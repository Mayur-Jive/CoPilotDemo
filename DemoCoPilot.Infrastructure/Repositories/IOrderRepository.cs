using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using DemoCoPilot.Domain.Entities;

namespace DemoCoPilot.Infrastructure.Repositories
{
    // Add the repository contract as an interface 
    // with async methods AddAsync and GetByIdAsync
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order> GetByIdAsync(Guid id);
    }
}
