using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Repositories.Tests
{
    [Trait("Category", "Integration")]
    public class RatingRepositoryIntegrationTest : IClassFixture<DatabaseFixture>
    {
        private readonly DatabaseFixture _fixture;
        private readonly RatingRepository _repository;

        public RatingRepositoryIntegrationTest(DatabaseFixture fixture)
        {
            _fixture = fixture;
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Home"] = fixture.ConnectionString })
                .Build();
            _repository = new RatingRepository(fixture.CreateContext(), configuration);
        }

        [Fact]
        public async Task AddRating_ValidRating_PersistsRowAndReturnsOne()
        {
            Rating rating = CreateRating();

            int rowsAffected = _repository.AddRating(rating);

            Assert.Equal(1, rowsAffected);
            Rating saved = await GetSavedRating(rating.Path);
            Assert.Equal(
                (rating.Host, rating.Method, rating.Referer, rating.UserAgent),
                (saved.Host, saved.Method.Trim(), saved.Referer, saved.UserAgent));
        }

        [Fact]
        public async Task AddRating_NullReferer_ThrowsAndDoesNotSave()
        {
            Rating rating = CreateRating();
            rating.Referer = null;

            Assert.Throws<SqlException>(() => _repository.AddRating(rating));

            using StoreDBContext context = _fixture.CreateContext();
            Assert.False(await context.Ratings.AnyAsync(saved => saved.Path == rating.Path));
        }

        private static Rating CreateRating()
        {
            return new Rating
            {
                Host = "localhost:5148",
                Method = "GET",
                Path = $"/Products/{Guid.NewGuid():N}",
                Referer = "http://localhost:5148/index.html",
                UserAgent = "TestAgent/1.0",
                RecordDate = new DateTime(2026, 12, 1, 10, 0, 0)
            };
        }

        private async Task<Rating> GetSavedRating(string path)
        {
            using StoreDBContext context = _fixture.CreateContext();
            return await context.Ratings.SingleAsync(rating => rating.Path == path);
        }
    }
}
