using DBContext.UnitOfWork;
using Services;

namespace CentralAPI;

public class GlobalService : IGlobalService
{
    public IUnitOfWork UnitOfWork { get; set; }

    public GlobalService(IUnitOfWork unitOfWork)
    {
        this.UnitOfWork = unitOfWork;
    }


    public ICustomerService CustomerService => new CustomerService(UnitOfWork, UnitOfWork.Customers);
    
    public IHeatDeviceService HeatDeviceService => new EnergyDeviceService(UnitOfWork, UnitOfWork.EnergyDevices);
    
}