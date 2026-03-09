

namespace Domain.IRepositories;

public interface IAddRepository<TModel>
{
    Task Add(TModel model);
}