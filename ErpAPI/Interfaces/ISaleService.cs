using ErpAPI.Entities;

namespace ErpAPI.Interfaces
{
    public interface ISaleService
    {
        public Sale CreateSale(Sale sale);

        public void AddSale(Sale sale);
    }
}
