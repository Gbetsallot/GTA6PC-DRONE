using GTA6Drone.Core;
using Xunit;

namespace GTA6Drone.Tests;

public sealed class KeyboardInputMapperTests
{
    [Fact]
    public void Map_ForwardAndRight_ReturnsPositivePitchAndRoll()
    {
        var input = KeyboardInputMapper.Map(DroneKeys.Forward | DroneKeys.Right);

        Assert.Equal(1f, input.Pitch);
        Assert.Equal(1f, input.Roll);
        Assert.Equal(0f, input.Yaw);
        Assert.Equal(0f, input.Throttle);
    }

    [Fact]
    public void Map_BackwardAndLeft_ReturnsNegativePitchAndRoll()
    {
        var input = KeyboardInputMapper.Map(DroneKeys.Backward | DroneKeys.Left);

        Assert.Equal(-1f, input.Pitch);
        Assert.Equal(-1f, input.Roll);
    }

    [Fact]
    public void Map_TurnAndVerticalKeys_ReturnExpectedAxes()
    {
        var input = KeyboardInputMapper.Map(
            DroneKeys.TurnRight | DroneKeys.Descend);

        Assert.Equal(1f, input.Yaw);
        Assert.Equal(-1f, input.Throttle);
    }

    [Fact]
    public void Map_OpposingKeysCancelOut()
    {
        var input = KeyboardInputMapper.Map(
            DroneKeys.Forward | DroneKeys.Backward |
            DroneKeys.Ascend | DroneKeys.Descend);

        Assert.Equal(0f, input.Pitch);
        Assert.Equal(0f, input.Throttle);
    }

    [Fact]
    public void Map_NoKeys_ReturnsNeutralInput()
    {
        Assert.Equal(default, KeyboardInputMapper.Map(DroneKeys.None));
    }
}
