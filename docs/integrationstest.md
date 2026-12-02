# Integrationstest: administratörsfunktionen kräver nyckel

## Syfte

Testet visar att administratörsfunktionen är skyddad. Utan nyckel får man inte se kundlistan (T11).

## Förutsättningar

API:et körs i en testserver i samma process med WebApplicationFactory. Cyklarna finns i minnet och ingen databas används.

## Anrop

GET /api/admin/customers utan huvudet X-Api-Key.

## Förväntat resultat

Statuskod 401 Unauthorized. Ingen kundlista skickas tillbaka.

## Hur det körs

Kör dotnet test tests/CityBike.Api.Tests. Svaret ska visa Passed och Failed: 0.
