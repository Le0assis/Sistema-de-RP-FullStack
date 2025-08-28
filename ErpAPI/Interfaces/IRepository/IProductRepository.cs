using ErpAPI.Entities;

namespace ErpAPI.Interfaces.IRepository
{
    public interface IProductRepository
    {
        public List<Product> GetProducts();
        public void CreateProduct(Product product);
        public Product FindById(Guid id);
    }
}
