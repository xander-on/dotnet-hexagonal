


namespace Application.Interfaces;

public interface IAddService<TDto, TModel>
{
    Task AddAsync(TDto dto);
}

