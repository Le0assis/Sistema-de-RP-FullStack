using ErpAPI.Entities;

namespace ErpAPI.Interfaces.IRepositories
{
    public interface IClientRepository
    {
        public List<Client> GetClients();
        public Client GetClientByEmail(string email);
        public Client FindById(Guid id);
        public void CreateClient(Client client);
    }
}
