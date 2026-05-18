using System.Drawing;
using System.Drawing.Drawing2D;

namespace BCS_Loader
{
    static class Icons
    {
        public static Bitmap Connect(bool connected)
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var c = connected ? Color.FromArgb(0, 180, 0) : Color.FromArgb(140, 140, 140);
                g.FillEllipse(new SolidBrush(c), 2, 2, 16, 16);
                using (var p = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                {
                    if (connected)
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

        public static Bitmap Gear()
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                var c = Color.FromArgb(80, 80, 80);
                using (var br = new SolidBrush(c))
                using (var p  = new Pen(c, 3f))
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

        public static Bitmap Plus()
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

        public static Bitmap Minus()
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

        public static Bitmap Pencil()
        {
            var b = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(b))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var p = new Pen(Color.FromArgb(0, 100, 200), 1.5f))
                {
                    g.DrawLines(p, new System.Drawing.Point[] {
                        new System.Drawing.Point(4, 16), new System.Drawing.Point(4, 12),
                        new System.Drawing.Point(13, 3), new System.Drawing.Point(17, 7),
                        new System.Drawing.Point(8, 16), new System.Drawing.Point(4, 16)
                    });
                    g.DrawLine(p, 4, 12, 8, 16);
                }
            }
            return b;
        }
    }
}
