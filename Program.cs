using System;
using CompanyManagement.Models;

class Program
{
    static void Main()
    {
        Client client1 = new Client("SnowTech Solutions", "info@snowtech.com");
        Client client2 = new Client(
            Guid.NewGuid(),
            "Futa Nishida", 
            "futa.nishida@students.snow.edu",
            new DateTime(2024, 5, 7),
            true
        );

        Console.WriteLine(client1.GetSummary());
        Console.WriteLine();

        Console.WriteLine(client2.GetSummary());
        Console.WriteLine();

        client2.Deactivate();
        Console.WriteLine(client2.GetSummary());
    }
}