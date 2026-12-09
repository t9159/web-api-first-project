using Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace Repositories.Tests
{
    [Trait("Category", "Integration")]
    public class ProductRepositoryIntegrationTest : IClassFixture<DatabaseFixture>, IDisposable
    {
        private const int AllPages = 0;
        private const int MissingProductId = -1;

        private readonly StoreDBContext _context;
        private readonly IDbContextTransaction _transaction;
        private readonly ProductRepository _repository;

        private int _gamesId;

        public ProductRepositoryIntegrationTest(DatabaseFixture fixture)
        {
            _context = fixture.CreateContext();
            _transaction = _context.Database.BeginTransaction();
            _repository = new ProductRepository(_context);
        }

        [Fact]
        public async Task GetProducts_ByName_ReturnsMatching()
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(0, AllPages, "Puz", null, null, null, []);

            Assert.Equal(["Puzzle"], Names(result));
        }

        [Fact]
        public async Task GetProducts_ByDescription_ReturnsMatching()
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(0, AllPages, null, "story", null, null, []);

            Assert.Equal(["Novel"], Names(result));
        }

        [Fact]
        public async Task GetProducts_PriceRange_ReturnsWithinRangeOrderedByPrice()
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(0, AllPages, null, null, 15, 50, []);

            Assert.Equal(["Puzzle", "Novel"], Names(result));
        }

        [Fact]
        public async Task GetProducts_ByCategories_ReturnsOnlyThoseCategories()
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(0, AllPages, null, null, null, null, [_gamesId]);

            Assert.Equal(["Puzzle", "Chess"], Names(result));
        }

        [Fact]
        public async Task GetProducts_CategoriesAndMaxPrice_AppliesBothFilters()
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(0, AllPages, null, null, null, 30, [_gamesId]);

            Assert.Equal(["Puzzle"], Names(result));
        }

        [Fact]
        public async Task GetProducts_PageSizeZero_ReturnsAllProducts()
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(0, AllPages, null, null, null, null, []);

            Assert.Equal(["Notebook", "Puzzle", "Novel", "Chess"], Names(result));
        }

        [Theory]
        [InlineData(0, new[] { "Notebook", "Puzzle" })]
        [InlineData(1, new[] { "Novel", "Chess" })]
        [InlineData(2, new string[0])]
        public async Task GetProducts_PageSizeTwo_ReturnsRequestedPage(int position, string[] expectedNames)
        {
            await SeedProducts();

            IEnumerable<Product> result = await _repository.GetProducts(position, 2, null, null, null, null, []);

            Assert.Equal(expectedNames, Names(result));
        }

        [Fact]
        public async Task GetProduct_ExistingId_IncludesCategory()
        {
            await SeedProducts();
            int notebookId = _context.Products.Single(product => product.ProductName == "Notebook").Id;

            Product result = await _repository.GetProduct(notebookId);

            Assert.NotNull(result.Category);
            Assert.Equal("Books", result.Category.CategoryName);
        }

        [Fact]
        public async Task GetProduct_NonExistingId_ReturnsNull()
        {
            Product result = await _repository.GetProduct(MissingProductId);

            Assert.Null(result);
        }

        public void Dispose()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _context.Dispose();
        }

        private async Task SeedProducts()
        {
            Category books = TestData.NewCategory("Books");
            Category games = TestData.NewCategory("Games");
            _context.Categories.AddRange(books, games);
            await _context.SaveChangesAsync();

            _context.Products.AddRange(
                TestData.NewProduct(books.Id, "Notebook", 10, "A lined notebook"),
                TestData.NewProduct(books.Id, "Novel", 40, "A long story"),
                TestData.NewProduct(games.Id, "Puzzle", 20, "A wooden puzzle"),
                TestData.NewProduct(games.Id, "Chess", 60, "A classic board game"));
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            _gamesId = games.Id;
        }

        private static IEnumerable<string> Names(IEnumerable<Product> products)
        {
            return products.Select(product => product.ProductName);
        }
    }
}
