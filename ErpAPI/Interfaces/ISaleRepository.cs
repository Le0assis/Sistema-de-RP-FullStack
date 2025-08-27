using ErpAPI.Entities;

namespace ErpAPI.Interfaces
{
    public interface ISaleRepository
    {
        public Sale CreateSale(Sale sale);

        public Sale GetSaleById(int id);

        public void AddSale(Sale sale);

        public List<Sale> GetSales();
    }
}
