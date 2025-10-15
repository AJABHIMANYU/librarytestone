using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using Xunit;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Application.Services;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Tests.Services
{
    public class StandaloneServiceTests
    {
        private readonly Mock<ICustomerRepository> _mockCustomerRepository;
        private readonly Mock<IEmployeeRepository> _mockEmployeeRepository;
        private readonly Mock<IBookRepository> _mockBookRepository;
        private readonly Mock<IVideoRepository> _mockVideoRepository;
        private readonly Mock<ICardRepository> _mockCardRepository;
        private readonly Mock<IRentRepository> _mockRentRepository;
        private readonly StandaloneService _standaloneService;

        public StandaloneServiceTests()
        {
            _mockCustomerRepository = new Mock<ICustomerRepository>();
            _mockEmployeeRepository = new Mock<IEmployeeRepository>();
            _mockBookRepository = new Mock<IBookRepository>();
            _mockVideoRepository = new Mock<IVideoRepository>();
            _mockCardRepository = new Mock<ICardRepository>();
            _mockRentRepository = new Mock<IRentRepository>();

            _standaloneService = new StandaloneService(
                _mockCustomerRepository.Object,
                _mockEmployeeRepository.Object,
                _mockBookRepository.Object,
                _mockVideoRepository.Object,
                _mockCardRepository.Object,
                _mockRentRepository.Object
            );
        }

        [Fact]
        public async Task LoginCustomerAsync_ShouldReturnTrue_WhenCredentialsAreCorrect()
        {
            // Arrange
            var userName = "testUser";
            var password = "testPass";
            var customers = new List<Customer> { new Customer { UserName = userName, Password = password } };
            _mockCustomerRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(customers);

            // Act
            var result = await _standaloneService.LoginCustomerAsync(userName, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task LoginCustomerAsync_ShouldThrowArgumentException_WhenUserNotFound()
        {
            // Arrange
            var userName = "nonExistentUser";
            var password = "testPass";
            _mockCustomerRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Customer>());

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.LoginCustomerAsync(userName, password));
        }

        [Fact]
        public async Task LoginEmployeeAsync_ShouldReturnTrue_WhenCredentialsAreCorrect()
        {
            // Arrange
            var userName = "testEmployee";
            var password = "testPass";
            var employees = new List<Employee> { new Employee { UserName = userName, Password = password } };
            _mockEmployeeRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(employees);

            // Act
            var result = await _standaloneService.LoginEmployeeAsync(userName, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task LoginEmployeeAsync_ShouldThrowArgumentException_WhenUserNotFound()
        {
            // Arrange
            var userName = "nonExistentEmployee";
            var password = "testPass";
            _mockEmployeeRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Employee>());

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.LoginEmployeeAsync(userName, password));
        }

        [Fact]
        public async Task ViewItemAsync_ShouldReturnBookDto_WhenBookExists()
        {
            // Arrange
            var itemId = "book123";
            var book = new Book { BookID = itemId, ISBN = "1234567890", State = "New", Avalability = "A", DebyCost = 10, LostCost = 50, Address = "Shelf A" };
            _mockBookRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(book);

            // Act
            var result = await _standaloneService.ViewItemAsync(itemId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Book", result.ItemType);
            Assert.Equal(book.ISBN, result.ISBN);
        }

        [Fact]
        public async Task ViewItemAsync_ShouldReturnVideoDto_WhenVideoExists()
        {
            // Arrange
            var itemId = "video123";
            var video = new Video { VideoID = itemId, Title = "Test Video", Year = 2020, State = "New", Avalability = "A", DebyCost = 5, LostCost = 25, Address = "Shelf B" };
            _mockVideoRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(video);

            // Act
            var result = await _standaloneService.ViewItemAsync(itemId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Video", result.ItemType);
            Assert.Equal(video.Title, result.Title);
        }

        [Fact]
        public async Task ViewItemAsync_ShouldThrowArgumentException_WhenItemDoesNotExist()
        {
            // Arrange
            var itemId = "nonExistentItem";
            _mockBookRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync((Book)null);
            _mockVideoRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync((Video)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.ViewItemAsync(itemId));
        }

        [Fact]
        public async Task GetCustomerAccountAsync_ShouldReturnCustomerAccountDto_WhenCustomerExists()
        {
            // Arrange
            var customerId = 1;
            var customer = new Customer { CustomerID = customerId, CardNumber = 123 };
            var card = new Card { CardID = 123, Fines = 10 };
            var rents = new List<Rent> { new Rent { CardID = 123, BookID = "book123", ReturnDate = DateTime.Now.AddDays(7) } };

            _mockCustomerRepository.Setup(repo => repo.GetByIdAsync(customerId)).ReturnsAsync(customer);
            _mockCardRepository.Setup(repo => repo.GetByIdAsync(customer.CardNumber)).ReturnsAsync(card);
            _mockRentRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(rents);

            // Act
            var result = await _standaloneService.GetCustomerAccountAsync(customerId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(customerId, result.CustomerId);
            Assert.Equal(card.CardID, result.CardNumber);
            Assert.Equal(card.Fines, result.Fines);
            Assert.Single(result.RentedItems);
        }

        [Fact]
        public async Task GetCustomerAccountAsync_ShouldThrowArgumentException_WhenCustomerDoesNotExist()
        {
            // Arrange
            var customerId = 1;
            _mockCustomerRepository.Setup(repo => repo.GetByIdAsync(customerId)).ReturnsAsync((Customer)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.GetCustomerAccountAsync(customerId));
        }

        [Fact]
        public async Task RentItemAsync_ShouldRentBook_WhenBookIsAvailable()
        {
            // Arrange
            var cardId = 123;
            var itemId = "book123";
            var returnDate = DateTime.Now.AddDays(7);
            var card = new Card { CardID = cardId, Status = "A" };
            var book = new Book { BookID = itemId, Avalability = "A" };

            _mockCardRepository.Setup(repo => repo.GetByIdAsync(cardId)).ReturnsAsync(card);
            _mockBookRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(book);

            // Act
            await _standaloneService.RentItemAsync(cardId, itemId, returnDate);

            // Assert
            _mockBookRepository.Verify(repo => repo.UpdateAsync(It.Is<Book>(b => b.Avalability == "O")), Times.Once);
            _mockRentRepository.Verify(repo => repo.AddAsync(It.Is<Rent>(r => r.CardID == cardId && r.BookID == itemId)), Times.Once);
        }

        [Fact]
        public async Task RentItemAsync_ShouldThrowArgumentException_WhenCardIsBlocked()
        {
            // Arrange
            var cardId = 123;
            var itemId = "book123";
            var returnDate = DateTime.Now.AddDays(7);
            var card = new Card { CardID = cardId, Status = "B" };

            _mockCardRepository.Setup(repo => repo.GetByIdAsync(cardId)).ReturnsAsync(card);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.RentItemAsync(cardId, itemId, returnDate));
        }

        [Fact]
        public async Task PayFinesAsync_ShouldUpdateCardStatus_WhenFinesArePaidInFull()
        {
            // Arrange
            var cardId = 123;
            var amount = 10m;
            var card = new Card { CardID = cardId, Fines = 10, Status = "B" };

            _mockCardRepository.Setup(repo => repo.GetByIdAsync(cardId)).ReturnsAsync(card);

            // Act
            await _standaloneService.PayFinesAsync(cardId, amount);

            // Assert
            _mockCardRepository.Verify(repo => repo.UpdateAsync(It.Is<Card>(c => c.Status == "A" && c.Fines == 0)), Times.Once);
        }

        [Fact]
        public async Task PayFinesAsync_ShouldThrowArgumentException_WhenCardHasNoFines()
        {
            // Arrange
            var cardId = 123;
            var amount = 10m;
            var card = new Card { CardID = cardId, Fines = 0 };

            _mockCardRepository.Setup(repo => repo.GetByIdAsync(cardId)).ReturnsAsync(card);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.PayFinesAsync(cardId, amount));
        }

        [Fact]
        public async Task UpdateCustomerInfoAsync_ShouldUpdateCustomerDetails_WhenCustomerExists()
        {
            // Arrange
            var customerId = 1;
            var phoneNumber = 1234567890;
            var address = "New Address";
            var newPassword = "newPassword";
            var customer = new Customer { CustomerID = customerId };

            _mockCustomerRepository.Setup(repo => repo.GetByIdAsync(customerId)).ReturnsAsync(customer);

            // Act
            await _standaloneService.UpdateCustomerInfoAsync(customerId, phoneNumber, address, newPassword);

            // Assert
            _mockCustomerRepository.Verify(repo => repo.UpdateAsync(It.Is<Customer>(c => c.Phone == phoneNumber && c.CustomerAddress == address && c.Password == newPassword)), Times.Once);
        }

        [Fact]
        public async Task UpdateCustomerInfoAsync_ShouldThrowArgumentException_WhenCustomerDoesNotExist()
        {
            // Arrange
            var customerId = 1;
            var phoneNumber = 1234567890;
            var address = "New Address";
            var newPassword = "newPassword";

            _mockCustomerRepository.Setup(repo => repo.GetByIdAsync(customerId)).ReturnsAsync((Customer)null);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.UpdateCustomerInfoAsync(customerId, phoneNumber, address, newPassword));
        }

        [Fact]
        public async Task AddCustomerAsync_ShouldAddCustomerAndCard_WhenCustomerDoesNotExist()
        {
            // Arrange
            var customerDto = new CustomerDto { CustomerID = 1, Name = "Test Customer", CustomerAddress = "Address", Phone = 1234567890, Password = "password", UserName = "username", CardNumber = 123 };

            _mockCustomerRepository.Setup(repo => repo.GetByIdAsync(customerDto.CustomerID)).ReturnsAsync((Customer)null);

            // Act
            await _standaloneService.AddCustomerAsync(customerDto);

            // Assert
            _mockCardRepository.Verify(repo => repo.AddAsync(It.Is<Card>(c => c.CardID == customerDto.CardNumber && c.Status == "A" && c.Fines == 0)), Times.Once);
            _mockCustomerRepository.Verify(repo => repo.AddAsync(It.Is<Customer>(c => c.CustomerID == customerDto.CustomerID && c.UserName == customerDto.UserName)), Times.Once);
        }

        [Fact]
        public async Task AddCustomerAsync_ShouldThrowArgumentException_WhenCustomerAlreadyExists()
        {
            // Arrange
            var customerDto = new CustomerDto { CustomerID = 1, Name = "Test Customer", CustomerAddress = "Address", Phone = 1234567890, Password = "password", UserName = "username", CardNumber = 123 };
            var existingCustomer = new Customer { CustomerID = 1 };

            _mockCustomerRepository.Setup(repo => repo.GetByIdAsync(customerDto.CustomerID)).ReturnsAsync(existingCustomer);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.AddCustomerAsync(customerDto));
        }

        [Fact]
        public async Task GetAllMediaAsync_ShouldReturnBooks_WhenMediaTypeIsBooks()
        {
            // Arrange
            var mediaType = "books";
            var books = new List<Book> { new Book { ISBN = "1234567890", BookID = "book123", State = "New", Avalability = "A", DebyCost = 10, LostCost = 50, Address = "Shelf A" } };

            _mockBookRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(books);

            // Act
            var result = await _standaloneService.GetAllMediaAsync(mediaType);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("1234567890", result.First().ISBN);
        }

        [Fact]
        public async Task GetAllMediaAsync_ShouldReturnVideos_WhenMediaTypeIsVideos()
        {
            // Arrange
            var mediaType = "videos";
            var videos = new List<Video> { new Video { Title = "Test Video", Year = 2020, VideoID = "video123", State = "New", Avalability = "A", DebyCost = 5, LostCost = 25, Address = "Shelf B" } };

            _mockVideoRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(videos);

            // Act
            var result = await _standaloneService.GetAllMediaAsync(mediaType);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("Test Video", result.First().Title);
        }

        [Fact]
        public async Task GetAllMediaAsync_ShouldThrowArgumentException_WhenMediaTypeIsInvalid()
        {
            // Arrange
            var mediaType = "invalidType";

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.GetAllMediaAsync(mediaType));
        }

        [Fact]
        public async Task HandleReturnsAsync_ShouldUpdateAvailability_WhenItemIsReturned()
        {
            // Arrange
            var itemId = "book123";
            var rent = new Rent { RentID = 1, BookID = itemId };
            var book = new Book { BookID = itemId, Avalability = "O" };

            _mockRentRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Rent> { rent });
            _mockBookRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(book);

            // Act
            await _standaloneService.HandleReturnsAsync(itemId);

            // Assert
            _mockRentRepository.Verify(repo => repo.DeleteAsync(rent.RentID), Times.Once);
            _mockBookRepository.Verify(repo => repo.UpdateAsync(It.Is<Book>(b => b.Avalability == "A")), Times.Once);
        }

        [Fact]
        public async Task HandleReturnsAsync_ShouldThrowArgumentException_WhenItemIsNotRented()
        {
            // Arrange
            var itemId = "nonExistentItem";
            _mockRentRepository.Setup(repo => repo.GetAllAsync()).ReturnsAsync(new List<Rent>());

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _standaloneService.HandleReturnsAsync(itemId));
        }

        [Fact]
        public async Task AddBookAsync_ShouldAddBook_WhenBookIsValid()
        {
            // Arrange
            var bookDto = new BookDto { ISBN = "1234567890", BookID = "book123", State = "New", DebyCost = 10, LostCost = 50, Address = "Shelf A" };

            // Act
            await _standaloneService.AddBookAsync(bookDto);

            // Assert
            _mockBookRepository.Verify(repo => repo.AddAsync(It.Is<Book>(b => b.ISBN == bookDto.ISBN && b.BookID == bookDto.BookID)), Times.Once);
        }

        [Fact]
        public async Task RemoveItemAsync_ShouldRemoveBook_WhenBookExists()
        {
            // Arrange
            var itemId = "book123";
            var book = new Book { BookID = itemId };

            _mockBookRepository.Setup(repo => repo.GetByIdAsync(itemId)).ReturnsAsync(book);

            // Act
            await _standaloneService.RemoveItemAsync(itemId);

            // Assert
            _mockBookRepository.Verify(repo => repo.DeleteAsync(itemId), Times.Once);
        }

        [Fact]
        public async Task RemoveItem