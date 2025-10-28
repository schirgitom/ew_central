using DBContext.Model;

namespace Services;

public interface IHeatDeviceService : IService<EnergyDevice>
{
    public Task<EnergyDevice> FindByDeviceIDAsync(string deviceid);
    
    public Task<List<EnergyDevice>> FindDevicesForCustomerAsync(int customer);
}