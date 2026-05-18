using System;
using System.Collections.Generic;
using System.Windows.Forms;
using BCS_Loader.Models;
using BCS_Loader.Services;

namespace BCS_Loader
{
    public partial class Form1 : Form
    {
        private bool _connected = false;

        public Form1()
        {
            InitializeComponent();
            Settings.Load();
            btnConnect.Image       = Icons.Connect(false);
            btnSources.Image       = Icons.Gear();
            btnAdd.Image           = Icons.Plus();
            btnDelete.Image        = Icons.Minus();
            btnEdit.Image          = Icons.Pencil();
            btnConnect.ToolTipText = "Подключить";
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (_connected) { Disconnect(); return; }

            btnConnect.Enabled = false;
            var ip   = Settings.RemoteIp;
            var port = Settings.RemotePort;

            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                string error = null;
                List<IndicatorInfo> indicators = null;
                try
                {
                    indicators = new DrillMonitorClient(ip, port).GetActiveIndicators();
                }
                catch (Exception ex) { error = ex.Message; }

                Invoke(new Action(() =>
                {
                    btnConnect.Enabled = true;
                    if (error != null)
                    {
                        MessageBox.Show("Ошибка подключения:\n" + error, "BCS Loader",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Connect(indicators);
                }));
            });
        }

        private void Connect(List<IndicatorInfo> indicators)
        {
            _connected             = true;
            btnConnect.Image       = Icons.Connect(true);
            btnConnect.ToolTipText = "Отключить";
            grid.Rows.Clear();
            foreach (var ind in indicators)
                grid.Rows.Add(ind.Id, ind.HeaderText, "", "");
        }

        private void Disconnect()
        {
            _connected             = false;
            btnConnect.Image       = Icons.Connect(false);
            btnConnect.ToolTipText = "Подключить";
            grid.Rows.Clear();
        }

        private void btnSources_Click(object sender, EventArgs e)
        {
            using (var dlg = new SettingsForm())
                dlg.ShowDialog(this);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Добавить параметр — в разработке", "BCS Loader",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            MessageBox.Show("Удалить параметр — в разработке", "BCS Loader",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grid.SelectedRows.Count == 0) return;
            MessageBox.Show("Редактировать параметр — в разработке", "BCS Loader",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
