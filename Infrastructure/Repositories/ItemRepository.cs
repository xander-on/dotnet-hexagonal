using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories;

public class ItemRepository : IItemRepository, ICompleteRepository, IGetRepository<Item>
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


    public async Task<Item?> GetByIdAsync(int id)
    {
        var model = await _dbContext.ItemsModel.FindAsync(id);
        return model == null 
            ? null 
            : new Item(model.Id, model.Title, model.IsCompleted);
    }


    public async Task Complete(int id)
    {
        var model = await _dbContext.ItemsModel.FindAsync(id) 
            ?? throw new InvalidOperationException("Item not found");

        model.IsCompleted = true;
        await _dbContext.SaveChangesAsync();
    }

}