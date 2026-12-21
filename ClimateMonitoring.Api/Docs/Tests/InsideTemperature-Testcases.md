# Testfall – Inside Temperature (C#)

## Testmiljö

- Testdatum: 2026-12-21
- Testmetod: Manuell API-testning med Postman
- Endpoint: `https://localhost:8000/api/temperature/inside`
- Förutsättning: Applikationen är startad och Postman är tillgängligt.

## Grundtestdata

```json
{
    "deviceId": "sensor-001",
    "type": "temperature",
    "location": "inside",
    "value": 23.5,
    "unit": "°C",
    "timestamp": "2026-12-20T13:00:00Z"
}
```

## TC-01 – Giltig temperaturmätning

**Krav:** En giltig mätning ska accepteras och kunna hämtas med korrekta uppgifter.

**Testdata:** Grundtestdata utan ändringar.

**Teststeg:**

1. Skicka ett POST-anrop med giltig testdata.
2. Kontrollera statuskod och svarsinnehåll.
3. Skicka ett GET-anrop till samma endpoint.
4. Kontrollera att mätningen har sparats med ett genererat measurementId och korrekta mätuppgifter.

**Förväntat resultat:** Båda anropen returnerar HTTP 200 OK. Mätningen sparas och kan hämtas med korrekta uppgifter.

**Faktiskt resultat:** POST returnerade HTTP 200 OK med tom svarskropp. GET returnerade HTTP 200 OK och bekräftade att mätningen hade sparats med korrekta uppgifter.

**Status:** Godkänt.

## TC-02 – Obligatoriska fält

**Krav:** Anrop där obligatoriska fält saknas ska avvisas.

**Testdata:** Grundtestdata där ett fält i taget tas bort: `deviceId`, `type`, `location`, `value`, `unit` och `timestamp`.

**Teststeg:**

1. Ta bort ett obligatoriskt fält från grundtestdatan.
2. Skicka ett POST-anrop.
3. Kontrollera statuskod och felmeddelande.
4. Upprepa för samtliga sex fält.
5. Skicka ett GET-anrop och kontrollera att inga ogiltiga mätningar har sparats.

**Förväntat resultat:** Samtliga ogiltiga POST-anrop returnerar HTTP 400 Bad Request. Felmeddelandet identifierar det saknade fältet. Inga ogiltiga mätningar sparas.

**Faktiskt resultat:** Testfallet genomfördes och godkändes enligt testaren.

**Status:** Godkänt.

## Sammanfattning

| Testfall-ID | Krav | Resultat |
|---|---|---|
| TC-01 | Giltig mätning | Godkänt |
| TC-02 | Obligatoriska fält | Godkänt |

Totalt: 2 genomförda och godkända testfall.

Övriga kravområden har inte dokumenterats som färdigtestade här.
