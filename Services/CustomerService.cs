using System.Security.Cryptography.Xml;
using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using DBContext.UnitOfWork;
using Services.Models.Response.Basis;
using String = System.String;

namespace Services;

public class CustomerService :  Service<Customer>, ICustomerService
{
    
    ICustomerRepository Repository { get; }
    
    public CustomerService(IUnitOfWork uow, ICustomerRepository repo) : base(uow, repo)
    {
        Repository = repo;
    }


    public override async Task<bool> Validate(Customer entry)
    {
        if (entry != null)
        {
           
            
            if (String.IsNullOrEmpty(entry.Name))
            {
                validationDictionary.AddError("NoName", "Name is required");
            }
        }
        else
        {
            validationDictionary.AddError("ItemEmpty", "Object is empty");
        }

        return validationDictionary.IsValid;
    }

    public override async Task<ItemResponseModel<Customer>> CreateHandler(Customer entry)
    {
        ItemResponseModel<Customer> response = new ItemResponseModel<Customer>();
        Customer cust = await Repository.CreateAsync(entry);

        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }

    public override async Task<ItemResponseModel<Customer>> UpdateHandler(int id, Customer entry)
    {
        ItemResponseModel<Customer> response = new ItemResponseModel<Customer>();
        entry.ID = id;
        Customer cust = await Repository.Update(entry);
        
        await UnitOfWork.SaveChangesAsync();
        
        response.Data = cust;
        
        return response;
    }
    



}