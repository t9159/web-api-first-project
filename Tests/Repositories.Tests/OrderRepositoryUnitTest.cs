using Entities;
using Moq;
using Moq.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class OrderRepositoryUnitTest
    {
        private const int ExistingOrderId = 5;
        private const int MissingOrderId = 99;

        private readonly Order _existingOrder;
        private readonly Mock<StoreDBContext> _contextMock;
        private readonly OrderRepository _repository;

        public OrderRepositoryUnitTest()
        {
            _existingOrder = TestData.NewOrder(userId: 1, TestData.NewOrderItem(productId: 1, quantity: 2));
            _existingOrder.Id = ExistingOrderId;

            _contextMock = new Mock<StoreDBContext>();
            _contextMock.Setup(context => context.Orders).ReturnsDbSet(new List<Order> { _existingOrder });
            _repository = new OrderRepository(_contextMock.Object);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_AddsAndSavesOnce()
        {
            await _repository.AddOrder(_existingOrder);

            _contextMock.Verify(context => context.AddAsync(_existingOrder, It.IsAny<CancellationToken>()), Times.Once);
            _contextMock.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_ReturnsOrderReadBackById()
        {
            Order result = await _repository.AddOrder(_existingOrder);

            Assert.Equal(ExistingOrderId, result.Id);
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrder()
        {
            Order result = await _repository.GetOrder(ExistingOrderId);

            Assert.Same(_existingOrder, result);
        }

        [Fact]
        public async Task GetOrder_NonExistingId_ReturnsNull()
        {
            Order result = await _repository.GetOrder(MissingOrderId);

            Assert.Null(result);
        }
    }
}
