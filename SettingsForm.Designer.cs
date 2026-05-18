namespace BCS_Loader
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpRemote  = new System.Windows.Forms.GroupBox();
            this.lblStatus  = new System.Windows.Forms.Label();
            this.btnTest    = new System.Windows.Forms.Button();
            this.numDelay   = new System.Windows.Forms.NumericUpDown();
            this.numPort    = new System.Windows.Forms.NumericUpDown();
            this.txtIp      = new System.Windows.Forms.TextBox();
            this.lblDelay   = new System.Windows.Forms.Label();
            this.lblPort    = new System.Windows.Forms.Label();
            this.lblIp      = new System.Windows.Forms.Label();
            this.grpSources = new System.Windows.Forms.GroupBox();
            this.lblSourcesPlaceholder = new System.Windows.Forms.Label();
            this.btnOk      = new System.Windows.Forms.Button();
            this.btnCancel  = new System.Windows.Forms.Button();
            this.grpRemote.SuspendLayout();
            this.grpSources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // grpRemote
            this.grpRemote.Controls.Add(this.lblStatus);
            this.grpRemote.Controls.Add(this.btnTest);
            this.grpRemote.Controls.Add(this.numDelay);
            this.grpRemote.Controls.Add(this.numPort);
            this.grpRemote.Controls.Add(this.txtIp);
            this.grpRemote.Controls.Add(this.lblDelay);
            this.grpRemote.Controls.Add(this.lblPort);
            this.grpRemote.Controls.Add(this.lblIp);
            this.grpRemote.Location = new System.Drawing.Point(12, 12);
            this.grpRemote.Name = "grpRemote";
            this.grpRemote.Size = new System.Drawing.Size(460, 145);
            this.grpRemote.TabIndex = 0;
            this.grpRemote.TabStop = false;
            this.grpRemote.Text = "Удалённое табло DrillMonitorWeb";
            // lblIp
            this.lblIp.AutoSize = true;
            this.lblIp.Location = new System.Drawing.Point(10, 30);
            this.lblIp.Name = "lblIp";
            this.lblIp.Text = "IP-адрес:";
            // txtIp
            this.txtIp.Location = new System.Drawing.Point(150, 27);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(150, 20);
            this.txtIp.TabIndex = 1;
            // lblPort
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(10, 60);
            this.lblPort.Name = "lblPort";
            this.lblPort.Text = "Порт:";
            // numPort
            this.numPort.Location = new System.Drawing.Point(150, 57);
            this.numPort.Maximum = 65535;
            this.numPort.Minimum = 1;
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(80, 20);
            this.numPort.TabIndex = 2;
            this.numPort.Value = 3000;
            // lblDelay
            this.lblDelay.AutoSize = true;
            this.lblDelay.Location = new System.Drawing.Point(10, 90);
            this.lblDelay.Name = "lblDelay";
            this.lblDelay.Text = "Задержка между отправкой (мс):";
            // numDelay
            this.numDelay.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            this.numDelay.Location = new System.Drawing.Point(240, 87);
            this.numDelay.Maximum = 60000;
            this.numDelay.Minimum = 100;
            this.numDelay.Name = "numDelay";
            this.numDelay.Size = new System.Drawing.Size(80, 20);
            this.numDelay.TabIndex = 3;
            this.numDelay.Value = 1000;
            // btnTest
            this.btnTest.Location = new System.Drawing.Point(10, 113);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(140, 23);
            this.btnTest.TabIndex = 4;
            this.btnTest.Text = "Тест подключения";
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(160, 118);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "";
            // grpSources
            this.grpSources.Controls.Add(this.lblSourcesPlaceholder);
            this.grpSources.Location = new System.Drawing.Point(12, 165);
            this.grpSources.Name = "grpSources";
            this.grpSources.Size = new System.Drawing.Size(460, 80);
            this.grpSources.TabIndex = 5;
            this.grpSources.TabStop = false;
            this.grpSources.Text = "Источники данных";
            // lblSourcesPlaceholder
            this.lblSourcesPlaceholder.AutoSize = true;
            this.lblSourcesPlaceholder.ForeColor = System.Drawing.Color.Gray;
            this.lblSourcesPlaceholder.Location = new System.Drawing.Point(10, 30);
            this.lblSourcesPlaceholder.Name = "lblSourcesPlaceholder";
            this.lblSourcesPlaceholder.Text = "— в разработке —";
            // btnOk
            this.btnOk.Location = new System.Drawing.Point(316, 258);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 10;
            this.btnOk.Text = "OK";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(397, 258);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // SettingsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 293);
            this.Controls.Add(this.grpRemote);
            this.Controls.Add(this.grpSources);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Настройки";
            this.grpRemote.ResumeLayout(false);
            this.grpRemote.PerformLayout();
            this.grpSources.ResumeLayout(false);
            this.grpSources.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox grpRemote;
        private System.Windows.Forms.Label    lblIp;
        private System.Windows.Forms.TextBox  txtIp;
        private System.Windows.Forms.Label    lblPort;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label    lblDelay;
        private System.Windows.Forms.NumericUpDown numDelay;
        private System.Windows.Forms.Button   btnTest;
        private System.Windows.Forms.Label    lblStatus;
        private System.Windows.Forms.GroupBox grpSources;
        private System.Windows.Forms.Label    lblSourcesPlaceholder;
        private System.Windows.Forms.Button   btnOk;
        private System.Windows.Forms.Button   btnCancel;
    }
}
