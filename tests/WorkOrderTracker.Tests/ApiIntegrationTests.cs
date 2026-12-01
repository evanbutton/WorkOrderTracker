using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using WorkOrderTracker.Api.Dtos;
using WorkOrderTracker.Core.Models;

namespace WorkOrderTracker.Tests;

/// <summary>Spins up the real app against a throwaway SQLite file and exercises it over HTTP.</summary>
public sealed class ApiIntegrationTests : IClassFixture<ApiIntegrationTests.TestFactory>
{
    public sealed class TestFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"wot-test-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:Default", $"Data Source={_dbPath}");
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(_dbPath)) File.Delete(_dbPath);
        }
    }

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client;

    public ApiIntegrationTests(TestFactory factory) => _client = factory.CreateClient();

    private async Task<string> RegisterAndGetTokenAsync(string email)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            email,
            displayName = "Integration Tester",
            password = "correct-horse-battery"
        });
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(Json);
        return auth!.Token;
    }

    [Fact]
    public async Task WorkOrders_RequireAuthentication()
    {
        var response = await _client.GetAsync("/api/work-orders");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_RejectsWeakPasswordsAndDuplicates()
    {
        var weak = await _client.PostAsJsonAsync("/api/auth/register",
            new { email = "weak@example.com", displayName = "Weak", password = "short" });
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);

        await RegisterAndGetTokenAsync("dupe@example.com");
        var dupe = await _client.PostAsJsonAsync("/api/auth/register",
            new { email = "DUPE@example.com", displayName = "Again", password = "correct-horse-battery" });
        Assert.Equal(HttpStatusCode.Conflict, dupe.StatusCode);
    }

    [Fact]
    public async Task Login_FailsWithWrongPassword()
    {
        await RegisterAndGetTokenAsync("login@example.com");

        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = "login@example.com", password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task WorkOrder_CrudRoundTrip()
    {
        var token = await RegisterAndGetTokenAsync("crud@example.com");
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/work-orders")
        {
            Content = JsonContent.Create(new { title = "Replace pump seal", priority = "High", station = "Line 4" })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createResponse = await _client.SendAsync(request);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<WorkOrderResponse>(Json);
        Assert.NotNull(created);
        Assert.Equal("Open", created!.Status.ToString());

        using var listRequest = new HttpRequestMessage(HttpMethod.Get, "/api/work-orders?search=pump");
        listRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var list = await (await _client.SendAsync(listRequest))
            .Content.ReadFromJsonAsync<PagedResult<WorkOrderResponse>>(Json);
        Assert.Contains(list!.Items, w => w.Id == created.Id);

        using var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/work-orders/{created.Id}");
        deleteRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.SendAsync(deleteRequest)).StatusCode);
    }
}
