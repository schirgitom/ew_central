using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DBContext.Model;

[Table("Customers")]
public class Customer : Entity
{
 
    [Required]
    public string Name { get; set; }
        
    public string Adresse { get; set; }
    
    public int? Longitude { get; set; }

    public int? Latitude { get; set; }
    
        
  
}