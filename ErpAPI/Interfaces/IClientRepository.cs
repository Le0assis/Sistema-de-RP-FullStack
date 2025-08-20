using ErpAPI.Entities;

namespace ErpAPI.Interfaces
{
    public interface IClientRepository
    {
        public List<Client> GetClients();
        public Client GetClientByEmail(string email);
        public Client CreateClient(Client client);

        public Client GetClientById(int id);
    }
}
