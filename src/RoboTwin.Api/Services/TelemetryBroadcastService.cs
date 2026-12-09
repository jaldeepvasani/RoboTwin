using Microsoft.AspNetCore.SignalR;
using RoboTwin.Api.Hubs;
using RoboTwin.Core.Simulation;

namespace RoboTwin.Api.Services;

public class TelemetryBroadcastService : BackgroundService
{
    private readonly RobotSimulationEngine _engine;
    private readonly IHubContext<RobotTelemetryHub> _hubContext;
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(33); // ~30 Hz

    public TelemetryBroadcastService(
        RobotSimulationEngine engine,
        IHubContext<RobotTelemetryHub> hubContext)
    {
        _engine = engine;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TickInterval);

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            var snapshot = _engine.Step(TickInterval.TotalSeconds);
            await _hubContext.Clients.All.SendAsync("ReceiveTelemetry", snapshot, stoppingToken);
        }
    }
}
