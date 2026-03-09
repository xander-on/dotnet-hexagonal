using Application.Dtos;
using Application.Services.IServices;
using Domain.IRepositories;

namespace Application.Services;

public class NoteDtoService : ICommonService<NoteDto>
{
    private readonly ICommonRepository<NoteDto> _repository;

    public NoteDtoService(ICommonRepository<NoteDto> repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<NoteDto>> GetAllAsync()
        => await _repository.GetAllAsync();

        
    public async Task AddAsync(NoteDto dto)
    {
        await _repository.AddAsync(dto);
    }
}