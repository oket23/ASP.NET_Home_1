using Home_1.DTOs;
using Home_1.Filters;
using Home_1.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Home_1.Controllers;

[ApiController]
[Route("v1/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }
    
    [HttpGet]
    public IActionResult Get([FromQuery] int? year, [FromQuery] bool? sortByName)
    {
        try
        {
            var filters = new CustomerFilters()
            {
                BornAfterYear = year,
                SortByName = sortByName ?? false
            };
        
            var customers = _customerService.GetAll(filters);
            
            return customers.Any() ? Ok(customers) : NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById([FromRoute] int id)
    {
        try
        {
            var customer = _customerService.GetById(id);
            
            if (customer == null)
            {
                return NotFound($"Customer with id {id} not found");
            }

            return Ok(customer);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("names")]
    public IActionResult GetNames()
    {
        try
        {
            var customersNames = _customerService.GetNames();
            
            return Ok(customersNames);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
    [HttpPost]
    public IActionResult Post([FromBody] CreateCustomerDTO customer)
    {
        try
        {
            var createdCustomer = _customerService.Create(customer);
            
            return Ok(createdCustomer);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Put([FromRoute] int id, [FromBody] UpdateCustomerDTO customer)
    {
        try
        {
            if (id != customer.Id)
            {
                return BadRequest("Route id does not match customer id");
            }
            
            var updatedCustomer = _customerService.Update(customer);
            
            if (updatedCustomer == null)
            {
                return NotFound($"Customer with id {id} not found for update");
            }
            
            return Ok(updatedCustomer);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    
    [HttpDelete]
    public IActionResult Delete([FromQuery] int[] ids)
    {
        try
        {
            var deletedIds = _customerService.Delete(ids);
            
            return Ok(deletedIds);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
}