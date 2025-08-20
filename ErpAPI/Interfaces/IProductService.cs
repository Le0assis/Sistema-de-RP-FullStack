using ErpAPI.Entities;

namespace ErpAPI.Interfaces
{
    public interface IProductService
    {
        public Product CreateProduct(Product product);
        public List<Product> GetProducts();
    }
}
