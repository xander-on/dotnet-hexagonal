using Application.Dtos;
using Application.Mappers.IMappers;
using Infrastructure.Models;

namespace Infrastructure.Mappers;

public class NoteModelMapper:IMapper<NoteDto, NoteModel>
{
    public NoteModel Map(NoteDto dto)
        => new NoteModel()
        {
            Id = dto.Id,
            ItemId = dto.ItemId,
            Message = dto.Message,
            CreatedDate = DateTime.Now,
            Color = dto.Color
        };
}