/*
 * Copyright © ABB Inc. 2016 -2018
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Domain.Repositories;

namespace ModernApiProject.Application.Services
{
    public class StandaloneService : IStandaloneService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IVideoRepository _videoRepository;
        private readonly ICardRepository _cardRepository;
        private readonly IRentRepository _rentRepository;

        public StandaloneService(ICustomerRepository customerRepository, IEmployeeRepository employeeRepository, IBookRepository bookRepository, IVideoRepository videoRepository, ICardRepository cardRepository, IRentRepository rentRepository)
        {
            _customerRepository = customerRepository;
            _employeeRepository = employeeRepository;
            _bookRepository = bookRepository;
            _videoRepository = videoRepository;
            _cardRepository = cardRepository;
            _rentRepository = rentRepository;
        }

        public async Task<bool> LoginCustomerAsync(string userName, string password)
        {
            var customer = await _customerRepository.GetAllAsync();
            var user = customer.FirstOrDefault(c => c.UserName == userName);
            if (user == null || user.Password != password)
            {
                throw new ArgumentException("Incorrect username or password.");
            }
            return true;
        }

        public async Task<bool> LoginEmployeeAsync(string userName, string password)
        {
            var employees = await _employeeRepository.GetAllAsync();
            var user = employees.FirstOrDefault(e => e.UserName == userName);
            if (user == null || user.Password != password)
            {
                throw new ArgumentException("Incorrect username or password.");
            }
            return true;
        }

        public async Task<ItemDto> ViewItemAsync(string itemId)
        {
            var book = await _bookRepository.GetByIdAsync(itemId);
            if (book != null)
            {
                return new ItemDto
                {
                    ItemType = "Book",
                    ISBN = book.ISBN,
                    State = book.State,
                    Availability = book.Avalability,
                    DebyCost = book.DebyCost,
                    LostCost = book.LostCost,
                    Address = book.Address
                };
            }

            var video = await _videoRepository.GetByIdAsync(itemId);
            if (video != null)
            {
                return new ItemDto
                {
                    ItemType = "Video",
                    Title = video.Title,
                    Year = video.Year,
                    State = video.State,
                    Availability = video.Avalability,
                    DebyCost = video.DebyCost,
                    LostCost = video.LostCost,
                    Address = video.Address
                };
            }

            throw new ArgumentException("No book or video found with ID: " + itemId);
        }

        public async Task<CustomerAccountDto> GetCustomerAccountAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new ArgumentException("Customer with ID " + customerId + " not found.");
            }

            var card = await _cardRepository.GetByIdAsync(customer.CardNumber);
            var rents = await _rentRepository.GetAllAsync();
            var rentedItems = rents.Where(r => r.CardID == card.CardID).Select(r => new RentedItemDto
            {
                ItemType = r.BookID != null ? "Book" : "Video",
                TitleOrISBN = r.BookID ?? r.VideoID,
                ReturnDate = r.ReturnDate
            }).ToList();

            return new CustomerAccountDto
            {
                CustomerId = customer.CustomerID,
                CardNumber = card.CardID,
                Fines = card.Fines,
                RentedItems = rentedItems
            };
        }

        public async Task RentItemAsync(int cardId, string itemId, DateTime returnDate)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);
            if (card == null || card.Status != "A")
            {
                throw new ArgumentException("The user card " + cardId + " is blocked and cannot rent items.");
            }

            var book = await _bookRepository.GetByIdAsync(itemId);
            if (book != null && book.Avalability == "A")
            {
                book.Avalability = "O";
                await _bookRepository.UpdateAsync(book);
                await _rentRepository.AddAsync(new Rent { CardID = cardId, BookID = itemId, AppropriationDate = DateTime.Now, ReturnDate = returnDate });
                return;
            }

            var video = await _videoRepository.GetByIdAsync(itemId);
            if (video != null && video.Avalability == "A")
            {
                video.Avalability = "O";
                await _videoRepository.UpdateAsync(video);
                await _rentRepository.AddAsync(new Rent { CardID = cardId, VideoID = itemId, AppropriationDate = DateTime.Now, ReturnDate = returnDate });
                return;
            }

            throw new ArgumentException("Item " + itemId + " is not available for rent or does not exist.");
        }

        public async Task PayFinesAsync(int cardId, decimal amount)
        {
            var card = await _cardRepository.GetByIdAsync(cardId);
            if (card == null)
            {
                throw new ArgumentException("Card with ID " + cardId + " not found.");
            }

            if (card.Fines <= 0)
            {
                throw new ArgumentException("This card has no outstanding fines.");
            }

            if (card.Fines <= amount)
            {
                card.Status = "A";
                card.Fines = 0;
            }
            else
            {
                card.Fines -= amount;
            }

            await _cardRepository.UpdateAsync(card);
        }

        public async Task UpdateCustomerInfoAsync(int customerId, int phoneNumber, string address, string newPassword)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
            {
                throw new ArgumentException("Customer " + customerId + " not found.");
            }

            customer.Phone = phoneNumber;
            customer.CustomerAddress = address;
            customer.Password = newPassword;

            await _customerRepository.UpdateAsync(customer);
        }

        public async Task AddCustomerAsync(CustomerDto customerDto)
        {
            var existingCustomer = await _customerRepository.GetByIdAsync(customerDto.CustomerID);
            if (existingCustomer != null)
            {
                throw new ArgumentException("Error: Customer ID, Username, or Card Number already exists.");
            }

            var card = new Card { CardID = customerDto.CardNumber, Status = "A", Fines = 0 };
            await _cardRepository.AddAsync(card);

            var customer = new Customer
            {
                CustomerID = customerDto.CustomerID,
                Name = customerDto.Name,
                CustomerAddress = customerDto.CustomerAddress,
                Phone = customerDto.Phone,
                Password = customerDto.Password,
                UserName = customerDto.UserName,
                DateSignUp = DateTime.Now,
                CardNumber = customerDto.CardNumber
            };

            await _customerRepository.AddAsync(customer);
        }

        public async Task<IEnumerable<MediaDto>> GetAllMediaAsync(string mediaType)
        {
            if (mediaType.ToLower() == "books")
            {
                var books = await _bookRepository.GetAllAsync();
                return books.Select(b => new MediaDto
                {
                    ISBN = b.ISBN,
                    ID = b.BookID,
                    State = b.State,
                    Availability = b.Avalability,
                    DebyCost = b.DebyCost,
                    LostCost = b.LostCost,
                    Location = b.Address
                }).ToList();
            }
            else if (mediaType.ToLower() == "videos")
            {
                var videos = await _videoRepository.GetAllAsync();
                return videos.Select(v => new MediaDto
                {
                    Title = v.Title,
                    Year = v.Year,
                    ID = v.VideoID,
                    State = v.State,
                    Availability = v.Avalability,
                    DebyCost = v.DebyCost,
                    LostCost = v.LostCost,
                    Location = v.Address
                }).ToList();
            }
            else
            {
                throw new ArgumentException("Type incorrect, you must choose between 'books' or 'videos'.");
            }
        }

        public async Task HandleReturnsAsync(string itemId)
        {
            var rents = await _rentRepository.GetAllAsync();
            var rent = rents.FirstOrDefault(r => r.BookID == itemId || r.VideoID == itemId);
            if (rent == null)
            {
                throw new ArgumentException("Item " + itemId + " is not currently rented or does not exist.");
            }

            await _rentRepository.DeleteAsync(rent.RentID);

            if (rent.BookID != null)
            {
                var book = await _bookRepository.GetByIdAsync(itemId);
                book.Avalability = "A";
                await _bookRepository.UpdateAsync(book);
            }
            else
            {
                var video = await _videoRepository.GetByIdAsync(itemId);
                video.Avalability = "A";
                await _videoRepository.UpdateAsync(video);
            }
        }

        public async Task AddBookAsync(BookDto bookDto)
        {
            var book = new Book
            {
                ISBN = bookDto.ISBN,
                BookID = bookDto.BookID,
                State = bookDto.State,
                Avalability = "A",
                DebyCost = bookDto.DebyCost,
                LostCost = bookDto.LostCost,
                Address = bookDto.Address
            };

            await _bookRepository.AddAsync(book);
        }

        public async Task RemoveItemAsync(string itemId)
        {
            var book = await _bookRepository.GetByIdAsync(itemId);
            if (book != null)
            {
                await _bookRepository.DeleteAsync(itemId);
                return;
            }

            var video = await _videoRepository.GetByIdAsync(itemId);
            if (video != null)
            {
                await _videoRepository.DeleteAsync(itemId);
                return;
            }

            throw new ArgumentException("Item " + itemId + " does not exist.");
        }
    }
}