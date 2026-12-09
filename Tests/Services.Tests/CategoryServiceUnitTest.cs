using Entities;
using Moq;
using Repositories;

namespace Services.Tests
{
    public class CategoryServiceUnitTest
    {
        private readonly Mock<ICategoriesRepository> _repositoryMock = new();
        private readonly CategoryService _service;

        public CategoryServiceUnitTest()
        {
            _service = new CategoryService(_repositoryMock.Object);
        }

        [Fact]
        public async Task GetCategories_WithCategories_ReturnsCategoriesFromRepository()
        {
            List<Category> categories = [new() { Id = 1, CategoryName = "Books" }, new() { Id = 2, CategoryName = "Games" }];
            _repositoryMock.Setup(repository => repository.GetCategories()).ReturnsAsync(categories);

            IEnumerable<Category> result = await _service.GetCategories();

            Assert.Same(categories, result);
            _repositoryMock.Verify(repository => repository.GetCategories(), Times.Once);
        }

        [Fact]
        public async Task GetCategories_NoCategories_ReturnsEmpty()
        {
            _repositoryMock.Setup(repository => repository.GetCategories()).ReturnsAsync([]);

            IEnumerable<Category> result = await _service.GetCategories();

            Assert.Empty(result);
        }
    }
}
