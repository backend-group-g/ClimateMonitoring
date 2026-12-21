# Testfall – Inside Humidity (C#)

## Testmiljö

- **Testdatum:** 2026-12-21
- **Testmetod:** Manuell API-testning i Visual Studio
- **Utvecklingsmiljö:** Visual Studio
- **Endpoint:** `https://localhost:8000/api/measurements/inside/humidity`
- **Förutsättningar:**
  - ASP.NET Core API startad via Visual Studio.
  - API:et körs lokalt.
  - Inside Humidity-modulen är registrerad och tillgänglig.

## Grundtestdata

Följande JSON användes som grund för testerna. Värdet ändrades beroende på vilket testfall som genomfördes.

```json
{
  "deviceId": "test-001",
  "type": "humidity",
  "location": "inside",
  "value": 45.5,
  "unit": "%",
  "timestamp": "2026-12-14T23:00:00+01:00"
}
```

## Testfall

### TC-01 – Giltigt luftfuktighetsvärde

**Krav:** API:et ska acceptera ett giltigt luftfuktighetsvärde mellan 0 och 100 procent och spara mätningen.

**Testdata:**

```json
{
  "deviceId": "test-001",
  "type": "humidity",
  "location": "inside",
  "value": 45.5,
  "unit": "%",
  "timestamp": "2026-12-14T23:00:00+01:00"
}
```

**Teststeg:**
1. Starta API:et i Visual Studio.
2. Skicka en POST-förfrågan till endpointen med testdatan.
3. Kontrollera svaret från API:et.
4. Skicka en GET-förfrågan till samma endpoint.
5. Kontrollera att den sparade mätningen returneras.

**Förväntat resultat:**
- POST returnerar HTTP 201 Created.
- Mätningen sparas.
- GET returnerar HTTP 200 OK med korrekt mätdata.

**Faktiskt resultat:**
- API:et returnerade HTTP 201 Created.
- Mätningen sparades korrekt.
- GET returnerade HTTP 200 OK med det sparade luftfuktighetsvärdet 45.5 %.

**Status:** Godkänt

---

### TC-02 – Ogiltigt luftfuktighetsvärde under minimum

**Krav:** API:et ska avvisa luftfuktighetsvärden under 0 procent.

**Testdata:**

```json
{
  "deviceId": "test-001",
  "type": "humidity",
  "location": "inside",
  "value": -1,
  "unit": "%",
  "timestamp": "2026-12-14T23:00:00+01:00"
}
```

**Teststeg:**
1. Starta API:et i Visual Studio.
2. Skicka en POST-förfrågan med luftfuktighetsvärdet -1.
3. Kontrollera svaret från API:et.
4. Skicka en GET-förfrågan för att kontrollera att den ogiltiga mätningen inte har sparats.

**Förväntat resultat:**
- POST returnerar HTTP 400 Bad Request.
- API:et avvisar värdet eftersom det ligger under tillåtet intervall.
- Den ogiltiga mätningen sparas inte.

**Faktiskt resultat:**
- API:et returnerade HTTP 400 Bad Request.
- Valideringen fungerade korrekt och värdet avvisades.
- Den ogiltiga mätningen sparades inte.

**Status:** Godkänt

---

### TC-03 – Ogiltigt luftfuktighetsvärde över maximum

**Krav:** API:et ska avvisa luftfuktighetsvärden över 100 procent.

**Testdata:**

```json
{
  "deviceId": "test-001",
  "type": "humidity",
  "location": "inside",
  "value": 101,
  "unit": "%",
  "timestamp": "2026-12-14T23:00:00+01:00"
}
```

**Teststeg:**
1. Starta API:et i Visual Studio.
2. Skicka en POST-förfrågan med luftfuktighetsvärdet 101.
3. Kontrollera svaret från API:et.
4. Skicka en GET-förfrågan för att kontrollera att den ogiltiga mätningen inte har sparats.

**Förväntat resultat:**
- POST returnerar HTTP 400 Bad Request.
- API:et avvisar värdet eftersom det ligger över tillåtet intervall.
- Den ogiltiga mätningen sparas inte.

**Faktiskt resultat:**
- API:et returnerade HTTP 400 Bad Request.
- Valideringen fungerade korrekt och värdet avvisades.
- Den ogiltiga mätningen sparades inte.

**Status:** Godkänt

---

## Sammanfattning

| Testfall | Beskrivning | Resultat | Status |
|---|---|---|---|
| TC-01 | Giltigt värde (45.5 %) | HTTP 201 Created, mätningen sparades | Godkänt |
| TC-02 | Ogiltigt värde (-1 %) | HTTP 400 Bad Request, mätningen sparades inte | Godkänt |
| TC-03 | Ogiltigt värde (101 %) | HTTP 400 Bad Request, mätningen sparades inte | Godkänt |

**Totalt antal testfall:** 3

**Godkända testfall:** 3

**Underkända testfall:** 0

## Slutsats

Inside Humidity-modulen testades med ett giltigt luftfuktighetsvärde samt två ogiltiga värden. Testerna visade att API:et accepterar och sparar giltiga värden inom intervallet 0–100 procent, samtidigt som värden under 0 och över 100 avvisas.

Valideringen fungerade enligt förväntningarna och inga ogiltiga mätningar sparades.
