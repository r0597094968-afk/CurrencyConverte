using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace CurrencyConverter.Forms
{
    internal static class Theme
    {
        public static readonly Color Canvas = Color.FromArgb(26, 26, 58);
        public static readonly Color Sidebar = Color.FromArgb(34, 30, 84);
        public static readonly Color Surface = Color.FromArgb(36, 38, 80);
        public static readonly Color Raised = Color.FromArgb(46, 48, 98);
        public static readonly Color Field = Color.FromArgb(24, 26, 56);
        public static readonly Color Ink = Color.FromArgb(236, 238, 255);
        public static readonly Color Muted = Color.FromArgb(162, 166, 208);
        public static readonly Color Navy = Color.FromArgb(44, 40, 104);
        public static readonly Color NavHover = Color.FromArgb(60, 54, 130);
        public static readonly Color Accent = Color.FromArgb(124, 58, 237);
        public static readonly Color AccentHover = Color.FromArgb(109, 40, 217);
        public static readonly Color Highlight = Color.FromArgb(56, 214, 240);
        public static readonly Color Selection = Color.FromArgb(88, 60, 190);
        public static readonly Color Line = Color.FromArgb(66, 68, 118);
        public static readonly Color Error = Color.FromArgb(248, 113, 113);
        public static readonly Font BodyFont = new Font("Segoe UI", 10.5f);
        public static readonly Font StrongFont = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        private static readonly Font TitleFont = new Font("Segoe UI", 24, FontStyle.Bold);
        private static readonly Font SectionFont = new Font("Segoe UI", 15, FontStyle.Bold);
        private static readonly Font ResultFont = new Font("Segoe UI", 22, FontStyle.Bold);

        public static string Date(DateTime date)
        {
            return date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        }

        public static string InlineDate(DateTime date)
        {
            return "\u200E" + Date(date) + "\u200E";
        }

        public static string Number(decimal value, string format = "F4")
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }

        public static void FormStyle(Form form)
        {
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.AutoScaleDimensions = new SizeF(96, 96);
            form.BackColor = Canvas;
            form.ForeColor = Ink;
            form.Font = BodyFont;
            form.RightToLeft = RightToLeft.Yes;
            form.RightToLeftLayout = false;
        }

        public static Label Label(string text, Color? color = null, bool bold = false)
        {
            return new Label
            {
                Text = text, ForeColor = color ?? Ink, Font = bold ? StrongFont : BodyFont,
                RightToLeft = RightToLeft.Yes, TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill, Margin = Padding.Empty, AutoEllipsis = true,
                BackColor = Color.Transparent
            };
        }

        public static Label Title(string text)
        {
            var label = Label(text);
            label.Font = TitleFont;
            return label;
        }

        public static Label Heading(string text, Color? color = null)
        {
            var label = Label(text, color);
            label.Font = SectionFont;
            return label;
        }

        public static Label Metric(string text)
        {
            var label = Label(text, Highlight);
            label.Font = ResultFont;
            label.RightToLeft = RightToLeft.No;
            label.TextAlign = ContentAlignment.MiddleRight;
            return label;
        }

        public static Button Button(string text, bool primary = true)
        {
            var button = new Button
            {
                Text = text, FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Accent : Raised, ForeColor = primary ? Color.White : Highlight,
                Dock = DockStyle.Fill, Margin = Padding.Empty, Font = StrongFont,
                Cursor = Cursors.Hand, RightToLeft = RightToLeft.Yes, UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = primary ? Accent : Line;
            button.FlatAppearance.MouseOverBackColor = primary ? AccentHover : Line;
            button.FlatAppearance.MouseDownBackColor = primary ? AccentHover : Navy;
            return button;
        }

        public static TextBox Input(string accessibleName, bool rightToLeft = true)
        {
            return new TextBox
            {
                AccessibleName = accessibleName, Dock = DockStyle.Fill,
                Font = SectionFont, BackColor = Field, ForeColor = Ink,
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = rightToLeft ? RightToLeft.Yes : RightToLeft.No,
                TextAlign = rightToLeft ? HorizontalAlignment.Left : HorizontalAlignment.Right,
                Margin = new Padding(0, 3, 0, 0)
            };
        }

        public static ComboBox Combo(string accessibleName)
        {
            return new ComboBox
            {
                AccessibleName = accessibleName, Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList, RightToLeft = RightToLeft.Yes,
                FlatStyle = FlatStyle.Flat, BackColor = Field, ForeColor = Ink,
                Font = BodyFont, IntegralHeight = true, Margin = new Padding(0, 7, 0, 0)
            };
        }

        public static TableLayoutPanel Layout(params float[] heights)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Margin = Padding.Empty, ColumnCount = 1,
                RowCount = heights.Length, GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                RightToLeft = RightToLeft.No, BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            foreach (var height in heights)
                layout.RowStyles.Add(height < 0
                    ? new RowStyle(SizeType.Percent, -height)
                    : new RowStyle(SizeType.Absolute, height));
            return layout;
        }

        public static TableLayoutPanel Columns(params float[] widths)
        {
            var layout = Layout(-100);
            layout.ColumnCount = widths.Length;
            layout.ColumnStyles.Clear();
            foreach (var width in widths)
                layout.ColumnStyles.Add(width < 0
                    ? new ColumnStyle(SizeType.Percent, -width)
                    : new ColumnStyle(SizeType.Absolute, width));
            return layout;
        }

        public static Panel Card(Control content, int padding = 18)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill, Padding = new Padding(padding), Margin = Padding.Empty,
                BackColor = Surface
            };
            panel.Paint += OutlineCard;
            content.Dock = DockStyle.Fill;
            panel.Controls.Add(content);
            return panel;
        }

        private static void OutlineCard(object sender, PaintEventArgs e)
        {
            var bounds = ((Panel)sender).ClientRectangle;
            if (bounds.Width > 0 && bounds.Height > 0)
            {
                using (var pen = new Pen(Line))
                    e.Graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
            }
        }

        public static DataGridView Grid(string accessibleName)
        {
            var grid = new DataGridView
            {
                AccessibleName = accessibleName, Dock = DockStyle.Fill, Margin = Padding.Empty,
                RightToLeft = RightToLeft.Yes, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToOrderColumns = false, AllowUserToResizeRows = false,
                AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Surface, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                ColumnHeadersHeight = 40,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                EnableHeadersVisualStyles = false, GridColor = Line, MultiSelect = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.RowTemplate.Height = 34;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Highlight;
            grid.ColumnHeadersDefaultCellStyle.Font = StrongFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Highlight;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Raised;
            grid.CellFormatting += FormatNumberCell;
            return grid;
        }

        private static void FormatNumberCell(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value is decimal number && !string.IsNullOrEmpty(e.CellStyle.Format))
            {
                e.Value = "\u200E" + number.ToString(e.CellStyle.Format, CultureInfo.InvariantCulture);
                e.FormattingApplied = true;
            }
        }

        public static DataGridViewTextBoxColumn Column(string propertyName, string header, float fillWeight, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = propertyName, DataPropertyName = propertyName, HeaderText = header,
                FillWeight = fillWeight, SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (format != null)
                column.DefaultCellStyle.Format = format;
            return column;
        }

        public static void Message(IWin32Window owner, string title, string text, MessageBoxIcon icon)
        {
            MessageBox.Show(owner, text, title, MessageBoxButtons.OK, icon, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }
    }

}
