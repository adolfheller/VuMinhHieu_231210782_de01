using Microsoft.EntityFrameworkCore;
using vmhMsvDe01.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

// Connection string for LocalDB
var vmhConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=vmh_msv_de01;Trusted_Connection=True;MultipleActiveResultSets=true";

builder.Services.AddDbContext<vmhDbContext>(options => options.UseSqlServer(vmhConnectionString));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/vmhHome/vmhError");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=vmhHome}/{action=vmhIndex}/{id?}"
);

app.Run();
