using System.Net;
using System.Net.Http.Json;
using DTOs;
using Entities;
using Repositories;

namespace WebAPI.Tests
{
    [Trait("Category", "Integration")]
    public class OrdersApiIntegrationTest : IClassFixture<ApiFactory>
    {
        private const string Url = "api/Orders";
        private const int MissingId = -1;

        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public OrdersApiIntegrationTest(ApiFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Post_ValidOrder_ReturnsCreatedWithItems()
        {
            (int userId, int productId) = await SeedUserAndProduct("Pen");
            var request = new OrderRequestDTO(userId, new DateTime(2026, 12, 1), 20, [new OrderItemRequestDTO(productId, 2)]);

            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            OrderResponseDTO? created = await response.Content.ReadFromJsonAsync<OrderResponseDTO>();
            Assert.Equal([new OrderItemResponseDTO("Pen", 2)], created!.OrderItems);
            Assert.EndsWith($"/{Url}/{created.Id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Get_CreatedOrder_ReturnsOkWithOrder()
        {
            (int userId, int productId) = await SeedUserAndProduct("Bag");
            var request = new OrderRequestDTO(userId, new DateTime(2026, 12, 1), 20, [new OrderItemRequestDTO(productId, 1)]);
            OrderResponseDTO? created = await (await _client.PostAsJsonAsync(Url, request)).Content.ReadFromJsonAsync<OrderResponseDTO>();

            HttpResponseMessage response = await _client.GetAsync($"{Url}/{created!.Id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            OrderResponseDTO? order = await response.Content.ReadFromJsonAsync<OrderResponseDTO>();
            Assert.Equal((userId, 20m), (order!.UserId, order.TotalSum));
            Assert.Equal([new OrderItemResponseDTO("Bag", 1)], order.OrderItems);
        }

        [Fact]
        public async Task Post_WrongTotalSum_SavesCalculatedTotalSum()
        {
            (int userId, int productId) = await SeedUserAndProduct("Book");
            var request = new OrderRequestDTO(userId, new DateTime(2026, 12, 1), 999, [new OrderItemRequestDTO(productId, 2)]);
            OrderResponseDTO? created = await (await _client.PostAsJsonAsync(Url, request)).Content.ReadFromJsonAsync<OrderResponseDTO>();

            OrderResponseDTO? order = await _client.GetFromJsonAsync<OrderResponseDTO>($"{Url}/{created!.Id}");

            Assert.Equal(40m, order!.TotalSum);
        }

        [Fact]
        public async Task Post_NonExistingProduct_ReturnsNotFound()
        {
            (int userId, _) = await SeedUserAndProduct("Cup");
            var request = new OrderRequestDTO(userId, new DateTime(2026, 12, 1), 20, [new OrderItemRequestDTO(MissingId, 1)]);

            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, request);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNotFound()
        {
            HttpResponseMessage response = await _client.GetAsync($"{Url}/{MissingId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        private async Task<(int UserId, int ProductId)> SeedUserAndProduct(string productName)
        {
            using StoreDBContext context = _factory.CreateContext();
            var user = new User { FirstName = "Dana", LastName = "Levi", Email = $"{Guid.NewGuid():N}@example.com", Password = "Str0ng!Pass" };
            var category = new Category { CategoryName = $"Cat-{Guid.NewGuid():N}"[..20] };
            context.Users.Add(user);
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var product = new Product { CategoryId = category.Id, ProductName = productName, Price = 20, Description = "Test product", ImageName = "test.png" };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            return (user.Id, product.Id);
        }
    }
}
