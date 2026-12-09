using Entities;

namespace Repositories.Tests
{
    public static class TestData
    {
        public static User NewUser(string email = "dana@example.com", string password = "Str0ng!Pass")
        {
            return new User { FirstName = "Dana", LastName = "Levi", Email = email, Password = password };
        }

        public static Category NewCategory(string categoryName = "Books")
        {
            return new Category { CategoryName = categoryName };
        }

        public static Product NewProduct(int categoryId, string productName = "Notebook", decimal price = 10, string description = "A lined notebook")
        {
            return new Product
            {
                CategoryId = categoryId,
                ProductName = productName,
                Price = price,
                Description = description,
                ImageName = "notebook.png"
            };
        }

        public static Order NewOrder(int userId, params OrderItem[] items)
        {
            return new Order
            {
                UserId = userId,
                Date = new DateTime(2026, 12, 1),
                TotalSum = 50,
                OrderItems = items.ToList()
            };
        }

        public static OrderItem NewOrderItem(int productId, int quantity = 1)
        {
            return new OrderItem { ProductId = productId, Quantity = quantity };
        }
    }
}
