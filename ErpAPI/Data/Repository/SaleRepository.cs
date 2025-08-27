using ErpAPI.Data.Context;
using ErpAPI.Entities;
using ErpAPI.Interfaces;

namespace ErpAPI.Data.Repository
{
    public class SaleRepository : ISaleRepository
    {   
        protected readonly DataContext _db;

        public SaleRepository(DataContext db) {
            _db = db;
        }
        public void AddSale(Sale sale)
        {
            throw new NotImplementedException();
        }

        public Sale CreateSale(Sale sale)
        {
            throw new NotImplementedException();
        }

        public Sale GetSaleById(int id)
        {
            throw new NotImplementedException();
        }

        public List<Sale> GetSales()
        {
            throw new NotImplementedException();
        }
    }
}