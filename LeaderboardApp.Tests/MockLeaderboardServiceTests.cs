using LeaderboardApp.Models;
using LeaderboardApp.Services;

namespace LeaderboardApp.Tests;

public class MockLeaderboardServiceTests
{
    private readonly MockLeaderboardService service = new();

    private Task<LeaderboardPage> Query(int page, int size, string? search = null) =>
        service.GetRankingsAsync(new LeaderboardQuery(page, size, search), TestContext.Current.CancellationToken);

    [Fact]
    public async Task Returns_requested_page_and_totals()
    {
        var page = await Query(2, 500);

        Assert.Equal(1000, page.TotalCount);
        Assert.Equal(2, page.TotalPages);
        Assert.Equal(Enumerable.Range(501, 500), page.Items.Select(entry => entry.Rank));
    }

    [Theory]
    [InlineData("maya")]
    [InlineData("  MAYA  ")]
    public async Task Search_ignores_case_and_surrounding_whitespace(string search)
    {
        var page = await Query(1, 500, search);

        Assert.Equal(100, page.TotalCount);
        Assert.All(page.Items, entry => Assert.StartsWith("Maya ", entry.Name));
    }

    [Fact]
    public async Task Search_without_matches_is_an_empty_page()
    {
        var page = await Query(1, 500, "zzz");

        Assert.Empty(page.Items);
        Assert.Equal(0, page.TotalPages);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    public async Task Rejects_invalid_paging(int page, int size) =>
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => Query(page, size));

    [Fact]
    public async Task Honours_cancellation() =>
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.GetRankingsAsync(new LeaderboardQuery(1, 10), new CancellationToken(canceled: true)));
}
