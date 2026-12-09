using Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Repositories.Tests
{
    [Trait("Category", "Integration")]
    public class CategoriesRepositoryIntegrationTest : IClassFixture<DatabaseFixture>, IDisposable
    {
        private readonly StoreDBContext _context;
        private readonly IDbContextTransaction _transaction;
        private readonly CategoriesRepository _repository;

        public CategoriesRepositoryIntegrationTest(DatabaseFixture fixture)
        {
            _context = fixture.CreateContext();
            _transaction = _context.Database.BeginTransaction();
            _repository = new CategoriesRepository(_context);
        }

        [Fact]
        public async Task GetCategories_CategoryWithProducts_IncludesProducts()
        {
            Category category = TestData.NewCategory("Books");
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            _context.Products.Add(TestData.NewProduct(category.Id, "Notebook"));
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            IEnumerable<Category> result = await _repository.GetCategories();

            Category saved = Assert.Single(result);
            Product product = Assert.Single(saved.Products);
            Assert.Equal("Notebook", product.ProductName);
        }

        public void Dispose()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _context.Dispose();
        }
    }
}
