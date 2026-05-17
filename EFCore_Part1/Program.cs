using EFCore_Part1;
using EFCore_Part1.SeddingData;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDBContext>(d =>
d.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app=builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDBContext>();
    SeddingD.intialise(context);
}

app.Run();
