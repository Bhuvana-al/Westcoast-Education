using Core.Interfaces;
using Infrastructure.Repositories;

namespace Client;

class Program
{
    static void Main()
    {
        ICustomerRepository repo = new CustomerRepository();
        var customers = repo.ListAllCustomers();

        foreach(var customer in customers)
        {
            Console.WriteLine($"{customer.FirstName}");
        }
    }
}
