using ErpAPI.Data.Context;
using ErpAPI.Entities;
using ErpAPI.Interfaces;

namespace ErpAPI.Data.Repository
{
    public class ClientRepositpory : IClientRepository
    {
        private readonly DataContext _db;

        public ClientRepositpory (DataContext db)
        {
            _db = db;
        }
        void IClientRepository.CreateClient(Client client)
        {
            _db.Clients.Add(client);
        }

        Client IClientRepository.GetClientByEmail(string email)
        {
            return _db.Clients
                .Select (client => client)
                .Where (client => client.Email == email)
                .First ();
        }

        Client IClientRepository.GetClientById(int id)
        {
            throw new NotImplementedException();
        }

        List<Client> IClientRepository.GetClients()
        {
            List<Client> results = _db.Clients.ToList();
            return results;
        }
    }
}
