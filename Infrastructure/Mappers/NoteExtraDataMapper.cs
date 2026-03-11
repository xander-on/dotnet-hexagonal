
using Application.Dtos;
using Application.Mappers.IMappers;
using Infrastructure.ExtraData;

namespace Infrastructure.Mappers;

public class NoteExtraDataMapper : IMapper<NoteDto, NoteExtraData>
{
    public NoteExtraData Map(NoteDto dto)
        => new NoteExtraData()
        {
            Color = dto?.Color
        };
}