using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MdiTrafficLightApp
{
    public partial class LogForm : Form
    {
        public LogForm()
        {
            InitializeComponent();
        }

        public void AddLog(string message)
        {
            if (lstLog != null)
            {
                lstLog.Items.Add($"{DateTime.Now:HH:mm:ss} - {message}");
            }
        }
    }
}
