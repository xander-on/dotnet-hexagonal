

namespace Domain.IRepositories;

public interface ICompleteRepository
{
    public Task Complete(int id);
}