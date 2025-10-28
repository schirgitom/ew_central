using System.ComponentModel.DataAnnotations;
using CentralAPI;
using DBContext.Model;
using Microsoft.AspNetCore.Mvc;
using Services;
using String = System.String;

namespace CentralAPI.Controllers;

public class CustomerController : BaseController<Customer>
{
    
    ICustomerService _customerService;
    
    // GET
    public CustomerController(IGlobalService service, IHttpContextAccessor accessor) : base(service.CustomerService, accessor)
    {
        _customerService = service.CustomerService;
    }
    


}