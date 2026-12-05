using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class OrderRepository:IOrderRepository
    {
        StoreDBContext _context;
        public OrderRepository(StoreDBContext context)
        {
            _context = context;
        }
        public async Task<Order> AddOrder(Order order)
        {
            await _context.AddAsync(order);
            await _context.SaveChangesAsync();
            return await GetOrder(order.Id);
        }
        public async Task<Order> GetOrder(int id)
        {
            return await _context.Orders.Include(o=>o.OrderItems).ThenInclude(oi=>oi.Product).FirstOrDefaultAsync(o=>o.Id==id);
        }
    }
}