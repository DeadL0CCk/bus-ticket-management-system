using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace BusTicketingSystem.Controls
{
    public enum SeatState
    {
        Available,
        Selected,
        Taken
    }

    /// <summary>
    /// Custom-painted seat tile displaying an upright tinted seat icon in the upper
    /// 34px strip and the seat code in the lower 16px strip. Controls shorter than
    /// 40px render as icon-only legend swatches.
    /// </summary>
    public sealed class SeatButton : Button
    {
        private const string IconResourceSuffix = "car-seat.png";
        private const int TileCornerRadius = 6;
        private const int LegendCornerRadius = 4;
        private const int IconAreaHeight = 34;
        private const int LabelAreaHeight = 16;
        private const int LegendHeightLimit = 40;

        // Available palette
        private static readonly Color AvailableTileColor = Color.White;
        private static readonly Color AvailableHoverTileColor = Color.FromArgb(239, 246, 255); // #EFF6FF
        private static readonly Color AvailableBorderColor = Color.FromArgb(203, 213, 225);    // #CBD5E1
        private static readonly Color AvailableIconColor = Color.FromArgb(30, 41, 59);       // #1E293B
        private static readonly Color AvailableTextColor = Color.FromArgb(15, 23, 42);       // #0F172A

        // Selected palette
        private static readonly Color SelectedTileColor = Color.FromArgb(29, 78, 216);       // #1D4ED8
        private static readonly Color SelectedBorderColor = Color.FromArgb(30, 64, 175);     // #1E40AF
        private static readonly Color SelectedIconColor = Color.White;
        private static readonly Color SelectedTextColor = Color.White;

        // Taken palette
        private static readonly Color TakenTileColor = Color.FromArgb(241, 245, 249);        // #F1F5F9
        private static readonly Color TakenBorderColor = Color.FromArgb(226, 232, 240);      // #E2E8F0
        private static readonly Color TakenIconColor = Color.FromArgb(148, 163, 184);        // #94A3B8
        private static readonly Color TakenTextColor = Color.FromArgb(100, 116, 139);        // #64748B

        // Pre-cached base and tinted icons created once for the process.
        private static readonly Bitmap? BaseIcon = LoadBaseIcon();
        private static readonly Bitmap? IconAvailable = CreateTintedIcon(BaseIcon, AvailableIconColor);
        private static readonly Bitmap? IconSelected = CreateTintedIcon(BaseIcon, SelectedIconColor);
        private static readonly Bitmap? IconTaken = CreateTintedIcon(BaseIcon, TakenIconColor);

        private SeatState _seatState = SeatState.Available;
        private bool _isHovered;
        private bool _isPressed;

        public SeatButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            SetStyle(ControlStyles.Selectable, false);

            BackColor = Color.Transparent;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Size = new Size(46, 54);
            TabStop = false;
            UseVisualStyleBackColor = false;
        }

        /// <summary>Raised after <see cref="SeatState"/> changes so tooltips stay synchronized.</summary>
        public event EventHandler? SeatStateChanged;

        [DefaultValue(SeatState.Available)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public SeatState SeatState
        {
            get => _seatState;
            set
            {
                if (_seatState == value)
                {
                    return;
                }

                _seatState = value;
                Enabled = value != SeatState.Taken;
                Cursor = value == SeatState.Available ? Cursors.Hand : Cursors.Default;
                Invalidate();
                SeatStateChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            SetHovered(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHovered(false);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);

            if (_seatState == SeatState.Available)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);

            if (_isPressed)
            {
                _isPressed = false;
                Invalidate();
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (!Enabled)
            {
                _isHovered = false;
                _isPressed = false;
            }

            Invalidate();
        }

        private void SetHovered(bool hovered)
        {
            if (_isHovered == hovered || _seatState != SeatState.Available)
            {
                return;
            }

            _isHovered = hovered;
            if (!hovered)
            {
                _isPressed = false;
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            // Full custom paint: skip base.OnPaint to prevent overlapping default Button text/fills.
            Graphics g = pevent.Graphics;
            g.Clear(SurfaceColor);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Rectangle tileBounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            int radius = Height < LegendHeightLimit ? LegendCornerRadius : TileCornerRadius;

            using (GraphicsPath path = CreateRoundedPath(tileBounds, radius))
            {
                using var fillBrush = new SolidBrush(GetTileColor());
                g.FillPath(fillBrush, path);

                using var borderPen = new Pen(GetBorderColor(), 1F);
                g.DrawPath(borderPen, path);
            }

            if (Height < LegendHeightLimit)
            {
                DrawIconOnly(g);
                return;
            }

            int pressOffset = _isPressed ? 1 : 0;

            Rectangle iconArea = new Rectangle(3, 2 + pressOffset, Math.Max(1, Width - 6), IconAreaHeight - 4);
            DrawSeatIcon(g, GetIconBounds(iconArea), GetStateIcon());

            if (string.IsNullOrEmpty(Text))
            {
                return;
            }

            Rectangle labelBounds = new Rectangle(
                0,
                Math.Max(IconAreaHeight, Height - LabelAreaHeight - 2) + pressOffset,
                Width,
                LabelAreaHeight);

            DrawLabel(g, Text, labelBounds, GetTextColor());
        }

        private void DrawIconOnly(Graphics g)
        {
            Rectangle bounds = new Rectangle(
                3,
                2,
                Math.Max(1, Width - 6),
                Math.Max(1, Height - 4));

            DrawSeatIcon(g, GetIconBounds(bounds), GetStateIcon());
        }

        private void DrawSeatIcon(Graphics g, Rectangle bounds, Bitmap? icon)
        {
            if (icon == null)
            {
                DrawFallbackSeat(g, bounds, GetFallbackIconColor());
                return;
            }

            g.DrawImage(icon, bounds);
        }

        private void DrawLabel(Graphics g, string text, Rectangle bounds, Color color)
        {
            using var brush = new SolidBrush(color);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.None
            };

            g.DrawString(text, Font, brush, bounds, format);
        }

        private Color GetTileColor()
        {
            return _seatState switch
            {
                SeatState.Selected => SelectedTileColor,
                SeatState.Taken => TakenTileColor,
                _ => (_isHovered || _isPressed) ? AvailableHoverTileColor : AvailableTileColor
            };
        }

        private Color GetBorderColor()
        {
            return _seatState switch
            {
                SeatState.Selected => SelectedBorderColor,
                SeatState.Taken => TakenBorderColor,
                _ => AvailableBorderColor
            };
        }

        private Color GetTextColor()
        {
            return _seatState switch
            {
                SeatState.Selected => SelectedTextColor,
                SeatState.Taken => TakenTextColor,
                _ => AvailableTextColor
            };
        }

        private Color GetFallbackIconColor()
        {
            return _seatState switch
            {
                SeatState.Selected => SelectedIconColor,
                SeatState.Taken => TakenIconColor,
                _ => AvailableIconColor
            };
        }

        private Bitmap? GetStateIcon()
        {
            return _seatState switch
            {
                SeatState.Selected => IconSelected,
                SeatState.Taken => IconTaken,
                _ => IconAvailable
            };
        }

        private Color SurfaceColor
        {
            get
            {
                for (Control? control = Parent; control != null; control = control.Parent)
                {
                    Color color = control.BackColor;
                    if (color.A == 255)
                    {
                        return color;
                    }
                }

                return Color.White;
            }
        }

        private static Rectangle GetIconBounds(Rectangle area)
        {
            if (BaseIcon == null)
            {
                return area;
            }

            float scale = Math.Min(
                (float)area.Width / BaseIcon.Width,
                (float)area.Height / BaseIcon.Height);

            int width = Math.Max(1, (int)Math.Round(BaseIcon.Width * scale));
            int height = Math.Max(1, (int)Math.Round(BaseIcon.Height * scale));

            return new Rectangle(
                area.X + ((area.Width - width) / 2),
                area.Y + ((area.Height - height) / 2),
                width,
                height);
        }

        private static void DrawFallbackSeat(Graphics g, Rectangle bounds, Color outlineColor)
        {
            Rectangle backrest = new Rectangle(
                bounds.X,
                bounds.Y,
                bounds.Width,
                Math.Max(1, (int)(bounds.Height * 0.62f)));

            Rectangle cushion = new Rectangle(
                bounds.X,
                bounds.Y + backrest.Height + 1,
                bounds.Width,
                Math.Max(1, bounds.Bottom - (bounds.Y + backrest.Height) - 1));

            using var pen = new Pen(outlineColor, 2F);
            g.DrawRectangle(pen, backrest);
            g.DrawRectangle(pen, cushion);
        }

        private static Bitmap? CreateTintedIcon(Bitmap? source, Color tint)
        {
            if (source == null)
            {
                return null;
            }

            var tinted = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(tinted))
            using (var attributes = new ImageAttributes())
            {
                var matrix = new ColorMatrix(new[]
                {
                    new float[] { 0F, 0F, 0F, 0F, 0F },
                    new float[] { 0F, 0F, 0F, 0F, 0F },
                    new float[] { 0F, 0F, 0F, 0F, 0F },
                    new float[] { 0F, 0F, 0F, 1F, 0F },
                    new[] { tint.R / 255F, tint.G / 255F, tint.B / 255F, 0F, 1F }
                });

                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                attributes.SetWrapMode(WrapMode.TileFlipXY);

                g.DrawImage(
                    source,
                    new Rectangle(0, 0, source.Width, source.Height),
                    0,
                    0,
                    source.Width,
                    source.Height,
                    GraphicsUnit.Pixel,
                    attributes);
            }

            return tinted;
        }

        private static Bitmap? LoadBaseIcon()
        {
            Assembly assembly = typeof(SeatButton).Assembly;

            try
            {
                string? resourceName = null;

                foreach (string name in assembly.GetManifestResourceNames())
                {
                    if (name.EndsWith(IconResourceSuffix, StringComparison.OrdinalIgnoreCase))
                    {
                        resourceName = name;
                        break;
                    }
                }

                if (resourceName != null)
                {
                    using Stream? stream = assembly.GetManifestResourceStream(resourceName);
                    if (stream != null)
                    {
                        using var loaded = new Bitmap(stream);
                        return new Bitmap(loaded);
                    }
                }
            }
            catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is ExternalException)
            {
                // Fall through to the file-based lookup below.
            }

            foreach (string? folder in new[] { Path.GetDirectoryName(assembly.Location), AppContext.BaseDirectory })
            {
                if (string.IsNullOrEmpty(folder))
                {
                    continue;
                }

                string candidate = Path.Combine(folder, "Assets", IconResourceSuffix);
                if (!File.Exists(candidate))
                {
                    continue;
                }

                try
                {
                    using var fileImage = new Bitmap(candidate);
                    return new Bitmap(fileImage);
                }
                catch (Exception ex) when (ex is IOException || ex is ArgumentException || ex is ExternalException)
                {
                    // Try the next folder.
                }
            }

            return null;
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diameter = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));

            if (diameter <= 1)
            {
                path.AddRectangle(rect);
                path.CloseFigure();
                return path;
            }

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
