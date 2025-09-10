using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;

namespace ImageCapture3
{
    public partial class Form1 : Form
    {
        SerialPort sp;
        bool isConnect = false;
        public Form1()
        {
            InitializeComponent();
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (sp != null)
            {
                sp.Close();
            }
            sp = new SerialPort("COM1", 11520, Parity.None, 8, StopBits.One);
        }
        private void btnConnectCOM_Click(object sender, EventArgs e)
        {
            if (!isConnect)
            {
                try
                {
                    btnConnectCOM.BackColor = Color.Green;
                    btnConnectCOM.Text = "Connected";
                    sp.Open();
                }
                catch (Exception ex)
                {
                    //listbox log
                }
            }
            else
            {
                try
                {
                    btnConnectCOM.BackColor = SystemColors.ControlLightLight;
                    btnConnectCOM.Text = "Connect";
                } catch(Exception ex)
                {

                }
            }
            
        }
    }
}
