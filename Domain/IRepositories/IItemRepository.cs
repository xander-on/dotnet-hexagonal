


using Domain.Entities;

namespace Domain.IRepositories;


public interface IItemRepository: ICommonRepository<Item>
{   
    // ya no son necesarios ahora heredan de commonrepository
    // Task<IEnumerable<Item>> GetAllAsync();
    // Task AddAsync(Item item);
}