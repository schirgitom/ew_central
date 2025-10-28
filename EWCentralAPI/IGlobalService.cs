using DBContext.Repository.Impl;
using Services;

namespace CentralAPI;

public interface IGlobalService
{
    public ICustomerService CustomerService { get; }
    
    public IHeatDeviceService HeatDeviceService { get; }
    

    
}

