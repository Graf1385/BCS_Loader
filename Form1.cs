using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BCS_Loader
{
    public partial class Form1 : Form
    {
        private bool _connected = false;

        public Form1()
        {
            InitializeComponent();
            InitIcons();
        }

        private void InitIcons()
        {
            btnConnect.Image = MakeConnectIcon(false);
            btnSources.Image = MakeGearIcon();
            btnAdd.Image = MakePlusIcon();
            btnDelete.Image = MakeMinusIcon();
            btnEdit.Image = MakePencilIcon();
        }

        private static Bitmap MakeConnectIcon(bool on)
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var c = on ? Color.FromArgb(0, 180, 0) : Color.FromArgb(140, 140, 140);
                g.FillEllipse(new SolidBrush(c), 2, 2, 16, 16);
                using (var p = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    if (on)
                    {
                        g.DrawLine(p, 6, 10, 8, 13);
                        g.DrawLine(p, 8, 13, 14, 7);
                    }
                    else
                    {
                        g.DrawLine(p, 7, 7, 13, 13);
                        g.DrawLine(p, 13, 7, 7, 13);
                    }
                }
            }
            return b;
        }

        private static Bitmap MakeGearIcon()
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var c = Color.FromArgb(80, 80, 80);
                using (var br = new SolidBrush(c))
                using (var p = new Pen(c, 3f))
                {
                    g.DrawEllipse(p, 3, 3, 14, 14);
                    g.FillEllipse(Brushes.White, 7, 7, 6, 6);
                    g.DrawEllipse(new Pen(c, 1.5f), 7, 7, 6, 6);
                    g.FillRectangle(br, 8, 0, 4, 3);
                    g.FillRectangle(br, 8, 17, 4, 3);
                    g.FillRectangle(br, 0, 8, 3, 4);
                    g.FillRectangle(br, 17, 8, 3, 4);
                }
            }
            return b;
        }

        private static Bitmap MakePlusIcon()
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var p = new Pen(Color.FromArgb(0, 160, 0), 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(p, 10, 3, 10, 17);
                    g.DrawLine(p, 3, 10, 17, 10);
                }
            }
            return b;
        }

        private static Bitmap MakeMinusIcon()
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var p = new Pen(Color.FromArgb(200, 0, 0), 2.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    g.DrawLine(p, 3, 10, 17, 10);
                }
            }
            return b;
        }

        private static Bitmap MakePencilIcon()
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var p = new Pen(Color.FromArgb(0, 100, 200), 1.5f))
                {
                    var body = new Point[] {
                        new Point(4, 16), new Point(4, 12),
                        new Point(13, 3), new Point(17, 7),
                        new Point(8, 16), new Point(4, 16)
                    };
                    g.DrawLines(p, body);
                    g.DrawLine(p, 4, 12, 8, 16);
                }
            }
            return b;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            _connected = !_connected;
            btnConnect.Image = MakeConnectIcon(_connected);
            btnConnect.ToolTipText = _connected ? "Отключить" : "Подключить";
        }

        private void btnSources_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Настройка источников — в разработке", "BCS Loader",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
