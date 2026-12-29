using System.Collections.Concurrent;
using Bunit;
using LeaderboardApp.Models;
using LeaderboardApp.Services;
using Microsoft.Extensions.DependencyInjection;
using LeaderboardComponent = LeaderboardApp.Components.Pages.Leaderboard;

namespace LeaderboardApp.Tests;

public class LeaderboardComponentTests : BunitContext
{
    [Fact]
    public void Next_and_previous_move_between_pages()
    {
        Services.AddScoped<ILeaderboardService, MockLeaderboardService>();
        var component = Render<LeaderboardComponent>();

        Assert.Equal("1", component.Find(".rank-number").TextContent);
        Assert.True(Button(component, "Previous").HasAttribute("disabled"));

        Button(component, "Next").Click();
        Assert.Equal("501", component.Find(".rank-number").TextContent);
        Assert.True(Button(component, "Next").HasAttribute("disabled"));

        Button(component, "Previous").Click();
        Assert.Equal("1", component.Find(".rank-number").TextContent);
    }

    [Fact]
    public void Searching_goes_back_to_the_first_page_and_keeps_the_podium()
    {
        Services.AddScoped<ILeaderboardService, MockLeaderboardService>();
        var component = Render<LeaderboardComponent>();
        Button(component, "Next").Click();

        component.Find("input[type=search]").Input("maya");

        Assert.Equal("2", component.Find(".rank-number").TextContent);
        Assert.Equal(100, component.FindAll(".board-row").Count);
        Assert.Equal(["#1", "#2", "#3"], component.FindAll(".podium-card .rank-badge").Select(badge => badge.TextContent));
    }

    [Fact]
    public void Search_without_matches_shows_a_message_and_no_pagination()
    {
        Services.AddScoped<ILeaderboardService, MockLeaderboardService>();
        var component = Render<LeaderboardComponent>();

        component.Find("input[type=search]").Input("zzz");

        Assert.Contains("zzz", component.Find(".no-results").TextContent);
        Assert.Empty(component.FindAll(".pagination-bar"));
    }

    [Fact]
    public async Task Late_result_of_an_older_search_is_ignored()
    {
        var service = new ControlledService();
        Services.AddSingleton<ILeaderboardService>(service);
        var component = Render<LeaderboardComponent>();
        service.Complete("", "Initial");
        component.WaitForAssertion(() =>
            Assert.Equal("Initial", component.Find(".competitor-cell strong").TextContent));

        // Not awaited: each handler only finishes once its query completes.
        var older = component.Find("input[type=search]").InputAsync("a");
        component.WaitForState(() => service.HasPending("a"));
        var newer = component.Find("input[type=search]").InputAsync("ab");
        component.WaitForState(() => service.HasPending("ab"));
        service.Complete("ab", "Newer");
        service.Complete("a", "Older");
        await Task.WhenAll(older, newer).WaitAsync(TimeSpan.FromSeconds(5), Xunit.TestContext.Current.CancellationToken);

        component.WaitForAssertion(() =>
            Assert.Equal("Newer", component.Find(".competitor-cell strong").TextContent));
    }

    private static AngleSharp.Dom.IElement Button(IRenderedComponent<LeaderboardComponent> component, string text) =>
        component.FindAll(".pagination-controls button").Single(button => button.TextContent.Trim() == text);

    private sealed class ControlledService : ILeaderboardService
    {
        private readonly ConcurrentDictionary<string, TaskCompletionSource<LeaderboardPage>> pending = [];

        // Ignores cancellation on purpose, like a backend that answers anyway.
        public Task<LeaderboardPage> GetRankingsAsync(LeaderboardQuery query, CancellationToken cancellationToken = default) =>
            (pending[query.SearchTerm ?? ""] = new TaskCompletionSource<LeaderboardPage>()).Task;

        public bool HasPending(string search) => pending.ContainsKey(search);

        public void Complete(string search, string name) =>
            pending[search].SetResult(new LeaderboardPage(
                [new LeaderboardEntry(1, name, "Team", 90, 100, "1-0", 0, "WWWWW")], 1, 1, 500));
    }
}
