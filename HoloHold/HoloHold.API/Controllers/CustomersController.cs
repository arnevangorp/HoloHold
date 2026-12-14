using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using HoloHold.Domain.Entities;
using HoloHold.Contracts.Models;
using HoloHold.Infrastructure.Services;

namespace HoloHold.API.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomersController(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<CustomerDto>> GetCustomer(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email.Trim()))
            {
                return BadRequest("Give a valid email address.");
            }

            var customer = await _customerRepository.GetCustomerByEmailAsync(email);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<CustomerDto>(customer));
        }

        [HttpPost]
        public async Task<ActionResult<CustomerDto>> CreateCustomer(CreateCustomerDto customer)
        {
            customer.Email = customer.Email.Trim();

            if (await _customerRepository.GetCustomerByEmailAsync(customer.Email) != null)
            {
                return Conflict("A customer with this email address already exists.");
            }

            var customerEntity = _mapper.Map<Customer>(customer);

            _customerRepository.AddCustomer(customerEntity);
            await _customerRepository.SaveChangesAsync();

            var createdCustomerToReturn = _mapper.Map<CustomerDto>(customerEntity);

            return CreatedAtAction(nameof(GetCustomer),
                new
                {
                    email = createdCustomerToReturn.Email
                },
                createdCustomerToReturn);
        }
    }
}
