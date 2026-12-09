using System.Net;
using System.Net.Http.Json;
using DTOs;
using Entities;
using Repositories;

namespace WebAPI.Tests
{
    [Trait("Category", "Integration")]
    public class CategoryApiIntegrationTest : IClassFixture<ApiFactory>
    {
        private const string Url = "api/Category";

        private readonly ApiFactory _factory;
        private readonly HttpClient _client;

        public CategoryApiIntegrationTest(ApiFactory factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Get_SeededCategories_ReturnsOkWithAllCategories()
        {
            string[] names = [$"Books-{Guid.NewGuid():N}"[..20], $"Games-{Guid.NewGuid():N}"[..20]];
            await SeedCategories(names);

            HttpResponseMessage response = await _client.GetAsync(Url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            List<CategoryDTO>? categories = await response.Content.ReadFromJsonAsync<List<CategoryDTO>>();
            Assert.Subset(categories!.Select(category => category.CategoryName).ToHashSet(), names.ToHashSet());
        }

        private async Task SeedCategories(string[] names)
        {
            using StoreDBContext context = _factory.CreateContext();
            context.Categories.AddRange(names.Select(name => new Category { CategoryName = name }));
            await context.SaveChangesAsync();
        }
    }
}
