namespace GTA6Drone.Core;

/// <summary>
/// Platform-neutral snapshot of a standard gamepad. An input backend (for example
/// XInput or SDL) must translate the physical controller into these logical controls.
/// Stick axes are expected in the range -1..1; triggers are expected in 0..1.
/// </summary>
public readonly record struct GamepadState(
    float LeftStickX,
    float LeftStickY,
    float RightStickX,
    float RightStickY,
    float LeftTrigger,
    float RightTrigger,
    GamepadButtons Buttons);

/// <summary>Logical gamepad buttons, independent of Xbox/PlayStation button labels.</summary>
[Flags]
public enum GamepadButtons
{
    None = 0,
    South = 1 << 0,
    East = 1 << 1,
    West = 1 << 2,
    North = 1 << 3,
    LeftShoulder = 1 << 4,
    RightShoulder = 1 << 5,
    Start = 1 << 6,
    Back = 1 << 7
}

/// <summary>
/// Converts a standard gamepad snapshot to drone flight input.
/// Left stick controls flight direction, right stick X turns, and triggers control altitude.
/// </summary>
public static class GamepadInputMapper
{
    public static DroneInput Map(GamepadState state, float deadzone = 0.15f)
    {
        if (!float.IsFinite(deadzone) || deadzone < 0f || deadzone >= 1f)
            throw new ArgumentOutOfRangeException(nameof(deadzone));

        var pitch = ApplyDeadzone(-ClampAxis(state.LeftStickY), deadzone);
        var roll = ApplyDeadzone(ClampAxis(state.LeftStickX), deadzone);
        var yaw = ApplyDeadzone(ClampAxis(state.RightStickX), deadzone);

        // Right trigger ascends; left trigger descends.
        var ascend = ClampTrigger(state.RightTrigger);
        var descend = ClampTrigger(state.LeftTrigger);
        var throttle = ascend - descend;

        // Shoulder buttons provide digital altitude controls when triggers are unavailable.
        if ((state.Buttons & GamepadButtons.RightShoulder) != 0)
            throttle = MathF.Max(throttle, 1f);
        if ((state.Buttons & GamepadButtons.LeftShoulder) != 0)
            throttle = MathF.Min(throttle, -1f);

        return new DroneInput(pitch, roll, yaw, Math.Clamp(throttle, -1f, 1f));
    }

    private static float ClampAxis(float value) =>
        float.IsFinite(value) ? Math.Clamp(value, -1f, 1f) : 0f;

    private static float ClampTrigger(float value) =>
        float.IsFinite(value) ? Math.Clamp(value, 0f, 1f) : 0f;

    private static float ApplyDeadzone(float value, float deadzone) =>
        MathF.Abs(value) <= deadzone ? 0f : MathF.CopySign(
            (MathF.Abs(value) - deadzone) / (1f - deadzone), value);
}
