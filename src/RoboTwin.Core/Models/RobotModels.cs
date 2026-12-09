namespace RoboTwin.Core.Models;

public readonly record struct Vector3D(double X, double Y, double Z);

public readonly record struct JointAngles(
    double BaseYawDeg,
    double ShoulderPitchDeg,
    double ElbowPitchDeg
);

public record RobotConfiguration(
    double BaseHeight = 1.0,
    double UpperArmLength = 2.0,
    double ForearmLength = 1.5,
    double MaxBaseYawDeg = 180.0,
    double MinShoulderPitchDeg = -10.0,
    double MaxShoulderPitchDeg = 135.0,
    double MinElbowPitchDeg = -135.0,
    double MaxElbowPitchDeg = 135.0
);

public record KinematicsResult(
    JointAngles Angles,
    Vector3D ShoulderPosition,
    Vector3D ElbowPosition,
    Vector3D EndEffectorPosition,
    bool IsWithinLimits,
    string? FaultMessage = null
);
