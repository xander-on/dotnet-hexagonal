

using Application.Services.IServices;
using Domain.Entities;
using Domain.IRepositories;

namespace Application;

public class CompleteItemService : ICompleteService
{
    private readonly ICompleteRepository _completeRepository;
    private readonly IGetRepository<Item> _getRepository;


    public CompleteItemService(
        ICompleteRepository completeRepository, 
        IGetRepository<Item> getRepository
    )
    {
        _completeRepository = completeRepository;
        _getRepository = getRepository;
    }

    public async Task Complete(int id)
    {
        var item = await _getRepository.GetByIdAsync(id);

        if (item == null)
            throw new InvalidOperationException("Item not found");

        await _completeRepository.Complete(id);
    }
}