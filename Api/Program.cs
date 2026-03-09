using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Infrastructure.Items;
using Application.Items.Services;
using Domain.Items;
using Domain.Interfaces;
using Domain.Notes;
using Infrastructure.Notes;
using Application.Interfaces;
using Application.Notes;
using Application.Dtos;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("SqlServer");


builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString)
);

builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IItemService, ItemService>();

builder.Services.AddScoped<ICommonRepository<Note>, NoteRepository>();
builder.Services.AddScoped<ICommonService<Note>, NoteService>();


builder.Services.AddScoped<ICommonRepository<NoteDto>, NoteDtoRepository>();
builder.Services.AddScoped<ICommonService<NoteDto>, NoteDtoService>();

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
