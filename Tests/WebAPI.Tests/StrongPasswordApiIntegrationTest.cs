using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace WebAPI.Tests
{
    [Trait("Category", "Integration")]
    public class StrongPasswordApiIntegrationTest : IClassFixture<ApiFactory>
    {
        private const string Url = "api/StrongPassword";

        private readonly HttpClient _client;

        public StrongPasswordApiIntegrationTest(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Theory]
        [InlineData("123", 0)]
        [InlineData("Tr0ub4dour&Zebra!Quilt", 4)]
        public async Task Post_Password_ReturnsOkWithScore(string password, int expectedScore)
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, password);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(expectedScore, await ReadScore(response));
        }

        [Fact]
        public async Task Post_EmptyPassword_ReturnsBadRequest()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, string.Empty);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        private static async Task<int> ReadScore(HttpResponseMessage response)
        {
            using JsonDocument json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return json.RootElement.GetProperty("score").GetInt32();
        }
    }
}
