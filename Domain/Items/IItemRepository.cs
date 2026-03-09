

using Domain.Interfaces;

namespace Domain.Items;


public interface IItemRepository: ICommonRepository<Item>
{   
    // ya no son necesarios ahora heredan de commonrepository
    // Task<IEnumerable<Item>> GetAllAsync();
    // Task AddAsync(Item item);
}