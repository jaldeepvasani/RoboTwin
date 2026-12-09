using RoboTwin.Core.Kinematics;
using RoboTwin.Core.Models;
using RoboTwin.Core.Simulation;

namespace RoboTwin.Tests;

public class RobotSimulationEngineTests
{
    [Fact]
    public void SetManualAngles_SwitchesToManualAndUpdatesPosition()
    {
        var engine = new RobotSimulationEngine(new ForwardKinematicsSolver());

        var snapshot = engine.SetManualAngles(new JointAngles(30, 60, -30));

        Assert.Equal(OperationMode.Manual, snapshot.Mode);
        Assert.Equal(30, snapshot.Kinematics.Angles.BaseYawDeg);
    }

    [Fact]
    public void Step_InAutoCycle_CompletesPickAndPlaceCycles()
    {
        var engine = new RobotSimulationEngine(new ForwardKinematicsSolver());
        engine.StartAutoCycle();

        TelemetrySnapshot snapshot = engine.GetCurrentSnapshot();
        for (int i = 0; i < 100; i++)
        {
            snapshot = engine.Step(0.1);
        }

        Assert.Equal(OperationMode.AutoCycle, snapshot.Mode);
        Assert.True(snapshot.CycleCount >= 1);
    }
}
