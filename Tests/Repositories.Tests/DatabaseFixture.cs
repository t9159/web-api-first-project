using Microsoft.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class DatabaseFixture : IDisposable
    {
        private const string ConnectionStringTemplate =
            @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog={0};Integrated Security=True";
        private const string DatabaseNamePrefix = "StoreDB_Test_";

        private readonly DbContextOptions<StoreDBContext> _options;

        public DatabaseFixture()
        {
            string databaseName = $"{DatabaseNamePrefix}{Guid.NewGuid():N}";
            ConnectionString = string.Format(ConnectionStringTemplate, databaseName);
            _options = new DbContextOptionsBuilder<StoreDBContext>()
                .UseSqlServer(ConnectionString)
                .Options;

            using StoreDBContext context = CreateContext();
            context.Database.EnsureCreated();
        }

        public string ConnectionString { get; }

        public StoreDBContext CreateContext()
        {
            return new StoreDBContext(_options);
        }

        public void Dispose()
        {
            using StoreDBContext context = CreateContext();
            context.Database.EnsureDeleted();
        }
    }
}
