using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CityBike.Api.Tests;

public record PriceResponse(int Seconds, decimal Price);

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetBike_UnknownId_ReturnsNotFound()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/bikes/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPrice_61Seconds_Returns15()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/price?seconds=61");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        PriceResponse? body = await response.Content.ReadFromJsonAsync<PriceResponse>();
        Assert.NotNull(body);
        Assert.Equal(15m, body.Price);
    }

    [Fact]
    public async Task GetPrice_NegativeSeconds_ReturnsBadRequest()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/price?seconds=-5");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithoutKey_ReturnsUnauthorized()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/admin/customers");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetAdminCustomers_WithKey_ReturnsOk()
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/customers");
        request.Headers.Add("X-Api-Key", "test-admin-key");

        HttpResponseMessage response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // Kontrollfrågor
    //
    // 1. Vilken testnivå har dina tester i CityBike.Api.Tests enligt ISTQB, och varför
    // är det inte systemtest?
    // Svar: Integration. API:et körs i en testserver, men utan riktig databas, styrenhet
    // och app. Hela systemet körs inte, så det är inte systemtest.
    //
    // 2. Varför har du ett separat testprojekt för integrationstesterna?
    // Svar: Integrationstesterna är långsammare och behöver andra paket och API:et.
    // I ett eget projekt kan de snabba enhetstesterna köras för sig.
    //
    // 3. Vad skulle behöva ändras för att T3 från lektion 1 (en rad skapas i tabellen
    // Trips i en riktig SQL Server-databas) skulle kunna skrivas?
    // Svar: Det behövs en riktig databas i stället för InMemoryBikeRepository, och en kod
    // som sparar resor i tabellen Trips. Testet behöver en egen testdatabas som töms
    // efter varje test.
}
