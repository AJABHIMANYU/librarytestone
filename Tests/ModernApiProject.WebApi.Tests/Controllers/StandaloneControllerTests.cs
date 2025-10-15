using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using ModernApiProject.WebApi.Controllers;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Application.DTOs;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace ModernApiProject.WebApi.Tests.Controllers
{
    public class StandaloneControllerTests
    {
        private readonly Mock<IStandaloneService> _mockService;
        private readonly StandaloneController _controller;

        public StandaloneControllerTests()
        {
            _mockService = new Mock<IStandaloneService>();
            _controller = new StandaloneController(_mockService.Object);
        }

        [Fact]
        public async Task LoginCustomerAsync_ValidCredentials_ReturnsOk()
        {
            // Arrange
            var loginDto = new LoginDto { UserName = "validUser", Password = "validPass" };
            _mockService.Setup(s => s.LoginCustomerAsync(loginDto.UserName, loginDto.Password)).ReturnsAsync(true);

            // Act
            var result = await _controller.LoginCustomerAsync(loginDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Login successful.", okResult.Value);
            _mockService.Verify(s => s.LoginCustomerAsync(loginDto.UserName, loginDto.Password), Times.Once);
        }

        [Fact]
        public async Task LoginCustomerAsync_InvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var loginDto = new LoginDto { UserName = "invalidUser", Password = "invalidPass" };
            _mockService.Setup(s => s.LoginCustomerAsync(loginDto.UserName, loginDto.Password)).ReturnsAsync(false);

            // Act
            var result = await _controller.LoginCustomerAsync(loginDto);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Incorrect username or password.", unauthorizedResult.Value);
            _mockService.Verify(s => s.LoginCustomerAsync(loginDto.UserName, loginDto.Password), Times.Once);
        }

        [Fact]
        public async Task LoginCustomerAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.LoginCustomerAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid login data.", badRequestResult.Value);
        }

        [Fact]
        public async Task ViewItemAsync_ExistingItem_ReturnsOk()
        {
            // Arrange
            var itemId = "item123";
            var item = new { Id = itemId, Name = "Sample Item" };
            _mockService.Setup(s => s.ViewItemAsync(itemId)).ReturnsAsync(item);

            // Act
            var result = await _controller.ViewItemAsync(itemId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(item, okResult.Value);
            _mockService.Verify(s => s.ViewItemAsync(itemId), Times.Once);
        }

        [Fact]
        public async Task ViewItemAsync_NonExistingItem_ReturnsNotFound()
        {
            // Arrange
            var itemId = "nonExistingItem";
            _mockService.Setup(s => s.ViewItemAsync(itemId)).ReturnsAsync((object)null);

            // Act
            var result = await _controller.ViewItemAsync(itemId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Item not found.", notFoundResult.Value);
            _mockService.Verify(s => s.ViewItemAsync(itemId), Times.Once);
        }

        [Fact]
        public async Task GetCustomerAccountAsync_ExistingCustomer_ReturnsOk()
        {
            // Arrange
            var customerId = 1;
            var account = new { CustomerId = customerId, Balance = 100.0 };
            _mockService.Setup(s => s.GetCustomerAccountAsync(customerId)).ReturnsAsync(account);

            // Act
            var result = await _controller.GetCustomerAccountAsync(customerId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(account, okResult.Value);
            _mockService.Verify(s => s.GetCustomerAccountAsync(customerId), Times.Once);
        }

        [Fact]
        public async Task GetCustomerAccountAsync_NonExistingCustomer_ReturnsNotFound()
        {
            // Arrange
            var customerId = 999;
            _mockService.Setup(s => s.GetCustomerAccountAsync(customerId)).ReturnsAsync((object)null);

            // Act
            var result = await _controller.GetCustomerAccountAsync(customerId);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Customer not found.", notFoundResult.Value);
            _mockService.Verify(s => s.GetCustomerAccountAsync(customerId), Times.Once);
        }

        [Fact]
        public async Task RentItemAsync_ValidData_ReturnsOk()
        {
            // Arrange
            var rentItemDto = new RentItemDto { CardId = 1, ItemId = "item123", ReturnDate = System.DateTime.Now.AddDays(7) };

            // Act
            var result = await _controller.RentItemAsync(rentItemDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Item rented successfully.", okResult.Value);
            _mockService.Verify(s => s.RentItemAsync(rentItemDto.CardId, rentItemDto.ItemId, rentItemDto.ReturnDate), Times.Once);
        }

        [Fact]
        public async Task RentItemAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.RentItemAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid rent data.", badRequestResult.Value);
        }

        [Fact]
        public async Task PayFinesAsync_ValidData_ReturnsOk()
        {
            // Arrange
            var payFinesDto = new PayFinesDto { CardId = 1, Amount = 50.0 };

            // Act
            var result = await _controller.PayFinesAsync(payFinesDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Fines paid successfully.", okResult.Value);
            _mockService.Verify(s => s.PayFinesAsync(payFinesDto.CardId, payFinesDto.Amount), Times.Once);
        }

        [Fact]
        public async Task PayFinesAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.PayFinesAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid payment data.", badRequestResult.Value);
        }

        [Fact]
        public async Task UpdateCustomerInfoAsync_ValidData_ReturnsOk()
        {
            // Arrange
            var updateCustomerDto = new UpdateCustomerDto { CustomerId = 1, PhoneNumber = "1234567890", Address = "123 Main St", NewPassword = "newPass" };

            // Act
            var result = await _controller.UpdateCustomerInfoAsync(updateCustomerDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Customer information updated successfully.", okResult.Value);
            _mockService.Verify(s => s.UpdateCustomerInfoAsync(updateCustomerDto.CustomerId, updateCustomerDto.PhoneNumber, updateCustomerDto.Address, updateCustomerDto.NewPassword), Times.Once);
        }

        [Fact]
        public async Task UpdateCustomerInfoAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.UpdateCustomerInfoAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid update data.", badRequestResult.Value);
        }

        [Fact]
        public async Task AddCustomerAsync_ValidData_ReturnsOk()
        {
            // Arrange
            var customerDto = new CustomerDto { CustomerId = 1, Name = "John Doe", Address = "123 Main St", Phone = "1234567890", Password = "password", UserName = "johndoe", CardNumber = 123 };

            // Act
            var result = await _controller.AddCustomerAsync(customerDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Customer added successfully.", okResult.Value);
            _mockService.Verify(s => s.AddCustomerAsync(customerDto), Times.Once);
        }

        [Fact]
        public async Task AddCustomerAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.AddCustomerAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid customer data.", badRequestResult.Value);
        }

        [Fact]
        public async Task GetAllMediaAsync_ValidMediaType_ReturnsOk()
        {
            // Arrange
            var mediaType = "books";
            var mediaList = new List<object> { new { Id = "book1", Title = "Book One" } };
            _mockService.Setup(s => s.GetAllMediaAsync(mediaType)).ReturnsAsync(mediaList);

            // Act
            var result = await _controller.GetAllMediaAsync(mediaType);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal(mediaList, okResult.Value);
            _mockService.Verify(s => s.GetAllMediaAsync(mediaType), Times.Once);
        }

        [Fact]
        public async Task HandleReturnsAsync_ValidData_ReturnsOk()
        {
            // Arrange
            var returnItemDto = new ReturnItemDto { ItemId = "item123" };

            // Act
            var result = await _controller.HandleReturnsAsync(returnItemDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Item returned successfully.", okResult.Value);
            _mockService.Verify(s => s.HandleReturnsAsync(returnItemDto.ItemId), Times.Once);
        }

        [Fact]
        public async Task HandleReturnsAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.HandleReturnsAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid return data.", badRequestResult.Value);
        }

        [Fact]
        public async Task AddBookAsync_ValidData_ReturnsOk()
        {
            // Arrange
            var bookDto = new BookDto { ISBN = "1234567890", BookID = "book123", State = "New", DebyCost = 10.0, LostCost = 50.0, Address = "Library A" };

            // Act
            var result = await _controller.AddBookAsync(bookDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Book added successfully.", okResult.Value);
            _mockService.Verify(s => s.AddBookAsync(bookDto), Times.Once);
        }

        [Fact]
        public async Task AddBookAsync_NullDto_ReturnsBadRequest()
        {
            // Act
            var result = await _controller.AddBookAsync(null);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Invalid book data.", badRequestResult.Value);
        }

        [Fact]
        public async Task RemoveItemAsync_ValidItemId_ReturnsOk()
        {
            // Arrange
            var itemId = "item123";

            // Act
            var result = await _controller.RemoveItemAsync(itemId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Item removed successfully.", okResult.Value);
            _mockService.Verify(s => s.RemoveItemAsync(itemId), Times.Once);
        }
    }
}
