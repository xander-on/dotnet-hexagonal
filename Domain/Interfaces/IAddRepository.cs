

namespace Domain.Interfaces;

public interface IAddRepository<TModel>
{
    Task Add(TModel model);
}