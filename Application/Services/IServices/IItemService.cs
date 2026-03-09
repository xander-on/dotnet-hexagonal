using Application.Interfaces;
using Domain.Entities;

namespace Application.Items.Services;

public interface IItemService
{
    Task<IEnumerable<Item>> GetAllAsync();
    Task AddAsync(string title);
}