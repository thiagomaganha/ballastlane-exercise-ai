using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskManagement.API.IntegrationTests.Helpers;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.API.IntegrationTests;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    public static class TestJwt
    {
        public const string SecretKey = "test-secret-key-for-integration-tests-minimum-32!";
        public const string Issuer = "TestIssuer";
        public const string Audience = "TestAudience";
    }

    public Guid TestUserId { get; } = Guid.NewGuid();
    public string TestUserToken { get; private set; } = string.Empty;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JwtSettings:SecretKey"] = TestJwt.SecretKey,
                ["JwtSettings:Issuer"] = TestJwt.Issuer,
                ["JwtSettings:Audience"] = TestJwt.Audience,
                ["JwtSettings:ExpiresInMinutes"] = "60",
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(_connection));
        });

        builder.UseEnvironment("Test");
    }

    async Task IAsyncLifetime.InitializeAsync()
    {
        await _connection.OpenAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.EnsureCreatedAsync();

        db.Users.Add(User.Create(TestUserId, "Test User", "test@example.com"));
        await db.SaveChangesAsync();

        TestUserToken = JwtTokenHelper.Generate(TestUserId, TestJwt.SecretKey, TestJwt.Issuer, TestJwt.Audience);
    }

    Task IAsyncLifetime.DisposeAsync() => _connection.DisposeAsync().AsTask();
}
