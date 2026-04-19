using CompanyG02DAL.models;
using System.Net;
using System.Net.Mail;

namespace CompanyG02PL.Helpers
{
    public class EmailSettings
    {

        public static void SendEmail(Email email) {

            var smtp = new SmtpClient("smtp.gmail.com", 587);
            smtp.EnableSsl=true;
            smtp.Credentials = new NetworkCredential("deshaalazwak@gmail.com", "cuvvztmjrtesnlzt");
            smtp.Send("deshaalazwak@gmail.com", email.To, email.Subject, email.Body);
        }

    }
}
