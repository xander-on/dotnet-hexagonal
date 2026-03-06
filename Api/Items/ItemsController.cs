using Application.Items.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/items")]
public class ItemsController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemsController(IItemService itemService)
    {
        _itemService = itemService;
    }


    [HttpGet]
    public async Task<IActionResult> GetItems()
        => Ok(await _itemService.GetAllItemsAsync());
        

    [HttpPost]
    public async Task<IActionResult> AddItem(string title)    
    {
        await _itemService.AddAsync(title);
        return Created();
    }
}