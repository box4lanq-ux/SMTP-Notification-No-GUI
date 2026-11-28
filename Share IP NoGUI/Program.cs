using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;



namespace SMTPMessNoGui
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
           
           

            if(!Internet.IsConnectedToInternet())
                return;
            foreach (var s in args)
            {
                // share ip
                var sendInfo = new SendInfo();
                sendInfo.CreateEmail(s);
                if (args.Length == 0)
                    return;
                sendInfo.Send();
            }
        }
    }
}
