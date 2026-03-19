using System;
using System.Collections.Generic;
using CompanyManagement.Models;


namespace CompanyManagement.Services
{
    public class ClientRepository
    {
        private Dictionary<Guid, Client> _clients;

        public ClientRepository ()
        {
            _clients = new Dictionary<Guid, Client>();
        }

        public void AddClient(Client client)
        {
            _clients[client.Id] = client;
        }

        public Client? GetClientById(Guid id)
        {
            if (_clients.ContainsKey(id)) return _clients[id];

            return null;
        }

        public List<Client> GetAllClients()
        {
            return new List<Client>(_clients.Values);
        }

        public List<Client> GetActiveClients()
        {
            List<Client> activeClients = new List<Client>();

            foreach(Client client in _clients.Values)
            {
                if (client.ActiveOrNot) activeClients.Add(client);
            }
            return activeClients;
        }
    }
}