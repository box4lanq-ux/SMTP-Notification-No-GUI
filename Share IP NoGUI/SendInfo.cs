using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace SMTPMessNoGui
{
    class SendInfo
    {
        MailMessage _mailMessage = new MailMessage();
        public SendInfo()
        {
            
        }

        public void CreateEmail(string message)
        {
            if (!Internet.IsConnectedToInternet())
                return;
            var settings = new Settings();
           
            _mailMessage.From = settings.Read(Keys.EmailWord, Keys.FromWord, "FromEMail");
            _mailMessage.To = settings.Read(Keys.EmailWord, Keys.ToWord1, Keys.EmptyValue);
            _mailMessage.To2 = settings.Read(Keys.EmailWord, Keys.ToWord2, Keys.EmptyValue);
            _mailMessage.Subject = message;
            _mailMessage.MailType = MailEncodingType.HTML;
            _mailMessage.MailPriority = MailSendPriority.NORMAL;
            _mailMessage.Message = message;

        }

        public void Send()
        {
            SendEmail(_mailMessage);
        }


        private void SendEmail(object mail_msg)
        {
            
            MailMessage mess = (MailMessage)mail_msg;
            if(mess.To==Keys.EmptyValue)
                return;

            MailAddress to = new MailAddress(mess.To);

            MailAddress from = new MailAddress(mess.From);

            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage(from, to);
            
            if(mess.To2!=Keys.EmptyValue)
                mail.To.Add(new MailAddress(mess.To2));

            mail.Subject = mess.Subject;

            mail.Body = mess.Message;

            var settings = new Settings();
            string portTxt = settings.Read(Keys.SmtpWord, Keys.SmtpPortWord, "587");
            int port = int.Parse(portTxt);
            string server = settings.Read(Keys.SmtpWord, Keys.SmtpSrvWord, "smtp.gmail.com");
            string userName = settings.Read(Keys.SmtpWord, Keys.SmtpUserWord, "XXXXXX@gmail.com");
            string password = settings.Read(Keys.SmtpWord, Keys.SmtpPswdWord, "XXXXXXXX");

            System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
            smtp.Host = server;
            smtp.Port = port;

            smtp.Credentials = new NetworkCredential(userName, password);
            smtp.EnableSsl = true;
            
            smtp.Send(mail);
            settings.Write(Keys.SmtpWord, Keys.SmtpSendedWord, DateTime.Now.ToString());
        }

    }
}
