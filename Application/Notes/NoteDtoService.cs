using Application.Dtos;
using Application.Interfaces;
using Domain.Interfaces;

namespace Application.Notes;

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