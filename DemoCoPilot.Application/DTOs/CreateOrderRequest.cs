using System;
using System.Collections.Generic;
using System.Text;

namespace DemoCoPilot.Application.DTOs
{
    // DTO for creating an order using record type
    // Pure data carrier - no validation logic
        public record CreateOrderRequest(Guid CustomerId, decimal TotalAmount);

    
}
