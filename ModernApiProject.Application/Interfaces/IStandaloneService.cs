/*
 * Copyright © ABB Inc. 2016 -2018
 */

using System.Threading.Tasks;
using ModernApiProject.Application.DTOs;

namespace ModernApiProject.Application.Interfaces
{
    public interface IStandaloneService
    {
        Task<bool> LoginCustomerAsync(string userName, string password);
        Task<bool> LoginEmployeeAsync(string userName, string password);
        Task<ItemDto> ViewItemAsync(string itemId);
        Task<CustomerAccountDto> GetCustomerAccountAsync(int customerId);
        Task RentItemAsync(int cardId, string itemId, DateTime returnDate);
        Task PayFinesAsync(int cardId, decimal amount);
        Task UpdateCustomerInfoAsync(int customerId, int phoneNumber, string address, string newPassword);
        Task AddCustomerAsync(CustomerDto customerDto);
        Task<IEnumerable<MediaDto>> GetAllMediaAsync(string mediaType);
        Task HandleReturnsAsync(string itemId);
        Task AddBookAsync(BookDto bookDto);
        Task RemoveItemAsync(string itemId);
    }
}