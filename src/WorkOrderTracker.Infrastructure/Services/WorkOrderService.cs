using Microsoft.EntityFrameworkCore;
using WorkOrderTracker.Core.Entities;
using WorkOrderTracker.Core.Interfaces;
using WorkOrderTracker.Core.Models;
using WorkOrderTracker.Infrastructure.Data;

namespace WorkOrderTracker.Infrastructure.Services;

public class WorkOrderService(AppDbContext db, TimeProvider clock) : IWorkOrderService
{
    private const int MaxPageSize = 100;

    public async Task<PagedResult<WorkOrder>> GetAsync(WorkOrderQuery query, CancellationToken ct = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var q = db.WorkOrders.AsNoTracking().Include(w => w.CreatedBy).AsQueryable();

        if (query.Status is { } status)
            q = q.Where(w => w.Status == status);

        if (query.Priority is { } priority)
            q = q.Where(w => w.Priority == priority);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(w => w.Title.Contains(term) || (w.Station != null && w.Station.Contains(term)));
        }

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(w => w.CreatedAtUtc)
            .ThenByDescending(w => w.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<WorkOrder>(items, page, pageSize, total);
    }

    public Task<WorkOrder?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.WorkOrders.AsNoTracking().Include(w => w.CreatedBy).FirstOrDefaultAsync(w => w.Id == id, ct);

    public async Task<WorkOrder> CreateAsync(WorkOrderInput input, int createdByUserId, CancellationToken ct = default)
    {
        var workOrder = new WorkOrder
        {
            Title = input.Title.Trim(),
            Description = input.Description?.Trim(),
            Priority = input.Priority,
            Station = input.Station?.Trim(),
            DueDateUtc = input.DueDateUtc,
            Status = WorkOrderStatus.Open,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime,
            CreatedByUserId = createdByUserId
        };

        db.WorkOrders.Add(workOrder);
        await db.SaveChangesAsync(ct);
        await db.Entry(workOrder).Reference(w => w.CreatedBy).LoadAsync(ct);
        return workOrder;
    }

    public async Task<WorkOrder?> UpdateAsync(
        int id, WorkOrderInput input, WorkOrderStatus status, CancellationToken ct = default)
    {
        var workOrder = await db.WorkOrders.Include(w => w.CreatedBy).FirstOrDefaultAsync(w => w.Id == id, ct);
        if (workOrder is null)
            return null;

        workOrder.Title = input.Title.Trim();
        workOrder.Description = input.Description?.Trim();
        workOrder.Priority = input.Priority;
        workOrder.Station = input.Station?.Trim();
        workOrder.DueDateUtc = input.DueDateUtc;
        workOrder.Status = status;
        workOrder.UpdatedAtUtc = clock.GetUtcNow().UtcDateTime;

        await db.SaveChangesAsync(ct);
        return workOrder;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var workOrder = await db.WorkOrders.FirstOrDefaultAsync(w => w.Id == id, ct);
        if (workOrder is null)
            return false;

        db.WorkOrders.Remove(workOrder);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
