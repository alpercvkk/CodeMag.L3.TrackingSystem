using CodeMag.L3.Core.DTOs;
using CodeMag.L3.Core.Entities;
using CodeMag.L3.Data.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CodeMag.L3.TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly IGenericRepository<Customer> _customerRepository;

        public CustomerController(IGenericRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }


        // Müşteri Listeleme Alanı 


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _customerRepository.GetAllAsync();

            var result = customers.Select(c => new CustomerListDto
            {
                Id = c.Id,
                Name = c.Name,
                GLN = c.GLN,
                Description = c.Description
            }).ToList();

            return Ok(result);

        }

        // Müşteri Ekleme Alanı

        [HttpPost]
        public async Task<IActionResult> Create(CustomerCreateDto customerDto)
        {
            var customer = new Customer
            {
                Name = customerDto.Name,
                GLN = customerDto.GLN,
                Description = customerDto.Description
            };

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveAsync();
            return Ok(customer);
        }
    }
}