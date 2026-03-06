using Microsoft.EntityFrameworkCore;
using Infrastructure.Persistence;
using Infrastructure.Items;
using Domain.Items.Interfaces;
using Application.Items.Services;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("SqlServer");


builder.Services.AddDbContext<ItemsDbContext>(
    options => options.UseSqlServer(connectionString)
);

builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IItemService, ItemService>();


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
app.UseHttpsRedirection();
app.Run();
