using Microsoft.EntityFrameworkCore;
using Stepwise.Application.Repositories;
using Stepwise.Data;
using Stepwise.Infrastructure.Repositories;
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
    ).UseSnakeCaseNamingConvention()
    );
//Repositories
builder.Services.AddScoped<IApplicationRepository, ApplicationRepository>();
builder.Services.AddScoped<IContactInfoRepository, ContactInfoRepository>();
builder.Services.AddScoped<ICompanyInfoRepository, CompanyInfoRepository>();
builder.Services.AddScoped<IPartnerRepository, PartnerRepository>();
builder.Services.AddScoped<IAddressRepository, AddressRepository>();
//Services
builder.Services.AddScoped<IApplicationService, ApplicationService>();
//builder.Services.AddScoped<IContactInfoService, ContactInfoService>();


var app = builder.Build();



app.UseHttpsRedirection();

app.MapControllers();

app.Run();