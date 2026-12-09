using RoboTwin.Core.Kinematics;
using RoboTwin.Core.Models;

namespace RoboTwin.Tests;

public class ForwardKinematicsSolverTests
{
    private readonly ForwardKinematicsSolver _solver = new(new RobotConfiguration(
        BaseHeight: 1.0,
        UpperArmLength: 2.0,
        ForearmLength: 1.5
    ));

    [Fact]
    public void Solve_ZeroAngles_ExtendsHorizontallyAlongX()
    {
        var result = _solver.Solve(new JointAngles(0, 0, 0));

        Assert.True(result.IsWithinLimits);
        Assert.Equal(new Vector3D(0, 1.0, 0), result.ShoulderPosition);
        Assert.Equal(new Vector3D(2.0, 1.0, 0), result.ElbowPosition);
        Assert.Equal(new Vector3D(3.5, 1.0, 0), result.EndEffectorPosition);
    }

    [Fact]
    public void Solve_ShoulderAt90Deg_PointsStraightUp()
    {
        var result = _solver.Solve(new JointAngles(0, 90, 0));

        Assert.True(result.IsWithinLimits);
        Assert.Equal(new Vector3D(0, 3.0, 0), result.ElbowPosition);
        Assert.Equal(new Vector3D(0, 4.5, 0), result.EndEffectorPosition);
    }

    [Fact]
    public void Solve_BaseYaw90Deg_RotatesTowardNegativeZ()
    {
        var result = _solver.Solve(new JointAngles(90, 0, 0));

        Assert.True(result.IsWithinLimits);
        Assert.Equal(new Vector3D(0, 1.0, -3.5), result.EndEffectorPosition);
    }

    [Fact]
    public void Solve_ExceedingBaseLimit_ReturnsFault()
    {
        var result = _solver.Solve(new JointAngles(200, 0, 0));

        Assert.False(result.IsWithinLimits);
        Assert.NotNull(result.FaultMessage);
    }
}
