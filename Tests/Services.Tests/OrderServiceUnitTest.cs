using Entities;
using Moq;
using Repositories;

namespace Services.Tests
{
    public class OrderServiceUnitTest
    {
        private const int OrderId = 5;

        private readonly Order _order = new() { Id = OrderId, UserId = 1, Date = new DateTime(2026, 12, 1), TotalSum = 50 };
        private readonly Mock<IOrderRepository> _repositoryMock = new();
        private readonly OrderService _service;

        public OrderServiceUnitTest()
        {
            _service = new OrderService(_repositoryMock.Object);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_ReturnsOrderFromRepository()
        {
            _repositoryMock.Setup(repository => repository.AddOrder(_order)).ReturnsAsync(_order);

            Order result = await _service.AddOrder(_order);

            Assert.Same(_order, result);
            _repositoryMock.Verify(repository => repository.AddOrder(_order), Times.Once);
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrderFromRepository()
        {
            _repositoryMock.Setup(repository => repository.GetOrder(OrderId)).ReturnsAsync(_order);

            Order result = await _service.GetOrder(OrderId);

            Assert.Same(_order, result);
        }

        [Fact]
        public async Task GetOrder_NonExistingId_ReturnsNull()
        {
            Order result = await _service.GetOrder(OrderId);

            Assert.Null(result);
        }
    }
}
