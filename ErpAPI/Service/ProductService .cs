using ErpAPI.Entities;
using ErpAPI.Interfaces;
using ErpAPI.Interfaces.IServices;

namespace ErpAPI.Service
{
    public class ProductService : IProductService
    {
        private IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository) {
            _productRepository = productRepository;
        }

        public Product CreateProduct(Product product)
        {
            Product newProduct = _productRepository.CreateProduct(product);
            return newProduct;
        }

        public List<Product> GetProducts()
        {
            return _productRepository.GetProducts();
        }

        public Product GetProductById(int productId)
        { 
            var product =  _productRepository.GetProductById(productId);
            
            return product;
        }
    }
}
 