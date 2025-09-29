using BarberShop.Web.Data;
using BarberShop.Web.Models;
using BarberShop.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace BarberShop.Web.Controllers;

public class AppointmentController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _config;

    public AppointmentController(ApplicationDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new AppointmentCreateVm
        {
            BarberOptions = await _db.Barbers
                .Where(b => b.IsActive)                 // تأكد أنها true
                .OrderBy(b => b.FullName)
                .Select(b => new SelectListItem
                {
                    Value = b.Id.ToString(),
                    Text = b.FullName
                })
                .AsNoTracking()
                .ToListAsync(),

            ServiceOptions = await _db.Services
                .Where(s => s.IsActive)
                .Select(s => new ServiceOptionVm
                {
                    Id = s.Id,
                    Name = s.Name,
                    DurationMinutes = s.DurationMinutes
                })
                .AsNoTracking()
                .ToListAsync()
        };

        return View(vm);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AppointmentCreateVm vm)
    {
        // must choose one service at least (UI provides single-select)
        if (vm.ServiceIds == null || vm.ServiceIds.Count == 0)
            ModelState.AddModelError(nameof(vm.ServiceIds), "Please choose a service.");

        async Task RefillAsync()
        {
            vm.BarberOptions = await _db.Barbers
                .Where(b => b.IsActive)
                .Select(b => new SelectListItem { Value = b.Id.ToString(), Text = b.FullName })
                .ToListAsync();

            vm.ServiceOptions = await _db.Services
                .Where(s => s.IsActive)
                .Select(s => new ServiceOptionVm { Id = s.Id, Name = s.Name, DurationMinutes = s.DurationMinutes })
                .ToListAsync();
        }

        if (!ModelState.IsValid)
        {
            await RefillAsync();
            return View(vm);
        }

        // validate services exist
        var services = await _db.Services
            .Where(s => vm.ServiceIds.Contains(s.Id))
            .ToListAsync();

        if (!services.Any())
        {
            ModelState.AddModelError(nameof(vm.ServiceIds), "Selected service is invalid.");
            await RefillAsync();
            return View(vm);
        }

        // compute time window
        var totalMinutes = services.Sum(s => s.DurationMinutes);
        var startAt = DateTime.SpecifyKind(vm.StartAt, DateTimeKind.Unspecified);
        var endAt = startAt.AddMinutes(totalMinutes);

        // race-free overlap check
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        await _db.Database.ExecuteSqlRawAsync(
            "SELECT 1 FROM Appointments WITH (UPDLOCK, HOLDLOCK) WHERE BarberId = {0} AND CAST(StartAt AS date) = {1}",
            vm.BarberId, startAt.Date);

        var hasOverlap = await _db.Appointments
            .Where(a => a.BarberId == vm.BarberId && a.Status != AppointmentStatus.Cancelled)
            .Where(a => a.StartAt.Date == startAt.Date)
            .AnyAsync(a => startAt < a.EndAt && endAt > a.StartAt);

        if (hasOverlap)
        {
            await tx.RollbackAsync();
            ModelState.AddModelError(nameof(vm.StartAt), "That time is already booked for this barber. Please choose another time.");
            await RefillAsync();
            return View(vm);
        }

        var appt = new Appointment
        {
            CustomerName = vm.CustomerName,
            Phone = vm.Phone,
            Email = vm.Email,
            BarberId = vm.BarberId,
            StartAt = startAt,
            EndAt = endAt,
            Status = AppointmentStatus.Confirmed
        };

        foreach (var sid in vm.ServiceIds.Distinct())
            appt.AppointmentServices.Add(new AppointmentService { ServiceId = sid });

        _db.Appointments.Add(appt);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        // SweetAlert data via TempData (PRG pattern)
        TempData["Swal_Type"] = "success";
        TempData["Swal_Title"] = "Booked successfully ✅";
        TempData["Swal_Text"] = "Your appointment has been created.";

        return RedirectToAction(nameof(Create));
    }
}
