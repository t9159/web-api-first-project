using AutoMapper;
using DTOs;
using Entities;

namespace WebAPI.Tests
{
    public class MappingUnitTest
    {
        private readonly MapperConfiguration _configuration;
        private readonly IMapper _mapper;

        public MappingUnitTest()
        {
            _configuration = new MapperConfiguration(config => config.AddProfile<Mapping>());
            _mapper = _configuration.CreateMapper();
        }

        [Fact]
        public void Configuration_AllMaps_IsValid()
        {
            _configuration.AssertConfigurationIsValid();
        }

        [Fact]
        public void Map_ProductToProductDTO_SetsCategoryName()
        {
            var product = new Product
            {
                Id = 3,
                ProductName = "Notebook",
                Price = 10,
                Description = "A lined notebook",
                Category = new Category { CategoryName = "Books" }
            };

            ProductDTO result = _mapper.Map<ProductDTO>(product);

            Assert.Equal(new ProductDTO(3, "Notebook", "Books", 10, "A lined notebook"), result);
        }

        [Fact]
        public void Map_OrderItemToResponseDTO_SetsProductName()
        {
            var orderItem = new OrderItem { Quantity = 2, Product = new Product { ProductName = "Pen" } };

            OrderItemResponseDTO result = _mapper.Map<OrderItemResponseDTO>(orderItem);

            Assert.Equal(new OrderItemResponseDTO("Pen", 2), result);
        }

        [Fact]
        public void Map_UserToUserResponseDTO_CopiesPublicFields()
        {
            var user = new User { Id = 7, FirstName = "Dana", LastName = "Levi", Email = "dana@example.com", Password = "Str0ng!Pass" };

            UserResponseDTO result = _mapper.Map<UserResponseDTO>(user);

            Assert.Equal(new UserResponseDTO(7, "Dana", "Levi", "dana@example.com"), result);
        }

        [Fact]
        public void Map_UserRequestDTOToUser_CopiesAllFields()
        {
            var request = new UserRequestDTO("Dana", "Levi", "dana@example.com", "Str0ng!Pass");

            User result = _mapper.Map<User>(request);

            Assert.Equal(("Dana", "Levi", "dana@example.com", "Str0ng!Pass"), (result.FirstName, result.LastName, result.Email, result.Password));
        }

        [Fact]
        public void Map_LoginUserRequestDTOToLoginUser_CopiesCredentials()
        {
            var request = new LoginUserRequestDTO("dana@example.com", "Str0ng!Pass");

            LoginUser result = _mapper.Map<LoginUser>(request);

            Assert.Equal(("dana@example.com", "Str0ng!Pass"), (result.Email, result.Password));
        }

        [Fact]
        public void Map_OrderRequestDTOToOrder_MapsItems()
        {
            var request = new OrderRequestDTO(1, new DateTime(2026, 12, 1), 50, [new OrderItemRequestDTO(3, 2), new OrderItemRequestDTO(4, 1)]);

            Order result = _mapper.Map<Order>(request);

            Assert.Equal(1, result.UserId);
            Assert.Equal([(3, 2), (4, 1)], result.OrderItems.Select(item => (item.ProductId, item.Quantity)));
        }

        [Fact]
        public void Map_OrderToOrderResponseDTO_MapsItemsWithProductNames()
        {
            var order = new Order
            {
                Id = 5,
                UserId = 1,
                Date = new DateTime(2026, 12, 1),
                TotalSum = 50,
                OrderItems = [new OrderItem { Quantity = 2, Product = new Product { ProductName = "Pen" } }]
            };

            OrderResponseDTO result = _mapper.Map<OrderResponseDTO>(order);

            Assert.Equal(5, result.Id);
            Assert.Equal([new OrderItemResponseDTO("Pen", 2)], result.OrderItems);
        }
    }
}
