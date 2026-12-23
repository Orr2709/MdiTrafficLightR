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
    public partial class LightChildForm : Form
    {
        private int _interval = 1000;

        public LightChildForm()
        {
            InitializeComponent();
            ResetLights();
        }

        private void tmrLight_Tick(object sender, EventArgs e)
        {
            if (lblRed.BackColor == Color.Red)
            {
                lblRed.BackColor = Color.Gray;
                lblYellow.BackColor = Color.Yellow;
                lblGreen.BackColor = Color.Gray;
                _interval = 1000;
            }
            else if (lblYellow.BackColor == Color.Yellow)
            {
                lblRed.BackColor = Color.Gray;
                lblYellow.BackColor = Color.Gray;
                lblGreen.BackColor = Color.Green;
                _interval = 2000;
            }
            else
            {
                lblRed.BackColor = Color.Red;
                lblYellow.BackColor = Color.Gray;
                lblGreen.BackColor = Color.Gray;
                _interval = 1000;
            }

            tmrLight.Interval = _interval;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            tmrLight.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            tmrLight.Stop();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            tmrLight.Stop();
            ResetLights();
        }

        private void ResetLights()
        {
            lblRed.BackColor = Color.Red;
            lblYellow.BackColor = Color.Gray;
            lblGreen.BackColor = Color.Gray;
            _interval = 1000;
            tmrLight.Interval = _interval;
        }

        private void LightChildForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrLight.Stop();
        }
    }
}
