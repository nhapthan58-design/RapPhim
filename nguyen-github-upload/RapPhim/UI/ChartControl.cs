using System.Drawing.Drawing2D;

namespace RapPhim.UI
{
    public enum ChartKind { Column, Pie }

    /// <summary>
    /// Custom control that draws a column chart or a pie chart with GDI+ (no external library).
    /// </summary>
    public class ChartControl : Control
    {
        private List<(string Label, decimal Value)> _data = new();
        private ChartKind _kind = ChartKind.Column;
        private string _title = string.Empty;

        private static readonly Color[] Palette =
        {
            Color.FromArgb(225, 29, 72),   // red
            Color.FromArgb(59, 130, 246),  // blue
            Color.FromArgb(34, 197, 94),   // green
            Color.FromArgb(234, 179, 8),   // yellow
            Color.FromArgb(168, 85, 247),  // purple
            Color.FromArgb(249, 115, 22),  // orange
            Color.FromArgb(20, 184, 166),  // teal
            Color.FromArgb(236, 72, 153)   // pink
        };

        public ChartControl()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(24, 24, 28);
            ForeColor = Color.FromArgb(244, 244, 245);
            Font = new Font("Segoe UI", 9F);
        }

        /// <summary>Sets the data and redraws the chart.</summary>
        public void SetData(IEnumerable<(string Label, decimal Value)> data, ChartKind kind, string title)
        {
            _data = data.ToList();
            _kind = kind;
            _title = title;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            using var textBrush = new SolidBrush(ForeColor);
            using (var titleFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            {
                g.DrawString(_title, titleFont, textBrush, 12, 8);
            }

            var area = new Rectangle(12, 40, Width - 24, Height - 52);
            if (area.Width < 60 || area.Height < 60) return;

            if (_data.Count == 0 || _data.All(x => x.Value <= 0))
            {
                using var centered = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                using var grayBrush = new SolidBrush(Color.FromArgb(161, 161, 170));
                g.DrawString("No data to display", Font, grayBrush, area, centered);
                return;
            }

            if (_kind == ChartKind.Column) DrawColumns(g, area);
            else DrawPie(g, area);
        }

        // ================= COLUMN CHART =================
        private void DrawColumns(Graphics g, Rectangle area)
        {
            const int leftMargin = 58;
            const int bottomMargin = 38;

            var plot = new Rectangle(area.Left + leftMargin, area.Top + 6,
                                     area.Width - leftMargin, area.Height - bottomMargin - 6);
            if (plot.Width <= 20 || plot.Height <= 20) return;

            decimal max = _data.Max(x => x.Value);

            using var gridPen = new Pen(Color.FromArgb(63, 63, 70));
            using var grayBrush = new SolidBrush(Color.FromArgb(161, 161, 170));
            using var rightAligned = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center
            };

            // Horizontal grid lines + Y axis labels (5 ticks)
            for (int i = 0; i <= 4; i++)
            {
                int y = plot.Bottom - plot.Height * i / 4;
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                g.DrawString(ShortenNumber(max * i / 4), Font, grayBrush,
                    new RectangleF(area.Left, y - 10, leftMargin - 6, 20), rightAligned);
            }

            float slot = (float)plot.Width / _data.Count;
            float barWidth = Math.Min(slot * 0.65f, 60f);
            int labelStep = Math.Max(1, (int)Math.Ceiling(56f / slot)); // skip some labels when there are many bars

            using var barBrush = new SolidBrush(Palette[0]);
            using var centered = new StringFormat
            {
                Alignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };

            for (int i = 0; i < _data.Count; i++)
            {
                float centerX = plot.Left + slot * (i + 0.5f);
                float barHeight = (float)(_data[i].Value / max) * plot.Height;

                if (barHeight >= 1f)
                {
                    g.FillRectangle(barBrush, centerX - barWidth / 2, plot.Bottom - barHeight, barWidth, barHeight);
                }

                if (i % labelStep == 0)
                {
                    float labelWidth = slot * labelStep;
                    g.DrawString(_data[i].Label, Font, grayBrush,
                        new RectangleF(centerX - labelWidth / 2, plot.Bottom + 4, labelWidth, bottomMargin - 4), centered);
                }
            }
        }

        // ================= PIE CHART =================
        private void DrawPie(Graphics g, Rectangle area)
        {
            var items = _data.Where(x => x.Value > 0).ToList();
            decimal total = items.Sum(x => x.Value);

            int legendWidth = Math.Min(230, area.Width / 2);
            int diameter = Math.Min(area.Width - legendWidth - 10, area.Height);
            if (diameter < 40) return;

            var pieBounds = new Rectangle(area.Left, area.Top + (area.Height - diameter) / 2,
                                          diameter, diameter);

            using var borderPen = new Pen(BackColor, 2f);
            float startAngle = -90f;
            for (int i = 0; i < items.Count; i++)
            {
                float sweep = (float)(items[i].Value / total * 360m);
                using var brush = new SolidBrush(Palette[i % Palette.Length]);
                g.FillPie(brush, pieBounds, startAngle, sweep);
                g.DrawPie(borderPen, pieBounds, startAngle, sweep);
                startAngle += sweep;
            }

            // Legend on the right: color box + label + percentage
            using var textBrush = new SolidBrush(ForeColor);
            using var format = new StringFormat
            {
                FormatFlags = StringFormatFlags.NoWrap,
                Trimming = StringTrimming.EllipsisCharacter,
                LineAlignment = StringAlignment.Center
            };

            int legendX = pieBounds.Right + 16;
            int maxRows = Math.Max(1, area.Height / 24);
            for (int i = 0; i < items.Count && i < maxRows; i++)
            {
                int y = area.Top + i * 24;
                using var brush = new SolidBrush(Palette[i % Palette.Length]);
                g.FillRectangle(brush, legendX, y + 6, 12, 12);

                string text = $"{items[i].Label} ({items[i].Value / total:P1})";
                g.DrawString(text, Font, textBrush,
                    new RectangleF(legendX + 20, y, legendWidth - 20, 24), format);
            }
        }

        // 1_500_000 -> "1.5M", 25_000 -> "25k"
        private static string ShortenNumber(decimal value) =>
            value >= 1_000_000m ? $"{value / 1_000_000m:0.#}M"
            : value >= 1_000m ? $"{value / 1_000m:0.#}k"
            : $"{value:0}";
    }
}