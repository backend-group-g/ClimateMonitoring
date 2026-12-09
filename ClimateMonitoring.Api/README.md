# Climate Monitoring System

A modular ASP.NET Core Web API for receiving, validating, storing and displaying climate measurements from sensors.

## Project Status

This project is currently under development. The architecture and conventions below are initial proposals and may change as the team agrees on implementation details.

## System Overview

```text
Sensors → MQTT Broker → Relay → Web API → Dashboard (via GET requests)
```

The API receives measurements from the Relay, validates incoming data and makes the latest valid measurements available to the dashboard.

## Architecture

The project follows a Modular Monolith architecture with one ASP.NET Core project and separate folders for each module.

```text
ClimateMonitoring/
├── ClimateMonitoring.Api/
│   ├── Modules/
│   │   ├── OutsideTemperature/
│   │   ├── InsideTemperature/
│   │   ├── InsideHumidity/
│   │   └── InsidePressure/
│   ├── wwwroot/
│   ├── Program.cs
│   └── appsettings.json
├── docs/                 (planned)
├── .gitignore
└── README.md
```

Each selected module will contain Models, Endpoints, Services and Repositories. The final selection of modules is to be agreed by the team.

## Planned API Endpoints

| Method | Endpoint | Purpose |
| --- | --- | --- |
| POST / GET | `/api/measurements/outside/temperature` | Receive / retrieve outside temperature |
| POST / GET | `/api/measurements/inside/temperature` | Receive / retrieve inside temperature |
| POST / GET | `/api/measurements/inside/humidity` | Receive / retrieve inside humidity |
| POST / GET | `/api/measurements/inside/pressure` | Receive / retrieve inside pressure |

## Example API Response

```json
{
  "deviceId": "pressure-inside-01",
  "type": "pressure",
  "location": "inside",
  "value": 1013,
  "unit": "hPa",
  "timestamp": "2026-12-04T08:15:00+01:00"
}
```

Proposed validation error format (400 Bad Request):

```json
{
  "errors": ["DeviceId is required.", "Invalid unit."]
}
```

## Getting Started

Install the .NET SDK matching the project's target framework. From the solution root, run:

```bash
dotnet restore
dotnet run --project ClimateMonitoring.Api
```

Open the URL shown in the terminal. The dashboard will be available at the application root once implemented and configured.

## Git and Collaboration

- Work in separate feature branches, such as `feature/inside-pressure`.
- Write clear commit messages.
- Create pull requests and have another team member review them before merging into `main`.
- Follow the agreed module structure and API conventions.

## Testing

Each team member will document and execute valid and invalid measurement test cases for their module. Invalid measurements must not replace the latest valid measurement. The team will also test the integrated dashboard, including missing measurements and error handling.

Test cases and results will be documented in `docs/`.

## Team and Responsibilities

To be completed once module ownership is agreed.

## Technical Decisions

- Architecture: Modular Monolith.
- Storage and validation implementation: to be agreed.

## AI Usage and Limitations

ChatGPT was used to help draft this initial README and discuss architecture and API conventions. The team will review these suggestions and document further AI usage and known limitations during development.
