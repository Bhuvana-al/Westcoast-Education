using Core.Entities;

namespace Core.Interfaces;

public interface ICustomerRepository
{
    List<Customer> ListAllCustomers();
}
