
using Application.Services.IServices;
using Domain.Entities;
using Domain.IRepositories;

namespace Application.Services;

public class NoteService : ICommonService<Note>
{
    private readonly ICommonRepository<Note> _repository;

    public NoteService(ICommonRepository<Note> repository)
    {
        _repository = repository;
    }

    public Task AddAsync(Note entity)
        => _repository.AddAsync(entity);

    public async Task<IEnumerable<Note>> GetAllAsync()
        => await _repository.GetAllAsync();
}