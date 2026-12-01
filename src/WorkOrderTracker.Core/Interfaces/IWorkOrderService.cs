using WorkOrderTracker.Core.Entities;
using WorkOrderTracker.Core.Models;

namespace WorkOrderTracker.Core.Interfaces;

public interface IWorkOrderService
{
    Task<PagedResult<WorkOrder>> GetAsync(WorkOrderQuery query, CancellationToken ct = default);
    Task<WorkOrder?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<WorkOrder> CreateAsync(WorkOrderInput input, int createdByUserId, CancellationToken ct = default);
    Task<WorkOrder?> UpdateAsync(int id, WorkOrderInput input, WorkOrderStatus status, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
