using ErpAPI.Entities;
using ErpAPI.Interfaces;
using ErpAPI.Interfaces.IServices;

namespace ErpAPI.Service
{
    public class SaleService : ISaleService 
    {
        private IProductRepository _productRepository;
        private IClientRepository _clientRepository;
        private ISaleRepository _saleRepository;

        public SaleService(ISaleService saleRepository, IClientRepository clientRepository, IProductRepository _)
        SaleService() { }


        public Sale Create([FromBody] Sale saleDto) {
            try
            {
                if (saleDto == null)
                {
                    throw new Exception("Dados invalidos")
                }

                Client clientOld = _clientRepository.FindById(saleDto.Id);
                if (clientOld == null)
                {
                    throw new Exception("Cliente não existe");
                }

                Product productOld = _productRepository.FindById(productOld.Id);
                if(productOld == null)
                {
                    throw new Exception("produto nao existe");
                }
                if (productOld.Quantity < saleDto.Quantity) {
                    throw new Exception("Estoque indisponivel");
                }

                Sale newSale = new Sale();
                newSale.Quantity = saleDto.Quantity;
                newSale.IdProduct = saleDto.IdProduct;
                newSale.IdClient = saleDto.IdClient;
                newSale.Price = saleDto.Price;
            }
            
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
            return sale;
        }
    }
}
