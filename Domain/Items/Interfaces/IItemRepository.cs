
using Domain.Items.Entities;

namespace Domain.Items.Interfaces;


public interface IItemRepository
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task AddAsync(Item item);
}