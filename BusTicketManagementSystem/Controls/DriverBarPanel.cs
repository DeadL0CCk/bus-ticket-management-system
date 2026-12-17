using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace BusTicketingSystem.Controls
{
    /// <summary>
    /// Light-gray bar at the front of the coach. Draws the "Front / Driver" text
    /// and a steering wheel in OnPaint, so the design surface shows it too.
    /// </summary>
    public sealed class DriverBarPanel : Panel
    {
        private static readonly Font DriverBarFont =
            new("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);

        private string _modeText = string.Empty;

        public DriverBarPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            BackColor = Color.FromArgb(229, 231, 235);
            Height = 30;
        }

        /// <summary>Layout mode shown after the title, for example "1+2".</summary>
        [System.ComponentModel.DefaultValue("")]
        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Visible)]
        public string ModeText
        {
            get => _modeText;
            set
            {
                string mode = value ?? string.Empty;
                if (_modeText == mode)
                {
                    return;
                }

                _modeText = mode;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            string label = string.IsNullOrEmpty(_modeText)
                ? "Front / Driver"
                : $"Front / Driver  •  {_modeText}";

            using (var textBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                float textY = (Height - DriverBarFont.Height) / 2f;
                g.DrawString(label, DriverBarFont, textBrush, new PointF(10F, textY));
            }

            const int wheelSize = 20;
            int cx = Width - 24;
            int cy = Height / 2;
            using var wheelPen = new Pen(Color.FromArgb(51, 65, 85), 2F);

            var rim = new Rectangle(cx - (wheelSize / 2), cy - (wheelSize / 2), wheelSize, wheelSize);
            g.DrawEllipse(wheelPen, rim);
            g.DrawEllipse(wheelPen, cx - 3, cy - 3, 6, 6);

            int rimEdge = cx - (wheelSize / 2);
            int rimRight = cx + (wheelSize / 2);
            int rimBottom = cy + (wheelSize / 2);

            g.DrawLine(wheelPen, cx, cy + 3, cx, rimBottom);
            g.DrawLine(wheelPen, cx - 3, cy - 1, rimEdge + 1, cy - 5);
            g.DrawLine(wheelPen, cx + 3, cy - 1, rimRight - 1, cy - 5);
        }
    }
}
