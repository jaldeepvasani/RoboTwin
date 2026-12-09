# RoboTwin — 3D Industrial Robot Digital Twin

![.NET CI](https://github.com/jaldeepvasani/RoboTwin/actions/workflows/ci.yml/badge.svg)

**Live Interactive Demo:** https://robotwin.onrender.com/ *(Free cloud instance — allow ~30s cold start on initial load)*

A lightweight, web-based **3D Industrial Robot Digital Twin & Telemetry Dashboard** built with **C# / .NET 11**, **ASP.NET Core SignalR**, and **Three.js**. Inspired by industrial virtual commissioning workflows, RoboTwin decouples deterministic kinematics and cycle simulation in a testable .NET class library from real-time 30 Hz WebSocket visualization in the browser.

![RoboTwin 3D Cell](docs/preview.png)

## Architecture

- **`RoboTwin.Core` (C# Class Library):**
  - **Forward Kinematics Solver:** Computes 3D joint and Tool Center Point (TCP) positions in a Y-up right-handed coordinate frame with configurable joint-limit fault detection.
  - **Simulation State Engine:** Thread-safe state machine supporting automated 7-waypoint pick-and-place cycles and real-time manual joint jogging.
- **`RoboTwin.Api` (ASP.NET Core + SignalR):**
  - **30 Hz Telemetry Broadcaster:** `BackgroundService` streaming joint angles, TCP coordinates, cycle counters, and safety faults over SignalR (`/hubs/telemetry`) plus a REST snapshot endpoint (`/api/telemetry`).
  - **3D Web Viewport (`wwwroot`):** Zero-build Three.js client with orbit controls, live workpiece transfer animation, manual override sliders, and visual fault highlighting.
- **`RoboTwin.Tests` (xUnit):**
  - Unit tests verifying forward kinematics geometry, joint limit fault triggers, and automated cycle completion.

## Quickstart

### Run Locally (.NET 11 SDK)

    dotnet test
    dotnet run --project src/RoboTwin.Api

Open the local URL printed in the terminal (e.g., `http://localhost:5222`).

### Run with Docker

    docker build -t robotwin:latest .
    docker run -p 8080:8080 robotwin:latest

Open `http://localhost:8080`.
