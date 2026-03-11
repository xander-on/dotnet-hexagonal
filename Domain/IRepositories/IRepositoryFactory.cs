
namespace Domain.IRepositories;

public interface IRepositoryFactory<TRepository, TExtraData>
{
    public TRepository Create(TExtraData extraData);
}