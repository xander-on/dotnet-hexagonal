

namespace Domain.IRepositories;

public interface IGetRepository<TEntity>
{
    public Task<TEntity?> GetByIdAsync(int id);
}