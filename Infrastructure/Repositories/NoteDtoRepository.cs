

using Application.Dtos;
using Domain.IRepositories;
using Infrastructure.Models;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NoteDtoRepository : ICommonRepository<NoteDto>
{
    private readonly AppDbContext _context;

    public NoteDtoRepository(AppDbContext context)
    {
        _context = context;
    }


    public Task AddAsync(NoteDto note)
    {
       var model = new NoteModel()
       {
            Message     = note.Message,
            ItemId      = note.ItemId,
            Color       = note.Color,
            CreatedDate = DateTime.UtcNow
       };

        _context.NotesModel.Add(model);
        return _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<NoteDto>> GetAllAsync()
        => await _context.NotesModel
            .Select(n => new NoteDto
            {
                Id      = n.Id,
                ItemId  = n.ItemId,
                Message = n.Message,
                Color   = n.Color
            })
            .ToListAsync();
}