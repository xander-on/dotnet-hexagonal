

namespace Domain.IRepositories;

public interface IAddRepository<TModel>
{
    Task AddAsync(TModel model);
}