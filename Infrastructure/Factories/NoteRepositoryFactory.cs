

using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.ExtraData;
using Infrastructure.Persistence;
using Infrastructure.Repositories;

namespace Infrastructure.Factories;

public class NoteRepositoryFactory : IRepositoryFactory<IAddRepository<Note>, NoteExtraData>
{
    private readonly AppDbContext _context;
    
    public NoteRepositoryFactory(AppDbContext context)
    {
        _context = context;
    }

    public IAddRepository<Note> Create(NoteExtraData extraData)
        => new NoteFactoryRepository(_context, extraData);
}