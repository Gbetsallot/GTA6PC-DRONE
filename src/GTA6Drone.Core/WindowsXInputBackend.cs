using System.Runtime.InteropServices;

namespace GTA6Drone.Core;

/// <summary>
/// Reads an XInput-compatible controller on Windows and converts it into the
/// platform-neutral gamepad format used by the drone input mapper.
/// </summary>
public static class WindowsXInputBackend
{
    private const uint ErrorSuccess = 0;
    private const ushort DpadUp = 0x0001;
    private const ushort DpadDown = 0x0002;
    private const ushort DpadLeft = 0x0004;
    private const ushort DpadRight = 0x0008;
    private const ushort Start = 0x0010;
    private const ushort Back = 0x0020;
    private const ushort LeftShoulder = 0x0100;
    private const ushort RightShoulder = 0x0200;
    private const ushort South = 0x1000;
    private const ushort East = 0x2000;
    private const ushort West = 0x4000;
    private const ushort North = 0x8000;

    /// <summary>
    /// Attempts to read a connected XInput controller (user index 0 through 3).
    /// Returns false when the platform is not Windows, the index is invalid,
    /// or no controller is connected at that index.
    /// </summary>
    public static bool TryGetState(int userIndex, out GamepadState state)
    {
        state = default;

        if (!OperatingSystem.IsWindows() || userIndex is < 0 or > 3)
            return false;

        try
        {
            if (XInputGetState((uint)userIndex, out var nativeState) != ErrorSuccess)
                return false;

            var pad = nativeState.Gamepad;
            var buttons = MapButtons(pad.Buttons);

            state = new GamepadState(
                NormalizeStick(pad.LeftThumbX),
                -NormalizeStick(pad.LeftThumbY),
                NormalizeStick(pad.RightThumbX),
                -NormalizeStick(pad.RightThumbY),
                pad.LeftTrigger / 255f,
                pad.RightTrigger / 255f,
                buttons);

            return true;
        }
        catch (DllNotFoundException)
        {
            return false;
        }
        catch (EntryPointNotFoundException)
        {
            return false;
        }
    }

    private static float NormalizeStick(short value) =>
        value < 0 ? value / 32768f : value / 32767f;

    private static GamepadButtons MapButtons(ushort value)
    {
        var result = GamepadButtons.None;

        if ((value & (South | DpadDown)) != 0) result |= GamepadButtons.South;
        if ((value & (East | DpadRight)) != 0) result |= GamepadButtons.East;
        if ((value & (West | DpadLeft)) != 0) result |= GamepadButtons.West;
        if ((value & (North | DpadUp)) != 0) result |= GamepadButtons.North;
        if ((value & LeftShoulder) != 0) result |= GamepadButtons.LeftShoulder;
        if ((value & RightShoulder) != 0) result |= GamepadButtons.RightShoulder;
        if ((value & Start) != 0) result |= GamepadButtons.Start;
        if ((value & Back) != 0) result |= GamepadButtons.Back;

        return result;
    }

    [DllImport("xinput1_4.dll", EntryPoint = "XInputGetState")]
    private static extern uint XInputGetState(uint userIndex, out XInputState state);

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputState
    {
        public uint PacketNumber;
        public XInputGamepad Gamepad;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct XInputGamepad
    {
        public ushort Buttons;
        public byte LeftTrigger;
        public byte RightTrigger;
        public short LeftThumbX;
        public short LeftThumbY;
        public short RightThumbX;
        public short RightThumbY;
    }
}
