using Microsoft.EntityFrameworkCore;
using Stepwise.Data;
using Stepwise.Repositories.Interfaces;
using Stepwise.Repositories.Repositories;
using Stepwise.Service.Interfaces;
using Stepwise.Service.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("PostgreSql")
    ));
//Repositories
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
//Services
builder.Services.AddScoped<IApplicationService, ApplicationService>();

var app = builder.Build();



app.UseHttpsRedirection();

app.MapControllers();

app.Run();