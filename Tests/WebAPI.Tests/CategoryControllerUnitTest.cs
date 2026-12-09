using AutoMapper;
using DTOs;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebAPI.Controllers;

namespace WebAPI.Tests
{
    public class CategoryControllerUnitTest
    {
        private readonly Mock<ICategoryService> _serviceMock = new();
        private readonly CategoryController _controller;

        public CategoryControllerUnitTest()
        {
            IMapper mapper = new MapperConfiguration(config => config.AddProfile<Mapping>()).CreateMapper();
            _controller = new CategoryController(_serviceMock.Object, mapper);
        }

        [Fact]
        public async Task Get_WithCategories_ReturnsOkWithDTOs()
        {
            List<Category> categories = [new() { Id = 1, CategoryName = "Books" }, new() { Id = 2, CategoryName = "Games" }];
            _serviceMock.Setup(service => service.GetCategories()).ReturnsAsync(categories);

            ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            IEnumerable<CategoryDTO> dtos = Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value);
            Assert.Equal([new CategoryDTO(1, "Books"), new CategoryDTO(2, "Games")], dtos);
        }

        [Fact]
        public async Task Get_NoCategories_ReturnsOkWithEmptyList()
        {
            _serviceMock.Setup(service => service.GetCategories()).ReturnsAsync([]);

            ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Empty(Assert.IsAssignableFrom<IEnumerable<CategoryDTO>>(ok.Value));
        }

        [Fact]
        public async Task Get_ServiceReturnsNull_ReturnsNotFound()
        {
            _serviceMock.Setup(service => service.GetCategories()).ReturnsAsync((IEnumerable<Category>)null!);

            ActionResult<IEnumerable<CategoryDTO>> result = await _controller.Get();

            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}
