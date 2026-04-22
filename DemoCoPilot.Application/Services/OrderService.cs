using System;
using System.Collections.Generic;
using DemoCoPilot.Application.DTOs;
using DemoCoPilot.Application.Interfaces;
using DemoCoPilot.Domain.Entities;
using DemoCoPilot.Infrastructure.Repositories;

namespace DemoCoPilot.Application.Services
{
    // Application service as a class for handling order-related operations
    // Responsibilities: 
    // - Orchestrate order creation
    // - call domain logic
    // - persist via repositories
    // non goals:
    // - no http concerns
    // - no infrastructure concerns

    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
        }

        public async Task<Order> CreateAsync(CreateOrderRequest request)
        {
            // Orchestrate order creation
            // Call domain logic (could be methods on Order entity or domain services)
            var order = new Order(request.CustomerId, request.TotalAmount);// Example domain logic
    
            // Persist via repository
            await _orderRepository.AddAsync(order);

            return order;
        }

        public async Task<Order?> GetByIdAsync(Guid orderId)
        {
            return await _orderRepository.GetByIdAsync(orderId);
        }

    }
}
