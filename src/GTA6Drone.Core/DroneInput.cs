namespace GTA6Drone.Core;

/// <summary>
/// Normalized pilot input. Every axis is expected to be in the range -1..1.
/// Positive pitch moves forward; positive roll moves right; positive yaw turns right.
/// Throttle is vertical input: -1 down, 0 hold, +1 up.
/// </summary>
public readonly record struct DroneInput(float Pitch, float Roll, float Yaw, float Throttle)
{
    public DroneInput Clamped() => new(
        Math.Clamp(Pitch, -1f, 1f),
        Math.Clamp(Roll, -1f, 1f),
        Math.Clamp(Yaw, -1f, 1f),
        Math.Clamp(Throttle, -1f, 1f));
}
