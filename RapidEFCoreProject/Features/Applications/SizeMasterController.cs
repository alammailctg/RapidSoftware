using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RapidEFCoreProject.Features.CommandQuery.Commands;
using RapidEFCoreProject.Features.CommandQuery.Queries;
using RapidEFCoreProject.Features.Messagings;

namespace RapidEFCoreProject.Features.Applications
{
    [Route("api/[controller]")]
    [ApiController]
    public class SizeMasterController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SizeMasterController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateSize([FromBody] CreateSizeCommand command)
        {
            if (command == null)
                return BadRequest("Request body is null.");

            try
            {
                int sizeId = await _mediator.Send(command);
                return Ok(new { Id = sizeId, Message = "Size created successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateSize([FromBody] UpdateSizeCommand command)
        {
            if (command == null)
                return BadRequest(new { Message = "Request body is null." });

            try
            {
                int sizeId = await _mediator.Send(command);
                return Ok(new { Id = sizeId, Message = "Size updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                return StatusCode(500, new { Message = "Internal server error.", Details = ex.Message });
            }
        }

        [HttpGet("get-all")]
        public async Task<ActionResult<GetAllSizeMasterResponse>> GetAll()
        {
            var query = new GetAllSizeMasterQuery();
            var result = await _mediator.Send(query);

            if (result == null || result.SizeMasters!.Count() == 0)
                return NotFound("No SizeMasters found.");

            return Ok(result);
        }

        [HttpGet("get-all-history")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var query = new GetAllSizeHistoryQuery();

            var response = await _mediator.Send(query, cancellationToken);

            return Ok(response);
        }

        [HttpGet("getby/{id}")]
        public async Task<ActionResult<GetSizeMasterResponse>> GetById(int id)
        {
            var query = new GetBySizeMasterQuery(id);
            var result = await _mediator.Send(query);

            if (result == null || result.SizeMaster == null)
                return NotFound($"SizeMaster with id {id} not found.");

            return Ok(result);
        }
    }
}
