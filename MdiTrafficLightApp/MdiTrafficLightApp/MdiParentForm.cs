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
    public partial class MdiParentForm : Form
    {
        private int _count = 1;

        // שדות לשמירת מופעים פתוחים
        private ControlPanelForm _controlPanel;
        private LogForm _logForm;

        public MdiParentForm()
        {
            InitializeComponent();
            IsMdiContainer = true;
        }

        private void btnNewLight_Click(object sender, EventArgs e)
        {
            var child = new LightChildForm
            {
                MdiParent = this,
                Text = $"רמזור {_count++}"
            };
            child.Show();

            _logForm?.AddLog($"נפתח {child.Text}");
        }

        private void btnControlPanel_Click(object sender, EventArgs e)
        {
            if (_controlPanel == null || _controlPanel.IsDisposed)
            {
                _controlPanel = new ControlPanelForm();
                _controlPanel.Show(this); 
            }
            else
            {
                _controlPanel.BringToFront();
                _controlPanel.Focus();
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (var about = new AboutForm())
            {
                about.ShowDialog(this);
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            if (_logForm == null || _logForm.IsDisposed)
            {
                _logForm = new LogForm();
                _logForm.Show();
                _logForm.AddLog("יומן האירועים נפתח");
            }
            else
            {
                if (_logForm.WindowState == FormWindowState.Minimized)
                    _logForm.WindowState = FormWindowState.Normal;

                _logForm.BringToFront();
                _logForm.Focus();
            }
        }
    }
}
