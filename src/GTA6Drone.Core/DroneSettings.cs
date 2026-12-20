namespace GTA6Drone.Core;

/// <summary>Limits and handling values for the game-independent flight prototype.</summary>
public sealed record DroneSettings
{
    public float MaxSpeed { get; init; } = 22f;
    public float Acceleration { get; init; } = 12f;
    public float Drag { get; init; } = 1.8f;
    public float VerticalAcceleration { get; init; } = 9f;
    public float YawDegreesPerSecond { get; init; } = 110f;
    public float MaxTiltDegrees { get; init; } = 28f;
    public float MaxAltitude { get; init; } = 120f;
    public float MinAltitude { get; init; } = 0f;
    public float BatteryLifeSeconds { get; init; } = 1200f;
    public float SignalRangeMeters { get; init; } = 300f;
    public float AutoReturnSignalPercent { get; init; } = 20f;

    public void Validate()
    {
        if (MaxSpeed <= 0 || Acceleration <= 0 || Drag < 0 ||
            VerticalAcceleration <= 0 || YawDegreesPerSecond <= 0 ||
            MaxTiltDegrees <= 0 || MaxTiltDegrees >= 90 ||
            MaxAltitude <= MinAltitude ||
            BatteryLifeSeconds <= 0 || SignalRangeMeters <= 0 ||
            !float.IsFinite(AutoReturnSignalPercent) ||
            AutoReturnSignalPercent < 0f || AutoReturnSignalPercent > 100f)
        {
            throw new ArgumentOutOfRangeException(nameof(DroneSettings),
                "Drone settings must contain usable limits and percentages.");
        }
    }
}
