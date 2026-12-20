using GTA6Drone.Core;
using Xunit;

namespace GTA6Drone.Tests;

public sealed class GamepadInputMapperTests
{
    [Fact]
    public void Map_LeftStickControlsForwardAndStrafe()
    {
        var input = GamepadInputMapper.Map(new GamepadState(
            0.8f, -0.9f, 0f, 0f, 0f, 0f, GamepadButtons.None));

        Assert.True(input.Pitch > 0f);
        Assert.True(input.Roll > 0f);
    }

    [Fact]
    public void Map_RightStickXTurnsDrone()
    {
        var input = GamepadInputMapper.Map(new GamepadState(
            0f, 0f, -1f, 0f, 0f, 0f, GamepadButtons.None));

        Assert.Equal(-1f, input.Yaw);
    }

    [Fact]
    public void Map_TriggersControlAltitude()
    {
        var input = GamepadInputMapper.Map(new GamepadState(
            0f, 0f, 0f, 0f, 0.2f, 0.9f, GamepadButtons.None));

        Assert.Equal(0.7f, input.Throttle, 4);
    }

    [Fact]
    public void Map_DeadzoneSuppressesStickDrift()
    {
        var input = GamepadInputMapper.Map(new GamepadState(
            0.1f, -0.1f, 0.05f, 0f, 0f, 0f, GamepadButtons.None));

        Assert.Equal(0f, input.Pitch);
        Assert.Equal(0f, input.Roll);
        Assert.Equal(0f, input.Yaw);
    }

    [Fact]
    public void Map_ShoulderButtonsProvideDigitalAltitude()
    {
        var input = GamepadInputMapper.Map(new GamepadState(
            0f, 0f, 0f, 0f, 0f, 0f,
            GamepadButtons.RightShoulder));

        Assert.Equal(1f, input.Throttle);
    }

    [Fact]
    public void Map_ClampsOutOfRangeValues()
    {
        var input = GamepadInputMapper.Map(new GamepadState(
            5f, -5f, 3f, 0f, 0f, 4f, GamepadButtons.None));

        Assert.Equal(1f, input.Pitch);
        Assert.Equal(1f, input.Roll);
        Assert.Equal(1f, input.Yaw);
        Assert.Equal(1f, input.Throttle);
    }

    [Fact]
    public void Map_RejectsInvalidDeadzone()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GamepadInputMapper.Map(default, 1f));
    }
}
