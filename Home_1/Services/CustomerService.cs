using Home_1.DTOs;
using Home_1.Filters;
using Home_1.Interfaces;
using Home_1.Models;

namespace Home_1.Services;

public class CustomerService : ICustomerService
{
    private static List<Customer> _customers = new();
    private static int _nextId = 1;
    
    public IEnumerable<Customer> GetAll(CustomerFilters filters)
    {
        var customers = _customers.AsEnumerable();

        if (filters.BornAfterYear.HasValue)
        {
            customers = customers.Where(x => x.BirthDate.Year > filters.BornAfterYear.Value);
        }
        
        if (filters.SortByName)
        {
            customers = customers.OrderBy(x => x.FirstName).ThenBy(x => x.LastName);
        }

        return customers.ToList();
    }

    public Customer GetById(int id)
    {
        return _customers.FirstOrDefault(x => x.Id == id);
    }

    public Customer Create(CreateCustomerDTO createCustomerDTO)
    {
        var customer = new Customer()
        {
            Id = GenerateCustomerId(),
            FirstName = createCustomerDTO.FirstName,
            LastName = createCustomerDTO.LastName,
            BirthDate = createCustomerDTO.BirthDate,
            Reputation = createCustomerDTO.Reputation
        };
        
        _customers.Add(customer);
        return customer;
    }

    public Customer Update(UpdateCustomerDTO customerToUpdate)
    {
        var customer = _customers.FirstOrDefault(x => x.Id == customerToUpdate.Id);
        
        if (customer != null)
        {
            customer.FirstName = customerToUpdate.FirstName ??  customer.FirstName;
            customer.LastName = customerToUpdate.LastName ??  customer.LastName;
            customer.BirthDate = customerToUpdate.BirthDate ??  customer.BirthDate;
            customer.Reputation = customerToUpdate.Reputation ??  customer.Reputation;
        }
        
        return customer;
    }

    public IEnumerable<int> Delete(int[] ids)
    {
        var cutomersToDelete = _customers.Where(x => ids.Contains(x.Id)).ToList();
        var deletedCustomerIds = cutomersToDelete.Select(x => x.Id).ToList();
        
        foreach (var customer in cutomersToDelete)
        {
            _customers.Remove(customer);
        }

        return deletedCustomerIds;
    }

    public IEnumerable<string> GetNames()
    {
        return _customers.Select(x => x.FirstName + " " + x.LastName).Distinct().ToList();
    }
    
    private int GenerateCustomerId()
    {
        return _nextId++;
    }
}