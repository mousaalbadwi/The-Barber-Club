using System.ComponentModel.DataAnnotations;

namespace BarberShop.Web.Models;

public class Service
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = "";

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(0, 1000)]
    public decimal Price { get; set; }

    [Range(5, 480)]
    public int DurationMinutes { get; set; } = 30;

    public bool IsActive { get; set; } = true;
}
