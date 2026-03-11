
namespace Application.Mappers.IMappers;

public interface IMapper<TIn, TOut>
{
    public TOut Map(TIn data);
}
