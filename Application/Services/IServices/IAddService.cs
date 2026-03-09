


namespace Application.Services.IServices;

public interface IAddService<TDto, TModel>
{
    Task AddAsync(TDto dto);
}

