using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Estapar.Contratante.Application.Configuration;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepository(this IServiceCollection services, IConfiguration configuration)
    {
        var connStr = configuration.GetConnectionString("DefaultConnection");
        // services.AddDbContext<ContextAPI>(options =>
        //     options.UseMySql(connStr, ServerVersion.AutoDetect(connStr), x => x.MigrationsAssembly("Estapar.Contratante.Data")));

        return services;
    }

    public static void RunMigrate(this WebApplication app)
    {
        // const int maxRetries = 10;
        // const int delaySeconds = 5;
        // int attempt = 0;

        // using var scope = app.Services.CreateScope();
        // var db = scope.ServiceProvider.GetRequiredService<ContextAPI>();

        // while (true)
        // {
        //     try
        //     {
        //         db.Database.Migrate();
        //         break;
        //     }
        //     catch (Exception ex)
        //     {
        //         attempt++;
        //         if (attempt >= maxRetries)
        //         {
        //             Console.WriteLine($"[ERROR] Migration failed after {maxRetries} attempts: {ex.Message}");
        //             throw;
        //         }

        //         Console.WriteLine($"[WARN] DB not ready yet. Retry {attempt}/{maxRetries} in {delaySeconds}s...");
        //         Thread.Sleep(TimeSpan.FromSeconds(delaySeconds));
        //     }
        // }
    }
}
