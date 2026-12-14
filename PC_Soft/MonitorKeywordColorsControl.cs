using System.ComponentModel;
using System.Globalization;

namespace ESP8266_CmA
{
    public partial class MonitorKeywordColorsControl : UserControl
    {
        private const string DefaultTitleTextValue = "RX keyword colors";
        private const string DefaultInfoTextValue = "If more than one keyword matches an RX frame, only the first matching keyword from this list is used. Matching is case-insensitive and works on partial words too.";
        private const string DefaultAddButtonTextValue = "Add Keyword";
        private const string DefaultKeywordColumnHeaderTextValue = "Keyword";
        private const string DefaultColorColumnHeaderTextValue = "Color";
        private const string DefaultDeleteColumnHeaderTextValue = "";
        private const string DefaultDeleteButtonTextValue = "Delete";
        private const int DefaultHeaderRowHeightValue = 42;
        private const int DefaultInfoRowHeightValue = 40;
        private const int DefaultHeaderButtonColumnWidthValue = 160;
        private const int DefaultAddButtonWidthValue = 160;
        private const int DefaultAddButtonHeightValue = 38;
        private const int DefaultDeleteButtonHeightValue = 38;
        private const int DefaultKeywordColumnMinimumWidthValue = 120;
        private const int DefaultColorColumnWidthValue = 140;
        private const int DefaultDeleteColumnWidthValue = 160;

