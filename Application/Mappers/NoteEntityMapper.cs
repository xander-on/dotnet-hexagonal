

using System.Drawing;
using Application.Dtos;
using Application.Mappers.IMappers;
using Domain.Entities;

namespace Application.Mappers;

public class NoteEntityMapper:IMapper<NoteDto, Note>
{
    public Note Map(NoteDto dto)
        => new Note(dto.Id, dto.ItemId, dto.Message);
}

