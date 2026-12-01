using System.ComponentModel.DataAnnotations;
using WorkOrderTracker.Core.Entities;
using WorkOrderTracker.Core.Models;

namespace WorkOrderTracker.Api.Dtos;

public class CreateWorkOrderRequest
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [StringLength(4000)]
    public string? Description { get; init; }

    public WorkOrderPriority Priority { get; init; } = WorkOrderPriority.Medium;

    [StringLength(100)]
    public string? Station { get; init; }

    public DateTime? DueDateUtc { get; init; }

    public WorkOrderInput ToInput() => new(Title, Description, Priority, Station, DueDateUtc);
}

public sealed class UpdateWorkOrderRequest : CreateWorkOrderRequest
{
    public WorkOrderStatus Status { get; init; } = WorkOrderStatus.Open;
}

public sealed record WorkOrderResponse(
    int Id,
    string Title,
    string? Description,
    WorkOrderStatus Status,
    WorkOrderPriority Priority,
    string? Station,
    DateTime? DueDateUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    string CreatedBy)
{
    public static WorkOrderResponse From(WorkOrder w) => new(
        w.Id,
        w.Title,
        w.Description,
        w.Status,
        w.Priority,
        w.Station,
        w.DueDateUtc,
        w.CreatedAtUtc,
        w.UpdatedAtUtc,
        w.CreatedBy.DisplayName);
}
