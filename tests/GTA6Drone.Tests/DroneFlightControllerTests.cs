using System.Numerics;
using GTA6Drone.Core;
using Xunit;

namespace GTA6Drone.Tests;

public sealed class DroneFlightControllerTests
{
    [Fact]
    public void Launch_ClampsStartingAltitude_AndEnablesFlight()
    {
        var controller = new DroneFlightController(new DroneSettings { MaxAltitude = 50f });
        controller.Launch(new Vector3(3f, 4f, 100f));

        Assert.True(controller.State.IsFlying);
        Assert.Equal(new Vector3(3f, 4f, 50f), controller.State.Position);
        Assert.Equal(Vector3.Zero, controller.State.Velocity);
        Assert.Equal(100f, controller.State.BatteryPercent);
        Assert.Equal(100f, controller.State.SignalStrengthPercent);
        Assert.False(controller.State.IsReturning);
    }

    [Fact]
    public void WeakSignal_EnablesAutomaticReturnAndOverridesPilotDirection()
    {
        var controller = new DroneFlightController(new DroneSettings
        {
            SignalRangeMeters = 10f,
            AutoReturnSignalPercent = 80f,
            Acceleration = 100f,
            Drag = 0f
        });
        controller.Launch(Vector3.Zero);

        var outboundState = controller.Update(new DroneInput(1f, 0f, 0f, 0f), 0.2f);
        var returningState = controller.Update(new DroneInput(1f, 0f, 0f, 0f), 0.05f);

        Assert.True(returningState.IsReturning);
        Assert.True(returningState.Velocity.Y < outboundState.Velocity.Y);
    }

    [Fact]
    public void Battery_DecreasesWhileFlying()
    {
        var controller = new DroneFlightController(new DroneSettings { BatteryLifeSeconds = 100f });
        controller.Launch(Vector3.Zero);

        var state = controller.Update(default, 0.1f);

        Assert.True(state.BatteryPercent < 100f);
        Assert.Equal(99.9f, state.BatteryPercent, 3);
    }

    [Fact]
    public void Signal_DecreasesAsDroneMovesAwayFromLaunchPoint()
    {
        var controller = new DroneFlightController(new DroneSettings
        {
            SignalRangeMeters = 10f,
            Acceleration = 100f,
            Drag = 0f
        });
        controller.Launch(Vector3.Zero);

        var state = controller.Update(new DroneInput(1f, 0f, 0f, 0f), 0.1f);

        Assert.True(state.Position.Y > 0f);
        Assert.True(state.SignalStrengthPercent < 100f);
    }

    [Fact]
    public void Signal_ReachesZeroAtOrBeyondConfiguredRange()
    {
        var controller = new DroneFlightController(new DroneSettings
        {
            SignalRangeMeters = 1f,
            Acceleration = 100f,
            Drag = 0f
        });
        controller.Launch(Vector3.Zero);

        var state = controller.Update(new DroneInput(1f, 0f, 0f, 0f), 0.2f);

        Assert.Equal(0f, state.SignalStrengthPercent);
    }

    [Fact]
    public void ForwardInput_MovesDroneForward()
    {
        var controller = new DroneFlightController();
        controller.Launch(new Vector3(0f, 0f, 10f));

        var state = controller.Update(new DroneInput(1f, 0f, 0f, 0f), 0.1f);

        Assert.True(state.Position.Y > 0f);
        Assert.Equal(0f, state.Position.X, 4);
    }

    [Fact]
    public void Update_ClampsAltitudeToConfiguredCeiling()
    {
        var controller = new DroneFlightController(new DroneSettings
        {
            MaxAltitude = 10f,
            VerticalAcceleration = 100f
        });
        controller.Launch(new Vector3(0f, 0f, 9.9f));

        var state = controller.Update(new DroneInput(0f, 0f, 0f, 1f), 0.1f);

        Assert.Equal(10f, state.Position.Z);
        Assert.Equal(0f, state.Velocity.Z);
    }

    [Fact]
    public void Land_StopsFlightAndResetsAltitudeAndVelocity()
    {
        var controller = new DroneFlightController();
        controller.Launch(new Vector3(0f, 0f, 20f));
        controller.Update(new DroneInput(1f, 1f, 1f, 1f), 0.1f);

        controller.Land();

        Assert.False(controller.State.IsFlying);
        Assert.Equal(0f, controller.State.Position.Z);
        Assert.Equal(Vector3.Zero, controller.State.Velocity);
        Assert.False(controller.State.IsReturning);
    }

    [Fact]
    public void Update_WhileLanded_DoesNotMove()
    {
        var controller = new DroneFlightController();
        var before = controller.State;

        var after = controller.Update(new DroneInput(1f, 1f, 1f, 1f), 0.1f);

        Assert.Equal(before, after);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-0.01f)]
    [InlineData(0.251f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void Update_RejectsInvalidFrameDelta(float deltaSeconds)
    {
        var controller = new DroneFlightController();
        Assert.Throws<ArgumentOutOfRangeException>(
            () => controller.Update(default, deltaSeconds));
    }

    [Fact]
    public void Constructor_RejectsInvalidSettings()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new DroneFlightController(new DroneSettings { MaxSpeed = 0f }));
    }
}
