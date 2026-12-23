namespace MdiTrafficLightApp
{
    partial class MdiParentForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnNewLight = new System.Windows.Forms.Button();
            this.btnControlPanel = new System.Windows.Forms.Button();
            this.btnAbout = new System.Windows.Forms.Button();
            this.btnLog = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnNewLight
            // 
            this.btnNewLight.Location = new System.Drawing.Point(637, 125);
            this.btnNewLight.Name = "btnNewLight";
            this.btnNewLight.Size = new System.Drawing.Size(75, 23);
            this.btnNewLight.TabIndex = 1;
            this.btnNewLight.Text = "רמזור חדש";
            this.btnNewLight.UseVisualStyleBackColor = true;
            this.btnNewLight.Click += new System.EventHandler(this.btnNewLight_Click);
            // 
            // btnControlPanel
            // 
            this.btnControlPanel.Location = new System.Drawing.Point(244, 125);
            this.btnControlPanel.Name = "btnControlPanel";
            this.btnControlPanel.Size = new System.Drawing.Size(199, 23);
            this.btnControlPanel.TabIndex = 2;
            this.btnControlPanel.Text = "Goto Control Panel";
            this.btnControlPanel.UseVisualStyleBackColor = true;
            this.btnControlPanel.Click += new System.EventHandler(this.btnControlPanel_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Location = new System.Drawing.Point(244, 172);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(199, 23);
            this.btnAbout.TabIndex = 3;
            this.btnAbout.Text = "Goto About Form";
            this.btnAbout.UseVisualStyleBackColor = true;
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
            // 
            // btnLog
            // 
            this.btnLog.Location = new System.Drawing.Point(244, 228);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(199, 23);
            this.btnLog.TabIndex = 4;
            this.btnLog.Text = "Goto Logs  Form";
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Click += new System.EventHandler(this.btnLog_Click);
            // 
            // MdiParentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.btnAbout);
            this.Controls.Add(this.btnControlPanel);
            this.Controls.Add(this.btnNewLight);
            this.IsMdiContainer = true;
            this.Name = "MdiParentForm";
            this.Text = "MdiParentForm";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnNewLight;
        private System.Windows.Forms.Button btnControlPanel;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnLog;
    }
}