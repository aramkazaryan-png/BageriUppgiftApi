using Microsoft.EntityFrameworkCore;
using BageriUppgiftAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BakeryContext>(options =>
    options.UseSqlite("Data Source=bakery.db"));

builder.Services.AddControllers();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BakeryContext>();
    context.Database.EnsureCreated();
    SeedData.Initialize(context);
}

app.MapControllers();
app.Run();
