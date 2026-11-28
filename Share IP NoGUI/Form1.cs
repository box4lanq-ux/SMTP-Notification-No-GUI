using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SMTPMessNoGui
{
    public partial class Form1 : Form
    {
        public string IP { get; set; }
        public string IniValue { get; set; }

        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }

        void Form1_Load(object sender, EventArgs e)
        {
            textBoxIP.Text = IP;
            textBoxIni.Text = IniValue;
        }
    }
}
