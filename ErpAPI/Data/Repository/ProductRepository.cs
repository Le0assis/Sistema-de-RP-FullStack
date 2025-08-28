using ErpAPI.Data.Context;
using ErpAPI.Entities;
using ErpAPI.Interfaces;
using ErpAPI.Interfaces.IRepository;

namespace ErpAPI.Data.Repository
{
    public class ProductRepository : IProductRepository
    {
        protected readonly DataContext _db;

        public ProductRepository(DataContext db) {
            _db = db;
        }

        public void IProductRepository.CreateProduct(Product product)
        {

            _db.Products.Add(product);
        }

        Product IProductRepository.FindById(Guid productId)
        {
            return _db.Products
                .Select(p => p)
                .Where(p => p.Id == productId)
                .First();
        }

        List<Product> IProductRepository.GetProducts()
        {
            List<Product> Results = _db.Products
                .Select (products => products)
                .ToList();
            return Results;

        }
    }
}
