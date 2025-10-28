using System.ComponentModel.DataAnnotations;
using CentralAPI;
using DBContext.Model;
using DBContext.Repository.Impl;
using Microsoft.AspNetCore.Mvc;
using Services;
using String = System.String;

namespace CentralAPI.Controllers;

public class EnergyDeviceController : BaseController<EnergyDevice>
{
    
    IHeatDeviceService _heatDeviceService;
    
    // GET
    public EnergyDeviceController(IGlobalService service, IHttpContextAccessor accessor) : base(service.HeatDeviceService, accessor)
    {
        _heatDeviceService = service.HeatDeviceService;
    }
    
    
    [HttpGet("GetByDeviceID/{DeviceID}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<EnergyDevice> GetByDeviceID([Required] String DeviceID)
    {
        return await _heatDeviceService.FindByDeviceIDAsync(DeviceID);
    }
    
    [HttpGet("GetForCustomer/{CustomerID}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<List<EnergyDevice>> GetForCustomer([Required] int CustomerID)
    {
        return await _heatDeviceService.FindDevicesForCustomerAsync(CustomerID);
    }
    
}