using Domain.Items.Entities;

namespace Application.Items.Services;

public interface IItemService
{
    Task<IEnumerable<Item>> GetAllItemsAsync();

    Task AddAsync(string title);
}