using RoboTwin.Core.Models;

namespace RoboTwin.Core.Kinematics;

public class ForwardKinematicsSolver
{
    private readonly RobotConfiguration _config;

    public ForwardKinematicsSolver(RobotConfiguration? config = null)
    {
        _config = config ?? new RobotConfiguration();
    }

    public KinematicsResult Solve(JointAngles angles)
    {
        var fault = ValidateLimits(angles);

        double yawRad = DegreesToRadians(angles.BaseYawDeg);
        double shoulderRad = DegreesToRadians(angles.ShoulderPitchDeg);
        double elbowTotalRad = DegreesToRadians(angles.ShoulderPitchDeg + angles.ElbowPitchDeg);

        var shoulderPos = new Vector3D(0, _config.BaseHeight, 0);

        double r1 = _config.UpperArmLength * Math.Cos(shoulderRad);
        double y1 = _config.BaseHeight + _config.UpperArmLength * Math.Sin(shoulderRad);
        var elbowPos = new Vector3D(
            Math.Round(r1 * Math.Cos(yawRad), 4),
            Math.Round(y1, 4),
            Math.Round(-r1 * Math.Sin(yawRad), 4)
        );

        double r2 = r1 + _config.ForearmLength * Math.Cos(elbowTotalRad);
        double y2 = y1 + _config.ForearmLength * Math.Sin(elbowTotalRad);
        var endEffectorPos = new Vector3D(
            Math.Round(r2 * Math.Cos(yawRad), 4),
            Math.Round(y2, 4),
            Math.Round(-r2 * Math.Sin(yawRad), 4)
        );

        return new KinematicsResult(
            angles,
            shoulderPos,
            elbowPos,
            endEffectorPos,
            IsWithinLimits: fault is null,
            FaultMessage: fault
        );
    }

    private string? ValidateLimits(JointAngles angles)
    {
        if (Math.Abs(angles.BaseYawDeg) > _config.MaxBaseYawDeg)
            return $"Base yaw {angles.BaseYawDeg}° exceeds ±{_config.MaxBaseYawDeg}° limit.";

        if (angles.ShoulderPitchDeg < _config.MinShoulderPitchDeg || angles.ShoulderPitchDeg > _config.MaxShoulderPitchDeg)
            return $"Shoulder pitch {angles.ShoulderPitchDeg}° outside [{_config.MinShoulderPitchDeg}°, {_config.MaxShoulderPitchDeg}°].";

        if (angles.ElbowPitchDeg < _config.MinElbowPitchDeg || angles.ElbowPitchDeg > _config.MaxElbowPitchDeg)
            return $"Elbow pitch {angles.ElbowPitchDeg}° outside [{_config.MinElbowPitchDeg}°, {_config.MaxElbowPitchDeg}°].";

        return null;
    }

    private static double DegreesToRadians(double degrees) => degrees * Math.PI / 180.0;
}
