using Domain.Items.Entities;
using Domain.Items.Interfaces;

namespace Application.Items.Services;

public class ItemService:IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }


    public async Task<IEnumerable<Item>> GetAllItemsAsync()
        => await _repository.GetAllAsync();


    public async Task AddAsync(string title)
    {
        var item = new Item(0, title, false);
        await _repository.AddAsync(item);
    }
}