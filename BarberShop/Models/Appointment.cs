using System.ComponentModel.DataAnnotations;

namespace BarberShop.Web.Models;

public enum AppointmentStatus { Confirmed = 1, Cancelled = 2 }

public class Appointment
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string CustomerName { get; set; } = "";

    [Required, MaxLength(30)]
    public string Phone { get; set; } = "";

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }

    [Required]
    public int BarberId { get; set; }
    public Barber Barber { get; set; } = null!;

    [Required]
    public DateTime StartAt { get; set; }

    [Required]
    public DateTime EndAt { get; set; }

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Confirmed;

    public ICollection<AppointmentService> AppointmentServices { get; set; } = new List<AppointmentService>();
}
