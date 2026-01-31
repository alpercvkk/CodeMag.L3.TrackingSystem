using CodeMag.L3.Core.DTOs;
using CodeMag.L3.Core.Entities;
using CodeMag.L3.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeMag.L3.TrackingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IGenericRepository<Product> _productRepository;

        public ProductController(IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }



        // Müşteriye bağlı ürün tanımlama Alanı

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDto productDto)
        {
            var product = new Product
            {
                Name = productDto.Name,
                GTIN = productDto.GTIN,
                CustomerId = productDto.CustomerId
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveAsync();

            var savedProduct = await _productRepository.GetQueryable()
                .Include(x => x.Customer)
                .FirstOrDefaultAsync(x => x.Id == product.Id);

            return Ok(savedProduct); 
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productRepository.GetQueryable().Include(p => p.Customer).ToListAsync();

            var result = products.Select(p => new ProductListDto
            {
               Id = p.Id,
               Name = p.Name,
               GTIN = p.GTIN,
               CustomerName = p.Customer != null ? p.Customer.Name : "Bilinmiyor"
            }).ToList();

            return Ok(result);
        }

    }
}
