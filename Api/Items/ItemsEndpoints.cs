using Application.Items.Services;

public static class ItemsEndpoints
{
    public static void MapItemsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/items", async (IItemService service) =>
        {
            var items = await service.GetAllItemsAsync();
            return Results.Ok(items);
        }).WithTags("Items");

        app.MapPost("/api/items", async (string title, IItemService service) =>
        {
            await service.AddAsync(title);
            return Results.Created();
        }).WithTags("Items");
    }
}