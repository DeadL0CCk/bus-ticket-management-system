using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using BusTicketingSystem.Entities;

namespace BusTicketingSystem.Controls
{
    /// <summary>
    /// Coach seat map container with a top "Front / Driver" header bar and AutoScroll
    /// support. Supports Designer-placed SeatButton controls as well as dynamic fallback
    /// rendering for 2+2 coaches or trips exceeding the Designer seat count.
    /// </summary>
    public sealed class SeatMapPanel : Panel
    {
        internal const int SeatWidth = 46;
        internal const int SeatHeight = 54;
        internal const int SeatGap = 8;
        internal const int AisleGap = 28;
        private const int TopSeatOffset = 40;
        private const int BottomScrollPadding = 12;

        private readonly DriverBarPanel _driverBar;
        private readonly ToolTip _toolTip = new();
        private readonly List<(SeatButton Button, int Row, int Column)> _dynamicSeats = new();
        private int _columnsPerRow = 4;
        private int _aisleAfterIndex = 2;

        public SeatMapPanel()
        {
            AutoScroll = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            _driverBar = new DriverBarPanel
            {
                Dock = DockStyle.Top,
                Name = "pnlDriverBar",
                TabIndex = 0
            };

            Controls.Add(_driverBar);
            ClientSizeChanged += (_, _) => RepositionDynamicSeats();
        }

        /// <summary>Raised when a dynamically rendered available seat control is clicked.</summary>
        public event EventHandler<SeatClickedEventArgs>? SeatClicked;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DriverBarModeText
        {
            get => _driverBar.ModeText;
            set => _driverBar.ModeText = value ?? string.Empty;
        }

        public void BindSeatToolTip(SeatButton seatButton)
        {
            ArgumentNullException.ThrowIfNull(seatButton);
            seatButton.SeatStateChanged += SeatButton_StateChanged;
            UpdateSeatToolTip(seatButton);
        }

        /// <summary>
        /// Removes dynamically generated fallback seats while keeping the driver bar
        /// and any Designer-placed SeatButton controls intact.
        /// </summary>
        public void ClearSeats()
        {
            _driverBar.ModeText = string.Empty;
            AutoScrollMinSize = Size.Empty;

            if (_dynamicSeats.Count == 0)
            {
                return;
            }

            SuspendLayout();
            try
            {
                foreach ((SeatButton button, _, _) in _dynamicSeats)
                {
                    button.SeatStateChanged -= SeatButton_StateChanged;
                    button.Click -= DynamicSeatButton_Click;
                    Controls.Remove(button);
                    button.Dispose();
                }

                _dynamicSeats.Clear();
            }
            finally
            {
                ResumeLayout();
            }
        }

        /// <summary>
        /// Dynamically renders seats in the requested bus-aisle layout below the
        /// Front / Driver header bar.
        /// </summary>
        public void RenderSeats(
            IEnumerable<Seat> seats,
            int columnsPerRow,
            int aisleAfterIndex,
            string modeText)
        {
            ArgumentNullException.ThrowIfNull(seats);
            if (columnsPerRow < 2)
            {
                throw new ArgumentOutOfRangeException(nameof(columnsPerRow));
            }

            if (aisleAfterIndex < 1 || aisleAfterIndex >= columnsPerRow)
            {
                throw new ArgumentOutOfRangeException(nameof(aisleAfterIndex));
            }

            ClearSeats();
            _columnsPerRow = columnsPerRow;
            _aisleAfterIndex = aisleAfterIndex;
            _driverBar.ModeText = modeText;

            var seatList = new List<Seat>(seats);

            SuspendLayout();
            try
            {
                for (int i = 0; i < seatList.Count; i++)
                {
                    int row = i / _columnsPerRow;
                    int col = i % _columnsPerRow;

                    Seat seat = seatList[i];
                    var seatButton = new SeatButton
                    {
                        Text = seat.SeatNo,
                        Tag = seat,
                        Size = new Size(SeatWidth, SeatHeight),
                        TabIndex = i,
                        SeatState = seat.IsBooked ? SeatState.Taken : SeatState.Available
                    };

                    BindSeatToolTip(seatButton);
                    if (!seat.IsBooked)
                    {
                        seatButton.Click += DynamicSeatButton_Click;
                    }

                    _dynamicSeats.Add((seatButton, row, col));
                    Controls.Add(seatButton);
                }

                RepositionDynamicSeats();
            }
            finally
            {
                ResumeLayout();
            }
        }

        private void RepositionDynamicSeats()
        {
            if (_dynamicSeats.Count == 0)
            {
                return;
            }

            int blockWidth = (_columnsPerRow * SeatWidth)
                + ((_columnsPerRow - 2) * SeatGap)
                + AisleGap;

            int startX = Math.Max(12, (ClientSize.Width - blockWidth) / 2);

            foreach ((SeatButton button, int row, int col) in _dynamicSeats)
            {
                int x = startX + (col * SeatWidth);
                if (col > 0)
                {
                    x += col >= _aisleAfterIndex
                        ? AisleGap + ((col - 1) * SeatGap)
                        : col * SeatGap;
                }

                int y = TopSeatOffset + (row * (SeatHeight + SeatGap));
                button.Location = new Point(x, y);
            }

            int maxRow = _dynamicSeats[^1].Row;
            int requiredHeight = TopSeatOffset + ((maxRow + 1) * SeatHeight) + (maxRow * SeatGap) + BottomScrollPadding;
            AutoScrollMinSize = new Size(0, requiredHeight);
        }

        private void SeatButton_StateChanged(object? sender, EventArgs e)
        {
            if (sender is SeatButton seatButton)
            {
                UpdateSeatToolTip(seatButton);
            }
        }

        public void UpdateSeatToolTip(SeatButton seatButton)
        {
            _toolTip.SetToolTip(seatButton, $"Seat {seatButton.Text} — {seatButton.SeatState}");
        }

        private void DynamicSeatButton_Click(object? sender, EventArgs e)
        {
            if (sender is not SeatButton seatButton || seatButton.Tag is not Seat seat || seat.IsBooked)
            {
                return;
            }

            SeatClicked?.Invoke(this, new SeatClickedEventArgs(seatButton, seat));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _toolTip.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    /// <summary>Carries the clicked seat and its control.</summary>
    public sealed class SeatClickedEventArgs : EventArgs
    {
        public SeatClickedEventArgs(SeatButton seatButton, Seat seat)
        {
            SeatButton = seatButton;
            Seat = seat;
        }

        public SeatButton SeatButton { get; }

        public Seat Seat { get; }
    }
}
