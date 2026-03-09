


using Domain.Interfaces;
using Domain.Notes;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Notes;

public class NoteRepository : ICommonRepository<Note>
{
    private readonly AppDbContext _context;

    public NoteRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Note note)
    {
        var model = new NoteModel
        {
            Message = note.Message,
            ItemId = note.ItemId,
            CreatedDate = DateTime.UtcNow
        };

        _context.NotesModel.Add(model);
        await _context.SaveChangesAsync();
    }
    

    public async Task<IEnumerable<Note>> GetAllAsync()
     => await _context.NotesModel
        .Select(n => new Note(n.Id, n.ItemId, n.Message))
        .ToListAsync();
}