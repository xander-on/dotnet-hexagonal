

using Application.Mappers.IMappers;
using Application.Services.IServices;
using Domain.Entities;
using Domain.IRepositories;

namespace Application.Services;

public class NoteMapperService<TDto, TModel> : IAddService<TDto, TModel>
{
    private readonly IAddRepository<TModel> _repository;
    private readonly IMapper<TDto, Note> _mapperEntity;
    private readonly IMapper<TDto, TModel> _mapperModel;


    public NoteMapperService(
        IAddRepository<TModel> repository,
        IMapper<TDto, Note> mapperEntity,
        IMapper<TDto, TModel> mapperModel
    )
    {
        _repository   = repository;
        _mapperEntity = mapperEntity;
        _mapperModel  = mapperModel;
    }


    public async Task AddAsync(TDto dto)
    {
        var note      = _mapperEntity.Map(dto);
        var noteModel = _mapperModel.Map(dto);

        if(note.Message.Length < 3)
            throw new Exception("Message must be at least 3 characters long.");

        await _repository.AddAsync(noteModel);
    }
}