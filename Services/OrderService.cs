using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.Extensions.Logging;
using NLog;
using Repositories;
namespace Services
{
    public class OrderService:IOrderService
    {
        IOrderRepository _orderRepository;
        IProductsRepository _ProductRepository;
        ILogger<OrderService> _logger;
        
        public OrderService(IOrderRepository orderRepository, IProductsRepository ProductRepository, ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _ProductRepository = ProductRepository;
            _logger = logger;
        }
        public async Task<Order> AddOrder(Order order)
        {
            try
            {
                decimal totalSum = 0;
                foreach (var product in order.OrderItems)
                {
                    var p = await _ProductRepository.GetProduct(product.ProductId);
                    if (p == null)
                        throw new Exception("Trying to create order, with not existing product");
                    totalSum += p.Price* product.Quantity;
                }
                if (totalSum != order.TotalSum)
                    _logger.LogError("Trying to create order with wrong total sum");
                order.TotalSum = totalSum;
                return await _orderRepository.AddOrder(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                throw(ex);
            }
        }
        public async Task<Order> GetOrder(int id) 
        {
            return await _orderRepository.GetOrder(id);
        }
    }
}
