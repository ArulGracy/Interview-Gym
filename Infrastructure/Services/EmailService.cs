namespace ProIdentity.Infrastructure.Services
{
    public class EmailService
    {
        public async Task SendEmail(string to, string subject, string body)
        {
            // Replace with SMTP or SendGrid later
            Console.WriteLine($"Sending email to {to}");

            await Task.CompletedTask;
        }
    }
}
