using Entities;
using Moq;
using Repositories;

namespace Services.Tests
{
    public class UsersServiceUnitTest
    {
        private const int UserId = 7;

        private readonly User _user = new() { Id = UserId, FirstName = "Dana", LastName = "Levi", Email = "dana@example.com", Password = "Str0ng!Pass" };
        private readonly Mock<IUserRepository> _repositoryMock = new();
        private readonly UsersService _service;

        public UsersServiceUnitTest()
        {
            _service = new UsersService(_repositoryMock.Object);
        }

        [Fact]
        public async Task AddUser_ValidUser_ReturnsUserFromRepository()
        {
            _repositoryMock.Setup(repository => repository.AddUser(_user)).ReturnsAsync(_user);

            User result = await _service.AddUser(_user);

            Assert.Same(_user, result);
            _repositoryMock.Verify(repository => repository.AddUser(_user), Times.Once);
        }

        [Fact]
        public async Task GetUser_ExistingId_ReturnsUserFromRepository()
        {
            _repositoryMock.Setup(repository => repository.GetUser(UserId)).ReturnsAsync(_user);

            User result = await _service.GetUser(UserId);

            Assert.Same(_user, result);
        }

        [Fact]
        public async Task GetUser_NonExistingId_ReturnsNull()
        {
            User result = await _service.GetUser(UserId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_ValidCredentials_ReturnsUserFromRepository()
        {
            var loginUser = new LoginUser { Email = _user.Email, Password = _user.Password };
            _repositoryMock.Setup(repository => repository.GetUser(loginUser)).ReturnsAsync(_user);

            User result = await _service.GetUser(loginUser);

            Assert.Same(_user, result);
        }

        [Fact]
        public async Task GetUser_InvalidCredentials_ReturnsNull()
        {
            var loginUser = new LoginUser { Email = _user.Email, Password = "wrong-password" };

            User result = await _service.GetUser(loginUser);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_ValidUser_PassesIdAndUserToRepository()
        {
            await _service.UpdateUser(UserId, _user);

            _repositoryMock.Verify(repository => repository.UpdateUser(UserId, _user), Times.Once);
        }
    }
}
