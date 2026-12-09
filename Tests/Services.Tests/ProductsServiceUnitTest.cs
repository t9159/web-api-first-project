using Entities;
using Moq;
using Repositories;

namespace Services.Tests
{
    public class ProductsServiceUnitTest
    {
        private const int ProductId = 3;

        private readonly Mock<IProductsRepository> _repositoryMock = new();
        private readonly ProductsService _service;

        public ProductsServiceUnitTest()
        {
            _service = new ProductsService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetProducts_WithFilters_PassesAllArgumentsToRepository()
        {
            int?[] categoriesId = [1, 2];
            List<Product> products = [new() { Id = ProductId, ProductName = "Notebook", Price = 10 }];
            _repositoryMock
                .Setup(repository => repository.GetProducts(1, 20, "note", "lined", 5, 50, categoriesId))
                .ReturnsAsync(products);

            IEnumerable<Product> result = await _service.GetProducts(1, 20, "note", "lined", 5, 50, categoriesId);

            Assert.Same(products, result);
            _repositoryMock.Verify(repository => repository.GetProducts(1, 20, "note", "lined", 5, 50, categoriesId), Times.Once);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsProductFromRepository()
        {
            var product = new Product { Id = ProductId, ProductName = "Notebook" };
            _repositoryMock.Setup(repository => repository.GetProduct(ProductId)).ReturnsAsync(product);

            Product result = await _service.GetProduct(ProductId);

            Assert.Same(product, result);
        }

        [Fact]
        public async Task GetProduct_NonExistingId_ReturnsNull()
        {
            Product result = await _service.GetProduct(ProductId);

            Assert.Null(result);
        }
    }
}
