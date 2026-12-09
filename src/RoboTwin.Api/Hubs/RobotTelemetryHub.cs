using Microsoft.AspNetCore.SignalR;
using RoboTwin.Core.Models;
using RoboTwin.Core.Simulation;

namespace RoboTwin.Api.Hubs;

public class RobotTelemetryHub : Hub
{
    private readonly RobotSimulationEngine _engine;

    public RobotTelemetryHub(RobotSimulationEngine engine)
    {
        _engine = engine;
    }

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("ReceiveTelemetry", _engine.GetCurrentSnapshot());
        await base.OnConnectedAsync();
    }

    public async Task SetManualAngles(double baseYawDeg, double shoulderPitchDeg, double elbowPitchDeg)
    {
        var snapshot = _engine.SetManualAngles(new JointAngles(baseYawDeg, shoulderPitchDeg, elbowPitchDeg));
        await Clients.All.SendAsync("ReceiveTelemetry", snapshot);
    }

    public async Task StartAutoCycle()
    {
        _engine.StartAutoCycle();
        await Clients.All.SendAsync("ReceiveTelemetry", _engine.GetCurrentSnapshot());
    }

    public async Task StopAutoCycle()
    {
        _engine.StopAutoCycle();
        await Clients.All.SendAsync("ReceiveTelemetry", _engine.GetCurrentSnapshot());
    }

    public async Task ResetHome()
    {
        var snapshot = _engine.ResetHome();
        await Clients.All.SendAsync("ReceiveTelemetry", snapshot);
    }
}
