using ErpAPI.Entities;

namespace ErpAPI.Interfaces.IServices
{
    public interface IProductService
    {
        public Product CreateProduct(Product product);
        public List<Product> GetProducts();
        public Product FindById(Guid Id);
        public void UpdateStock(Guid Id, int Quantity);
    }
}
