using RoboTwin.Core.Kinematics;
using RoboTwin.Core.Models;

namespace RoboTwin.Core.Simulation;

public enum OperationMode
{
    Manual,
    AutoCycle
}

public record TelemetrySnapshot(
    KinematicsResult Kinematics,
    OperationMode Mode,
    int CycleCount,
    DateTimeOffset Timestamp
);

public class RobotSimulationEngine
{
    private readonly ForwardKinematicsSolver _solver;
    private readonly object _sync = new();

    // Industrial Pick-and-Place waypoint sequence (BaseYaw, ShoulderPitch, ElbowPitch)
    private static readonly JointAngles[] PickAndPlaceWaypoints =
    [
        new(0, 45, -45),    // 0: Home
        new(-45, 25, -40),  // 1: Approach Pick station
        new(-45, 5, -25),   // 2: Pick part
        new(-45, 45, -50),  // 3: Lift part
        new(45, 45, -50),   // 4: Carry to Place station
        new(45, 5, -25),    // 5: Place part
        new(45, 35, -45)    // 6: Retract
    ];

    private JointAngles _currentAngles = PickAndPlaceWaypoints[0];
    private OperationMode _mode = OperationMode.AutoCycle;
    private int _waypointIndex = 1;
    private int _cycleCount;
    private const double JointSpeedDegPerSec = 90.0;

    public RobotSimulationEngine(ForwardKinematicsSolver solver)
    {
        _solver = solver;
    }

    public TelemetrySnapshot GetCurrentSnapshot()
    {
        lock (_sync)
        {
            return BuildSnapshot();
        }
    }

    public TelemetrySnapshot SetManualAngles(JointAngles angles)
    {
        lock (_sync)
        {
            _mode = OperationMode.Manual;
            _currentAngles = angles;
            return BuildSnapshot();
        }
    }

    public void StartAutoCycle()
    {
        lock (_sync)
        {
            _mode = OperationMode.AutoCycle;
        }
    }

    public void StopAutoCycle()
    {
        lock (_sync)
        {
            _mode = OperationMode.Manual;
        }
    }

    public TelemetrySnapshot ResetHome()
    {
        lock (_sync)
        {
            _mode = OperationMode.Manual;
            _waypointIndex = 1;
            _currentAngles = PickAndPlaceWaypoints[0];
            return BuildSnapshot();
        }
    }

    public TelemetrySnapshot Step(double deltaSeconds)
    {
        lock (_sync)
        {
            if (_mode == OperationMode.AutoCycle)
            {
                var target = PickAndPlaceWaypoints[_waypointIndex];
                double maxStep = JointSpeedDegPerSec * deltaSeconds;

                _currentAngles = new JointAngles(
                    MoveTowards(_currentAngles.BaseYawDeg, target.BaseYawDeg, maxStep),
                    MoveTowards(_currentAngles.ShoulderPitchDeg, target.ShoulderPitchDeg, maxStep),
                    MoveTowards(_currentAngles.ElbowPitchDeg, target.ElbowPitchDeg, maxStep)
                );

                if (ReachedTarget(_currentAngles, target))
                {
                    _waypointIndex = (_waypointIndex + 1) % PickAndPlaceWaypoints.Length;
                    if (_waypointIndex == 0)
                    {
                        _cycleCount++;
                    }
                }
            }

            return BuildSnapshot();
        }
    }

    private TelemetrySnapshot BuildSnapshot() =>
        new(_solver.Solve(_currentAngles), _mode, _cycleCount, DateTimeOffset.UtcNow);

    private static double MoveTowards(double current, double target, double maxDelta)
    {
        double diff = target - current;
        return Math.Abs(diff) <= maxDelta ? target : current + Math.Sign(diff) * maxDelta;
    }

    private static bool ReachedTarget(JointAngles a, JointAngles b) =>
        Math.Abs(a.BaseYawDeg - b.BaseYawDeg) < 0.01 &&
        Math.Abs(a.ShoulderPitchDeg - b.ShoulderPitchDeg) < 0.01 &&
        Math.Abs(a.ElbowPitchDeg - b.ElbowPitchDeg) < 0.01;
}
