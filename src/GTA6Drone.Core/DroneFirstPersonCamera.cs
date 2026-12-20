using System.Numerics;

namespace GTA6Drone.Core;

/// <summary>
/// Produces a first-person camera pose attached to the drone.
/// This is a game-independent camera model, not a rendered video feed.
/// </summary>
public static class DroneFirstPersonCamera
{
    public static DroneCameraView CreateView(DroneState state, float fieldOfViewDegrees = 90f)
    {
        if (!float.IsFinite(fieldOfViewDegrees) ||
            fieldOfViewDegrees < 30f || fieldOfViewDegrees > 120f)
        {
            throw new ArgumentOutOfRangeException(nameof(fieldOfViewDegrees),
                "Camera field of view must be between 30 and 120 degrees.");
        }

        return new DroneCameraView(
            state.Position,
            state.YawDegrees,
            state.PitchDegrees,
            state.RollDegrees,
            fieldOfViewDegrees,
            state.IsFlying);
    }
}

/// <summary>A first-person camera snapshot attached to the drone body.</summary>
public readonly record struct DroneCameraView(
    Vector3 Position,
    float YawDegrees,
    float PitchDegrees,
    float RollDegrees,
    float FieldOfViewDegrees,
    bool IsActive);
