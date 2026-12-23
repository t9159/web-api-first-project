using Entities;
using Microsoft.Extensions.Logging;
using Moq;
using Repositories;

namespace Services.Tests
{
    public class OrderServiceUnitTest
    {
        private const int OrderId = 5;
        private const int FirstProductId = 1;
        private const int SecondProductId = 2;
        private const decimal CorrectTotalSum = 50;

        private readonly Order _order;
        private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
        private readonly Mock<IProductsRepository> _productsRepositoryMock = new();
        private readonly Mock<ILogger<OrderService>> _loggerMock = new();
        private readonly OrderService _service;

        public OrderServiceUnitTest()
        {
            _order = new Order
            {
                Id = OrderId,
                UserId = 1,
                Date = new DateTime(2026, 12, 1),
                TotalSum = CorrectTotalSum,
                OrderItems = new List<OrderItem>
                {
                    new() { ProductId = FirstProductId, Quantity = 2 },
                    new() { ProductId = SecondProductId, Quantity = 3 }
                }
            };

            _productsRepositoryMock.Setup(repository => repository.GetProduct(FirstProductId))
                .ReturnsAsync(new Product { Id = FirstProductId, Price = 10 });
            _productsRepositoryMock.Setup(repository => repository.GetProduct(SecondProductId))
                .ReturnsAsync(new Product { Id = SecondProductId, Price = 10 });
            _orderRepositoryMock.Setup(repository => repository.AddOrder(_order)).ReturnsAsync(_order);

            _service = new OrderService(_orderRepositoryMock.Object, _productsRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task AddOrder_ValidOrder_ReturnsOrderFromRepository()
        {
            Order result = await _service.AddOrder(_order);

            Assert.Same(_order, result);
            _orderRepositoryMock.Verify(repository => repository.AddOrder(_order), Times.Once);
        }

        [Fact]
        public async Task AddOrder_CorrectTotalSum_KeepsTotalSumAndDoesNotLogError()
        {
            Order result = await _service.AddOrder(_order);

            Assert.Equal(CorrectTotalSum, result.TotalSum);
            VerifyErrorLogged(Times.Never());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(1000)]
        public async Task AddOrder_WrongTotalSum_SavesCalculatedTotalSum(decimal wrongTotalSum)
        {
            _order.TotalSum = wrongTotalSum;

            await _service.AddOrder(_order);

            _orderRepositoryMock.Verify(
                repository => repository.AddOrder(It.Is<Order>(order => order.TotalSum == CorrectTotalSum)),
                Times.Once);
        }

        [Fact]
        public async Task AddOrder_WrongTotalSum_LogsError()
        {
            _order.TotalSum = 1;

            await _service.AddOrder(_order);

            VerifyErrorLogged(Times.Once());
        }

        [Fact]
        public async Task AddOrder_NonExistingProduct_ThrowsAndDoesNotSaveOrder()
        {
            _productsRepositoryMock.Setup(repository => repository.GetProduct(SecondProductId))
                .ReturnsAsync((Product)null!);

            await Assert.ThrowsAsync<Exception>(() => _service.AddOrder(_order));

            _orderRepositoryMock.Verify(repository => repository.AddOrder(It.IsAny<Order>()), Times.Never);
        }

        [Fact]
        public async Task AddOrder_NoOrderItems_SavesZeroTotalSum()
        {
            _order.OrderItems = new List<OrderItem>();

            await _service.AddOrder(_order);

            _orderRepositoryMock.Verify(
                repository => repository.AddOrder(It.Is<Order>(order => order.TotalSum == 0)),
                Times.Once);
        }

        [Fact]
        public async Task GetOrder_ExistingId_ReturnsOrderFromRepository()
        {
            _orderRepositoryMock.Setup(repository => repository.GetOrder(OrderId)).ReturnsAsync(_order);

            Order result = await _service.GetOrder(OrderId);

            Assert.Same(_order, result);
        }

        [Fact]
        public async Task GetOrder_NonExistingId_ReturnsNull()
        {
            Order result = await _service.GetOrder(OrderId);

            Assert.Null(result);
        }

        private void VerifyErrorLogged(Times times)
        {
            _loggerMock.Verify(
                logger => logger.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                times);
        }
    }
}
