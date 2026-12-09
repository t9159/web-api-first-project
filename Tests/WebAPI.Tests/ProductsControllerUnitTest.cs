using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebAPI.Controllers;

namespace WebAPI.Tests
{
    public class ProductsControllerUnitTest
    {
        private const int ProductId = 3;

        private readonly Product _product = new()
        {
            Id = ProductId,
            ProductName = "Notebook",
            Price = 10,
            Description = "A lined notebook",
            Category = new Category { CategoryName = "Books" }
        };
        private readonly Mock<IProductsService> _serviceMock = new();
        private readonly ProductsController _controller;

        public ProductsControllerUnitTest()
        {
            IMapper mapper = new MapperConfiguration(config => config.AddProfile<Mapping>()).CreateMapper();
            _controller = new ProductsController(_serviceMock.Object, mapper);
        }

        [Fact]
        public async Task Get_WithProducts_ReturnsOkWithDTOs()
        {
            _serviceMock
                .Setup(service => service.GetProducts(0, 0, null, null, null, null, It.IsAny<int?[]>()))
                .ReturnsAsync([_product]);

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(0, 0, null, null, null, null, []);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<ProductDTO> dtos = Assert.IsAssignableFrom<IEnumerable<ProductDTO>>(ok.Value);
            Assert.Equal([new ProductDTO(ProductId, "Notebook", "Books", 10, "A lined notebook")], dtos);
        }

        [Fact]
        public async Task Get_WithFilters_PassesAllArgumentsToService()
        {
            int?[] categoriesId = [1, 2];
            _serviceMock
                .Setup(service => service.GetProducts(1, 20, "note", "lined", 5, 50, categoriesId))
                .ReturnsAsync([]);

            await _controller.Get(1, 20, "note", "lined", 5, 50, categoriesId);

            _serviceMock.Verify(service => service.GetProducts(1, 20, "note", "lined", 5, 50, categoriesId), Times.Once);
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            _serviceMock
                .Setup(service => service.GetProducts(0, 0, null, null, null, null, It.IsAny<int?[]>()))
                .ReturnsAsync((IEnumerable<Product>)null!);

            ActionResult<IEnumerable<ProductDTO>> result = await _controller.Get(0, 0, null, null, null, null, []);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOkWithDTO()
        {
            _serviceMock.Setup(service => service.GetProduct(ProductId)).ReturnsAsync(_product);

            ActionResult<ProductDTO> result = await _controller.Get(ProductId);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new ProductDTO(ProductId, "Notebook", "Books", 10, "A lined notebook"), ok.Value);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            ActionResult<ProductDTO> result = await _controller.Get(ProductId);

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
