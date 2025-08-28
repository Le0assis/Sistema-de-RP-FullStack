using ErpAPI.Entities;
using ErpAPI.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace ErpAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet(Name = "GetProducts")]
        public IActionResult GetProducts()
        {
            List<Product> products = _productService.GetProducts();
            return Ok(products);
        }

        [HttpPost(Name = "Createproduct")]
        public IActionResult Postproducts([FromBody] Product product)
        {
            _productService.CreateProduct(product);
            return Ok();
        }
    }
}
