using Core.Interfaces;
using Infrastructure.Repositories;

namespace Client;

class Program
{
    static void Main()
    {
        ICustomerRepository repo = new CustomerRepository();
    }
}
