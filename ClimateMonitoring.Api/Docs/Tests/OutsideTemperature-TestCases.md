# Test Cases – OutsideTemperature

**Tester:** Elham Mirzavand  
**Test Date:** 2026-12-17
**Testing Tool:** Postman  
**Branch:** feature/outside-temperature

## API Endpoints

| Method | Endpoint |
|---|---|
| POST | `https://localhost:8000/api/temperature/outside` |
| GET | `https://localhost:8000/api/temperature/outside` |

---

## OT-TC-001 – Valid Temperature Measurement

### Objective
Verify that a valid outside temperature measurement is accepted, stored and retrieved correctly, including a negative temperature value.

### Preconditions
- The API is running.
- Postman is available.
- ClimateRelay is stopped.
- No previous measurement is stored.

### Test Data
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

### Test Steps

#### POST Request
1. Open Postman and select POST.
2. Enter `https://localhost:8000/api/temperature/outside`.
3. Select Body → raw → JSON.
4. Paste the test data and click Send.
5. Verify the response status code.

#### GET Request
1. Create a GET request in Postman.
2. Enter `https://localhost:8000/api/temperature/outside`.
3. Click Send.
4. Verify the status code and response data.

### Expected Result

#### POST Request
- Returns 201 Created.
- Accepts the negative temperature value.
- Stores the measurement successfully.

#### GET Request
- Returns 200 OK.
- Returns the latest stored measurement.
- All returned properties match the submitted test data.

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

### Actual Result
- POST: To be completed after execution.
- GET: To be completed after execution.

---

## OT-TC-002 – Invalid Temperature Measurement

### Objective
Verify that a measurement with an invalid unit is rejected and does not overwrite the latest valid measurement.

### Preconditions
- The API is running.
- Postman is available.
- ClimateRelay is stopped.
- A valid measurement matching the test data in OT-TC-001 has been stored. Submit it as setup if necessary.

### Test Data
```json
{
    "deviceId": "outside-temp-ds18b20",
    "type": "temperature",
    "location": "outside",
    "value": 20,
    "unit": "hPa",
    "timestamp": "2026-12-21T10:05:00+01:00"
}
```

### Test Steps

#### POST Request
1. Open Postman and select POST.
2. Enter `https://localhost:8000/api/temperature/outside`.
3. Select Body → raw → JSON.
4. Paste the invalid test data and click Send.
5. Verify the status code and validation error message.

#### GET Request
1. Create a GET request in Postman.
2. Enter `https://localhost:8000/api/temperature/outside`.
3. Click Send.
4. Verify the status code and confirm that the previous valid measurement remains unchanged.

### Expected Result

#### POST Request
- Returns 400 Bad Request.
- Returns the validation error "Unit must be °C."
- Rejects the invalid measurement without storing it.

#### GET Request
- Returns 200 OK.
- Returns the previously stored valid measurement unchanged.
- The temperature remains -5.5 °C.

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

### Actual Result
- POST: To be completed after execution.
- GET: To be completed after execution.