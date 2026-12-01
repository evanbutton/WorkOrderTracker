namespace WorkOrderTracker.Core.Entities;

public class WorkOrder
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;
    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;

    /// <summary>Line, cell, or station the work applies to (e.g. "Line 3 - Weld Cell B").</summary>
    public string? Station { get; set; }

    public DateTime? DueDateUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }

    public int CreatedByUserId { get; set; }
    public User CreatedBy { get; set; } = null!;
}
