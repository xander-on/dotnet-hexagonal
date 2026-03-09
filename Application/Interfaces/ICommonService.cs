


namespace Application.Interfaces;

public interface ICommonService<TEntity>
{
    Task<IEnumerable<TEntity>> GetAllAsync();

    Task AddAsync(TEntity entity);
}

