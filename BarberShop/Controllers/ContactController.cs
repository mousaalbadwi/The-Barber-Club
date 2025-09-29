using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

// MailKit / MimeKit
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace BarberShop.Web.Controllers;

public class ContactController : Controller
{
    private readonly IConfiguration _config;

    public ContactController(IConfiguration config)
    {
        _config = config;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Google Maps settings (fallback to theme values if missing)
        ViewBag.MapsApiKey = _config["GoogleMaps:ApiKey"] ?? "YOUR_GOOGLE_MAPS_API_KEY";
        ViewBag.CenterLat = double.TryParse(_config["GoogleMaps:CenterLat"], out var lat) ? lat : -31.197;
        ViewBag.CenterLng = double.TryParse(_config["GoogleMaps:CenterLng"], out var lng) ? lng : 150.744;
        ViewBag.Zoom = int.TryParse(_config["GoogleMaps:Zoom"], out var zoom) ? zoom : 9;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string name, string email, string subject, string message)
    {
        // basic validation
        if (string.IsNullOrWhiteSpace(name))
            ModelState.AddModelError("name", "Please enter your name.");
        if (string.IsNullOrWhiteSpace(email))
            ModelState.AddModelError("email", "Please enter your email.");
        if (string.IsNullOrWhiteSpace(subject))
            ModelState.AddModelError("subject", "Please enter a subject.");
        if (string.IsNullOrWhiteSpace(message))
            ModelState.AddModelError("message", "Please write a message.");

        if (!ModelState.IsValid)
            return Index(); // يعيد إعدادات الخريطة أيضاً

        // read SMTP settings from appsettings.json -> "Mail" section
        var host = _config["Mail:Host"] ?? throw new Exception("Mail:Host missing.");
        var port = int.TryParse(_config["Mail:Port"], out var p) ? p : 587;
        var user = _config["Mail:User"] ?? throw new Exception("Mail:User missing.");
        var pass = _config["Mail:Pass"] ?? throw new Exception("Mail:Pass missing.");
        var fromName = _config["Mail:FromName"] ?? "Website";
        var toRaw = _config["Mail:To"] ?? user; // لو ما حطيت To، يرسل لنفس الحساب
        var toList = toRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        try
        {
            // compose message
            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(fromName, user)); // From لازم يكون حساب SMTP (لتفادي DMARC)
            foreach (var to in toList)
                msg.To.Add(MailboxAddress.Parse(to));

            msg.Subject = string.IsNullOrWhiteSpace(subject) ? "New contact message" : subject.Trim();

            var bodyText = $@"Name: {name}
Email: {email}

Message:
{message}";
            msg.Body = new TextPart("plain") { Text = bodyText };

            // reply-to = بريد الزائر عشان ترد مباشرة
            if (!string.IsNullOrWhiteSpace(email))
                msg.ReplyTo.Add(MailboxAddress.Parse(email.Trim()));

            // send
            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(user, pass);
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);

            TempData["Swal_Type"] = "success";
            TempData["Swal_Title"] = "Message sent";
            TempData["Swal_Text"] = "Thanks! We’ll get back to you soon.";
        }
        catch
        {
            TempData["Swal_Type"] = "error";
            TempData["Swal_Title"] = "Failed to send";
            TempData["Swal_Text"] = "Please try again later.";
        }

        return RedirectToAction(nameof(Index));
    }
}
