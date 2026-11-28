using lab4.Data; // <-- **ADD THIS LINE**
using lab7;
using lab7.Controllers;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);


// 1) Add DbContext
builder.Services.AddDbContext<Lab7Context>(options =>
// The connection string being retrieved is 'Lab7Context', so the error message should also refer to it.
options.UseSqlServer(builder.Configuration.GetConnectionString("Lab7Context") ??
    throw new InvalidOperationException("Connection string 'Lab7Context' not found.")));// 2) Add controllers + views (for MVC)
builder.Services.AddControllersWithViews();

// 3) Add CORS (you already had this)
builder.Services.AddCors(o =>
{
    o.AddPolicy("_myAllowSpecificOrigins", p =>
        p.AllowAnyOrigin()
         .AllowAnyMethod()
         .AllowAnyHeader());
});

// 4) Add Session (needed for HttpContext.Session)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

// 5) Swagger (optional, but you had it)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 6) Configure middleware pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// order matters:
app.UseStaticFiles();

app.UseRouting();

app.UseCors("_myAllowSpecificOrigins");

app.UseSession();

app.UseAuthorization();

// 7) Map MVC routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();