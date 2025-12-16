using Wolverine.Http;
using Wolverine;
using RapidEFCoreProject.Features.WolverineComandQuery.Commands;
using RapidEFCoreProject.Features.CommandQuery.Queries;
using RapidEFCoreProject.Features.ModelDto.GetAllDto;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using RapidEFCoreProject.Features.WolverineComandQuery.Queries;

namespace RapidEFCoreProject.Features.Applications
{
    //[Route("api/[controller]")]
    //[ApiController]
    public  class PurchaseOrdersWlv
    {
        // CREATE
        [WolverinePost("purchase-orders/create")]
        public static async Task<IResult> Create(CreatePurchaseOrderCommand command, IMessageBus bus)
        {
            var id = await bus.InvokeAsync<int>(command);
            return Results.Ok(new { id });
        }

         
        // UPDATE
        [WolverinePost("purchase-orders/update")]
        public static async Task<IResult> Update(UpdatePurchaseOrderCommand command, IMessageBus bus)
        {
            var id = await bus.InvokeAsync<int>(command);
            return Results.Ok(new { id });
        }

        // GET ALL
        [WolverineGet("purchase-orders/get-all")]
        public static async Task<IResult> GetAll(GetAllPurchaseOrdersQuery query, IMessageBus bus)
        {
            var result = await bus.InvokeAsync<List<PurchaseOrderDto>>(query);
            return Results.Ok(result);
        }

        [WolverineGet("purchase-orders/get/{id:int}")]
        public static async Task<IResult> GetById(int id, IMessageBus bus)
        {
            var query = new GetPurchaseOrderByIdQuery { Id = id };
            var result = await bus.InvokeAsync<PurchaseOrderDto?>(query);

            if (result == null)
                return Results.NotFound(new { message = "Purchase order not found" });

            return Results.Ok(result);
        }

    }
}
