using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using finalProject.Data;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<finalProjectContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("finalProjectContext") ?? throw new InvalidOperationException("Connection string 'finalProjectContext' not found.")));

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(1); });

builder.Services.AddCors(o =>
{
    o.AddPolicy("_myAllowSpecificOrigins", p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()

        );
});


// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseSession();

app.UseRouting();

app.UseAuthorization();



app.UseCors("_myAllowSpecificOrigins");
app.UseHttpsRedirection();
app.UseStaticFiles();




app.MapControllerRoute(
    name: "default",
    pattern: "{controller=usersaccounts}/{action=login}/{id?}");

app.Run();
