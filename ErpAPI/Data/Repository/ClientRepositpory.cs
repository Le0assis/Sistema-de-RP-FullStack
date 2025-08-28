using ErpAPI.Data.Context;
using ErpAPI.Entities;
using ErpAPI.Interfaces;
using ErpAPI.Interfaces.IRepositories;

namespace ErpAPI.Data.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly DataContext _db;

        public ClientRepository(DataContext db)
        {
            _db = db;
        }

        public void CreateClient(Client client)
        {
            _db.Clients.Add(client);
        }

        public Client GetClientByEmail(string email)
        {
            return _db.Clients
                .Select(client => client)
                .Where(Client => Client.Email.Equals(email))
                .First();
        }

        public Client FindById(Guid Id)
        {
            return _db.Clients.Select(c => c)
                .Where(c => c.Id == Id)
                .First();
        }

        public List<Client> GetClients()
        {
            List<Client> result = _db.Clients
                .Select(client => client)
                .ToList();

            return result;
        }


    }
}
