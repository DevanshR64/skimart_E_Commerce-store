using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // api/products

    // Using PrimaryConstructor!=
    public class ProductsController(IProductRepository repo) : ControllerBase
    {   
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(string? brand, string? type, string? sort)
        {
            /* Here, using Ok as ActionResult.NET has a issue that ActionResult has a 
            typeconvertion issue it cant convert ActionResult to IEnumerable or 
            even IReadOnly as defined in Repo, hense using Ok */

            return Ok(await repo.GetProductsAsync(brand, type, sort));
        }

        [HttpGet("{id:int}")] // api/products/2
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await repo.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Here its fine as its not a list hence we dont use return Ok()
            return product;
        }

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            repo.AddProduct(product);
            if(await repo.SaveChangesAsync())
            {
                return CreatedAtAction("GetProduct", new {id = product.Id}, product);
            }
            
            return BadRequest("Problem creating product");
        }

        [HttpPut("{id:int}")]
        
        public async Task<ActionResult> UpdateProduct(int id, Product product)
        {
            if(product.Id != id || !productExists(id))
            {
                return BadRequest("Can't update this product");
            }
            
            repo.UpdateProduct(product);
            
            if(await repo.SaveChangesAsync())
            {
                return NoContent();
            }
            
            return BadRequest("Problem updating the product");
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteProduct(int id)
        {
            var product = await repo.GetProductByIdAsync(id);
            if(product == null)
            {
                return NotFound();
            }

            repo.DeleteProduct(product);
            if(await repo.SaveChangesAsync())
            {
                return NoContent();
            }

            return BadRequest("Problem deleting the product");
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetProductBrands()
        {
            return Ok(await repo.GetBrandsAsync());
        }

        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetProductTypes()
        {
            return Ok(await repo.GetTypesAsync());
        }

        // Private Method to check if prod exists
        private bool productExists(int id)
        {
            return repo.ProductExists(id);
        }
    }
}