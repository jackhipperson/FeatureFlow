namespace FeatureFlow.Tests;

using FeatureFlow.Core.Enums;
using FeatureFlow.Core.Models;
using FeatureFlow.Infrastructure.Services;
using FeatureFlow.Tests.Helpers;

public class FeatureRequestServiceTests
{
    private static FeatureRequest MakeRequest(string title = "Test", Priority priority = Priority.Medium, Status status = Status.Open)
        => new() { Title = title, Description = "Desc", Priority = priority, Status = status };

    [Fact]
    public async Task GetAllAsync_ReturnsAllRequests()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        await svc.CreateAsync(MakeRequest("A"));
        await svc.CreateAsync(MakeRequest("B"));
        await svc.CreateAsync(MakeRequest("C"));

        var results = await svc.GetAllAsync(null, null);

        Assert.Equal(3, results.Count());
    }

    [Fact]
    public async Task GetAllAsync_SortByPriority_Ascending()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        await svc.CreateAsync(MakeRequest("High", Priority.High));
        await svc.CreateAsync(MakeRequest("Low", Priority.Low));
        await svc.CreateAsync(MakeRequest("Medium", Priority.Medium));

        var results = (await svc.GetAllAsync("priority", "asc")).ToList();

        Assert.Equal(Priority.Low, results[0].Priority);
        Assert.Equal(Priority.Medium, results[1].Priority);
        Assert.Equal(Priority.High, results[2].Priority);
    }

    [Fact]
    public async Task GetAllAsync_SortByStatus_Descending()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        await svc.CreateAsync(MakeRequest("Open", status: Status.Open));
        await svc.CreateAsync(MakeRequest("Done", status: Status.Done));
        await svc.CreateAsync(MakeRequest("InProgress", status: Status.InProgress));

        var results = (await svc.GetAllAsync("status", "desc")).ToList();

        Assert.Equal(Status.Done, results[0].Status);
        Assert.Equal(Status.InProgress, results[1].Status);
        Assert.Equal(Status.Open, results[2].Status);
    }

    [Fact]
    public async Task GetAllAsync_DefaultSort_NewestFirst()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        var first = await svc.CreateAsync(MakeRequest("First"));
        await Task.Delay(10);
        var second = await svc.CreateAsync(MakeRequest("Second"));

        var results = (await svc.GetAllAsync(null, null)).ToList();

        Assert.Equal(second.Id, results[0].Id);
        Assert.Equal(first.Id, results[1].Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectRequest()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        var created = await svc.CreateAsync(MakeRequest("Find Me"));

        var found = await svc.GetByIdAsync(created.Id);

        Assert.NotNull(found);
        Assert.Equal("Find Me", found.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);

        var found = await svc.GetByIdAsync(9999);

        Assert.Null(found);
    }

    [Fact]
    public async Task CreateAsync_PersistsRequest()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        var request = MakeRequest("New Feature");

        var created = await svc.CreateAsync(request);

        Assert.True(created.Id > 0);
        Assert.NotEqual(default, created.CreatedAt);
        Assert.NotEqual(default, created.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ChangesTitle()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        var created = await svc.CreateAsync(MakeRequest("Original"));
        var originalUpdatedAt = created.UpdatedAt;

        await Task.Delay(10);
        created.Title = "Updated";
        await svc.UpdateAsync(created);

        var found = await svc.GetByIdAsync(created.Id);
        Assert.Equal("Updated", found!.Title);
        Assert.True(found.UpdatedAt > originalUpdatedAt);
    }

    [Fact]
    public async Task UpdateStatusAsync_ChangesStatus()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        var created = await svc.CreateAsync(MakeRequest("Status Test"));

        await svc.UpdateStatusAsync(created.Id, Status.Done);

        var found = await svc.GetByIdAsync(created.Id);
        Assert.Equal(Status.Done, found!.Status);
    }

    [Fact]
    public async Task DeleteAsync_RemovesRequest()
    {
        using var db = DbContextFactory.Create();
        var svc = new FeatureRequestService(db);
        var created = await svc.CreateAsync(MakeRequest("To Delete"));

        await svc.DeleteAsync(created.Id);

        var found = await svc.GetByIdAsync(created.Id);
        Assert.Null(found);
    }
}
