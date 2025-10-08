using RacingDigital.RaceManager.Services.DataAccess.Repositories;
using RacingDigital.RaceManager.Services.WebApi.Business;
using RacingDigital.RaceManager.Services.WebApi.Business.Models;
using RacingDigital.RaceManager.Services.WebApi.DataAccess;
using RacingDigital.RaceManager.Services.WebApi.DataAccess.Repositories;
using RacingDigital.RaceManager.Services.WebApi.Shared;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IConfig, AppConfig>();
builder.Services.AddSingleton<IAppDbContextFactory, AppDbContextFactory>();

builder.Services.AddScoped(provider =>
{
    IAppDbContextFactory factory = provider.GetRequiredService<IAppDbContextFactory>();
    return factory.CreateDbContext();
});

builder.Services.AddScoped<IRaceRepository, RaceRepository>();
builder.Services.AddScoped<IRaceNotesRepository, RaceNotesRepository>();
builder.Services.AddScoped<IJockeyRepository, JockeyRepository>();
builder.Services.AddScoped<IRaceService, RaceService>();
builder.Services.AddScoped<IRaceNotesService, RaceNotesService>();
builder.Services.AddScoped<IJockeyService, JockeyService>();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngularClient");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
