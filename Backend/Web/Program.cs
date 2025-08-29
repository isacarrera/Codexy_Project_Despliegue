using Business.AutoMapper;
using Business.Services.JWTService;
using Business.Services.JWTService.Interfaces;
using CloudinaryDotNet;
using Data.DataINIT.SeederHelpers;
using Data.Factory;
using Data.Repository.Implementations.Strategy;
using Data.Repository.Implementations.System;
using Data.Repository.Interfaces;
using Data.Repository.Interfaces.Strategy;
using Entity.Models.System;
using Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// =============== [ SERVICES ] ===============
builder.Services.AddHttpContextAccessor(); // Middleware

// DbContext - Extension
builder.Services.AddPersistence(builder.Configuration);

// DataINIT - Extension
builder.Services.AddDataSeeders();

// Controllers
builder.Services.AddControllers();  

// AutoMapper
builder.Services.AddAutoMapper(typeof(GeneralMapper));

// Swagger 
builder.Services.AddSwaggerDocumentation();
builder.Services.AddSwaggerWithJwtSupport(); // Extension

// JWT - Extension
builder.Services.AddJwtAuthentication(builder.Configuration);

// CORS - Extension
builder.Services.AddCustomCors(builder.Configuration);

// =============== [ DI: Business Layer ] ===============
builder.Services.AddScoped<IDataFactoryGlobal, GlobalFactory>();

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();


// REGISTER STRATEGY SERVICES 
builder.Services.AddScoped(typeof(LogicalDeleteStrategy<>));
builder.Services.AddScoped(typeof(PermanentDeleteStrategy<>));
builder.Services.AddScoped(typeof(IDeleteStrategyResolver<>), typeof(DeleteStrategyResolver<>));

builder.Services.AddScoped<IGenericData<Item>, ItemData>();


// REGISTER ENTITIES SERVICES - Extension
builder.Services.AddEntitiesServices();



// =============== [ Cloudinary Config ] ===============
var account = new Account(
    builder.Configuration["Cloudinary:CloudName"],
    builder.Configuration["Cloudinary:ApiKey"],
    builder.Configuration["Cloudinary:ApiSecret"]
);

var cloudinary = new Cloudinary(account);
builder.Services.AddSingleton(cloudinary);

// =============== [ Build App ] ===============
var app = builder.Build();
app.UseStaticFiles();

// Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();

    using var scope = app.Services.CreateScope();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    await SeederExecutor.SeedAllAsync(scope.ServiceProvider, config);
}

if (app.Environment.IsProduction())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseCors();
app.UseAuthorization();
app.MapControllers();
app.Run();