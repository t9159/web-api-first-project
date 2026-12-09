using Entities;
using Moq;
using Moq.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class ProductRepositoryUnitTest
    {
        private const int CategoryId = 1;
        private const int MissingProductId = 99;

        private readonly ProductRepository _repository;

        public ProductRepositoryUnitTest()
        {
            List<Product> products =
            [
                WithId(TestData.NewProduct(CategoryId, "Pen", 30), 1),
                WithId(TestData.NewProduct(CategoryId, "Notebook", 10), 2),
                WithId(TestData.NewProduct(CategoryId, "Bag", 20), 3)
            ];

            var contextMock = new Mock<StoreDBContext>();
            contextMock.Setup(context => context.Products).ReturnsDbSet(products);
            _repository = new ProductRepository(contextMock.Object);
        }

        [Fact]
        public async Task GetProduct_ExistingId_ReturnsProduct()
        {
            Product result = await _repository.GetProduct(2);

            Assert.NotNull(result);
            Assert.Equal("Notebook", result.ProductName);
        }

        [Fact]
        public async Task GetProduct_NonExistingId_ReturnsNull()
        {
            Product result = await _repository.GetProduct(MissingProductId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllOrderedByPrice()
        {
            IEnumerable<Product> result = await _repository.GetProducts(0, 0, null, null, null, null, []);

            Assert.Equal([10m, 20m, 30m], result.Select(product => product.Price));
        }

        private static Product WithId(Product product, int id)
        {
            product.Id = id;
            return product;
        }
    }
}
