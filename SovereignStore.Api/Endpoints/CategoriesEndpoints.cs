using MediatR;
using SovereignStore.Application;
using SovereignStore.Application.Categories.Commands;
using SovereignStore.Application.Categories.Queries;

namespace SovereignStore.Api.Endpoints
{
    public static class CategoriesEndpoints
    {

        public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapPost("api/categories", async (CreateCategoryCommand command, ISender sender, CancellationToken cancellationToken) =>
            {
                var categoryId = await sender.Send(command, cancellationToken);
                return Results.Created($"/api/categories/{categoryId}", categoryId);
            })
              .WithName("CreateCategory")
              .Produces<Guid>(StatusCodes.Status201Created)
              .ProducesValidationProblem();

            app.MapGet("api/categories", async (ISender sender, CancellationToken cancellationToken) =>
            {
                var categories = await sender.Send(new GetCategoriesQuery(), cancellationToken);
                return Results.Ok(categories);
            })
              .WithName("GetCategories")
              .Produces<List<CategoryDto>>(StatusCodes.Status200OK);


            app.MapGet("api/categories/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var category = await sender.Send(new GetCategoryByIdQuery(id), cancellationToken);
                return Results.Ok(category);
            })
              .WithName("GetCategoryById")
              .Produces<CategoryDto>(StatusCodes.Status200OK)
              .ProducesProblem(StatusCodes.Status404NotFound);

            app.MapPut("api/categories/{id:guid}", async (Guid id, UpdateCategoryRequest request, ISender sender, CancellationToken cancellationToken) =>
            {
                var command = new UpdateCategoryCommand(id, request.Name, request.Description);

                await sender.Send(command, cancellationToken);
                return Results.NoContent();

            })
              .WithName("UpdateCategory")
              .Produces(StatusCodes.Status204NoContent)
              .ProducesValidationProblem()
              .ProducesProblem(StatusCodes.Status404NotFound);

            app.MapDelete("api/categories/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var deleted = await sender.Send(new DeleteCategoryCommand(id), cancellationToken);

                return deleted ? Results.NoContent() : Results.NotFound();
            })
            .WithName("DeleteCategory")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

            return app;
        }
    }
}
