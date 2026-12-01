using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    //Is ProductName an int? The product name is text: change its type to string, as the mapping fills it with the name
    public record OrderItemResponseDTO(int ProductName, int Quantity);  
    public record OrderItemRequestDTO(int ProductId, int Quantity);
    public record OrderItemDTO(int ProductId, int Quantity);
}