        private static readonly Color DefaultGridBackgroundColorValue = Color.White;
        private static readonly Color DefaultInfoForeColorValue = SystemColors.GrayText;
        private static readonly Color DefaultTitleForeColorValue = SystemColors.ControlText;
        private static readonly Font DefaultTitleFontValue = new("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
        private static readonly Color[] DefaultMonitorKeywordColors =
        [
            Color.Firebrick,
            Color.RoyalBlue,
            Color.ForestGreen,
            Color.DarkOrange,
            Color.MediumVioletRed,
            Color.SaddleBrown
        ];

        private readonly BindingList<MonitorKeywordColorRuleModel> _rules = [];
        private int _nextDefaultColorIndex;
        private int _hoveredDeleteRowIndex = -1;

        public MonitorKeywordColorsControl()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                InitializeRuleGrid();
            }
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Title shown above the keyword color rules.")]
        [DefaultValue(DefaultTitleTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string TitleText
        {
            get => lblMonitorKeywordColorsTitle.Text;
            set => lblMonitorKeywordColorsTitle.Text = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Helper text shown above the grid.")]
        [DefaultValue(DefaultInfoTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string InfoText
        {
            get => lblMonitorKeywordColorsInfo.Text;
            set => lblMonitorKeywordColorsInfo.Text = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Text shown on the add-keyword button.")]
        [DefaultValue(DefaultAddButtonTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string AddButtonText
        {
            get => btnAddMonitorKeywordColor.Text;
            set => btnAddMonitorKeywordColor.Text = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Background color used by the rules grid.")]
        [DefaultValue(typeof(Color), "White")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GridBackgroundColor
        {
            get => dgvMonitorKeywordColors.BackgroundColor;
            set => dgvMonitorKeywordColors.BackgroundColor = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Text color used by the helper label.")]
        [DefaultValue(typeof(Color), "GrayText")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color InfoForeColor
        {
            get => lblMonitorKeywordColorsInfo.ForeColor;
            set => lblMonitorKeywordColorsInfo.ForeColor = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Foreground color used by the title label.")]
        [DefaultValue(typeof(Color), "ControlText")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color TitleForeColor
        {
            get => lblMonitorKeywordColorsTitle.ForeColor;
            set => lblMonitorKeywordColorsTitle.ForeColor = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Font used by the title label.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Font TitleFont
        {
            get => lblMonitorKeywordColorsTitle.Font;
            set => lblMonitorKeywordColorsTitle.Font = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Header text used by the keyword column.")]
        [DefaultValue(DefaultKeywordColumnHeaderTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string KeywordColumnHeaderText
        {
            get => colMonitorKeyword.HeaderText;
            set => colMonitorKeyword.HeaderText = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Header text used by the color column.")]
        [DefaultValue(DefaultColorColumnHeaderTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string ColorColumnHeaderText
        {
            get => colMonitorKeywordColor.HeaderText;
            set => colMonitorKeywordColor.HeaderText = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Header text used by the delete column.")]
        [DefaultValue(DefaultDeleteColumnHeaderTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string DeleteColumnHeaderText
        {
            get => colMonitorKeywordDelete.HeaderText;
            set => colMonitorKeywordDelete.HeaderText = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Text shown on each delete button row.")]
        [DefaultValue(DefaultDeleteButtonTextValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string DeleteButtonText
        {
            get => colMonitorKeywordDelete.Text;
            set => colMonitorKeywordDelete.Text = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Absolute height of the title/header row.")]
        [DefaultValue(DefaultHeaderRowHeightValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int HeaderRowHeight
        {
            get => GetAbsoluteRowHeight(tableLayoutMain, 0, DefaultHeaderRowHeightValue);
            set => SetAbsoluteRowHeight(tableLayoutMain, 0, value, 24);
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Absolute height of the helper/info row.")]
        [DefaultValue(DefaultInfoRowHeightValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int InfoRowHeight
        {
            get => GetAbsoluteRowHeight(tableLayoutMain, 1, DefaultInfoRowHeightValue);
            set => SetAbsoluteRowHeight(tableLayoutMain, 1, value, 24);
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Absolute width of the header column that contains the add button.")]
        [DefaultValue(DefaultHeaderButtonColumnWidthValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int HeaderButtonColumnWidth
        {
            get => GetAbsoluteColumnWidth(tableLayoutHeader, 1, DefaultHeaderButtonColumnWidthValue);
            set => SetAbsoluteColumnWidth(tableLayoutHeader, 1, value, 60);
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Width of the add-keyword button.")]
        [DefaultValue(DefaultAddButtonWidthValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int AddButtonWidth
        {
            get => btnAddMonitorKeywordColor.Width;
            set => btnAddMonitorKeywordColor.Width = Math.Max(40, value);
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Height of the add-keyword button.")]
        [DefaultValue(DefaultAddButtonHeightValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int AddButtonHeight
        {
            get => btnAddMonitorKeywordColor.Height;
            set => btnAddMonitorKeywordColor.Height = Math.Max(24, value);
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Width of the color column.")]
        [DefaultValue(DefaultColorColumnWidthValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int ColorColumnWidth
        {
            get => colMonitorKeywordColor.Width;
            set => colMonitorKeywordColor.Width = Math.Max(40, value);
        }

        [Browsable(true)]
        [Category("Monitor Colors")]
        [Description("Width of the delete column.")]
        [DefaultValue(DefaultDeleteColumnWidthValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int DeleteColumnWidth
        {
            get => colMonitorKeywordDelete.Width;
            set => colMonitorKeywordDelete.Width = Math.Max(40, value);
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Auto-size mode of the keyword column.")]
        [DefaultValue(DataGridViewAutoSizeColumnMode.Fill)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DataGridViewAutoSizeColumnMode KeywordColumnAutoSizeMode
        {
            get => colMonitorKeyword.AutoSizeMode;
            set => colMonitorKeyword.AutoSizeMode = value;
        }

        [Browsable(true)]
        [Category("Monitor Colors - Layout")]
        [Description("Minimum width of the keyword column.")]
        [DefaultValue(DefaultKeywordColumnMinimumWidthValue)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int KeywordColumnMinimumWidth
        {
            get => colMonitorKeyword.MinimumWidth;
            set => colMonitorKeyword.MinimumWidth = Math.Max(20, value);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TableLayoutPanel RootLayout => tableLayoutMain;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TableLayoutPanel HeaderLayout => tableLayoutHeader;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Label TitleLabel => lblMonitorKeywordColorsTitle;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Label InfoLabel => lblMonitorKeywordColorsInfo;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Button AddKeywordButton => btnAddMonitorKeywordColor;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataGridView KeywordGrid => dgvMonitorKeywordColors;

        public void ResetTitleText() => TitleText = DefaultTitleTextValue;
        public bool ShouldSerializeTitleText() => !string.Equals(TitleText, DefaultTitleTextValue, StringComparison.Ordinal);

        public void ResetInfoText() => InfoText = DefaultInfoTextValue;
        public bool ShouldSerializeInfoText() => !string.Equals(InfoText, DefaultInfoTextValue, StringComparison.Ordinal);

        public void ResetAddButtonText() => AddButtonText = DefaultAddButtonTextValue;
        public bool ShouldSerializeAddButtonText() => !string.Equals(AddButtonText, DefaultAddButtonTextValue, StringComparison.Ordinal);

        public void ResetGridBackgroundColor() => GridBackgroundColor = DefaultGridBackgroundColorValue;
        public bool ShouldSerializeGridBackgroundColor() => GridBackgroundColor.ToArgb() != DefaultGridBackgroundColorValue.ToArgb();

        public void ResetInfoForeColor() => InfoForeColor = DefaultInfoForeColorValue;
        public bool ShouldSerializeInfoForeColor() => InfoForeColor.ToArgb() != DefaultInfoForeColorValue.ToArgb();

        public void ResetTitleForeColor() => TitleForeColor = DefaultTitleForeColorValue;
        public bool ShouldSerializeTitleForeColor() => TitleForeColor.ToArgb() != DefaultTitleForeColorValue.ToArgb();

        public void ResetTitleFont() => TitleFont = DefaultTitleFontValue;
        public bool ShouldSerializeTitleFont() => !TitleFont.Equals(DefaultTitleFontValue);

        public void ResetKeywordColumnHeaderText() => KeywordColumnHeaderText = DefaultKeywordColumnHeaderTextValue;
        public bool ShouldSerializeKeywordColumnHeaderText() => !string.Equals(KeywordColumnHeaderText, DefaultKeywordColumnHeaderTextValue, StringComparison.Ordinal);

        public void ResetColorColumnHeaderText() => ColorColumnHeaderText = DefaultColorColumnHeaderTextValue;
        public bool ShouldSerializeColorColumnHeaderText() => !string.Equals(ColorColumnHeaderText, DefaultColorColumnHeaderTextValue, StringComparison.Ordinal);

        public void ResetDeleteColumnHeaderText() => DeleteColumnHeaderText = DefaultDeleteColumnHeaderTextValue;
        public bool ShouldSerializeDeleteColumnHeaderText() => !string.Equals(DeleteColumnHeaderText, DefaultDeleteColumnHeaderTextValue, StringComparison.Ordinal);

        public void ResetDeleteButtonText() => DeleteButtonText = DefaultDeleteButtonTextValue;
        public bool ShouldSerializeDeleteButtonText() => !string.Equals(DeleteButtonText, DefaultDeleteButtonTextValue, StringComparison.Ordinal);

        public void ResetHeaderRowHeight() => HeaderRowHeight = DefaultHeaderRowHeightValue;
        public bool ShouldSerializeHeaderRowHeight() => HeaderRowHeight != DefaultHeaderRowHeightValue;

        public void ResetInfoRowHeight() => InfoRowHeight = DefaultInfoRowHeightValue;
        public bool ShouldSerializeInfoRowHeight() => InfoRowHeight != DefaultInfoRowHeightValue;

        public void ResetHeaderButtonColumnWidth() => HeaderButtonColumnWidth = DefaultHeaderButtonColumnWidthValue;
        public bool ShouldSerializeHeaderButtonColumnWidth() => HeaderButtonColumnWidth != DefaultHeaderButtonColumnWidthValue;

        public void ResetAddButtonWidth() => AddButtonWidth = DefaultAddButtonWidthValue;
        public bool ShouldSerializeAddButtonWidth() => AddButtonWidth != DefaultAddButtonWidthValue;

        public void ResetAddButtonHeight() => AddButtonHeight = DefaultAddButtonHeightValue;
        public bool ShouldSerializeAddButtonHeight() => AddButtonHeight != DefaultAddButtonHeightValue;

        public void ResetColorColumnWidth() => ColorColumnWidth = DefaultColorColumnWidthValue;
        public bool ShouldSerializeColorColumnWidth() => ColorColumnWidth != DefaultColorColumnWidthValue;

        public void ResetDeleteColumnWidth() => DeleteColumnWidth = DefaultDeleteColumnWidthValue;
        public bool ShouldSerializeDeleteColumnWidth() => DeleteColumnWidth != DefaultDeleteColumnWidthValue;

        public void ResetKeywordColumnAutoSizeMode() => KeywordColumnAutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        public bool ShouldSerializeKeywordColumnAutoSizeMode() => KeywordColumnAutoSizeMode != DataGridViewAutoSizeColumnMode.Fill;

        public void ResetKeywordColumnMinimumWidth() => KeywordColumnMinimumWidth = DefaultKeywordColumnMinimumWidthValue;
        public bool ShouldSerializeKeywordColumnMinimumWidth() => KeywordColumnMinimumWidth != DefaultKeywordColumnMinimumWidthValue;

        private void InitializeRuleGrid()
        {
            btnAddMonitorKeywordColor.Click -= BtnAddMonitorKeywordColor_Click;
            btnAddMonitorKeywordColor.Click += BtnAddMonitorKeywordColor_Click;

            dgvMonitorKeywordColors.CellClick -= MonitorKeywordColorGrid_CellClick;
            dgvMonitorKeywordColors.CellClick += MonitorKeywordColorGrid_CellClick;
            dgvMonitorKeywordColors.CellMouseEnter -= MonitorKeywordColorGrid_CellMouseEnter;
            dgvMonitorKeywordColors.CellMouseEnter += MonitorKeywordColorGrid_CellMouseEnter;
            dgvMonitorKeywordColors.CellMouseLeave -= MonitorKeywordColorGrid_CellMouseLeave;
            dgvMonitorKeywordColors.CellMouseLeave += MonitorKeywordColorGrid_CellMouseLeave;
            dgvMonitorKeywordColors.CellPainting -= MonitorKeywordColorGrid_CellPainting;
            dgvMonitorKeywordColors.CellPainting += MonitorKeywordColorGrid_CellPainting;
            dgvMonitorKeywordColors.CellFormatting -= MonitorKeywordColorGrid_CellFormatting;
            dgvMonitorKeywordColors.CellFormatting += MonitorKeywordColorGrid_CellFormatting;
            dgvMonitorKeywordColors.CellValidating -= MonitorKeywordColorGrid_CellValidating;
            dgvMonitorKeywordColors.CellValidating += MonitorKeywordColorGrid_CellValidating;
            dgvMonitorKeywordColors.RowsAdded -= MonitorKeywordColorGrid_RowsAdded;
            dgvMonitorKeywordColors.RowsAdded += MonitorKeywordColorGrid_RowsAdded;
            dgvMonitorKeywordColors.DataBindingComplete -= MonitorKeywordColorGrid_DataBindingComplete;
            dgvMonitorKeywordColors.DataBindingComplete += MonitorKeywordColorGrid_DataBindingComplete;
            colMonitorKeywordDelete.FlatStyle = FlatStyle.Flat;
            dgvMonitorKeywordColors.DataSource = _rules;
            ApplyDeleteButtonLayout();
        }

        public List<MonitorKeywordColorRuleModel> CaptureRules()
        {
            return _rules
                .Where(rule => !string.IsNullOrWhiteSpace(rule.Keyword))
                .Select(rule => new MonitorKeywordColorRuleModel
                {
                    Keyword = rule.Keyword.Trim(),
                    ColorArgb = rule.ColorArgb
                })
                .ToList();
        }

        public void ApplyRules(IEnumerable<MonitorKeywordColorRuleModel>? rules)
        {
            _rules.Clear();

            if (rules is null)
            {
                return;
            }

            foreach (MonitorKeywordColorRuleModel? rule in rules)
            {
                if (rule is null || string.IsNullOrWhiteSpace(rule.Keyword))
                {
                    continue;
                }

                _rules.Add(new MonitorKeywordColorRuleModel
                {
                    Keyword = rule.Keyword.Trim(),
                    ColorArgb = rule.ColorArgb
                });
            }

            ApplyDeleteButtonLayout();
        }

        public Color ResolveEntryColor(string payload)
        {
            foreach (MonitorKeywordColorRuleModel rule in _rules)
            {
                string keyword = rule.Keyword.Trim();
                if (keyword.Length == 0)
                {
                    continue;
                }

                if (payload.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return Color.FromArgb(rule.ColorArgb);
                }
            }

            return SystemColors.WindowText;
        }

        private void BtnAddMonitorKeywordColor_Click(object? sender, EventArgs e)
        {
            MonitorKeywordColorRuleModel newRule = new()
            {
                Keyword = string.Empty,
                ColorArgb = GetNextDefaultColor().ToArgb()
            };

            _rules.Add(newRule);

            int rowIndex = _rules.Count - 1;
            dgvMonitorKeywordColors.CurrentCell = dgvMonitorKeywordColors.Rows[rowIndex].Cells[0];
            dgvMonitorKeywordColors.BeginEdit(true);
        }

        private void MonitorKeywordColorGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= _rules.Count)
            {
                return;
            }

            MonitorKeywordColorRuleModel rule = _rules[e.RowIndex];
            string columnName = dgvMonitorKeywordColors.Columns[e.ColumnIndex].Name;

            if (string.Equals(columnName, "DeleteColumn", StringComparison.Ordinal))
            {
                _rules.RemoveAt(e.RowIndex);
                return;
            }

            if (!string.Equals(columnName, "ColorColumn", StringComparison.Ordinal))
            {
                return;
            }

            using ColorDialog colorDialog = new()
            {
                AllowFullOpen = true,
                FullOpen = true,
                Color = Color.FromArgb(rule.ColorArgb)
            };

            if (colorDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            rule.ColorArgb = colorDialog.Color.ToArgb();
            dgvMonitorKeywordColors.InvalidateRow(e.RowIndex);
        }

        private void MonitorKeywordColorGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= _rules.Count)
            {
                return;
            }

            if (string.Equals(dgvMonitorKeywordColors.Columns[e.ColumnIndex].Name, "DeleteColumn", StringComparison.Ordinal))
            {
                if (e.CellStyle is null)
                {
                    return;
                }

                bool isHovered = e.RowIndex == _hoveredDeleteRowIndex;
                e.CellStyle.BackColor = isHovered ? Color.LightSeaGreen : SystemColors.Control;
                e.CellStyle.SelectionBackColor = e.CellStyle.BackColor;
                e.CellStyle.ForeColor = isHovered ? Color.White : SystemColors.ControlText;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                return;
            }

            if (!string.Equals(dgvMonitorKeywordColors.Columns[e.ColumnIndex].Name, "ColorColumn", StringComparison.Ordinal))
            {
                return;
            }

            Color ruleColor = Color.FromArgb(_rules[e.RowIndex].ColorArgb);
            if (e.CellStyle is null)
            {
                return;
            }

            e.Value = FormatColor(ruleColor);
            e.CellStyle.BackColor = ruleColor;
            e.CellStyle.SelectionBackColor = ruleColor;
            e.CellStyle.ForeColor = GetContrastColor(ruleColor);
            e.CellStyle.SelectionForeColor = GetContrastColor(ruleColor);
            e.FormattingApplied = true;
        }

        private void MonitorKeywordColorGrid_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= _rules.Count)
            {
                return;
            }

            if (!string.Equals(dgvMonitorKeywordColors.Columns[e.ColumnIndex].DataPropertyName, nameof(MonitorKeywordColorRuleModel.Keyword), StringComparison.Ordinal))
            {
                return;
            }

            string keyword = Convert.ToString(e.FormattedValue, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            _rules[e.RowIndex].Keyword = keyword;
        }

        private void MonitorKeywordColorGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (!IsDeleteColumnCell(e.RowIndex, e.ColumnIndex))
            {
                return;
            }

            e.Handled = true;

            bool isHovered = e.RowIndex == _hoveredDeleteRowIndex;
            Color backColor = isHovered ? Color.LightSeaGreen : SystemColors.Control;
            Color foreColor = isHovered ? Color.White : SystemColors.ControlText;
            Rectangle buttonBounds = Rectangle.Inflate(e.CellBounds, -3, -3);

            if (e.Graphics is null)
            {
                return;
            }

            using SolidBrush backgroundBrush = new(dgvMonitorKeywordColors.BackgroundColor);
            e.Graphics.FillRectangle(backgroundBrush, e.CellBounds);

            using SolidBrush buttonBrush = new(backColor);
            e.Graphics.FillRectangle(buttonBrush, buttonBounds);

            using Pen borderPen = new(SystemColors.ControlDark);
            e.Graphics.DrawRectangle(borderPen, buttonBounds.X, buttonBounds.Y, buttonBounds.Width - 1, buttonBounds.Height - 1);

            TextRenderer.DrawText(
                e.Graphics,
                DeleteButtonText,
                e.CellStyle?.Font ?? dgvMonitorKeywordColors.Font,
                buttonBounds,
                foreColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            if ((e.PaintParts & DataGridViewPaintParts.Border) != 0)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);
            }
        }

        private void MonitorKeywordColorGrid_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (!IsDeleteColumnCell(e.RowIndex, e.ColumnIndex))
            {
                return;
            }

            _hoveredDeleteRowIndex = e.RowIndex;
            dgvMonitorKeywordColors.InvalidateCell(e.ColumnIndex, e.RowIndex);
        }

        private void MonitorKeywordColorGrid_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (!IsDeleteColumnCell(e.RowIndex, e.ColumnIndex))
            {
                return;
            }

            int previousRowIndex = _hoveredDeleteRowIndex;
            _hoveredDeleteRowIndex = -1;
            dgvMonitorKeywordColors.InvalidateCell(e.ColumnIndex, e.RowIndex);

            if (previousRowIndex >= 0 && previousRowIndex < dgvMonitorKeywordColors.Rows.Count && previousRowIndex != e.RowIndex)
            {
                dgvMonitorKeywordColors.InvalidateCell(e.ColumnIndex, previousRowIndex);
            }
        }

        private void MonitorKeywordColorGrid_RowsAdded(object? sender, DataGridViewRowsAddedEventArgs e)
        {
            ApplyDeleteButtonLayout();
        }

        private void MonitorKeywordColorGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplyDeleteButtonLayout();
        }

        private Color GetNextDefaultColor()
        {
            Color color = DefaultMonitorKeywordColors[_nextDefaultColorIndex % DefaultMonitorKeywordColors.Length];
            _nextDefaultColorIndex++;
            return color;
        }

        private void ApplyDeleteButtonLayout()
        {
            foreach (DataGridViewRow row in dgvMonitorKeywordColors.Rows)
            {
                if (!row.IsNewRow)
                {
                    row.Height = DefaultDeleteButtonHeightValue;
                }
            }
        }

        private bool IsDeleteColumnCell(int rowIndex, int columnIndex)
        {
            return rowIndex >= 0
                && columnIndex >= 0
                && columnIndex < dgvMonitorKeywordColors.Columns.Count
                && string.Equals(dgvMonitorKeywordColors.Columns[columnIndex].Name, "DeleteColumn", StringComparison.Ordinal);
        }

        private static int GetAbsoluteRowHeight(TableLayoutPanel layout, int rowIndex, int fallback)
        {
            if (rowIndex < 0 || rowIndex >= layout.RowStyles.Count)
            {
                return fallback;
            }

            return (int)Math.Round(layout.RowStyles[rowIndex].Height);
        }

        private static void SetAbsoluteRowHeight(TableLayoutPanel layout, int rowIndex, int value, int minimum)
        {
            if (rowIndex < 0 || rowIndex >= layout.RowStyles.Count)
            {
                return;
            }

            RowStyle rowStyle = layout.RowStyles[rowIndex];
            rowStyle.SizeType = SizeType.Absolute;
            rowStyle.Height = Math.Max(minimum, value);
        }

        private static int GetAbsoluteColumnWidth(TableLayoutPanel layout, int columnIndex, int fallback)
        {
            if (columnIndex < 0 || columnIndex >= layout.ColumnStyles.Count)
            {
                return fallback;
            }

            return (int)Math.Round(layout.ColumnStyles[columnIndex].Width);
        }

        private static void SetAbsoluteColumnWidth(TableLayoutPanel layout, int columnIndex, int value, int minimum)
        {
            if (columnIndex < 0 || columnIndex >= layout.ColumnStyles.Count)
            {
                return;
            }

            ColumnStyle columnStyle = layout.ColumnStyles[columnIndex];
            columnStyle.SizeType = SizeType.Absolute;
            columnStyle.Width = Math.Max(minimum, value);
        }

        private static string FormatColor(Color color)
        {
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        private static Color GetContrastColor(Color color)
        {
            double luminance = (0.299 * color.R) + (0.587 * color.G) + (0.114 * color.B);
            return luminance >= 140 ? Color.Black : Color.White;
        }
    }
}
