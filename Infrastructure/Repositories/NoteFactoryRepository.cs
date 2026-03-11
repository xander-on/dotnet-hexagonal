
using Domain.Entities;
using Domain.IRepositories;
using Infrastructure.ExtraData;
using Infrastructure.Models;
using Infrastructure.Persistence;

namespace Infrastructure.Repositories;

public class NoteFactoryRepository : IAddRepository<Note>
{
    private NoteExtraData _extraData;
    private readonly AppDbContext _context;

    public NoteFactoryRepository(AppDbContext context, NoteExtraData extraData)
    {
        _context   = context;
        _extraData = extraData;
    }


    public async Task AddAsync(Note note)
    {
        var model = new NoteModel()
        {
            Message = note.Message,
            ItemId  = note.ItemId,
            CreatedDate = DateTime.UtcNow,
            Color   = _extraData.Color
        };

        _context.NotesModel.Add(model);
        await _context.SaveChangesAsync();
    }
}