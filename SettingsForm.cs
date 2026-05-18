using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace BCS_Loader
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            txtIp.Text        = Settings.RemoteIp;
            numPort.Value     = Settings.RemotePort;
            numDelay.Value    = Settings.RemoteDelay;
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            btnTest.Enabled   = false;
            lblStatus.Text    = "Проверка...";
            lblStatus.ForeColor = Color.Gray;

            var ip   = txtIp.Text.Trim();
            var port = (int)numPort.Value;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                string result;
                Color  color;
                try
                {
                    var url = string.Format("http://{0}:{1}/api/health", ip, port);
                    var req = (HttpWebRequest)WebRequest.Create(url);
                    req.Timeout = 4000;
                    req.Method  = "GET";
                    using (var resp = (HttpWebResponse)req.GetResponse())
                    using (var sr   = new StreamReader(resp.GetResponseStream()))
                    {
                        var body = sr.ReadToEnd();
                        if ((int)resp.StatusCode == 200 && body.Contains("\"ok\":true"))
                        {
                            var ver = "";
                            var vi = body.IndexOf("\"version\":\"");
                            if (vi >= 0)
                            {
                                var vs = vi + 11;
                                var ve = body.IndexOf('"', vs);
                                if (ve > vs) ver = " v" + body.Substring(vs, ve - vs);
                            }
                            result = "Подключено — DrillMonitorWeb" + ver;
                            color  = Color.Green;
                        }
                        else
                        {
                            result = "Неизвестный сервер (HTTP " + (int)resp.StatusCode + ")";
                            color  = Color.OrangeRed;
                        }
                    }
                }
                catch (WebException ex)
                {
                    result = "Нет связи: " + ex.Message;
                    color  = Color.Red;
                }
                catch (Exception ex)
                {
                    result = "Ошибка: " + ex.Message;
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
