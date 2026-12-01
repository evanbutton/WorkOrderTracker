using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkOrderTracker.Api.Auth;
using WorkOrderTracker.Api.Dtos;
using WorkOrderTracker.Core.Interfaces;
using WorkOrderTracker.Core.Models;

namespace WorkOrderTracker.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/work-orders")]
public class WorkOrdersController(IWorkOrderService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<WorkOrderResponse>>> List(
        [FromQuery] WorkOrderQuery query, CancellationToken ct)
    {
        var result = await service.GetAsync(query, ct);
        var items = result.Items.Select(WorkOrderResponse.From).ToList();
        return Ok(new PagedResult<WorkOrderResponse>(items, result.Page, result.PageSize, result.TotalCount));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkOrderResponse>> GetById(int id, CancellationToken ct)
    {
        var workOrder = await service.GetByIdAsync(id, ct);
        return workOrder is null ? NotFound() : Ok(WorkOrderResponse.From(workOrder));
    }

    [HttpPost]
    public async Task<ActionResult<WorkOrderResponse>> Create(CreateWorkOrderRequest request, CancellationToken ct)
    {
        var created = await service.CreateAsync(request.ToInput(), User.GetUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, WorkOrderResponse.From(created));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<WorkOrderResponse>> Update(
        int id, UpdateWorkOrderRequest request, CancellationToken ct)
    {
        var updated = await service.UpdateAsync(id, request.ToInput(), request.Status, ct);
        return updated is null ? NotFound() : Ok(WorkOrderResponse.From(updated));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) =>
        await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}
