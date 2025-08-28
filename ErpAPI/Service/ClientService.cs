using ErpAPI.Entities;
using ErpAPI.Interfaces;
using ErpAPI.Interfaces.IServices;

namespace ErpAPI.Service
{
    public class ClientService : IClientService
    {
        private IClientRepository _clientRepository;
        public ClientService() { }

        public Client CreateClient(Client client)
        {
            var clientWithEmail = _clientRepository.GetClientByEmail(client.Email);

            if (clientWithEmail != null)
            {
                throw new Exception("Email ja cadastrado.");
            }

            Client newClient = _clientRepository.CreateClient(client);

            return newClient;
        }

        public List<Client> GetClients()
        {
            return _clientRepository.GetClients();
        }

        public Client GetClientById(int id)
        {
            return _clientRepository.GetClientById(id);
        }
    }
}
