

using Application.Mappers.IMappers;
using Application.Services.IServices;
using Domain.Entities;
using Domain.IRepositories;

namespace Application.Services;

public class NoteWithFactoryService<Tdto, TExtraData> : IAddService<Tdto, TExtraData>
{
    private readonly IRepositoryFactory<IAddRepository<Note>, TExtraData> _repositoryFactory;
    private readonly IMapper<Tdto, Note> _mapperEntity;
    private readonly IMapper<Tdto, TExtraData> _mapperExtraData;

    public NoteWithFactoryService(
        IRepositoryFactory<IAddRepository<Note>, TExtraData> repositoryFactory,
        IMapper<Tdto, Note> mapperEntity,
        IMapper<Tdto, TExtraData> mapperExtraData
    )
    {
        _repositoryFactory = repositoryFactory;
        _mapperEntity      = mapperEntity;
        _mapperExtraData   = mapperExtraData;
    }


    public Task AddAsync(Tdto dto)
    {
        var note       = _mapperEntity.Map(dto);
        var extraDta   = _mapperExtraData.Map(dto);
        var repository = _repositoryFactory.Create(extraDta);
        
        return repository.AddAsync(note);
    }
}