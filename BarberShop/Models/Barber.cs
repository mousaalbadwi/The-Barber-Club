using System.ComponentModel.DataAnnotations;

namespace BarberShop.Web.Models;

public class Barber
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = "";

    [MaxLength(120)]
    public string? Title { get; set; }

    [MaxLength(500)]
    public string? BioShort { get; set; }

    public string? PhotoPath { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
