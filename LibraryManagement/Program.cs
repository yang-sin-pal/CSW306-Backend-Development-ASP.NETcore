using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models.Context;
using LibraryManagement.Services;
using LibraryManagement.Settings;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<LibrarySettings>(builder.Configuration.GetSection("LibrarySettings"));

builder.Services.AddSingleton<IDateTimeService, SystemDateTimeService>();
builder.Services.AddSingleton<IGreetingService, GreetingService>();

//builder.Services.AddControllers();
builder.Services.AddControllersWithViews();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

//builder.Services.AddOpenApi(); not supported in .NET 8, use AddEndpointsApiExplorer and AddSwaggerGen instead

//Add swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LibraryManagementContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection")).EnableSensitiveDataLogging(); //.LogTo(Console.WriteLine) turn off this to test entity state changes in the controller, otherwise it will log the state changes before we can see them in the controller
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    //app.MapOpenApi(); not supported in .NET 8, use UseSwagger and UseSwaggerUI instead
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

//app.MapControllers(); //Api controllers prefer

app.MapControllerRoute( //MVC controllers prefer
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

//Add default endpoint
app.MapGet("/", () => "Welcome to Library Management API");

app.Run();
 