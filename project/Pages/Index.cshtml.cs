using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net;
using System.Net.Mail;

namespace DateProposalApp.Pages
{
    [IgnoreAntiforgeryToken]
    public class IndexModel : PageModel
    {
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostSendEmailAsync([FromBody] DateDetails details)
        {
            try
            {
                // Configure SMTP (Replace with your SMTP sender credentials if sending via custom server)
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("your-gmail@gmail.com", "your-app-password"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("your-gmail@gmail.com", "Neutron"),
                    Subject = "🎉 Date Confirmed by Neutron!",
                    Body = $@"
                        <h2>Date Confirmation Notice</h2>
                        <p>Neutron has accepted your invitation!</p>
                        <ul>
                            <li><strong>Date:</strong> {details?.SelectedDate ?? "2026-08-24"}</li>
                            <li><strong>Time:</strong> {details?.SelectedTime ?? "4:30 PM"}</li>
                            <li><strong>Food Selected:</strong> {details?.SelectedFood ?? "Sushi"}</li>
                        </ul>",
                    IsBodyHtml = true,
                };

                mailMessage.To.Add("sujatapatil027@gmail.com");

                await smtpClient.SendMailAsync(mailMessage);
                return new JsonResult(new { success = true });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { success = false, message = ex.Message });
            }
        }
    }

    public class DateDetails
    {
        public string? SelectedDate { get; set; }
        public string? SelectedTime { get; set; }
        public string? SelectedFood { get; set; }
    }
}