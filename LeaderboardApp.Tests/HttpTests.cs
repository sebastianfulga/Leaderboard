using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace LeaderboardApp.Tests;

public class HttpTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Theory]
    [InlineData("/", "Welcome to the Leaderboard App")]
    [InlineData("/leaderboard", "Jordan Stone")]
    [InlineData("/counter", "Current count: 0")]
    [InlineData("/weather", "Temp. (F)")]
    public async Task Page_renders_in_production(string path, string expected)
    {
        using var client = CreateProductionClient();

        using var response = await client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(expected, await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Unknown_path_renders_the_not_found_page_with_status_404()
    {
        using var client = CreateProductionClient();

        using var response = await client.GetAsync("/nope", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("<h1>Not Found</h1>", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    private HttpClient CreateProductionClient() =>
        factory.WithWebHostBuilder(builder => builder.UseEnvironment("Production"))
            .CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
}
