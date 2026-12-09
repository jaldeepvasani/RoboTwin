using System.Text.Json.Serialization;
using RoboTwin.Api.Hubs;
using RoboTwin.Api.Services;
using RoboTwin.Core.Kinematics;
using RoboTwin.Core.Simulation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ForwardKinematicsSolver>();
builder.Services.AddSingleton<RobotSimulationEngine>();
builder.Services.AddHostedService<TelemetryBroadcastService>();

builder.Services.AddSingleton<MqttTelemetryPublisherService>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<MqttTelemetryPublisherService>());

builder.Services.AddSignalR()
    .AddJsonProtocol(options =>
    {
        options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/telemetry", (RobotSimulationEngine engine) => Results.Ok(engine.GetCurrentSnapshot()));
app.MapGet("/api/mqtt/status", (MqttTelemetryPublisherService mqtt) => Results.Ok(mqtt.GetStatus()));
app.MapHub<RobotTelemetryHub>("/hubs/telemetry");

app.Run();
