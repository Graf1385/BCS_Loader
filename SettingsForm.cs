using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using BCS_Loader.Services;

namespace BCS_Loader
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            txtIp.Text     = Settings.RemoteIp;
            numPort.Value  = Settings.RemotePort;
            numDelay.Value = Settings.RemoteDelay;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            btnTest.Enabled     = false;
            lblStatus.Text      = "Проверка...";
            lblStatus.ForeColor = Color.Gray;

            var ip   = txtIp.Text.Trim();
            var port = (int)numPort.Value;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                string result;
                Color  color;
                try
                {
                    var version = new DrillMonitorClient(ip, port).GetVersion();
                    result = "Подключено — DrillMonitorWeb" + (version != null ? " v" + version : "");
                    color  = Color.Green;
                }
                catch (Exception ex)
                {
                    result = "Нет связи: " + ex.Message;
                    color  = Color.Red;
                }

                Invoke(new Action(() =>
                {
                    lblStatus.Text      = result;
                    lblStatus.ForeColor = color;
                    btnTest.Enabled     = true;
                }));
            });
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Settings.RemoteIp    = txtIp.Text.Trim();
            Settings.RemotePort  = (int)numPort.Value;
            Settings.RemoteDelay = (int)numDelay.Value;
            Settings.Save();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
