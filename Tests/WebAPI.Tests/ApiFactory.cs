using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Repositories;

namespace WebAPI.Tests
{
    public class ApiFactory : WebApplicationFactory<Program>
    {
        private const string ConnectionStringTemplate =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog={0};Integrated Security=True";
        private const string DatabaseNamePrefix = "StoreDB_ApiTest_";
        private const string TestReferer = "http://localhost/index.html";
        private const string TestUserAgent = "WebAPI.Tests/1.0";

        private readonly string _databaseName;
        private readonly string _connectionString;
        private bool _databaseDeleted;

        public ApiFactory()
        {
            _databaseName = $"{DatabaseNamePrefix}{Guid.NewGuid():N}";
            _connectionString = string.Format(ConnectionStringTemplate, _databaseName);

            using StoreDBContext context = CreateContext();
            context.Database.EnsureCreated();
        }

        public StoreDBContext CreateContext()
        {
            DbContextOptions<StoreDBContext> options = new DbContextOptionsBuilder<StoreDBContext>()
                .UseSqlServer(_connectionString)
                .Options;

            return new StoreDBContext(options);
        }

        public override async ValueTask DisposeAsync()
        {
            await base.DisposeAsync();
            DeleteDatabase();
        }

        protected override void ConfigureClient(HttpClient client)
        {
            base.ConfigureClient(client);
            client.DefaultRequestHeaders.Referrer = new Uri(TestReferer);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(TestUserAgent);
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Home", _connectionString);
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ILoggerProvider>();
                services.RemoveAll<DbContextOptions<StoreDBContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<StoreDBContext>>();
                services.AddDbContext<StoreDBContext>(options => options.UseSqlServer(_connectionString), ServiceLifetime.Transient);
            });
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            IHost host = base.CreateHost(builder);
            EnsureHostUsesTestDatabase(host);

            return host;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                DeleteDatabase();
            }
        }

        private void EnsureHostUsesTestDatabase(IHost host)
        {
            using IServiceScope scope = host.Services.CreateScope();
            StoreDBContext context = scope.ServiceProvider.GetRequiredService<StoreDBContext>();
            string? databaseName = context.Database.GetDbConnection().Database;

            if (databaseName != _databaseName)
            {
                throw new InvalidOperationException($"API tests must use {_databaseName}, but the app is configured for {databaseName}.");
            }
        }

        private void DeleteDatabase()
        {
            if (_databaseDeleted)
            {
                return;
            }

            using StoreDBContext context = CreateContext();
            context.Database.EnsureDeleted();
            _databaseDeleted = true;
        }
    }
}
