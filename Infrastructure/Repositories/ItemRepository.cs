using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories;

public class ItemRepository : IItemRepository
{

    private readonly AppDbContext _dbContext;
    
    public ItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    public async Task AddAsync(Item item)
    {
        var model = new ItemModel
        {
            Title = item.Title,
            IsCompleted = item.IsCompleted,
            CreatedDate = DateTime.UtcNow
        };

        _dbContext.ItemsModel.Add(model);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
        => await _dbContext.ItemsModel
            .Select(e => new Item(e.Id, e.Title, e.IsCompleted))
            .ToListAsync();
}