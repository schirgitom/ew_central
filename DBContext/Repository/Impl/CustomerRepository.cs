using DBContext.Model;

namespace DBContext.Repository.Impl;

public class CustomerRepository : EntityRepository<Customer>, ICustomerRepository
{
    public CustomerRepository(DBContext context) : base(context)
    {

  
    }
    
  
}