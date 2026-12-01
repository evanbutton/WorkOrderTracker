using WorkOrderTracker.Core.Entities;

namespace WorkOrderTracker.Core.Models;

/// <summary>Filter and paging options for listing work orders. Bound from the query string.</summary>
public class WorkOrderQuery
{
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>Editable fields shared by create and update.</summary>
public sealed record WorkOrderInput(
    string Title,
    string? Description,
    WorkOrderPriority Priority,
    string? Station,
    DateTime? DueDateUtc);
