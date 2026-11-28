using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SMTPMessNoGui
{
    public static class Keys
    {
        public static string AppName = System.Reflection.Assembly.GetEntryAssembly().GetName().Name;
        public static string EmptyValue = "-1";

        // words
        public static string ApplicationWord = "Application";
        public static string EmptyValWord = "Empty value";
        public static string NameWord = "Name";
        public static string IpWord = "IP";
        public static string InfoWord = "Info";
        public static string ChangedWord = "Changed";
        public static string EmailWord = "E-Mail";
        public static string FromWord = "From";
        public static string ToWord1 = "To1";
        public static string ToWord2 = "To2";
        public static string SubjWord = "Subject";
        //public static string BodyWord = "Body";
        public static string SmtpWord = "SMTP";
        public static string SmtpSrvWord = "server";
        public static string SmtpPortWord = "port";
        public static string SmtpUserWord = "user name";
        public static string SmtpPswdWord = "password";
        public static string SmtpSendedWord = "Sended";
    }
}
