using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Net;
using System.Net.Mail;

namespace WebApplication2mvc.Models
{
    public class clsEmailConfirm : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var fMail = "emgoogl6@gmail.com";
            var fPassword = "Qwertyuiop1234567890";


            var theMsg = new MailMessage();
            theMsg.From = new MailAddress(fMail);
            theMsg.To.Add(email);
            theMsg.Subject = subject;
            theMsg.Body = $"<html><body>{htmlMessage}</body></html>";
            theMsg.IsBodyHtml = true;

            var smtpClint = new SmtpClient("smtp.gmail.com")
            {
                EnableSsl = true,
                Port = 587,
                Credentials = new NetworkCredential(fMail, fPassword)
            };

            smtpClint.Send(theMsg);
        }
    }
    }

