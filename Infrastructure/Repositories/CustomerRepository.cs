using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    public List<Customer> ListAllCustomers()
    {
        List<Customer> customers = [];
        customers.Add(new Customer{Id =1, FirstName="Nisse",LastName="Trisse"});
        customers.Add(new Customer{Id =2, FirstName="Kalle",LastName="Anka"});
        customers.Add(new Customer{Id =3, FirstName="Musse",LastName="Pigg"});
        return customers;
    }
}
