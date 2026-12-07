using Microsoft.EntityFrameworkCore;
using Ticketly.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<TicketlyDbContext>(options =>
    options
    .UseNpgsql(builder.Configuration.GetConnectionString("Ticketly"))
    .UseSeeding((context, _) => DbSeeder.Seed((TicketlyDbContext)context)));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
