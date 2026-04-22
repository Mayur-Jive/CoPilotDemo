using DemoCoPilot.Application.DTOs;
using DemoCoPilot.Domain.Entities;

namespace DemoCoPilot.Application.Interfaces
{
    // Application service contract as an interface by the name IOrderService
    // with to async methods: CreateAsync and GetByIdAsync
    // Orchestrates use cases - no infrastructure code
    public interface IOrderService
    {
        Task<Order> CreateAsync(CreateOrderRequest request);
        Task<Order?> GetByIdAsync(Guid id);
    }



}
