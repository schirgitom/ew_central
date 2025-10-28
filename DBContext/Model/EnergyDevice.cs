using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace DBContext.Model;


[Index(nameof(DeviceID), IsUnique = true)]
public class EnergyDevice : Device
{
    [Required]
    public string DeviceID { get; set; }
    
    [Required]
    public string Topic { get; set; }

    
}