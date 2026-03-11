

using Application.Dtos;
using Application.Services.IServices;
using Domain.Entities;
using Infrastructure.ExtraData;
using Infrastructure.Models;

public static class NotesEndpoints
{
    public static void MapNotesEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/notes", async (ICommonService<Note> service) =>
        {
            var notes = await service.GetAllAsync();
            return Results.Ok(notes);
        }).WithTags("Notes");

        app.MapPost("/api/notes", async (Note note, ICommonService<Note> service) =>
        {
            await service.AddAsync(note);
            return Results.Created();
        }).WithTags("Notes");


        app.MapGet("/api/notesdto", async (ICommonService<NoteDto> service) =>
        {
            var notes = await service.GetAllAsync();
            return Results.Ok(notes);
        }).WithTags("Notes");

        app.MapPost("/api/notesdto", async (NoteDto note, ICommonService<NoteDto> service) =>
        {
            await service.AddAsync(note);
            return Results.Created();
        }).WithTags("Notes");


        app.MapPost("/api/notesmapper", async (NoteDto note, IAddService<NoteDto, NoteModel> service) =>
        {
            await service.AddAsync(note);
            return Results.Created();
        }).WithTags("Notes");


        app.MapPost("/api/notesfactory", async (NoteDto noteDto, IAddService<NoteDto, NoteExtraData> service) =>
        {
            await service.AddAsync(noteDto);
            return Results.Created();
        }).WithTags("Notes");
    }
}