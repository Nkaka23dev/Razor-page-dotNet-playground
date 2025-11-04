using Microsoft.EntityFrameworkCore;
using razor_simple_app.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<MyDbContext>();
// builder.Services.AddDbContext<MyDbContext>(options =>
// options.UseInMemoryDatabase("MyInMemoryDatabase"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    db.People.Add(new Person { Name = "Eric Seed", Age = 23 });
    db.SaveChanges();

    // if (!db.People.Any())
    // {
    //     db.People.Add(new Person { Id = 2, Name = "Eric Seed", Age = 23 });
    //     db.SaveChanges();
    // }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
