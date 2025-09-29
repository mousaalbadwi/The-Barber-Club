using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BarberShop.Web.ViewModels;

public class AppointmentCreateVm
{
    [Required, MaxLength(120)]
    public string CustomerName { get; set; } = "";

    [Required, MaxLength(30)]
    public string Phone { get; set; } = "";

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }

    [Required]
    public int BarberId { get; set; }

    [Required]
    public DateTime StartAt { get; set; }

    [Required]
    public List<int> ServiceIds { get; set; } = new();

    // بدل الـ tuples
    public List<SelectListItem> BarberOptions { get; set; } = new();
    public List<ServiceOptionVm> ServiceOptions { get; set; } = new();
}

public class ServiceOptionVm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DurationMinutes { get; set; }
}
