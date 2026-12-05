using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderRequestDTO(int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemRequestDTO> OrderItems);
    public record OrderResponseDTO(int Id, int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemResponseDTO> OrderItems);

}
