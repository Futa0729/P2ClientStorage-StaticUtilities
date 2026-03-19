using System;
using System.Collections.Generic;
using CompanyManagement.Models;
using CompanyManagement.Services;

class Program
{
    static void Main()
    {
        ClientRepository repository = new ClientRepository();

        Client client1 = new Client("SnowTech Solutions", "info@snowtech.com");
        Client client2 = new Client(
            Guid.NewGuid(),
            "Futa Nishida", 
            "futa.nishida@students.snow.edu",
            new DateTime(2024, 5, 7),
            true
        );

        // Console.WriteLine(client1.GetSummary());
        // Console.WriteLine();

        // Console.WriteLine(client2.GetSummary());
        // Console.WriteLine();

        // client2.Deactivate();
        // Console.WriteLine(client2.GetSummary());
        
        repository.AddClient(client1);
        repository.AddClient(client2);

        //----------

        Console.WriteLine("=== All Clients ===");
        List<Client> allClients = repository.GetAllClients();

        foreach (Client client in allClients)
        {
            Console.WriteLine(client.GetSummary());
            Console.WriteLine();
        }

        //----------
        
        client2.Deactivate();
        Console.WriteLine("=== Active Clients ===");
        List<Client> activeClients = repository.GetActiveClients();

        foreach (Client client in activeClients)
        {
            Console.WriteLine(client.GetSummary());
            Console.WriteLine();
        }

        //----------

        Console.WriteLine("=== Search by ID ===");
        Client? foundClient = repository.GetClientById(client1.Id);

        if (foundClient != null) Console.WriteLine(foundClient.GetSummary());
        else Console.WriteLine("Client not found.");
    }
}