using System.Numerics;

namespace GTA6Drone.Core;

/// <summary>Snapshot of the simulated drone. Coordinates use X=right, Y=forward, Z=up.</summary>
public readonly record struct DroneState(
    Vector3 Position,
    Vector3 Velocity,
    float YawDegrees,
    float PitchDegrees,
    float RollDegrees,
    bool IsFlying,
    float BatteryPercent,
    float SignalStrengthPercent,
    bool IsReturning);
