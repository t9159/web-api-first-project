using System.Net;
using System.Net.Http.Json;
using DTOs;

namespace WebAPI.Tests
{
    [Trait("Category", "Integration")]
    public class UsersApiIntegrationTest : IClassFixture<ApiFactory>
    {
        private const string Url = "api/Users";
        private const string StrongPassword = "Tr0ub4dour&Zebra!Quilt";
        private const string WeakPassword = "123";
        private const int MissingUserId = -1;

        private readonly HttpClient _client;

        public UsersApiIntegrationTest(ApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Register_StrongPassword_ReturnsCreatedWithLocation()
        {
            UserRequestDTO request = NewUserRequest(StrongPassword);

            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, request);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            UserResponseDTO? created = await response.Content.ReadFromJsonAsync<UserResponseDTO>();
            Assert.Equal(request.Email, created!.Email);
            Assert.EndsWith($"/{Url}/{created.Id}", response.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Register_WeakPassword_ReturnsBadRequest()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, NewUserRequest(WeakPassword));

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task Get_RegisteredUser_ReturnsOkWithUser()
        {
            UserResponseDTO registered = await RegisterUser();

            HttpResponseMessage response = await _client.GetAsync($"{Url}/{registered.Id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(registered, await response.Content.ReadFromJsonAsync<UserResponseDTO>());
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNotFound()
        {
            HttpResponseMessage response = await _client.GetAsync($"{Url}/{MissingUserId}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithUser()
        {
            UserResponseDTO registered = await RegisterUser();

            HttpResponseMessage response = await _client.PostAsJsonAsync($"{Url}/Login", new LoginUserRequestDTO(registered.Email, StrongPassword));

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal(registered, await response.Content.ReadFromJsonAsync<UserResponseDTO>());
        }

        [Fact]
        public async Task Login_WrongPassword_ReturnsNoContent()
        {
            UserResponseDTO registered = await RegisterUser();

            HttpResponseMessage response = await _client.PostAsJsonAsync($"{Url}/Login", new LoginUserRequestDTO(registered.Email, "wrong-password"));

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task Put_StrongPassword_UpdatesUser()
        {
            UserResponseDTO registered = await RegisterUser();
            var update = new UserRequestDTO("Dana", "Mizrahi", registered.Email, StrongPassword);

            HttpResponseMessage response = await _client.PutAsJsonAsync($"{Url}/{registered.Id}", update);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            UserResponseDTO? saved = await _client.GetFromJsonAsync<UserResponseDTO>($"{Url}/{registered.Id}");
            Assert.Equal("Mizrahi", saved!.LastName);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestAndKeepsUser()
        {
            UserResponseDTO registered = await RegisterUser();
            var update = new UserRequestDTO("Dana", "Mizrahi", registered.Email, WeakPassword);

            HttpResponseMessage response = await _client.PutAsJsonAsync($"{Url}/{registered.Id}", update);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            UserResponseDTO? saved = await _client.GetFromJsonAsync<UserResponseDTO>($"{Url}/{registered.Id}");
            Assert.Equal("Levi", saved!.LastName);
        }

        private async Task<UserResponseDTO> RegisterUser()
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(Url, NewUserRequest(StrongPassword));
            response.EnsureSuccessStatusCode();

            return (await response.Content.ReadFromJsonAsync<UserResponseDTO>())!;
        }

        private static UserRequestDTO NewUserRequest(string password)
        {
            return new UserRequestDTO("Dana", "Levi", $"{Guid.NewGuid():N}@example.com", password);
        }
    }
}
