using System;
using System.Collections.Generic;
using System.Text;

namespace DemoCoPilot.Domain.Entities
{
    // Write a class name Order with properties Id(Guid), CustomerId(Guid), CreatedAt(DateTime), and TotalAmount(Decimal)
        public class Order { 
            public Guid Id { get; set; }
            public Guid CustomerId { get; set; }
            public DateTime CreatedAt { get; set; }
            public decimal TotalAmount { get; set; }

        // Add default constructor for class Order
            public Order() { }

        // Add another parameterized constructor for initilising customer Id and totalAmount. Initialise Id with new Guid and CreatedAt with current date and time.

        public Order(Guid customerId, decimal totalAmount) {
                Id = Guid.NewGuid();
                CustomerId = customerId;
                CreatedAt = DateTime.Now;
                TotalAmount = totalAmount;
        }
    }
}
