
using Domain.IRepositories;
using Infrastructure.Models;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class NoteMapperRepository : IAddRepository<NoteModel>
{
    private readonly AppDbContext _context;

    public NoteMapperRepository(AppDbContext context)
    {
        _context = context;
    }


    public Task AddAsync(NoteModel model)
    {
        _context.NotesModel.Add(model);
        return _context.SaveChangesAsync();
    }
}