using MailKit.Net.Smtp;
using MimeKit;

namespace ProductApi.Service
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendOtp(string email, string otp)
        {
            await SendEmail(email, "Password Reset otp",
                $"your password reset otp : {otp}\n\n " +
                $"This otp expires in 5 minutes.");
        }
        public async Task SendOtp(string email, string otp, string username)
        {
            await SendEmail(email, "Account creation details",
                $"Username : {username}\n\n" +
                $"your otp :{otp}\n\n" +
                $"verify your otp and set your password to create your account.\n\n" +
                $"This otp expires in 30 minutes.");
        }

        private async Task SendEmail(string email, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Product Api", _configuration["Email:Email"]));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("plain")
            {
                Text = body
            };
            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls); //establishes connection with gmail server

            //authenticates sender

            await smtp.AuthenticateAsync(
                _configuration["Email:Email"],
                _configuration["Email:Password"]);

            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
    }
}
