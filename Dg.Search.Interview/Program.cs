using Dg.Search.Interview.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<SearchDbContext>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

await app.RunAsync();
