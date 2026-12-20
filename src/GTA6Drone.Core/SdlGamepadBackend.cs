using System.Runtime.InteropServices;

namespace GTA6Drone.Core;

/// <summary>
/// Reads standard gamepads through SDL3. SDL maps supported Xbox and PlayStation
/// controllers to the same positional button and axis layout.
/// The application must ship the SDL3 native runtime alongside this assembly.
/// </summary>
public static class SdlGamepadBackend
{
    private const uint InitGamepad = 0x00002000;
    private static IntPtr _gamepad;
    private static bool _initialized;
    private static bool _initializationAttempted;

    /// <summary>
    /// Reads the first connected SDL-recognized gamepad. Returns false when none
    /// is connected or the SDL3 runtime is unavailable.
    /// </summary>
    public static bool TryGetState(out GamepadState state, out string controllerName)
    {
        state = default;
        controllerName = string.Empty;

        try
        {
            if (!EnsureInitialized())
                return false;

            SdlUpdateGamepads();

            if (_gamepad != IntPtr.Zero && !SdlGamepadConnected(_gamepad))
            {
                SdlCloseGamepad(_gamepad);
                _gamepad = IntPtr.Zero;
            }

            if (_gamepad == IntPtr.Zero)
                _gamepad = OpenFirstGamepad();

            if (_gamepad == IntPtr.Zero)
                return false;

            controllerName = Marshal.PtrToStringUTF8(SdlGetGamepadName(_gamepad))
                ?? "Unknown gamepad";

            state = new GamepadState(
                NormalizeStick(SdlGetGamepadAxis(_gamepad, 0)),
                NormalizeStick(SdlGetGamepadAxis(_gamepad, 1)),
                NormalizeStick(SdlGetGamepadAxis(_gamepad, 2)),
                NormalizeStick(SdlGetGamepadAxis(_gamepad, 3)),
                NormalizeTrigger(SdlGetGamepadAxis(_gamepad, 4)),
                NormalizeTrigger(SdlGetGamepadAxis(_gamepad, 5)),
                ReadButtons(_gamepad));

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

    private static bool EnsureInitialized()
    {
        if (_initialized)
            return true;

        if (_initializationAttempted)
            return false;

        _initializationAttempted = true;
        _initialized = SdlInit(InitGamepad);
        return _initialized;
    }

    private static IntPtr OpenFirstGamepad()
    {
        var ids = SdlGetGamepads(out var count);
        if (ids == IntPtr.Zero)
            return IntPtr.Zero;

        try
        {
            for (var i = 0; i < count; i++)
            {
                var instanceId = unchecked((uint)Marshal.ReadInt32(ids, i * sizeof(int)));
                var gamepad = SdlOpenGamepad(instanceId);
                if (gamepad != IntPtr.Zero)
                    return gamepad;
            }

            return IntPtr.Zero;
        }
        finally
        {
            SdlFree(ids);
        }
    }

    private static GamepadButtons ReadButtons(IntPtr gamepad)
    {
        var buttons = GamepadButtons.None;

        // SDL uses positional names: South/East are A/B on Xbox and
        // Cross/Circle on PlayStation controllers.
        if (SdlGetGamepadButton(gamepad, 0)) buttons |= GamepadButtons.South;
        if (SdlGetGamepadButton(gamepad, 1)) buttons |= GamepadButtons.East;
        if (SdlGetGamepadButton(gamepad, 9)) buttons |= GamepadButtons.LeftShoulder;
        if (SdlGetGamepadButton(gamepad, 10)) buttons |= GamepadButtons.RightShoulder;
        if (SdlGetGamepadButton(gamepad, 4)) buttons |= GamepadButtons.Back;
        if (SdlGetGamepadButton(gamepad, 6)) buttons |= GamepadButtons.Start;

        return buttons;
    }

    private static float NormalizeStick(short value) =>
        value < 0 ? value / 32768f : value / 32767f;

    private static float NormalizeTrigger(short value) =>
        Math.Clamp(value / 32767f, 0f, 1f);

    [DllImport("SDL3", EntryPoint = "SDL_Init", CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool SdlInit(uint flags);

    [DllImport("SDL3", EntryPoint = "SDL_UpdateGamepads", CallingConvention = CallingConvention.Cdecl)]
    private static extern void SdlUpdateGamepads();

    [DllImport("SDL3", EntryPoint = "SDL_GetGamepads", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr SdlGetGamepads(out int count);

    [DllImport("SDL3", EntryPoint = "SDL_OpenGamepad", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr SdlOpenGamepad(uint instanceId);

    [DllImport("SDL3", EntryPoint = "SDL_GamepadConnected", CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool SdlGamepadConnected(IntPtr gamepad);

    [DllImport("SDL3", EntryPoint = "SDL_GetGamepadName", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr SdlGetGamepadName(IntPtr gamepad);

    [DllImport("SDL3", EntryPoint = "SDL_GetGamepadAxis", CallingConvention = CallingConvention.Cdecl)]
    private static extern short SdlGetGamepadAxis(IntPtr gamepad, int axis);

    [DllImport("SDL3", EntryPoint = "SDL_GetGamepadButton", CallingConvention = CallingConvention.Cdecl)]
    [return: MarshalAs(UnmanagedType.I1)]
    private static extern bool SdlGetGamepadButton(IntPtr gamepad, int button);

    [DllImport("SDL3", EntryPoint = "SDL_CloseGamepad", CallingConvention = CallingConvention.Cdecl)]
    private static extern void SdlCloseGamepad(IntPtr gamepad);

    [DllImport("SDL3", EntryPoint = "SDL_free", CallingConvention = CallingConvention.Cdecl)]
    private static extern void SdlFree(IntPtr memory);
}
