using DemoCoPilot.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoCoPilot.Infrastructure.Repositories
{
    // Repository implementation as a class that implements the IOrderRepository interface
    // Handles persistence only
    // no buisness logic
    public class OrderRepository : IOrderRepository
    {
        // In a real implementation, this would interact with a database context
        // For demonstration, we'll use an in-memory list to store orders
        private readonly List<Order> _orders = new List<Order>();
        public async Task AddAsync(Order order)
        {
            // Simulate async database operation
            await Task.Run(() => _orders.Add(order));
        }
        public async Task<Order?> GetByIdAsync(Guid id)
        {
            // Simulate async database operation
            return await Task.Run(() => _orders.Find(o => o.Id == id));
        }
    }

}
