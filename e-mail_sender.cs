using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. Create the email message
        var message = new MimeMessage();
        //change transmitter@yahoo.com.br to your e-mail
        message.From.Add(new MailboxAddress("Sender Name", "transmitter@yahoo.com.br"));

        //change receiver@gmail.com"
        message.To.Add(new MailboxAddress("Recipient Name", "receiver@gmail.com"));
        
        //choose your subject message
        message.Subject = "Hello from C# and MailKit!";
        
       // message.Cc = "CarbonCopy@gmail.com";
       // message.Bcc = "BlankCarbonCopy@gmail.com";



        // 2. Build the message body (Supports HTML)
        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = "<h1>Testing</h1><p>This is a modern SMTP email.</p>",
            TextBody = "Testing: This is a modern SMTP email."
        };
        message.Body = bodyBuilder.ToMessageBody();
        

        // 3. Connect and send using SmtpClient
        using (var client = new SmtpClient())
        {
            try
            {
                // Connect to the provider's SMTP server (e.g., smtp.gmail.com)
                // SecureSocketOptions.StartTls is typically used for port 587
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                // Authenticate with your username and App Password
                await client.AuthenticateAsync("transmitter@smtp.gmail.com", "your_app_password");

                // Send the email
                await client.SendAsync(message);
                Console.WriteLine("Email sent successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
            finally
            {
                // Disconnect cleanly from the server
                await client.DisconnectAsync(true);
            }
        }
    }
}
