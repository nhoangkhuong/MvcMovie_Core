using System.Net;
using System.Net.Mail;

namespace _88243020270_NguyenHoangKhuong.Extension
{
    public class EmailServiceNew
    {
        public static async Task<bool> SendMailGoogleSmtp(
            string _from,
            string _to,
            string _subject,
            string _body,
            string _gmailsend,
            string _gmailpassword)
        {
            if (string.IsNullOrWhiteSpace(_gmailsend) ||
                string.IsNullOrWhiteSpace(_gmailpassword) ||
                _gmailsend.Contains("your-email") ||
                _gmailpassword.Contains("your-app-password"))
            {
                return false;
            }

            var cleanEmail = _gmailsend.Trim();
            var cleanPassword = _gmailpassword.Replace(" ", "").Trim();

            using var message = new MailMessage(_from.Trim(), _to.Trim(), _subject, _body)
            {
                BodyEncoding = System.Text.Encoding.UTF8,
                SubjectEncoding = System.Text.Encoding.UTF8,
                IsBodyHtml = true
            };
            message.ReplyToList.Add(new MailAddress(_from.Trim()));
            message.Sender = new MailAddress(_from.Trim());

            using var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Timeout = 15000
            };
            smtpClient.Credentials = new NetworkCredential(cleanEmail, cleanPassword);

            await smtpClient.SendMailAsync(message);
            return true;
        }
    }
}
