using System.ComponentModel;

namespace ESP8266_CmA
{
    partial class MonitorKeywordColorsControl
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutMain;
        private TableLayoutPanel tableLayoutHeader;
        private Label lblMonitorKeywordColorsTitle;
        private Button btnAddMonitorKeywordColor;
        private Label lblMonitorKeywordColorsInfo;
        private DataGridView dgvMonitorKeywordColors;
        private DataGridViewTextBoxColumn colMonitorKeyword;
        private DataGridViewTextBoxColumn colMonitorKeywordColor;
        private DataGridViewButtonColumn colMonitorKeywordDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            tableLayoutMain = new TableLayoutPanel();
            tableLayoutHeader = new TableLayoutPanel();
            lblMonitorKeywordColorsTitle = new Label();
            btnAddMonitorKeywordColor = new Button();
            lblMonitorKeywordColorsInfo = new Label();
            dgvMonitorKeywordColors = new DataGridView();
            colMonitorKeyword = new DataGridViewTextBoxColumn();
            colMonitorKeywordColor = new DataGridViewTextBoxColumn();
            colMonitorKeywordDelete = new DataGridViewButtonColumn();
            tableLayoutMain.SuspendLayout();
            tableLayoutHeader.SuspendLayout();
            ((ISupportInitialize)dgvMonitorKeywordColors).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutMain
            // 
            tableLayoutMain.ColumnCount = 1;
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutMain.Controls.Add(tableLayoutHeader, 0, 0);
            tableLayoutMain.Controls.Add(lblMonitorKeywordColorsInfo, 0, 1);
            tableLayoutMain.Controls.Add(dgvMonitorKeywordColors, 0, 2);
            tableLayoutMain.Dock = DockStyle.Fill;
            tableLayoutMain.Location = new Point(0, 0);
            tableLayoutMain.Margin = new Padding(0);
            tableLayoutMain.Name = "tableLayoutMain";
            tableLayoutMain.RowCount = 3;
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Size = new Size(1082, 382);
            tableLayoutMain.TabIndex = 0;
            // 
            // tableLayoutHeader
            // 
            tableLayoutHeader.ColumnCount = 2;
            tableLayoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutHeader.Controls.Add(lblMonitorKeywordColorsTitle, 0, 0);
            tableLayoutHeader.Controls.Add(btnAddMonitorKeywordColor, 1, 0);
            tableLayoutHeader.Dock = DockStyle.Fill;
            tableLayoutHeader.Location = new Point(0, 0);
            tableLayoutHeader.Margin = new Padding(0);
            tableLayoutHeader.Name = "tableLayoutHeader";
            tableLayoutHeader.RowCount = 1;
            tableLayoutHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutHeader.Size = new Size(1082, 42);
            tableLayoutHeader.TabIndex = 0;
            // 
            // lblMonitorKeywordColorsTitle
            // 
            lblMonitorKeywordColorsTitle.AutoSize = true;
            lblMonitorKeywordColorsTitle.Dock = DockStyle.Fill;
            lblMonitorKeywordColorsTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
            lblMonitorKeywordColorsTitle.Location = new Point(3, 0);
            lblMonitorKeywordColorsTitle.Name = "lblMonitorKeywordColorsTitle";
            lblMonitorKeywordColorsTitle.Size = new Size(926, 42);
            lblMonitorKeywordColorsTitle.TabIndex = 0;
            lblMonitorKeywordColorsTitle.Text = "RX keyword colors";
            lblMonitorKeywordColorsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnAddMonitorKeywordColor
            // 
            btnAddMonitorKeywordColor.Anchor = AnchorStyles.Left;
            btnAddMonitorKeywordColor.Location = new Point(922, 2);
            btnAddMonitorKeywordColor.Margin = new Padding(0, 2, 0, 2);
            btnAddMonitorKeywordColor.Name = "btnAddMonitorKeywordColor";
            btnAddMonitorKeywordColor.Size = new Size(160, 38);
            btnAddMonitorKeywordColor.TabIndex = 1;
            btnAddMonitorKeywordColor.Text = "Add Keyword";
            btnAddMonitorKeywordColor.UseVisualStyleBackColor = true;
            // 
            // lblMonitorKeywordColorsInfo
            // 
            lblMonitorKeywordColorsInfo.AutoSize = true;
            lblMonitorKeywordColorsInfo.Dock = DockStyle.Fill;
            lblMonitorKeywordColorsInfo.ForeColor = SystemColors.GrayText;
            lblMonitorKeywordColorsInfo.Location = new Point(3, 42);
            lblMonitorKeywordColorsInfo.Margin = new Padding(3, 0, 3, 6);
            lblMonitorKeywordColorsInfo.Name = "lblMonitorKeywordColorsInfo";
            lblMonitorKeywordColorsInfo.Size = new Size(1076, 34);
            lblMonitorKeywordColorsInfo.TabIndex = 1;
            lblMonitorKeywordColorsInfo.Text = "If more than one keyword matches an RX frame, only the first matching keyword from this list is used. Matching is case-insensitive and works on partial words too.";
            lblMonitorKeywordColorsInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvMonitorKeywordColors
            // 
            dgvMonitorKeywordColors.AllowUserToAddRows = false;
            dgvMonitorKeywordColors.AllowUserToDeleteRows = false;
            dgvMonitorKeywordColors.AllowUserToResizeRows = false;
            dgvMonitorKeywordColors.AutoGenerateColumns = false;
            dgvMonitorKeywordColors.BackgroundColor = Color.White;
            dgvMonitorKeywordColors.BorderStyle = BorderStyle.FixedSingle;
            dgvMonitorKeywordColors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonitorKeywordColors.Columns.AddRange(new DataGridViewColumn[] { colMonitorKeyword, colMonitorKeywordColor, colMonitorKeywordDelete });
            dgvMonitorKeywordColors.Dock = DockStyle.Fill;
            dgvMonitorKeywordColors.Location = new Point(3, 85);
            dgvMonitorKeywordColors.MultiSelect = false;
            dgvMonitorKeywordColors.Name = "dgvMonitorKeywordColors";
            dgvMonitorKeywordColors.RowHeadersVisible = false;
            dgvMonitorKeywordColors.RowHeadersWidth = 51;
            dgvMonitorKeywordColors.RowTemplate.Height = 38;
            dgvMonitorKeywordColors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonitorKeywordColors.Size = new Size(1076, 294);
            dgvMonitorKeywordColors.TabIndex = 2;
            // 
            // colMonitorKeyword
            // 
            colMonitorKeyword.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMonitorKeyword.DataPropertyName = "Keyword";
            colMonitorKeyword.HeaderText = "Keyword";
            colMonitorKeyword.MinimumWidth = 120;
            colMonitorKeyword.Name = "colMonitorKeyword";
            // 
            // colMonitorKeywordColor
            // 
            colMonitorKeywordColor.HeaderText = "Color";
            colMonitorKeywordColor.MinimumWidth = 6;
            colMonitorKeywordColor.Name = "ColorColumn";
            colMonitorKeywordColor.ReadOnly = true;
            colMonitorKeywordColor.SortMode = DataGridViewColumnSortMode.NotSortable;
            colMonitorKeywordColor.Width = 140;
            // 
            // colMonitorKeywordDelete
            // 
            colMonitorKeywordDelete.HeaderText = "";
            colMonitorKeywordDelete.MinimumWidth = 6;
            colMonitorKeywordDelete.Name = "DeleteColumn";
            colMonitorKeywordDelete.Text = "Delete";
            colMonitorKeywordDelete.UseColumnTextForButtonValue = true;
            colMonitorKeywordDelete.Width = 160;
            // 
            // MonitorKeywordColorsControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutMain);
            Margin = new Padding(0);
            MinimumSize = new Size(320, 180);
            Name = "MonitorKeywordColorsControl";
            Size = new Size(1082, 382);
            tableLayoutMain.ResumeLayout(false);
            tableLayoutMain.PerformLayout();
            tableLayoutHeader.ResumeLayout(false);
            tableLayoutHeader.PerformLayout();
            ((ISupportInitialize)dgvMonitorKeywordColors).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}
