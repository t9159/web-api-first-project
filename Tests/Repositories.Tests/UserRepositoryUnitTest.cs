using Entities;
using Moq;
using Moq.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class UserRepositoryUnitTest
    {
        private const int ExistingUserId = 1;
        private const int MissingUserId = 99;
        private const string ExistingEmail = "dana@example.com";
        private const string ExistingPassword = "Str0ng!Pass";

        private readonly Mock<StoreDBContext> _contextMock;
        private readonly UserRepository _repository;

        public UserRepositoryUnitTest()
        {
            List<User> users =
            [
                new User { Id = ExistingUserId, FirstName = "Dana", LastName = "Levi", Email = ExistingEmail, Password = ExistingPassword },
                new User { Id = 2, FirstName = "Noa", LastName = "Cohen", Email = "noa@example.com", Password = "An0ther!Pass" }
            ];

            _contextMock = new Mock<StoreDBContext>();
            _contextMock.Setup(context => context.Users).ReturnsDbSet(users);
            _repository = new UserRepository(_contextMock.Object);
        }

        [Fact]
        public async Task GetUser_ExistingId_ReturnsUser()
        {
            User result = await _repository.GetUser(ExistingUserId);

            Assert.NotNull(result);
            Assert.Equal(ExistingEmail, result.Email);
        }

        [Fact]
        public async Task GetUser_NonExistingId_ReturnsNull()
        {
            User result = await _repository.GetUser(MissingUserId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_ValidCredentials_ReturnsUser()
        {
            var loginUser = new LoginUser { Email = ExistingEmail, Password = ExistingPassword };

            User result = await _repository.GetUser(loginUser);

            Assert.NotNull(result);
            Assert.Equal(ExistingUserId, result.Id);
        }

        [Fact]
        public async Task GetUser_WrongPassword_ReturnsNull()
        {
            var loginUser = new LoginUser { Email = ExistingEmail, Password = "wrong-password" };

            User result = await _repository.GetUser(loginUser);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_UnknownEmail_ReturnsNull()
        {
            var loginUser = new LoginUser { Email = "unknown@example.com", Password = ExistingPassword };

            User result = await _repository.GetUser(loginUser);

            Assert.Null(result);
        }

        [Fact]
        public async Task AddUser_ValidUser_AddsAndSavesOnce()
        {
            var newUser = new User { FirstName = "Yael", LastName = "Katz", Email = "yael@example.com", Password = "N3w!Pass" };

            User result = await _repository.AddUser(newUser);

            Assert.Same(newUser, result);
            _contextMock.Verify(context => context.Users.AddAsync(newUser, It.IsAny<CancellationToken>()), Times.Once);
            _contextMock.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUser_ValidUser_SetsIdAndSavesOnce()
        {
            var updatedUser = new User { FirstName = "Dana", LastName = "Mizrahi", Email = ExistingEmail, Password = ExistingPassword };

            await _repository.UpdateUser(ExistingUserId, updatedUser);

            Assert.Equal(ExistingUserId, updatedUser.Id);
            _contextMock.Verify(context => context.Users.Update(updatedUser), Times.Once);
            _contextMock.Verify(context => context.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
