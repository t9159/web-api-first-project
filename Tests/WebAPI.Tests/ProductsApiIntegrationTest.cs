using System.Net;
using System.Net.Http.Json;
using DTOs;
using Entities;
using Repositories;

namespace WebAPI.Tests
{
    [Trait("Category", "Integration")]
    public class ProductsApiIntegrationTest : IClassFixture<ApiFactory>
    {
        private const string Url = "api/Products";
        private const int MissingProductId = -1;

        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public ProductsApiIntegrationTest(ApiFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_ByNameAndMinPrice_ReturnsMatchingProducts()
        {
            string prefix = UniquePrefix();
            await SeedCategoryWithProducts((prefix + "Pen", 10), (prefix + "Bag", 40));

            List<ProductDTO> products = await GetProducts($"?name={prefix}&minPrice=20");

            Assert.Equal([prefix + "Bag"], products.Select(product => product.ProductName));
        }

        [Fact]
        public async Task Get_ByCategories_ReturnsCategoryProductsOrderedByPrice()
        {
            string prefix = UniquePrefix();
            int categoryId = await SeedCategoryWithProducts((prefix + "Bag", 40), (prefix + "Pen", 10));

            List<ProductDTO> products = await GetProducts($"?categoriesId={categoryId}");

            Assert.Equal([prefix + "Pen", prefix + "Bag"], products.Select(product => product.ProductName));
        }

        [Fact]
        public async Task GetById_ExistingProduct_ReturnsOkWithCategoryName()
        {
            string prefix = UniquePrefix();
            int categoryId = await SeedCategoryWithProducts((prefix + "Pen", 10));
            int productId = GetProductId(prefix + "Pen");

            HttpResponseMessage response = await _client.GetAsync($"{Url}/{productId}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            ProductDTO? product = await response.Content.ReadFromJsonAsync<ProductDTO>();
            Assert.Equal(CategoryName(categoryId), product!.CategoryName);
        }

        [Fact]
        public async Task GetById_NonExistingId_ReturnsNotFound()
        {
            HttpResponseMessage response = await _client.GetAsync($"{Url}/{MissingProductId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<List<ProductDTO>> GetProducts(string query)
        {
            HttpResponseMessage response = await _client.GetAsync(Url + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            return (await response.Content.ReadFromJsonAsync<List<ProductDTO>>())!;
        }

        private async Task<int> SeedCategoryWithProducts(params (string Name, decimal Price)[] products)
        {
            using StoreDBContext context = _factory.CreateContext();
            var category = new Category { CategoryName = $"Cat-{Guid.NewGuid():N}"[..20] };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            context.Products.AddRange(products.Select(product => new Product
            {
                CategoryId = category.Id,
                ProductName = product.Name,
                Price = product.Price,
                Description = "Test product",
                ImageName = "test.png"
            }));
            await context.SaveChangesAsync();

            return category.Id;
        }

        private int GetProductId(string productName)
        {
            using StoreDBContext context = _factory.CreateContext();
            return context.Products.Single(product => product.ProductName == productName).Id;
        }

        private string CategoryName(int categoryId)
        {
            using StoreDBContext context = _factory.CreateContext();
            return context.Categories.Single(category => category.Id == categoryId).CategoryName;
        }

        private static string UniquePrefix()
        {
            return $"{Guid.NewGuid():N}"[..12];
        }
    }
}
