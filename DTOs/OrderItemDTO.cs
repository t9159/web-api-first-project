using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemResponseDTO(string ProductName, int Quantity);  
    public record OrderItemRequestDTO(int ProductId, int Quantity);
}
