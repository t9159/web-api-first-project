using Entities;
using Moq;
using Moq.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class CategoriesRepositoryUnitTest
    {
        private readonly Mock<StoreDBContext> _contextMock = new();

        [Fact]
        public async Task GetCategories_WithCategories_ReturnsAll()
        {
            List<Category> categories = [TestData.NewCategory("Books"), TestData.NewCategory("Games")];
            _contextMock.Setup(context => context.Categories).ReturnsDbSet(categories);
            var repository = new CategoriesRepository(_contextMock.Object);

            IEnumerable<Category> result = await repository.GetCategories();

            Assert.Equal(["Books", "Games"], result.Select(category => category.CategoryName));
        }

        [Fact]
        public async Task GetCategories_Empty_ReturnsEmpty()
        {
            _contextMock.Setup(context => context.Categories).ReturnsDbSet(new List<Category>());
            var repository = new CategoriesRepository(_contextMock.Object);

            IEnumerable<Category> result = await repository.GetCategories();

            Assert.Empty(result);
        }
    }
}
