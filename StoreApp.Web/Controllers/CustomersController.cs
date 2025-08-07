using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StoreApp.Application.DTOs;
using StoreApp.Application.Services.Interfaces;

namespace StoreApp.Web.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService=customerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDto>>> GetAll()
        {
            var customers = await _customerService.GetAllCustomersAsync();
            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDto>> Get(Guid id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> Create(CreateCustomerDto createCustomerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var createdCustomer = await _customerService.CreateCustomerAsync(createCustomerDto);
            return CreatedAtAction(nameof(GetAll), new { id = createdCustomer.Id }, createdCustomer);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerDto>> Update(Guid id, UpdateCustomerDto updateCustomerDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var updatedCustomer = await _customerService.UpdateCustomerAsync(id, updateCustomerDto);
                return Ok(updatedCustomer);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _customerService.DeleteCustomerAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        /// <summary>
        /// Get all transactions for a specific customer
        /// </summary>
        /// <param name="customerId">Customer id</param>
        /// <returns>List of customer transactions</returns>
        [HttpGet("{customerId}/transactions")]
        public async Task<ActionResult<IEnumerable<CustomerTransationDto>>> GetCustomerTransactions(Guid customerId)
        {
            var transactions = await _customerService.GetCustomerTransactionsAsync(customerId);
            return Ok(transactions);
        }

        /// <summary>
        /// Get a specific customer transaction by id
        /// </summary>
        /// <param name="customerId">Customer id</param>
        /// <param name="transactionId">Transaction id</param>
        /// <returns>Customer transaction if found, NotFound if not found</returns>
        [HttpGet("{customerId}/transactions/{transactionId}")]
        public async Task<ActionResult<CustomerTransationDto>> GetCustomerTransaction(Guid customerId, Guid transactionId)
        {
            var transaction = await _customerService.GetCustomerTransactionByIdAsync(transactionId);
            if (transaction == null || transaction.CustomerId != customerId)
            {
                return NotFound();
            }
            return Ok(transaction);
        }
    }
}
