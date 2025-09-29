using Microsoft.EntityFrameworkCore;
using BarberShop.Web.Models;

namespace BarberShop.Web.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Service> Services => Set<Service>();
    public DbSet<Barber> Barbers => Set<Barber>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentService> AppointmentServices => Set<AppointmentService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppointmentService>()
            .HasKey(x => new { x.AppointmentId, x.ServiceId });

        modelBuilder.Entity<AppointmentService>()
            .HasOne(x => x.Appointment)
            .WithMany(a => a.AppointmentServices)
            .HasForeignKey(x => x.AppointmentId);

        modelBuilder.Entity<AppointmentService>()
            .HasOne(x => x.Service)
            .WithMany()
            .HasForeignKey(x => x.ServiceId);

        // Seed مبدئي (حلاقين + خدمات) — مفاتيح ثابتة
        modelBuilder.Entity<Barber>().HasData(
            new Barber { Id = 1, FullName = "Ahmad Y.", Title = "Senior Barber", IsActive = true },
            new Barber { Id = 2, FullName = "Musa K.", Title = "Barber", IsActive = true }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Haircut", Price = 6m, DurationMinutes = 30, IsActive = true },
            new Service { Id = 2, Name = "Beard Trim", Price = 4m, DurationMinutes = 15, IsActive = true },
            new Service { Id = 3, Name = "Haircut + Beard", Price = 9m, DurationMinutes = 45, IsActive = true }
        );
    }
}
