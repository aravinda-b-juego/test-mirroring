using System.Net.Mail;

namespace API.Library;

public class EmailHelper
{
    private static readonly string? SMTP_HOST = Environment.GetEnvironmentVariable("SMTP_HOST");
    private static readonly string SMTP_PORT = Environment.GetEnvironmentVariable("SMTP_PORT") ?? throw new ArgumentNullException("SMTP_PORT");
    private static readonly string? SMTP_USERNAME = Environment.GetEnvironmentVariable("SMTP_USERNAME");
    private static readonly string? SMTP_PASSWORD = Environment.GetEnvironmentVariable("SMTP_PASSWORD");
    private static readonly string SMTP_FROM_EMAIL = Environment.GetEnvironmentVariable("SMTP_FROM_EMAIL") ?? throw new ArgumentNullException("SMTP_FROM_EMAIL");

    public static void SendEmail(string toEmailId, string subject, string body)
    {
        try
        {
            SmtpClient client = new(SMTP_HOST, int.Parse(SMTP_PORT))
            {
                Credentials = new System.Net.NetworkCredential(SMTP_USERNAME, SMTP_PASSWORD),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                EnableSsl = true
            };

            MailMessage message = new(SMTP_FROM_EMAIL, toEmailId, subject, body);

            client.SendMailAsync(message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Email send operation failed with error code: {ex.GetHashCode()}, message: {ex.Message}");
        }
    }
}
