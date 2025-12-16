using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RapidDapperProject.Features.CQRSServiceImplementation.Command;
using RapidDapperProject.Features.CQRSServiceImplementation.Queries;

namespace RapidDapperProject.Features.Applications
{
    [Route("api/[controller]")]
    [ApiController]
    public class SizeMastersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SizeMastersController(IMediator mediator)
        {
            _mediator = mediator;
        }
 
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateSizeMasterCommand command, CancellationToken cancellationToken)
        {
            if (command == null)
                return BadRequest("Request data is required.");

            var sizeId = await _mediator.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(Create),
                new { id = sizeId },
                new
                {
                    SizeId = sizeId,
                    Message = "Size Master created successfully"
                }
            );
        }

        [HttpPost("update")] // Handles both create and update based on Id
        public async Task<IActionResult> CreateOrUpdate([FromBody] CreateUpdateSizeMasterCommand request)
        {
            if (request == null)
                return BadRequest("Request cannot be null.");

            try
            {
                int sizeId = await _mediator.Send(request);

                return Ok(new
                {
                    IsSuccess = true,
                    Message = request.Id == 0 ? "SizeMaster created successfully." : "SizeMaster updated successfully.",
                    Data = new { Id = sizeId }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var sizeMaster = await _mediator.Send(new GetSizeMasterByIdQuery { Id = id });

                if (sizeMaster == null)
                    return NotFound(new { IsSuccess = false, Message = "SizeMaster not found." });

                return Ok(new { IsSuccess = true, Data = sizeMaster });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { IsSuccess = false, Message = ex.Message });
            }
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> GetAll([FromQuery] int? lastId, [FromQuery] int pageSize = 10)
        {
            var query = new GetAllSizeMastersQuery
            {
                LastId = lastId,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);

            if (result == null || !result.Any())
                return NoContent();

            return Ok(new
            {
                isSuccess = true,
                count = result.Count,
                data = result
            });
        }
    }
}
