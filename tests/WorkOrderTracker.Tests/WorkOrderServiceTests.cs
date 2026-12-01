using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Core.Entities;
using WorkOrderTracker.Core.Models;
using WorkOrderTracker.Infrastructure.Data;
using WorkOrderTracker.Infrastructure.Services;

namespace WorkOrderTracker.Tests;

public sealed class WorkOrderServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly WorkOrderService _sut;
    private readonly int _userId;

    public WorkOrderServiceTests()
    {
        // In-memory SQLite lives only as long as the open connection.
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();

        var user = new User { Email = "tester@example.com", DisplayName = "Tester", PasswordHash = "x" };
        _db.Users.Add(user);
        _db.SaveChanges();
        _userId = user.Id;

        _sut = new WorkOrderService(_db, TimeProvider.System);
    }

    private static WorkOrderInput Input(
        string title, WorkOrderPriority priority = WorkOrderPriority.Medium, string? station = null) =>
        new(title, null, priority, station, null);

    [Fact]
    public async Task Create_SetsDefaultsAndAuthor()
    {
        var created = await _sut.CreateAsync(Input("  Replace conveyor belt  "), _userId);

        Assert.True(created.Id > 0);
        Assert.Equal("Replace conveyor belt", created.Title);
        Assert.Equal(WorkOrderStatus.Open, created.Status);
        Assert.Equal("Tester", created.CreatedBy.DisplayName);
        Assert.Equal(DateTimeKind.Utc, created.CreatedAtUtc.Kind);
    }

    [Fact]
    public async Task Get_FiltersByStatusPriorityAndSearch()
    {
        var a = await _sut.CreateAsync(Input("Calibrate torque wrench", WorkOrderPriority.High, "Line 1"), _userId);
        await _sut.CreateAsync(Input("Inspect hydraulic press", WorkOrderPriority.Low, "Line 2"), _userId);
        await _sut.UpdateAsync(a.Id, Input(a.Title, WorkOrderPriority.High, "Line 1"), WorkOrderStatus.InProgress);

        var byStatus = await _sut.GetAsync(new WorkOrderQuery { Status = WorkOrderStatus.InProgress });
        var byPriority = await _sut.GetAsync(new WorkOrderQuery { Priority = WorkOrderPriority.Low });
        var bySearch = await _sut.GetAsync(new WorkOrderQuery { Search = "hydraulic" });
        var byStation = await _sut.GetAsync(new WorkOrderQuery { Search = "Line 1" });

        Assert.Equal(a.Id, Assert.Single(byStatus.Items).Id);
        Assert.Equal("Inspect hydraulic press", Assert.Single(byPriority.Items).Title);
        Assert.Equal("Inspect hydraulic press", Assert.Single(bySearch.Items).Title);
        Assert.Equal(a.Id, Assert.Single(byStation.Items).Id);
    }

    [Fact]
    public async Task Get_PagesResultsAndClampsPageSize()
    {
        for (var i = 1; i <= 5; i++)
            await _sut.CreateAsync(Input($"Task {i}"), _userId);

        var page2 = await _sut.GetAsync(new WorkOrderQuery { Page = 2, PageSize = 2 });
        Assert.Equal(2, page2.Items.Count);
        Assert.Equal(5, page2.TotalCount);
        Assert.Equal(3, page2.TotalPages);

        var clamped = await _sut.GetAsync(new WorkOrderQuery { Page = -4, PageSize = 100_000 });
        Assert.Equal(1, clamped.Page);
        Assert.Equal(100, clamped.PageSize);
    }

    [Fact]
    public async Task Update_ReturnsNullWhenMissing()
    {
        var result = await _sut.UpdateAsync(999, Input("Nope"), WorkOrderStatus.Open);
        Assert.Null(result);
    }

    [Fact]
    public async Task Delete_RemovesWorkOrder()
    {
        var created = await _sut.CreateAsync(Input("Temporary"), _userId);

        Assert.True(await _sut.DeleteAsync(created.Id));
        Assert.Null(await _sut.GetByIdAsync(created.Id));
        Assert.False(await _sut.DeleteAsync(created.Id));
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }
}
