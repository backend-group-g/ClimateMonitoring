using ClimateMonitoring.Api.Modules.OutsideTemperature.Endpoints;
using ClimateMonitoring.Api.Modules.OutsideTemperature.Repositories;
using ClimateMonitoring.Api.Modules.OutsideTemperature.Services;
using ClimateMonitoring.Api.Modules.InsideHumidity.Endpoints;
using ClimateMonitoring.Api.Modules.InsideHumidity.Repositories;
using ClimateMonitoring.Api.Modules.InsideHumidity.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();
builder.Services.AddSingleton<IOutsideTemperatureRepository, OutsideTemperatureRepository>();
builder.Services.AddSingleton<IOutsideTemperatureService, OutsideTemperatureService>();
builder.Services.AddSingleton<IInsideHumidityRepository, InsideHumidityRepository>();
builder.Services.AddSingleton<IInsideHumidityService, InsideHumidityService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
var app = builder.Build();
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapOpenApi();
app.MapOutsideTemperature();
app.MapInsideHumidity();

app.Run();

