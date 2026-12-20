using System.Numerics;
using GTA6Drone.Core;
using Xunit;

namespace GTA6Drone.Tests;

public sealed class DroneFirstPersonCameraTests
{
    [Fact]
    public void CreateView_AttachesCameraToDroneAndCopiesItsOrientation()
    {
        var state = new DroneState(
            new Vector3(4f, 8f, 12f), Vector3.Zero,
            135f, -10f, 5f, true, 90f, 75f, false);

        var view = DroneFirstPersonCamera.CreateView(state);

        Assert.Equal(state.Position, view.Position);
        Assert.Equal(state.YawDegrees, view.YawDegrees);
        Assert.Equal(state.PitchDegrees, view.PitchDegrees);
        Assert.Equal(state.RollDegrees, view.RollDegrees);
        Assert.Equal(90f, view.FieldOfViewDegrees);
        Assert.True(view.IsActive);
    }

    [Fact]
    public void CreateView_IsInactiveWhenDroneIsLanded()
    {
        var view = DroneFirstPersonCamera.CreateView(default);

        Assert.False(view.IsActive);
    }

    [Theory]
    [InlineData(29f)]
    [InlineData(121f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void CreateView_RejectsInvalidFieldOfView(float fieldOfView)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DroneFirstPersonCamera.CreateView(default, fieldOfView));
    }
}
