namespace WorkOrderTracker.Core.Entities;

public enum WorkOrderStatus
{
    Open,
    InProgress,
    OnHold,
    Completed,
    Cancelled
}

public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Critical
}
