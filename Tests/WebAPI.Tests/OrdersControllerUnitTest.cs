using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebAPI.Controllers;

namespace WebAPI.Tests
{
    public class OrdersControllerUnitTest
    {
        private const int OrderId = 5;
        private const int UserId = 1;

        private readonly Order _savedOrder = new()
        {
            Id = OrderId,
            UserId = UserId,
            Date = new DateTime(2026, 12, 1),
            TotalSum = 50,
            OrderItems = [new OrderItem { ProductId = 3, Quantity = 2, Product = new Product { ProductName = "Pen" } }]
        };
        private readonly OrderRequestDTO _request = new(UserId, new DateTime(2026, 12, 1), 50, [new OrderItemRequestDTO(3, 2)]);
        private readonly Mock<IOrderService> _serviceMock = new();
        private readonly OrdersController _controller;

        public OrdersControllerUnitTest()
        {
            IMapper mapper = new MapperConfiguration(config => config.AddProfile<Mapping>()).CreateMapper();
            _controller = new OrdersController(_serviceMock.Object, NullLogger<OrdersController>.Instance, mapper);
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithDTO()
        {
            _serviceMock.Setup(service => service.GetOrder(OrderId)).ReturnsAsync(_savedOrder);

            ActionResult<OrderResponseDTO> result = await _controller.Get(OrderId);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            OrderResponseDTO dto = Assert.IsType<OrderResponseDTO>(ok.Value);
            Assert.Equal(OrderId, dto.Id);
            Assert.Equal([new OrderItemResponseDTO("Pen", 2)], dto.OrderItems);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNotFound()
        {
            ActionResult<OrderResponseDTO> result = await _controller.Get(OrderId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedAtGetWithDTO()
        {
            _serviceMock.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(_savedOrder);

            ActionResult<Order> result = await _controller.Post(_request);

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(OrdersController.Get), created.ActionName);
            Assert.Equal(OrderId, created.RouteValues!["id"]);
            Assert.Equal(OrderId, Assert.IsType<OrderResponseDTO>(created.Value).Id);
        }

        [Fact]
        public async Task Post_ValidOrder_PassesMappedOrderToService()
        {
            _serviceMock.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync(_savedOrder);

            await _controller.Post(_request);

            _serviceMock.Verify(service => service.AddOrder(It.Is<Order>(order =>
                order.UserId == UserId
                && order.TotalSum == 50
                && order.OrderItems.Single().ProductId == 3
                && order.OrderItems.Single().Quantity == 2)), Times.Once);
        }

        [Fact]
        public async Task Post_ServiceReturnsNull_ReturnsBadRequest()
        {
            _serviceMock.Setup(service => service.AddOrder(It.IsAny<Order>())).ReturnsAsync((Order)null!);

            ActionResult<Order> result = await _controller.Post(_request);

            Assert.IsType<BadRequestResult>(result.Result);
        }

        [Fact]
        public async Task Post_ServiceThrows_ReturnsNotFound()
        {
            _serviceMock.Setup(service => service.AddOrder(It.IsAny<Order>()))
                .ThrowsAsync(new Exception("Trying to create order, with not existing product"));

            ActionResult<Order> result = await _controller.Post(_request);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
