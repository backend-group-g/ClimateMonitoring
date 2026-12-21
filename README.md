# Climate Monitoring API

A REST API built with ASP.NET Core for receiving,
storing and retrieving climate measurements from
sensor devices through ClimateRelay.

## Group Members and Responsibilities

| Group member | Responsibility |
| --- | --- |
| Elham Mirzavand | Outside Temperature module|
| Jack Tissmar | Inside Temperature module |
| Barbara Tünde Bacsárdi | Inside Humidity module |


## Features

- Outside temperature monitoring.
- Inside temperature monitoring.
- Inside humidity monitoring.
- Request validation using Data Annotations.
- In-memory measurement storage.
- Retrieval of the latest measurements.
- Web dashboard with automatic updates.
- Manual API testing using Postman.

## Technologies

- .NET 11
- ASP.NET Core Minimal API
- C#
- HTML
- CSS
- JavaScript
- Postman
- Git and GitHub

## Architecture

The project follows a modular architecture where
each measurement module has its own responsibilities.

Each module consists of:

- **Models:** Define request and response data
  and validation rules.
- **Endpoints:** Handle HTTP requests and responses.
- **Services:** Handle business logic.
- **Repositories:** Handle measurement storage
  and retrieval.

The project follows the Separation of Concerns (SoC)
principle to improve maintainability, readability
and testability.

## System Overview

ClimateRelay receives sensor measurements via MQTT and forwards them to the backend using HTTP POST requests. The backend validates and stores the latest measurements in memory. The dashboard retrieves them using HTTP GET requests every 10 seconds.
The dashboard displays outside temperature, inside temperature and inside humidity.

## Prerequisites

- .NET 11 SDK is required to build and run the project.
- Postman for manual API testing.
- ClimateRelay for receiving live sensor data.

## Getting Started

### 1. Restore Dependencies

Run the following command from the solution directory:

```bash
dotnet restore
```

### 2. Build the Project

```bash
dotnet build
```

### 3. Run the API

```bash
dotnet run --project ClimateMonitoring.Api
```

The application is available at:

https://localhost:8000


## API Endpoints

### Outside Temperature

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/temperature/outside` | Submit an outside temperature measurement |
| GET | `/api/temperature/outside` | Retrieve the latest outside temperature |

### Inside Temperature

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/temperature/inside` | Submit an inside temperature measurement |
| GET | `/api/temperature/inside` | Retrieve the latest inside temperature |

### Inside Humidity

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/measurements/inside/humidity` | Submit an inside humidity measurement |
| GET | `/api/measurements/inside/humidity` | Retrieve the latest inside humidity |

## Example Request

### Outside Temperature

```json
{
    "deviceId": "outside-temp-ds18b20",
    "type": "temperature",
    "location": "outside",
    "value": -5.5,
    "unit": "°C",
    "timestamp": "2026-12-21T10:00:00+01:00"
}
```

### Inside Temperature

```json
{
    "deviceId": "inside-temp-bmp180",
    "type": "temperature",
    "location": "inside",
    "value": 23.5,
    "unit": "°C",
    "timestamp": "2026-12-21T10:00:00+01:00"
}
```

### Inside Humidity

```json
{
    "deviceId": "inside-humi-dht11",
    "type": "humidity",
    "location": "inside",
    "value": 31.0,
    "unit": "%",
    "timestamp": "2026-12-21T10:00:00+01:00"
}
```

## HTTP Status Codes

| Status Code | Description |
|-------------|-------------|
| 200 OK | Successful request |
| 201 Created | Measurement successfully stored |
| 400 Bad Request | Invalid measurement data |
| 404 Not Found | Requested measurement or resource not available |

## ClimateRelay

ClimateRelay receives sensor measurements through MQTT
and forwards them to the API using HTTP POST requests.

Start the API before running ClimateRelay.

Open a separate PowerShell terminal for each measurement
type in the directory containing ClimateRelay.exe.

### Outside Temperature

```powershell
.\ClimateRelay.exe -type outside-temp -url "https://localhost:8000/api/temperature/outside"
```

### Inside Temperature

```powershell
.\ClimateRelay.exe -type inside-temp -url "https://localhost:8000/api/temperature/inside"
```

### Inside Humidity

```powershell
.\ClimateRelay.exe -type inside-humidity -url "https://localhost:8000/api/measurements/inside/humidity"
```

ClimateRelay is only required for receiving live sensor
measurements. Measurements can also be submitted
manually using Postman.

## Dashboard

The web dashboard is implemented using HTML, CSS
and JavaScript and is served from the `wwwroot`
directory.

To access the dashboard, start the API and open:

https://localhost:8000

### Dashboard Features

- Displays outside temperature, inside temperature
  and inside humidity.
- Displays measurement values and units.
- Displays the timestamp of the received measurement.
- Automatically retrieves measurements every 10 seconds.
- Handles empty API responses.
- Displays "--" and "Not connected" when no
  measurement is available.

## Testing

Manual API test cases are documented in the `tests` folder.

## Limitations

- Measurements are stored in memory.
- Stored measurements are lost when the API restarts.
- Live measurements depend on ClimateRelay.
- Only the latest available measurements are displayed.
- Historical measurement data is not stored.
- The "Not connected" status indicates that no
  measurement is available, rather than directly
  detecting the ClimateRelay connection status.

  ## Use of AI

AI tools, including ChatGPT, were used as supporting
tools during the development process for:

- Architecture and design discussions.
- Code suggestions and implementation guidance.
- Debugging and troubleshooting.
- Test case design.
- Dashboard development.
- Technical documentation.


