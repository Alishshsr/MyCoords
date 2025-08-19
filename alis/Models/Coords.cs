using System.ComponentModel.DataAnnotations;
using NetTopologySuite.Geometries;


namespace alis.Models;

public class Coords
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public Point Coordinates { get; set; } = null!; 
    
    public int Accuracy { get; set; }   
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
}