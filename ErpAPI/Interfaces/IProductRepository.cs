using ErpAPI.Entities;

namespace ErpAPI.Interfaces
{
    public interface IProductRepository
    {
        public List<Product> GetProducts();
        public Product CreateProduct(Product product);

        public Product GetProductById(int productId);
    }
}
