using MediatR;
using SovereignStore.Application.Orders.Commands;
using SovereignStore.Application.Orders.Queries;

namespace SovereignStore.Api.Endpoints;

public static class OrdersEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("api/orders", async (CreateOrderCommand command, ISender sender, CancellationToken cancellationToken) =>
        {
            var orderId = await sender.Send(command, cancellationToken);
            return Results.Created($"/api/orders/{orderId}", orderId);
        })
         .WithName("CreateOrder")
         .Produces<Guid>(StatusCodes.Status201Created)
         .ProducesValidationProblem();

        app.MapGet("api/orders/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var order = await sender.Send(new GetOrderByIdQuery(id), cancellationToken);
            return Results.Ok(order);
        })
          .WithName("GetOrderById")
          .Produces<OrderDto>(StatusCodes.Status200OK)
          .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }
}
