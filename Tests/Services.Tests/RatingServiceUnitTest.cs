using Entities;
using Moq;
using Repositories;

namespace Services.Tests
{
    public class RatingServiceUnitTest
    {
        private readonly Rating _rating = new() { Host = "localhost", Method = "GET", Path = "/api/Products" };
        private readonly Mock<IRatingRepository> _repositoryMock = new();
        private readonly RatingService _service;

        public RatingServiceUnitTest()
        {
            _service = new RatingService(_repositoryMock.Object);
        }

        [Fact]
        public void AddRating_ValidRating_ReturnsRowsAffectedFromRepository()
        {
            _repositoryMock.Setup(repository => repository.AddRating(_rating)).Returns(1);

            int result = _service.AddRating(_rating);

            Assert.Equal(1, result);
            _repositoryMock.Verify(repository => repository.AddRating(_rating), Times.Once);
        }
    }
}
