using System.Linq;
using System.Threading.Tasks;
using BarberShop.Web.Data;
using BarberShop.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BarberShop.Web.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db)
        {
            // 1) اللستة المرجعية الوحيدة المسموح بها
            var desired = new[]
            {
                new Barber { FullName = "Mo Ali",        Title = "Junior Barber", PhotoPath = "img/team/1.png", IsActive = true },
                new Barber { FullName = "Ahamd Doller",  Title = "Mid Barber",    PhotoPath = "img/team/2.png", IsActive = true },
                new Barber { FullName = "Nader Alsady",  Title = "Senior Barber", PhotoPath = "img/team/3.png", IsActive = true },
                new Barber { FullName = "Mikle Awad",    Title = "Junior Barber", PhotoPath = "img/team/5.jpg", IsActive = true },
                new Barber { FullName = "Morad Awani",   Title = "Senior Barber", PhotoPath = "img/team/4.jpg", IsActive = true },
                new Barber { FullName = "Noor Samady",   Title = "Junior Barber", PhotoPath = "img/team/6.jpg", IsActive = true },
            };

            var desiredNames = desired.Select(x => x.FullName).ToHashSet();

            // 2) الموجودين حاليًا مع عدد مواعيدهم (لازم DbSet<Appointments> موجود بالكونتكست)
            var existing = await db.Barbers
                .Select(b => new
                {
                    Barber = b,
                    ApptCount = db.Appointments.Count(a => a.BarberId == b.Id)
                })
                .ToListAsync();

            // 3) Upsert: أضف أي اسم ناقص
            foreach (var d in desired)
            {
                var match = existing.FirstOrDefault(x => x.Barber.FullName == d.FullName)?.Barber;
                if (match == null)
                {
                    db.Barbers.Add(new Barber
                    {
                        FullName = d.FullName,
                        Title = d.Title,
                        PhotoPath = d.PhotoPath,
                        IsActive = true
                    });
                }
                else
                {
                    // تحديث خفيف لو كان موجود
                    bool changed = false;
                    if (match.Title != d.Title) { match.Title = d.Title; changed = true; }
                    if (match.PhotoPath != d.PhotoPath) { match.PhotoPath = d.PhotoPath; changed = true; }
                    if (!match.IsActive) { match.IsActive = true; changed = true; }
                    if (changed) db.Barbers.Update(match);
                }
            }

            await db.SaveChangesAsync();

            // 4) احذف/عطّل أي Barber مش ضمن القائمة المرجعية
            var afterInsert = await db.Barbers
                .Select(b => new
                {
                    Barber = b,
                    ApptCount = db.Appointments.Count(a => a.BarberId == b.Id)
                })
                .ToListAsync();

            var toRemoveOrDisable = afterInsert.Where(x => !desiredNames.Contains(x.Barber.FullName)).ToList();

            foreach (var x in toRemoveOrDisable)
            {
                if (x.ApptCount == 0)
                {
                    db.Barbers.Remove(x.Barber); // حذف آمن (لا مواعيد)
                }
                else
                {
                    // عنده مواعيد: عطل فقط حتى ما يظهر في القوائم
                    x.Barber.IsActive = false;
                    db.Barbers.Update(x.Barber);

                    // ملاحظة: لو بدك تمسح حتى لو عنده مواعيد:
                    // 1) امسح المواعيد التابعة له أولاً، أو
                    // 2) فعّل Cascade Delete على FK ثم db.Barbers.Remove(x.Barber)
                }
            }

            // 5) نظّف التكرارات باسم الحلاق (احتفظ بأقدم/أول واحد)
            var dupGroups = afterInsert
                .GroupBy(x => x.Barber.FullName)
                .Where(g => g.Count() > 1);

            foreach (var g in dupGroups)
            {
                // خليه يحتفظ بأقدم Barber (أقل Id عادةً)
                var ordered = g.OrderBy(y => y.Barber.Id).ToList();
                var keep = ordered.First();
                var dups = ordered.Skip(1);

                foreach (var d in dups)
                {
                    if (d.ApptCount == 0)
                    {
                        db.Barbers.Remove(d.Barber);
                    }
                    else
                    {
                        d.Barber.IsActive = false;
                        db.Barbers.Update(d.Barber);
                    }
                }
            }

            await db.SaveChangesAsync();
        }
    }
}
