using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace SMTPMessNoGui
{
    public delegate void ConnectEventHandler(object sender, string Server, int Port);
    public delegate void AuthenticateEventHandler(object sender, string userName);
    public delegate void DisconnectEventHandler(object sender, string Server);
    public delegate void DataTransferEventHandler(object sender);


    public class SmtpClient
    {
        // Data Members
        private string smtpServer;
        private int smtpPort;
        private MailMessage mailMessage;
        private int timeOut;
        private string userName;
        private string password;
        private string errorMessage;


        private Socket tcp_Socket;
        private NetworkStream networkStream;
        private SslStream secureStream;


        //Custom Events

        //Event that fires when connection is establishing with target SMTP server.
        public event ConnectEventHandler ConnectionEstablishing;
        //Event that fires when connection established with target SMTP server.
        public event ConnectEventHandler ConnectionEstablished;
        //Event that fires when dicconnected with target SMTP server.
        public event DisconnectEventHandler Disconnected;
        //Event that fires when authentication has begun
        public event AuthenticateEventHandler AuthenticationBegan;
        //Event that fires when authentication finished successfully
        public event AuthenticateEventHandler AuthenticationFinished;
        //Event that fires when email data transfer has begun
        public event DataTransferEventHandler StartedDataTransfer;
        //Event that fires when email data transfer has ended
        public event DataTransferEventHandler EndedDataTransfer;


        // Constructors
        public SmtpClient()
        {
            this.SmtpServer = "";
            this.smtpPort = 25;
            this.timeOut = 60;
            this.userName = "";
            this.password = "";
            this.errorMessage = "";
        }

        public SmtpClient(string server)
        {
            this.smtpServer = server;
            this.smtpPort = 25;
            this.timeOut = 60;
            this.userName = "";
            this.password = "";
            this.errorMessage = "";
        }

        public SmtpClient(string server, int port)
        {
            this.smtpServer = server;
            this.smtpPort = port;
            this.timeOut = 60;
            this.userName = "";
            this.password = "";
            this.errorMessage = "";
        }


        //Event Raising Methods
        private void RaiseConnectionEstablishing(string smtpServer, int smtpPort)
        {
            if (ConnectionEstablishing != null)
            {
                ConnectionEstablishing(this, smtpServer, smtpPort);
            }
        }

        private void RaiseConnectionEstablished(string smtpServer, int smtpPort)
        {
            if (ConnectionEstablished != null)
            {
                ConnectionEstablished(this, smtpServer, smtpPort);
            }
        }

        private void RaiseDisconnected(string smtpServer)
        {
            if (Disconnected != null)
            {
                Disconnected(this, smtpServer);
            }
        }

        private void RaiseAuthenticationBegan(string userName)
        {
            if (AuthenticationBegan != null)
            {
                AuthenticationBegan(this, userName);
            }
        }

        private void RaiseAuthenticationFinished(string userName)
        {
            if (AuthenticationFinished != null)
            {
                AuthenticationFinished(this, userName);
            }
        }

        private void RaiseStartedDataTransfer()
        {
            if (StartedDataTransfer != null)
            {
                StartedDataTransfer(this);
            }
        }

        private void RaiseEndedDataTransfer()
        {
            if (EndedDataTransfer != null)
            {
                EndedDataTransfer(this);
            }
        }



        // Properties
        public string SmtpServer
        {
            get
            {
                return this.smtpServer;
            }
            set
            {
                this.smtpServer = value;
            }
        }

        public int SmtpPort
        {
            get
            {
                return this.smtpPort;
            }
            set
            {
                this.smtpPort = value;
            }
        }

        public int TimeOut
        {
            get
            {
                return this.timeOut;
            }
            set
            {
                this.timeOut = value;
            }
        }

        public string UserName
        {
            get
            {
                return this.userName;
            }
            set
            {
                this.userName = value;
            }
        }

        public string Password
        {
            get
            {
                return this.password;
            }
            set
            {
                this.password = value;
            }
        }

    }
}
