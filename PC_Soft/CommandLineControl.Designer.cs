using System.ComponentModel;

namespace ESP8266_CmA
{

    partial class CommandLineControl
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutMain;
        private Label lblIndex;
        private CheckBox chkCr;
        private CheckBox chkLf;
        private TextBox txtCommand;
        private Button btnSend;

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
            lblIndex = new Label();
            chkCr = new CheckBox();
            chkLf = new CheckBox();
            txtCommand = new TextBox();
            btnSend = new Button();
            tableLayoutMain.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutMain
            // 
            tableLayoutMain.ColumnCount = 5;
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
            tableLayoutMain.Controls.Add(lblIndex, 0, 0);
            tableLayoutMain.Controls.Add(chkCr, 1, 0);
            tableLayoutMain.Controls.Add(chkLf, 2, 0);
            tableLayoutMain.Controls.Add(txtCommand, 3, 0);
            tableLayoutMain.Controls.Add(btnSend, 4, 0);
            tableLayoutMain.Dock = DockStyle.Fill;
            tableLayoutMain.Location = new Point(0, 0);
            tableLayoutMain.Margin = new Padding(0);
            tableLayoutMain.Name = "tableLayoutMain";
            tableLayoutMain.RowCount = 1;
            tableLayoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutMain.Size = new Size(716, 34);
            tableLayoutMain.TabIndex = 0;
            // 
            // lblIndex
            // 
            lblIndex.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblIndex.AutoSize = false;
            lblIndex.Location = new Point(6, 6);
            lblIndex.Margin = new Padding(6, 0, 3, 0);
            lblIndex.Name = "lblIndex";
            lblIndex.Size = new Size(33, 21);
            lblIndex.TabIndex = 0;
            lblIndex.Text = "001";
            lblIndex.TextAlign = ContentAlignment.MiddleRight;
            // 
            // chkCr
            // 
            chkCr.Anchor = AnchorStyles.Left;
            chkCr.AutoSize = true;
            chkCr.Checked = true;
            chkCr.CheckState = CheckState.Checked;
            chkCr.Location = new Point(48, 7);
            chkCr.Margin = new Padding(6, 3, 3, 3);
            chkCr.Name = "chkCr";
            chkCr.Size = new Size(42, 19);
            chkCr.TabIndex = 1;
            chkCr.Text = "CR";
            chkCr.UseVisualStyleBackColor = true;
            // 
            // chkLf
            // 
            chkLf.Anchor = AnchorStyles.Left;
            chkLf.AutoSize = true;
            chkLf.Checked = true;
            chkLf.CheckState = CheckState.Checked;
            chkLf.Location = new Point(100, 7);
            chkLf.Margin = new Padding(0, 3, 3, 3);
            chkLf.Name = "chkLf";
            chkLf.Size = new Size(39, 19);
            chkLf.TabIndex = 2;
            chkLf.Text = "LF";
            chkLf.UseVisualStyleBackColor = true;
            // 
            // txtCommand
            // 
            txtCommand.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCommand.Location = new Point(149, 5);
            txtCommand.Name = "txtCommand";
            txtCommand.PlaceholderText = "ESP8266 command...";
            txtCommand.Size = new Size(476, 23);
            txtCommand.TabIndex = 3;
            // 
            // btnSend
            // 
            btnSend.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnSend.Location = new Point(629, 4);
            btnSend.Name = "btnSend";
            //btnSend.Size = new Size(84, 26);
            btnSend.Size = new Size(84, 38);
            btnSend.TabIndex = 4;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // CommandLineControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutMain);
            Margin = new Padding(4);
            MinimumSize = new Size(260, 34);
            Name = "CommandLineControl";
            Size = new Size(716, 34);
            tableLayoutMain.ResumeLayout(false);
            tableLayoutMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}
