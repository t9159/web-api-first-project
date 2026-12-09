using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Services;
using WebAPI.Controllers;

namespace WebAPI.Tests
{
    public class UsersControllerUnitTest
    {
        private const int UserId = 7;
        private const string StrongPassword = "Tr0ub4dour&Zebra!Quilt";
        private const string WeakPassword = "123";

        private readonly User _savedUser = new() { Id = UserId, FirstName = "Dana", LastName = "Levi", Email = "dana@example.com", Password = StrongPassword };
        private readonly Mock<IUserService> _serviceMock = new();
        private readonly UsersController _controller;

        public UsersControllerUnitTest()
        {
            IMapper mapper = new MapperConfiguration(config => config.AddProfile<Mapping>()).CreateMapper();
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["StrongPasswordScore:Developer"] = "1" })
                .Build();

            _controller = new UsersController(
                _serviceMock.Object,
                new StrongPasswordService(),
                configuration,
                NullLogger<UsersController>.Instance,
                mapper);
        }

        [Fact]
        public async Task Get_ExistingId_ReturnsOkWithDTO()
        {
            _serviceMock.Setup(service => service.GetUser(UserId)).ReturnsAsync(_savedUser);

            ActionResult<UserResponseDTO> result = await _controller.Get(UserId);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new UserResponseDTO(UserId, "Dana", "Levi", "dana@example.com"), ok.Value);
        }

        [Fact]
        public async Task Get_NonExistingId_ReturnsNotFound()
        {
            ActionResult<UserResponseDTO> result = await _controller.Get(UserId);

            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task Post_StrongPassword_ReturnsCreatedAtGetWithDTO()
        {
            _serviceMock.Setup(service => service.AddUser(It.IsAny<User>())).ReturnsAsync(_savedUser);

            ActionResult<UserResponseDTO> result = await _controller.Post(NewUserRequest(StrongPassword));

            CreatedAtActionResult created = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(UsersController.Get), created.ActionName);
            Assert.Equal(UserId, created.RouteValues!["id"]);
            Assert.Equal(new UserResponseDTO(UserId, "Dana", "Levi", "dana@example.com"), created.Value);
        }

        [Fact]
        public async Task Post_StrongPassword_PassesMappedUserToService()
        {
            _serviceMock.Setup(service => service.AddUser(It.IsAny<User>())).ReturnsAsync(_savedUser);

            await _controller.Post(NewUserRequest(StrongPassword));

            _serviceMock.Verify(service => service.AddUser(It.Is<User>(user =>
                user.Email == "dana@example.com" && user.Password == StrongPassword)), Times.Once);
        }

        [Fact]
        public async Task Post_WeakPassword_ReturnsBadRequestAndDoesNotAddUser()
        {
            ActionResult<UserResponseDTO> result = await _controller.Post(NewUserRequest(WeakPassword));

            Assert.IsType<BadRequestResult>(result.Result);
            _serviceMock.Verify(service => service.AddUser(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsOkWithDTO()
        {
            _serviceMock
                .Setup(service => service.GetUser(It.Is<LoginUser>(login => login.Email == "dana@example.com" && login.Password == StrongPassword)))
                .ReturnsAsync(_savedUser);

            ActionResult<UserResponseDTO> result = await _controller.Post(new LoginUserRequestDTO("dana@example.com", StrongPassword));

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(new UserResponseDTO(UserId, "Dana", "Levi", "dana@example.com"), ok.Value);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ReturnsNoContent()
        {
            ActionResult<UserResponseDTO> result = await _controller.Post(new LoginUserRequestDTO("dana@example.com", "wrong-password"));

            Assert.IsType<NoContentResult>(result.Result);
        }

        [Fact]
        public async Task Put_StrongPassword_ReturnsOkAndUpdatesUserWithId()
        {
            IActionResult result = await _controller.Put(UserId, NewUserRequest(StrongPassword));

            Assert.IsType<OkResult>(result);
            _serviceMock.Verify(service => service.UpdateUser(UserId, It.Is<User>(user => user.Email == "dana@example.com")), Times.Once);
        }

        [Fact]
        public async Task Put_WeakPassword_ReturnsBadRequestAndDoesNotUpdate()
        {
            IActionResult result = await _controller.Put(UserId, NewUserRequest(WeakPassword));

            Assert.IsType<BadRequestResult>(result);
            _serviceMock.Verify(service => service.UpdateUser(It.IsAny<int>(), It.IsAny<User>()), Times.Never);
        }

        private static UserRequestDTO NewUserRequest(string password)
        {
            return new UserRequestDTO("Dana", "Levi", "dana@example.com", password);
        }
    }
}
