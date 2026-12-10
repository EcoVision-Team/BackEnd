using EcoVision.API.Middleware;
using EcoVision.BLL.DTOs.Admins;
using EcoVision.BLL.Interfaces;

namespace EcoVision.API.Extensions;

public static class WebApplicationExtensions
{
    public static IApplicationBuilder UseEcoVisionApiKey(this IApplicationBuilder app)
        => app.UseMiddleware<ApiKeyMiddleware>();

    // Creates the first admin from configuration (user-secrets or environment variables).
    // If the SeedAdmin values aren't set, this does nothing.
    public static async Task SeedAdminAsync(this WebApplication app)
    {
        var section = app.Configuration.GetSection("SeedAdmin");
        var email = section["Email"];
        var password = section["Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        // The seeder is scoped, so we need our own scope outside of a request
        using var scope = app.Services.CreateScope();
        var seeder = scope.ServiceProvider.GetRequiredService<IAdminSeedService>();
        await seeder.EnsureAdminExistsAsync(new AdminCreateDto(section["Name"] ?? "Admin", email, password));
    }
}