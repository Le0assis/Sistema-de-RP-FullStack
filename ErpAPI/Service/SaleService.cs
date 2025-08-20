using ErpAPI.Entities;
using ErpAPI.Interfaces;

namespace ErpAPI.Service
{
    public class SaleService : ISaleService 
    {
        private IProductRepository _productRepository;
        private IClientRepository _clientRepository;
        private ISaleService _saleService;

        SaleService() { }

        public void AddSale(Sale sale)
        {
            _saleService.AddSale(sale);
        }

        public Sale CreateSale(Sale sale) {

            var client = _clientRepository.GetClientById(sale.IdClient);
            if (client == null)
            {
                throw new Exception("Cliente não encontrado");
            }

            var product = _productRepository.GetProductById(sale.IdProduct);
            if (product == null)
            {
                throw new Exception("Produto não encontrado");
            }

            if (product.Quantity < sale.Quantity)
            {
                throw new Exception("Quantidade inválida");
            }

            product.Quantity -= sale.Quantity;
            
            _saleService.AddSale(sale);
            return sale;
        }
    }
}
