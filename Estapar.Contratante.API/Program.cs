using Estapar.Contratante.Application.Configuration;
using MyApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

var env = builder.Environment.EnvironmentName;
builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{env}.json", optional: true, reloadOnChange: true);

builder.Services
    .AddRepository(builder.Configuration)
    .AddService()
    .AddApiConfiguration();

var app = builder.Build();

app.RunMigrate();
app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();
app.MapControllers();

app.Run();
