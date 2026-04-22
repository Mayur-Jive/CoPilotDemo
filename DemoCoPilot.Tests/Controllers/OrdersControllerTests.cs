using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using DemoCoPilot.Controllers;
using DemoCoPilot.Application.Interfaces;
using DemoCoPilot.Application.DTOs;
using DemoCoPilot.Domain.Entities;

namespace DemoCoPilot.Tests.Controllers
{
    public class OrdersControllerTests
    {
        private readonly Mock<IOrderService> _orderServiceMock;
        private readonly OrdersController _controller;

        public OrdersControllerTests()
        {
            _orderServiceMock = new Mock<IOrderService>();
            _controller = new OrdersController(_orderServiceMock.Object);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenRequestIsNull()
        {
            // Act
            var result = await _controller.Create(null);

            // Assert
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid order data.", badRequest.Value);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenCustomerIdIsEmpty()
        {
            var request = new CreateOrderRequest { CustomerId = Guid.Empty, TotalAmount = 100 };
            var result = await _controller.Create(request);
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid order data.", badRequest.Value);
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenTotalAmountIsZeroOrNegative()
        {
            var request = new CreateOrderRequest { CustomerId = Guid.NewGuid(), TotalAmount = 0 };
            var result = await _controller.Create(request);
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid order data.", badRequest.Value);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenValidRequest()
        {
            var request = new CreateOrderRequest { CustomerId = Guid.NewGuid(), TotalAmount = 100 };
            var order = new Order { Id = Guid.NewGuid(), CustomerId = request.CustomerId, TotalAmount = request.TotalAmount };
            _orderServiceMock.Setup(s => s.CreateAsync(request)).ReturnsAsync(order);

            var result = await _controller.Create(request);
            var createdAt = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(_controller.GetById), createdAt.ActionName);
            Assert.Equal(order, createdAt.Value);
        }

        [Fact]
        public async Task GetById_ReturnsBadRequest_WhenIdIsEmpty()
        {
            var result = await _controller.GetById(Guid.Empty);
            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid order ID.", badRequest.Value);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenOrderDoesNotExist()
        {
            var id = Guid.NewGuid();
            _orderServiceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync((Order)null);
            var result = await _controller.GetById(id);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenOrderExists()
        {
            var id = Guid.NewGuid();
            var order = new Order { Id = id, CustomerId = Guid.NewGuid(), TotalAmount = 50 };
            _orderServiceMock.Setup(s => s.GetByIdAsync(id)).ReturnsAsync(order);
            var result = await _controller.GetById(id);
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(order, okResult.Value);
        }
    }
}
