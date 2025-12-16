using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.CommandQuery.Queries;
using RapidEFCoreProject.Features.ModelDto.UpdateDto;

namespace RapidEFCoreProject.Features.Applications
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchaseOrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PurchaseOrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreatePurchaseOrderCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var id = await _mediator.Send(command);
            return Ok();
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePurchaseOrderCommand command)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (id != command.Id)
                return BadRequest("Request ID mismatch");

            var updatedId = await _mediator.Send(command);
            return Ok(new { id = updatedId, message = "Purchase Order updated successfully" });
        }

        [HttpGet("get-all")]
        public async Task<ActionResult<List<PurchaseOrderDto>>> GetAll()
        {
            var purchaseOrders = await _mediator.Send(new GetAllPurchaseOrdersQuery());
            return Ok(purchaseOrders);
        }
    }
}
