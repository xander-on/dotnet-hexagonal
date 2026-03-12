using Application.Items.Services;
using Application.Services.IServices;

public static class ItemsEndpoints
{
    public static void MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/items", async (IItemService service) =>
        {
            var items = await service.GetAllAsync();
            return Results.Ok(items);
        }).WithTags("Items");

        app.MapPost("/api/items", async (string title, IItemService service) =>
        {
            await service.AddAsync(title);
            return Results.Created();
        }).WithTags("Items");

        app.MapPut("/api/items/{id}", async (ICompleteService service, int id) =>
        {
            try
            {
                await service.Complete(id);
                return Results.NoContent();
            }
            catch (InvalidOperationException ex)
            {   
                return Results.NotFound(ex.Message);
            }
            catch (Exception)
            {
                return Results.StatusCode(500);
            }
        }).WithTags("Items");
    }
}