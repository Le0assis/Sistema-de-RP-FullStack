using ErpAPI.Entities;

namespace ErpAPI.Interfaces.IServices
{
    public interface IClientService
    {
        public Client CreateClient(Client newClient);
        public List<Client> GetClients();
    }
}
