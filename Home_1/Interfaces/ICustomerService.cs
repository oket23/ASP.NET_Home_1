using Home_1.DTOs;
using Home_1.Filters;
using Home_1.Models;

namespace Home_1.Interfaces;

public interface ICustomerService
{
    IEnumerable<Customer> GetAll(CustomerFilters filters);
    Customer GetById(int id);
    Customer Create(CreateCustomerDTO customer);
    Customer Update(UpdateCustomerDTO customer);
    IEnumerable<int> Delete(int[] ids);
    IEnumerable<string> GetNames();
}