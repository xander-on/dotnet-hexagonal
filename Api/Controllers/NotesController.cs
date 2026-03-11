using Microsoft.AspNetCore.Mvc;
using Application.Services.IServices;
using Domain.Entities;
using Application.Dtos;
using Infrastructure.Models;

[ApiController]
[Route("api")]
public class NotesController : ControllerBase
{
    private readonly ICommonService<Note> _noteService;
    private readonly ICommonService<NoteDto> _noteDtoService;
    private readonly IAddService<NoteDto, NoteModel> _noteMapperService;

    public NotesController(
        ICommonService<Note> noteService,
        ICommonService<NoteDto> noteDtoService,
        IAddService<NoteDto, NoteModel> noteMapperService)
    {
        _noteService = noteService;
        _noteDtoService = noteDtoService;
        _noteMapperService = noteMapperService;
    }

    [HttpGet("notes")]
    public async Task<IActionResult> GetNotes()
    {
        var notes = await _noteService.GetAllAsync();
        return Ok(notes);
    }

    [HttpPost("notes")]
    public async Task<IActionResult> CreateNote(Note note)
    {
        await _noteService.AddAsync(note);
        return Created("", null);
    }

    [HttpGet("notesdto")]
    public async Task<IActionResult> GetNotesDto()
    {
        var notes = await _noteDtoService.GetAllAsync();
        return Ok(notes);
    }

    [HttpPost("notesdto")]
    public async Task<IActionResult> CreateNoteDto(NoteDto note)
    {
        await _noteDtoService.AddAsync(note);
        return Created("", null);
    }

    [HttpPost("notesmapper")]
    public async Task<IActionResult> CreateNoteMapper(NoteDto note)
    {
        await _noteMapperService.AddAsync(note);
        return Created("", null);
    }
}