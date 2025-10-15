using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ModernApiProject.Application.Interfaces;
using ModernApiProject.Application.DTOs;
using System.Collections.Generic;
using System;

namespace ModernApiProject.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;

        public StandaloneController(IStandaloneService standaloneService)
        {
            _standaloneService = standaloneService ?? throw new ArgumentNullException(nameof(standaloneService));
        }

        [HttpPost("login/customer")]
        public async Task<IActionResult> LoginCustomerAsync([FromBody] LoginDto loginDto)
        {
            if (loginDto == null) return BadRequest("Invalid login data.");
            var result = await _standaloneService.LoginCustomerAsync(loginDto.UserName, loginDto.Password);
            return result ? Ok("Login successful.") : Unauthorized("Incorrect username or password.");
        }

        [HttpPost("login/employee")]
        public async Task<IActionResult> LoginEmployeeAsync([FromBody] LoginDto loginDto)
        {
            if (loginDto == null) return BadRequest("Invalid login data.");
            var result = await _standaloneService.LoginEmployeeAsync(loginDto.UserName, loginDto.Password);
            return result ? Ok("Login successful.") : Unauthorized("Incorrect username or password.");
        }

        [HttpGet("item/{itemId}")]
        public async Task<IActionResult> ViewItemAsync(string itemId)
        {
            var item = await _standaloneService.ViewItemAsync(itemId);
            return item != null ? Ok(item) : NotFound("Item not found.");
        }

        [HttpGet("customer/account/{customerId}")]
        public async Task<IActionResult> GetCustomerAccountAsync(int customerId)
        {
            var account = await _standaloneService.GetCustomerAccountAsync(customerId);
            return account != null ? Ok(account) : NotFound("Customer not found.");
        }

        [HttpPost("rent/item")]
        public async Task<IActionResult> RentItemAsync([FromBody] RentItemDto rentItemDto)
        {
            if (rentItemDto == null) return BadRequest("Invalid rent data.");
            await _standaloneService.RentItemAsync(rentItemDto.CardId, rentItemDto.ItemId, rentItemDto.ReturnDate);
            return Ok("Item rented successfully.");
        }

        [HttpPost("pay/fines")]
        public async Task<IActionResult> PayFinesAsync([FromBody] PayFinesDto payFinesDto)
        {
            if (payFinesDto == null) return BadRequest("Invalid payment data.");
            await _standaloneService.PayFinesAsync(payFinesDto.CardId, payFinesDto.Amount);
            return Ok("Fines paid successfully.");
        }

        [HttpPut("customer/update")]
        public async Task<IActionResult> UpdateCustomerInfoAsync([FromBody] UpdateCustomerDto updateCustomerDto)
        {
            if (updateCustomerDto == null) return BadRequest("Invalid update data.");
            await _standaloneService.UpdateCustomerInfoAsync(updateCustomerDto.CustomerId, updateCustomerDto.PhoneNumber, updateCustomerDto.Address, updateCustomerDto.NewPassword);
            return Ok("Customer information updated successfully.");
        }

        [HttpPost("customer/add")]
        public async Task<IActionResult> AddCustomerAsync([FromBody] CustomerDto customerDto)
        {
            if (customerDto == null) return BadRequest("Invalid customer data.");
            await _standaloneService.AddCustomerAsync(customerDto);
            return Ok("Customer added successfully.");
        }

        [HttpGet("media/{mediaType}")]
        public async Task<IActionResult> GetAllMediaAsync(string mediaType)
        {
            var media = await _standaloneService.GetAllMediaAsync(mediaType);
            return Ok(media);
        }

        [HttpPost("return/item")]
        public async Task<IActionResult> HandleReturnsAsync([FromBody] ReturnItemDto returnItemDto)
        {
            if (returnItemDto == null) return BadRequest("Invalid return data.");
            await _standaloneService.HandleReturnsAsync(returnItemDto.ItemId);
            return Ok("Item returned successfully.");
        }

        [HttpPost("book/add")]
        public async Task<IActionResult> AddBookAsync([FromBody] BookDto bookDto)
        {
            if (bookDto == null) return BadRequest("Invalid book data.");
            await _standaloneService.AddBookAsync(bookDto);
            return Ok("Book added successfully.");
        }

        [HttpDelete("item/remove/{itemId}")]
        public async Task<IActionResult> RemoveItemAsync(string itemId)
        {
            await _standaloneService.RemoveItemAsync(itemId);
            return Ok("Item removed successfully.");
        }
    }
}
