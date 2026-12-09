using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Repositories.Tests
{
    [Trait("Category", "Integration")]
    public class OrderRepositoryIntegrationTest : IClassFixture<DatabaseFixture>, IDisposable
    {
        private const int MissingId = -1;

        private readonly StoreDBContext _context;
        private readonly IDbContextTransaction _transaction;
        private readonly OrderRepository _repository;

        public OrderRepositoryIntegrationTest(DatabaseFixture fixture)
        {
            _context = fixture.CreateContext();
            _transaction = _context.Database.BeginTransaction();
            _repository = new OrderRepository(_context);
        }

        [Fact]
        public async Task AddOrder_WithItems_PersistsOrderAndItems()
        {
            SeededData data = await SeedData();
            Order order = TestData.NewOrder(data.UserId, TestData.NewOrderItem(data.NotebookId, 2), TestData.NewOrderItem(data.PenId, 3));

            Order result = await _repository.AddOrder(order);
            _context.ChangeTracker.Clear();

            Assert.True(result.Id > 0);
            int savedItems = await _context.OrderItems.CountAsync(item => item.OrderId == result.Id);
            Assert.Equal(2, savedItems);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_ReturnsOrderWithProductsIncluded()
        {
            SeededData data = await SeedData();
            Order order = TestData.NewOrder(data.UserId, TestData.NewOrderItem(data.NotebookId));

            Order result = await _repository.AddOrder(order);

            OrderItem item = Assert.Single(result.OrderItems);
            Assert.Equal("Notebook", item.Product.ProductName);
        }

        [Fact]
        public async Task AddOrder_ItemWithUnknownProduct_ThrowsDbUpdateException()
        {
            SeededData data = await SeedData();
            Order order = TestData.NewOrder(data.UserId, TestData.NewOrderItem(MissingId));

            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddOrder(order));
        }

        [Fact]
        public async Task AddOrder_UnknownUser_ThrowsDbUpdateException()
        {
            SeededData data = await SeedData();
            Order order = TestData.NewOrder(MissingId, TestData.NewOrderItem(data.NotebookId));

            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddOrder(order));
        }

        [Fact]
        public async Task GetOrder_ExistingId_IncludesItemsAndProducts()
        {
            SeededData data = await SeedData();
            Order order = TestData.NewOrder(data.UserId, TestData.NewOrderItem(data.NotebookId), TestData.NewOrderItem(data.PenId));
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            Order result = await _repository.GetOrder(order.Id);

            Assert.Equal(["Notebook", "Pen"], result.OrderItems.Select(item => item.Product.ProductName).Order());
        }

        [Fact]
        public async Task GetOrder_NonExistingId_ReturnsNull()
        {
            Order result = await _repository.GetOrder(MissingId);

            Assert.Null(result);
        }

        public void Dispose()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _context.Dispose();
        }

        private async Task<SeededData> SeedData()
        {
            User user = TestData.NewUser();
            Category category = TestData.NewCategory();
            _context.Users.Add(user);
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            Product notebook = TestData.NewProduct(category.Id, "Notebook", 10);
            Product pen = TestData.NewProduct(category.Id, "Pen", 5);
            _context.Products.AddRange(notebook, pen);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            return new SeededData(user.Id, notebook.Id, pen.Id);
        }

        private record SeededData(int UserId, int NotebookId, int PenId);
    }
}
