using ErpAPI.Data.Context;
using ErpAPI.Entities;
using ErpAPI.Interfaces;

namespace ErpAPI.Data.Repository
{
    public class ProductRepository : IProductRepository
    {
        protected readonly DataContext _db;

        public ProductRepository(DataContext db) {
            _db = db;
        }

        Product IProductRepository.CreateProduct(Product product)
        {

            throw new NotImplementedException();
        }

        Product IProductRepository.GetProductById(int productId)
        {
            throw new NotImplementedException();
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
