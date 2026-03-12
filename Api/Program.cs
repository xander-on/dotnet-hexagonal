using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Application.Items.Services;
using Application.Services.IServices;
using Application.Services;
using Application.Dtos;
using Infrastructure.Repositories;
using Domain.IRepositories;
using Domain.Entities;
using Infrastructure.Models;
using Application.Mappers.IMappers;
using Application.Mappers;
using Infrastructure.Mappers;
using Infrastructure.ExtraData;
using Infrastructure.Factories;
using Application;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("SqlServer");


builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IItemService, ItemService>();

builder.Services.AddScoped<ICommonRepository<Note>, NoteRepository>();
builder.Services.AddScoped<ICommonService<Note>, NoteService>();

//Dto en application
builder.Services.AddScoped<ICommonRepository<NoteDto>, NoteDtoRepository>();
builder.Services.AddScoped<ICommonService<NoteDto>, NoteDtoService>();

//Mapper en application
builder.Services.AddScoped<
    IAddRepository<NoteModel>, 
    NoteMapperRepository
>();

builder.Services.AddScoped<
    IMapper<NoteDto, Note>, 
    NoteEntityMapper
>();

builder.Services.AddScoped<
    IMapper<NoteDto, NoteModel>, 
    NoteModelMapper
>();

builder.Services.AddScoped<
    IAddService<NoteDto, NoteModel>, 
    NoteMapperService<NoteDto, NoteModel>
>();


//fabrica 
builder.Services.AddScoped<
    IRepositoryFactory<IAddRepository<Note>, NoteExtraData>, 
    NoteRepositoryFactory
>();

builder.Services.AddScoped<
    IMapper<NoteDto, NoteExtraData>,
    NoteExtraDataMapper 
>();


builder.Services.AddScoped<
    IAddService<NoteDto, NoteExtraData>,
    NoteWithFactoryService<NoteDto, NoteExtraData>
>();


//completar
builder.Services.AddScoped<ICompleteService, CompleteItemService>();
builder.Services.AddScoped<ICompleteRepository, ItemRepository>();
builder.Services.AddScoped<IGetRepository<Item>, ItemRepository>();



// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.MapControllers();
app.MapItemsEndpoints(); // agrega ItemsEndpoints al pipeline de la aplicación
app.MapNotesEndpoints(); // agrega NotesEndpoints al pipeline de la aplicación
app.UseHttpsRedirection();
app.Run();
