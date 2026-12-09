using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Repositories.Tests
{
    [Trait("Category", "Integration")]
    public class UserRepositoryIntegrationTest : IClassFixture<DatabaseFixture>, IDisposable
    {
        private const int MissingUserId = -1;
        private const string SeedEmail = "dana@example.com";
        private const string SeedPassword = "Str0ng!Pass";

        private readonly StoreDBContext _context;
        private readonly IDbContextTransaction _transaction;
        private readonly UserRepository _repository;

        public UserRepositoryIntegrationTest(DatabaseFixture fixture)
        {
            _context = fixture.CreateContext();
            _transaction = _context.Database.BeginTransaction();
            _repository = new UserRepository(_context);
        }

        [Fact]
        public async Task AddUser_ValidUser_PersistsUserWithGeneratedId()
        {
            var newUser = new User { FirstName = "Yael", LastName = "Katz", Email = "yael@example.com", Password = "N3w!Pass" };

            User result = await _repository.AddUser(newUser);
            _context.ChangeTracker.Clear();

            Assert.True(result.Id > 0);
            User saved = await _context.Users.SingleAsync(user => user.Id == result.Id);
            Assert.Equal(newUser.Email, saved.Email);
        }

        [Fact]
        public async Task AddUser_LastNameLongerThanColumn_ThrowsDbUpdateException()
        {
            var newUser = new User { FirstName = "Yael", LastName = "VeryLongLastName", Email = "yael@example.com", Password = "N3w!Pass" };

            await Assert.ThrowsAsync<DbUpdateException>(() => _repository.AddUser(newUser));
        }

        [Fact]
        public async Task GetUser_ExistingId_ReturnsUser()
        {
            User seeded = await SeedUser();

            User result = await _repository.GetUser(seeded.Id);

            Assert.NotNull(result);
            Assert.Equal(SeedEmail, result.Email);
        }

        [Fact]
        public async Task GetUser_NonExistingId_ReturnsNull()
        {
            await SeedUser();

            User result = await _repository.GetUser(MissingUserId);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetUser_ValidCredentials_ReturnsUser()
        {
            User seeded = await SeedUser();
            var loginUser = new LoginUser { Email = SeedEmail, Password = SeedPassword };

            User result = await _repository.GetUser(loginUser);

            Assert.NotNull(result);
            Assert.Equal(seeded.Id, result.Id);
        }

        [Fact]
        public async Task GetUser_WrongPassword_ReturnsNull()
        {
            await SeedUser();
            var loginUser = new LoginUser { Email = SeedEmail, Password = "wrong-password" };

            User result = await _repository.GetUser(loginUser);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateUser_ExistingUser_PersistsChanges()
        {
            User seeded = await SeedUser();
            var updatedUser = new User { FirstName = "Dana", LastName = "Mizrahi", Email = SeedEmail, Password = SeedPassword };

            await _repository.UpdateUser(seeded.Id, updatedUser);
            _context.ChangeTracker.Clear();

            User saved = await _context.Users.SingleAsync(user => user.Id == seeded.Id);
            Assert.Equal("Mizrahi", saved.LastName);
        }

        [Fact]
        public async Task UpdateUser_NonExistingId_ThrowsDbUpdateConcurrencyException()
        {
            var updatedUser = new User { FirstName = "Dana", LastName = "Mizrahi", Email = SeedEmail, Password = SeedPassword };

            await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => _repository.UpdateUser(MissingUserId, updatedUser));
        }

        public void Dispose()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _context.Dispose();
        }

        private async Task<User> SeedUser()
        {
            User user = TestData.NewUser(SeedEmail, SeedPassword);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            _context.ChangeTracker.Clear();

            return user;
        }
    }
}
