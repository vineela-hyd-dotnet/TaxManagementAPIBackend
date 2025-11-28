using Microsoft.EntityFrameworkCore;
using TaxManagementAPIBackend.Models;
using TaxManagementAPIBackend.Repository;
using TaxManagementAPIBackend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITaxRepository, TaxRepository>();
builder.Services.AddScoped<ITaxService, TaxService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ? ADD CORS HERE (BEFORE builder.Build)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy
                .AllowAnyOrigin()     // allow all frontend origins
                .AllowAnyMethod()     // GET, POST, PUT, DELETE
                .AllowAnyHeader();    // headers
        });
});

var app = builder.Build();

// Configure middleware (after Build)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ? ENABLE CORS HERE (AFTER builder.Build)
app.UseCors("AllowFrontend");

app.UseAuthorization();
app.MapControllers();

app.Run();
