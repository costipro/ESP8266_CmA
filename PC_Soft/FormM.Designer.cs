using System.ComponentModel;

namespace ESP8266_CmA
{

    partial class FormM
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabMain;
        private TabPage tabCommands;
        private TabPage tabSerial;
        private TabPage tabInfo;
        private SplitContainer splitCommands;
        private Panel panelCommandsScroll;
        private TableLayoutPanel tableLayoutCommands;
        private TableLayoutPanel tableLayoutLogArea;
        private Label lblMonitorTitle;
        private RichTextBox txtMonitor;
        private TableLayoutPanel tableLayoutSerialTab;
        private GroupBox groupSerialBasics;
        private TableLayoutPanel tableLayoutSerialBasics;
        private Label lblPortName;
        private ComboBox cmbPortName;
        private Button btnRefreshPorts;
        private Label lblBaudRate;
        private ComboBox cmbBaudRate;
        private Label lblDataBits;
        private ComboBox cmbDataBits;
        private Label lblParity;
        private ComboBox cmbParity;
        private Label lblStopBits;
        private ComboBox cmbStopBits;
        private GroupBox groupSerialOptions;
        private TableLayoutPanel tableLayoutSerialOptions;
        private CheckBox chkDtrEnable;
        private CheckBox chkRtsEnable;
        private Label lblReadTimeout;
        private NumericUpDown nudReadTimeout;
        private Label lblWriteTimeout;
        private NumericUpDown nudWriteTimeout;
        private Label lblRxMonitorFlushDelay;
        private NumericUpDown nudRxMonitorFlushDelay;
        private Button btnOpenPort;
        private Button btnClosePort;
        private GroupBox groupAuthor;
        private TableLayoutPanel tableLayoutInfoMain;
        private Label lblAppTitle;
        private Label lblAuthor;
        private Label lblVersion;
        private Button btnAppInfo;
        private Button btnATcmd;
        private GroupBox groupPdfHelp;
        private TableLayoutPanel tableLayoutPdfHelp;
        private Label lblPdfPath;
        private TextBox txtPdfPath;
        private Button btnBrowseFile;
        private Button btnOpenPdf;
        private TextBox txtHelpNotes;
        private StatusStrip statusMain;
        private ToolStripStatusLabel toolStatusMode;
        private ToolStripStatusLabel toolStatusPort;        private CommandLineControl cmdLine01;
        private CommandLineControl cmdLine02;
        private CommandLineControl cmdLine03;
        private CommandLineControl cmdLine04;
        private CommandLineControl cmdLine05;
        private CommandLineControl cmdLine06;
        private CommandLineControl cmdLine07;
        private CommandLineControl cmdLine08;
        private CommandLineControl cmdLine09;
        private CommandLineControl cmdLine10;
        private CommandLineControl cmdLine11;
        private CommandLineControl cmdLine12;
        private CommandLineControl cmdLine13;
        private CommandLineControl cmdLine14;
        private CommandLineControl cmdLine15;
        private CommandLineControl cmdLine16;
        private CommandLineControl cmdLine17;
        private CommandLineControl cmdLine18;
        private CommandLineControl cmdLine19;
        private CommandLineControl cmdLine20;
        private CommandLineControl cmdLine21;
        private CommandLineControl cmdLine22;
        private CommandLineControl cmdLine23;
        private CommandLineControl cmdLine24;
        private CommandLineControl cmdLine25;
        private CommandLineControl cmdLine26;
        private CommandLineControl cmdLine27;
        private CommandLineControl cmdLine28;
        private CommandLineControl cmdLine29;
        private CommandLineControl cmdLine30;
        private CommandLineControl cmdLine31;
        private CommandLineControl cmdLine32;
        private CommandLineControl cmdLine33;
        private CommandLineControl cmdLine34;
        private CommandLineControl cmdLine35;
        private CommandLineControl cmdLine36;
        private CommandLineControl cmdLine37;
        private CommandLineControl cmdLine38;
        private CommandLineControl cmdLine39;
        private CommandLineControl cmdLine40;
        private CommandLineControl cmdLine41;
        private CommandLineControl cmdLine42;
        private CommandLineControl cmdLine43;
        private CommandLineControl cmdLine44;
        private CommandLineControl cmdLine45;
        private CommandLineControl cmdLine46;
        private CommandLineControl cmdLine47;
        private CommandLineControl cmdLine48;
        private CommandLineControl cmdLine49;
        private CommandLineControl cmdLine50;
        private CommandLineControl cmdLine51;
        private CommandLineControl cmdLine52;
        private CommandLineControl cmdLine53;
        private CommandLineControl cmdLine54;
        private CommandLineControl cmdLine55;
        private CommandLineControl cmdLine56;
        private CommandLineControl cmdLine57;
        private CommandLineControl cmdLine58;
        private CommandLineControl cmdLine59;
        private CommandLineControl cmdLine60;
        private CommandLineControl cmdLine61;
        private CommandLineControl cmdLine62;
        private CommandLineControl cmdLine63;
        private CommandLineControl cmdLine64;
        private CommandLineControl cmdLine65;
        private CommandLineControl cmdLine66;
        private CommandLineControl cmdLine67;
        private CommandLineControl cmdLine68;
        private CommandLineControl cmdLine69;
        private CommandLineControl cmdLine70;
        private CommandLineControl cmdLine71;
        private CommandLineControl cmdLine72;
        private CommandLineControl cmdLine73;
        private CommandLineControl cmdLine74;
        private CommandLineControl cmdLine75;
        private CommandLineControl cmdLine76;
        private CommandLineControl cmdLine77;
        private CommandLineControl cmdLine78;
        private CommandLineControl cmdLine79;
        private CommandLineControl cmdLine80;
        private CommandLineControl cmdLine81;
        private CommandLineControl cmdLine82;
        private CommandLineControl cmdLine83;
        private CommandLineControl cmdLine84;
        private CommandLineControl cmdLine85;
        private CommandLineControl cmdLine86;
        private CommandLineControl cmdLine87;
        private CommandLineControl cmdLine88;
        private CommandLineControl cmdLine89;
        private CommandLineControl cmdLine90;
        private CommandLineControl cmdLine91;
        private CommandLineControl cmdLine92;
        private CommandLineControl cmdLine93;
        private CommandLineControl cmdLine94;
        private CommandLineControl cmdLine95;
        private CommandLineControl cmdLine96;
        private CommandLineControl cmdLine97;
        private CommandLineControl cmdLine98;
        private CommandLineControl cmdLine99;
        private CommandLineControl cmdLine100;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabCommands = new TabPage();
            splitCommands = new SplitContainer();
            panelCommandsScroll = new Panel();
            tableLayoutCommands = new TableLayoutPanel();
            cmdLine01 = new CommandLineControl();
            cmdLine02 = new CommandLineControl();
            cmdLine03 = new CommandLineControl();
            cmdLine04 = new CommandLineControl();
            cmdLine05 = new CommandLineControl();
            cmdLine06 = new CommandLineControl();
            cmdLine07 = new CommandLineControl();
            cmdLine08 = new CommandLineControl();
            cmdLine09 = new CommandLineControl();
            cmdLine10 = new CommandLineControl();
            cmdLine11 = new CommandLineControl();
            cmdLine12 = new CommandLineControl();
            cmdLine13 = new CommandLineControl();
            cmdLine14 = new CommandLineControl();
            cmdLine15 = new CommandLineControl();
            cmdLine16 = new CommandLineControl();
            cmdLine17 = new CommandLineControl();
            cmdLine18 = new CommandLineControl();
            cmdLine19 = new CommandLineControl();
            cmdLine20 = new CommandLineControl();
            cmdLine21 = new CommandLineControl();
            cmdLine22 = new CommandLineControl();
            cmdLine23 = new CommandLineControl();
            cmdLine24 = new CommandLineControl();
            cmdLine25 = new CommandLineControl();
            cmdLine26 = new CommandLineControl();
            cmdLine27 = new CommandLineControl();
            cmdLine28 = new CommandLineControl();
            cmdLine29 = new CommandLineControl();
            cmdLine30 = new CommandLineControl();
            cmdLine31 = new CommandLineControl();
            cmdLine32 = new CommandLineControl();
            cmdLine33 = new CommandLineControl();
            cmdLine34 = new CommandLineControl();
            cmdLine35 = new CommandLineControl();
            cmdLine36 = new CommandLineControl();
            cmdLine37 = new CommandLineControl();
            cmdLine38 = new CommandLineControl();
            cmdLine39 = new CommandLineControl();
            cmdLine40 = new CommandLineControl();
            cmdLine41 = new CommandLineControl();
            cmdLine42 = new CommandLineControl();
            cmdLine43 = new CommandLineControl();
            cmdLine44 = new CommandLineControl();
            cmdLine45 = new CommandLineControl();
            cmdLine46 = new CommandLineControl();
            cmdLine47 = new CommandLineControl();
            cmdLine48 = new CommandLineControl();
            cmdLine49 = new CommandLineControl();
            cmdLine50 = new CommandLineControl();
            cmdLine51 = new CommandLineControl();
            cmdLine52 = new CommandLineControl();
            cmdLine53 = new CommandLineControl();
            cmdLine54 = new CommandLineControl();
            cmdLine55 = new CommandLineControl();
            cmdLine56 = new CommandLineControl();
            cmdLine57 = new CommandLineControl();
            cmdLine58 = new CommandLineControl();
            cmdLine59 = new CommandLineControl();
            cmdLine60 = new CommandLineControl();
            cmdLine61 = new CommandLineControl();
            cmdLine62 = new CommandLineControl();
            cmdLine63 = new CommandLineControl();
            cmdLine64 = new CommandLineControl();
            cmdLine65 = new CommandLineControl();
            cmdLine66 = new CommandLineControl();
            cmdLine67 = new CommandLineControl();
            cmdLine68 = new CommandLineControl();
            cmdLine69 = new CommandLineControl();
            cmdLine70 = new CommandLineControl();
            cmdLine71 = new CommandLineControl();
            cmdLine72 = new CommandLineControl();
            cmdLine73 = new CommandLineControl();
            cmdLine74 = new CommandLineControl();
            cmdLine75 = new CommandLineControl();
            cmdLine76 = new CommandLineControl();
            cmdLine77 = new CommandLineControl();
            cmdLine78 = new CommandLineControl();
            cmdLine79 = new CommandLineControl();
            cmdLine80 = new CommandLineControl();
            cmdLine81 = new CommandLineControl();
            cmdLine82 = new CommandLineControl();
            cmdLine83 = new CommandLineControl();
            cmdLine84 = new CommandLineControl();
            cmdLine85 = new CommandLineControl();
            cmdLine86 = new CommandLineControl();
            cmdLine87 = new CommandLineControl();
            cmdLine88 = new CommandLineControl();
            cmdLine89 = new CommandLineControl();
            cmdLine90 = new CommandLineControl();
            cmdLine91 = new CommandLineControl();
            cmdLine92 = new CommandLineControl();
            cmdLine93 = new CommandLineControl();
            cmdLine94 = new CommandLineControl();
            cmdLine95 = new CommandLineControl();
            cmdLine96 = new CommandLineControl();
            cmdLine97 = new CommandLineControl();
            cmdLine98 = new CommandLineControl();
            cmdLine99 = new CommandLineControl();
            cmdLine100 = new CommandLineControl();
            tableLayoutLogArea = new TableLayoutPanel();
            lblMonitorTitle = new Label();
            txtMonitor = new RichTextBox();
            panel1 = new Panel();
            tableLayoutMonitorSettings = new TableLayoutPanel();
            btnSaveMonitor = new Button();
            panelMonitorSettingsTitle = new Panel();
            label1 = new Label();
            btnClearMonitor = new Button();
            btnExportCommands = new Button();
            btnImportCommands = new Button();
            chkShowRx = new CheckBox();
            chkShowTx = new CheckBox();
            chkShowCR = new CheckBox();
            chkShowLF = new CheckBox();
            chkDelimiterRx = new CheckBox();
            chkDelimiterTx = new CheckBox();
            tabSerial = new TabPage();
            tableLayoutSerialTab = new TableLayoutPanel();
            groupSerialBasics = new GroupBox();
            tableLayoutSerialBasics = new TableLayoutPanel();
            lblPortName = new Label();
            cmbPortName = new ComboBox();
            btnRefreshPorts = new Button();
            lblBaudRate = new Label();
            cmbBaudRate = new ComboBox();
            lblDataBits = new Label();
            cmbDataBits = new ComboBox();
            lblParity = new Label();
            cmbParity = new ComboBox();
            lblStopBits = new Label();
            cmbStopBits = new ComboBox();
            lblHandshake = new Label();
            cmbHandshake = new ComboBox();
            groupSerialOptions = new GroupBox();
            tableLayoutSerialOptions = new TableLayoutPanel();
            btnOpenPort = new Button();
            btnClosePort = new Button();
            lblReadTimeout = new Label();
            nudReadTimeout = new NumericUpDown();
            lblWriteTimeout = new Label();
            nudWriteTimeout = new NumericUpDown();
            lblRxMonitorFlushDelay = new Label();
            nudRxMonitorFlushDelay = new NumericUpDown();
            chkRtsEnable = new CheckBox();
            chkDtrEnable = new CheckBox();
            tabInfo = new TabPage();
            tableLayoutInfoMain = new TableLayoutPanel();
            groupAuthor = new GroupBox();
            btnEspModule = new Button();
            btnATcmd = new Button();
            btnAppInfo = new Button();
            lblVersion = new Label();
            lblAuthor = new Label();
            lblAppTitle = new Label();
            groupPdfHelp = new GroupBox();
            tableLayoutPdfHelp = new TableLayoutPanel();
            lblPdfPath = new Label();
            txtPdfPath = new TextBox();
            btnBrowseFile = new Button();
            btnOpenPdf = new Button();
            txtHelpNotes = new TextBox();
            panelColorSet = new Panel();
            monitorKeywordColorsControl = new MonitorKeywordColorsControl();
            statusMain = new StatusStrip();
            toolStripStatusLabelBegin = new ToolStripStatusLabel();
            toolStatusMode = new ToolStripStatusLabel();
            toolStatusPort = new ToolStripStatusLabel();
            tableLayoutCommPortStatus = new TableLayoutPanel();
            lblCommPinout = new Label();
            lblLedDCD = new Label();
            lblTextDCD = new Label();
            lblLedRXD = new Label();
            lblTextRXD = new Label();
            lblLedTXD = new Label();
            lblTextTXD = new Label();
            lblLedDTR = new Label();
            lblTextDTR = new Label();
            lblLedGND = new Label();
            lblTextGND = new Label();
            lblLedDSR = new Label();
            lblTextDSR = new Label();
            lblLedRTS = new Label();
            lblTextRTS = new Label();
            lblLedCTS = new Label();
            lblTextCTS = new Label();
            lblLedRI = new Label();
            lblTextRI = new Label();
            tabMain.SuspendLayout();
            tabCommands.SuspendLayout();
            ((ISupportInitialize)splitCommands).BeginInit();
            splitCommands.Panel1.SuspendLayout();
            splitCommands.Panel2.SuspendLayout();
            splitCommands.SuspendLayout();
            panelCommandsScroll.SuspendLayout();
            tableLayoutCommands.SuspendLayout();
            tableLayoutLogArea.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutMonitorSettings.SuspendLayout();
            panelMonitorSettingsTitle.SuspendLayout();
            tabSerial.SuspendLayout();
            tableLayoutSerialTab.SuspendLayout();
            groupSerialBasics.SuspendLayout();
            tableLayoutSerialBasics.SuspendLayout();
            groupSerialOptions.SuspendLayout();
            tableLayoutSerialOptions.SuspendLayout();
            ((ISupportInitialize)nudReadTimeout).BeginInit();
            ((ISupportInitialize)nudWriteTimeout).BeginInit();
            ((ISupportInitialize)nudRxMonitorFlushDelay).BeginInit();
            tabInfo.SuspendLayout();
            tableLayoutInfoMain.SuspendLayout();
            groupAuthor.SuspendLayout();
            groupPdfHelp.SuspendLayout();
            tableLayoutPdfHelp.SuspendLayout();
            panelColorSet.SuspendLayout();
            statusMain.SuspendLayout();
            tableLayoutCommPortStatus.SuspendLayout();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabCommands);
            tabMain.Controls.Add(tabSerial);
            tabMain.Controls.Add(tabInfo);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1582, 993);
            tabMain.TabIndex = 0;
            // 
            // tabCommands
            // 
            tabCommands.Controls.Add(splitCommands);
            tabCommands.Location = new Point(4, 29);
            tabCommands.Margin = new Padding(3, 4, 3, 4);
            tabCommands.Name = "tabCommands";
            tabCommands.Padding = new Padding(7, 8, 7, 8);
            tabCommands.Size = new Size(1574, 960);
            tabCommands.TabIndex = 0;
            tabCommands.Text = "Commands";
            tabCommands.UseVisualStyleBackColor = true;
            // 
            // splitCommands
            // 
            splitCommands.Dock = DockStyle.Fill;
            splitCommands.Location = new Point(7, 8);
            splitCommands.Margin = new Padding(3, 4, 3, 4);
            splitCommands.Name = "splitCommands";
            // 
            // splitCommands.Panel1
            // 
            splitCommands.Panel1.Controls.Add(panelCommandsScroll);
            splitCommands.Panel1MinSize = 300;
            // 
            // splitCommands.Panel2
            // 
            splitCommands.Panel2.Controls.Add(tableLayoutLogArea);
            splitCommands.Panel2MinSize = 320;
            splitCommands.Size = new Size(1560, 944);
            splitCommands.SplitterDistance = 766;
            splitCommands.SplitterWidth = 5;
            splitCommands.TabIndex = 0;
            // 
            // panelCommandsScroll
            // 
            panelCommandsScroll.AutoScroll = true;
            panelCommandsScroll.Controls.Add(tableLayoutCommands);
            panelCommandsScroll.Dock = DockStyle.Fill;
            panelCommandsScroll.Location = new Point(0, 0);
            panelCommandsScroll.Margin = new Padding(3, 4, 3, 4);
            panelCommandsScroll.Name = "panelCommandsScroll";
            panelCommandsScroll.Padding = new Padding(7, 8, 7, 8);
            panelCommandsScroll.Size = new Size(766, 944);
            panelCommandsScroll.TabIndex = 0;
            // 
            // tableLayoutCommands
            // 
            tableLayoutCommands.AutoSize = true;
            tableLayoutCommands.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutCommands.ColumnCount = 1;
            tableLayoutCommands.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 869F));
            tableLayoutCommands.Controls.Add(cmdLine01, 0, 0);
            tableLayoutCommands.Controls.Add(cmdLine02, 0, 1);
            tableLayoutCommands.Controls.Add(cmdLine03, 0, 2);
            tableLayoutCommands.Controls.Add(cmdLine04, 0, 3);
            tableLayoutCommands.Controls.Add(cmdLine05, 0, 4);
            tableLayoutCommands.Controls.Add(cmdLine06, 0, 5);
            tableLayoutCommands.Controls.Add(cmdLine07, 0, 6);
            tableLayoutCommands.Controls.Add(cmdLine08, 0, 7);
            tableLayoutCommands.Controls.Add(cmdLine09, 0, 8);
            tableLayoutCommands.Controls.Add(cmdLine10, 0, 9);
            tableLayoutCommands.Controls.Add(cmdLine11, 0, 10);
            tableLayoutCommands.Controls.Add(cmdLine12, 0, 11);
            tableLayoutCommands.Controls.Add(cmdLine13, 0, 12);
            tableLayoutCommands.Controls.Add(cmdLine14, 0, 13);
            tableLayoutCommands.Controls.Add(cmdLine15, 0, 14);
            tableLayoutCommands.Controls.Add(cmdLine16, 0, 15);
            tableLayoutCommands.Controls.Add(cmdLine17, 0, 16);
            tableLayoutCommands.Controls.Add(cmdLine18, 0, 17);
            tableLayoutCommands.Controls.Add(cmdLine19, 0, 18);
            tableLayoutCommands.Controls.Add(cmdLine20, 0, 19);
            tableLayoutCommands.Controls.Add(cmdLine21, 0, 20);
            tableLayoutCommands.Controls.Add(cmdLine22, 0, 21);
            tableLayoutCommands.Controls.Add(cmdLine23, 0, 22);
            tableLayoutCommands.Controls.Add(cmdLine24, 0, 23);
            tableLayoutCommands.Controls.Add(cmdLine25, 0, 24);
            tableLayoutCommands.Controls.Add(cmdLine26, 0, 25);
            tableLayoutCommands.Controls.Add(cmdLine27, 0, 26);
            tableLayoutCommands.Controls.Add(cmdLine28, 0, 27);
            tableLayoutCommands.Controls.Add(cmdLine29, 0, 28);
            tableLayoutCommands.Controls.Add(cmdLine30, 0, 29);
            tableLayoutCommands.Controls.Add(cmdLine31, 0, 30);
            tableLayoutCommands.Controls.Add(cmdLine32, 0, 31);
            tableLayoutCommands.Controls.Add(cmdLine33, 0, 32);
            tableLayoutCommands.Controls.Add(cmdLine34, 0, 33);
            tableLayoutCommands.Controls.Add(cmdLine35, 0, 34);
            tableLayoutCommands.Controls.Add(cmdLine36, 0, 35);
            tableLayoutCommands.Controls.Add(cmdLine37, 0, 36);
            tableLayoutCommands.Controls.Add(cmdLine38, 0, 37);
            tableLayoutCommands.Controls.Add(cmdLine39, 0, 38);
            tableLayoutCommands.Controls.Add(cmdLine40, 0, 39);
            tableLayoutCommands.Controls.Add(cmdLine41, 0, 40);
            tableLayoutCommands.Controls.Add(cmdLine42, 0, 41);
            tableLayoutCommands.Controls.Add(cmdLine43, 0, 42);
            tableLayoutCommands.Controls.Add(cmdLine44, 0, 43);
            tableLayoutCommands.Controls.Add(cmdLine45, 0, 44);
            tableLayoutCommands.Controls.Add(cmdLine46, 0, 45);
            tableLayoutCommands.Controls.Add(cmdLine47, 0, 46);
            tableLayoutCommands.Controls.Add(cmdLine48, 0, 47);
            tableLayoutCommands.Controls.Add(cmdLine49, 0, 48);
            tableLayoutCommands.Controls.Add(cmdLine50, 0, 49);
            tableLayoutCommands.Controls.Add(cmdLine51, 0, 50);
            tableLayoutCommands.Controls.Add(cmdLine52, 0, 51);
            tableLayoutCommands.Controls.Add(cmdLine53, 0, 52);
            tableLayoutCommands.Controls.Add(cmdLine54, 0, 53);
            tableLayoutCommands.Controls.Add(cmdLine55, 0, 54);
            tableLayoutCommands.Controls.Add(cmdLine56, 0, 55);
            tableLayoutCommands.Controls.Add(cmdLine57, 0, 56);
            tableLayoutCommands.Controls.Add(cmdLine58, 0, 57);
            tableLayoutCommands.Controls.Add(cmdLine59, 0, 58);
            tableLayoutCommands.Controls.Add(cmdLine60, 0, 59);
            tableLayoutCommands.Controls.Add(cmdLine61, 0, 60);
            tableLayoutCommands.Controls.Add(cmdLine62, 0, 61);
            tableLayoutCommands.Controls.Add(cmdLine63, 0, 62);
            tableLayoutCommands.Controls.Add(cmdLine64, 0, 63);
            tableLayoutCommands.Controls.Add(cmdLine65, 0, 64);
            tableLayoutCommands.Controls.Add(cmdLine66, 0, 65);
            tableLayoutCommands.Controls.Add(cmdLine67, 0, 66);
            tableLayoutCommands.Controls.Add(cmdLine68, 0, 67);
            tableLayoutCommands.Controls.Add(cmdLine69, 0, 68);
            tableLayoutCommands.Controls.Add(cmdLine70, 0, 69);
            tableLayoutCommands.Controls.Add(cmdLine71, 0, 70);
            tableLayoutCommands.Controls.Add(cmdLine72, 0, 71);
            tableLayoutCommands.Controls.Add(cmdLine73, 0, 72);
            tableLayoutCommands.Controls.Add(cmdLine74, 0, 73);
            tableLayoutCommands.Controls.Add(cmdLine75, 0, 74);
            tableLayoutCommands.Controls.Add(cmdLine76, 0, 75);
            tableLayoutCommands.Controls.Add(cmdLine77, 0, 76);
            tableLayoutCommands.Controls.Add(cmdLine78, 0, 77);
            tableLayoutCommands.Controls.Add(cmdLine79, 0, 78);
            tableLayoutCommands.Controls.Add(cmdLine80, 0, 79);
            tableLayoutCommands.Controls.Add(cmdLine81, 0, 80);
            tableLayoutCommands.Controls.Add(cmdLine82, 0, 81);
            tableLayoutCommands.Controls.Add(cmdLine83, 0, 82);
            tableLayoutCommands.Controls.Add(cmdLine84, 0, 83);
            tableLayoutCommands.Controls.Add(cmdLine85, 0, 84);
            tableLayoutCommands.Controls.Add(cmdLine86, 0, 85);
            tableLayoutCommands.Controls.Add(cmdLine87, 0, 86);
            tableLayoutCommands.Controls.Add(cmdLine88, 0, 87);
            tableLayoutCommands.Controls.Add(cmdLine89, 0, 88);
            tableLayoutCommands.Controls.Add(cmdLine90, 0, 89);
            tableLayoutCommands.Controls.Add(cmdLine91, 0, 90);
            tableLayoutCommands.Controls.Add(cmdLine92, 0, 91);
            tableLayoutCommands.Controls.Add(cmdLine93, 0, 92);
            tableLayoutCommands.Controls.Add(cmdLine94, 0, 93);
            tableLayoutCommands.Controls.Add(cmdLine95, 0, 94);
            tableLayoutCommands.Controls.Add(cmdLine96, 0, 95);
            tableLayoutCommands.Controls.Add(cmdLine97, 0, 96);
            tableLayoutCommands.Controls.Add(cmdLine98, 0, 97);
            tableLayoutCommands.Controls.Add(cmdLine99, 0, 98);
            tableLayoutCommands.Controls.Add(cmdLine100, 0, 99);
            tableLayoutCommands.Location = new Point(7, 8);
            tableLayoutCommands.Margin = new Padding(3, 4, 3, 4);
            tableLayoutCommands.Name = "tableLayoutCommands";
            tableLayoutCommands.RowCount = 100;
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tableLayoutCommands.Size = new Size(869, 5600);
            tableLayoutCommands.TabIndex = 0;
            // 
            // cmdLine01
            // 
            cmdLine01.AppendCrLf = true;
            cmdLine01.CommandText = "AT";
            cmdLine01.Dock = DockStyle.Fill;
            cmdLine01.Location = new Point(7, 5);
            cmdLine01.Margin = new Padding(7, 5, 7, 5);
            cmdLine01.MinimumSize = new Size(594, 45);
            cmdLine01.Name = "cmdLine01";
            cmdLine01.Size = new Size(855, 46);
            cmdLine01.TabIndex = 0;
            // 
            // cmdLine02
            // 
            cmdLine02.AppendCrLf = true;
            cmdLine02.CommandText = "ATE0";
            cmdLine02.Dock = DockStyle.Fill;
            cmdLine02.Location = new Point(7, 61);
            cmdLine02.Margin = new Padding(7, 5, 7, 5);
            cmdLine02.MinimumSize = new Size(594, 45);
            cmdLine02.Name = "cmdLine02";
            cmdLine02.Size = new Size(855, 46);
            cmdLine02.TabIndex = 1;
            // 
            // cmdLine03
            // 
            cmdLine03.AppendCrLf = true;
            cmdLine03.CommandText = "ATI";
            cmdLine03.Dock = DockStyle.Fill;
            cmdLine03.Location = new Point(7, 117);
            cmdLine03.Margin = new Padding(7, 5, 7, 5);
            cmdLine03.MinimumSize = new Size(594, 45);
            cmdLine03.Name = "cmdLine03";
            cmdLine03.Size = new Size(855, 46);
            cmdLine03.TabIndex = 2;
            // 
            // cmdLine04
            // 
            cmdLine04.AppendCrLf = true;
            cmdLine04.CommandText = "AT+GMR";
            cmdLine04.Dock = DockStyle.Fill;
            cmdLine04.Location = new Point(7, 173);
            cmdLine04.Margin = new Padding(7, 5, 7, 5);
            cmdLine04.MinimumSize = new Size(594, 45);
            cmdLine04.Name = "cmdLine04";
            cmdLine04.Size = new Size(855, 46);
            cmdLine04.TabIndex = 3;
            // 
            // cmdLine05
            // 
            cmdLine05.AppendCrLf = true;
            cmdLine05.CommandText = "AT+RST";
            cmdLine05.Dock = DockStyle.Fill;
            cmdLine05.Location = new Point(7, 229);
            cmdLine05.Margin = new Padding(7, 5, 7, 5);
            cmdLine05.MinimumSize = new Size(594, 45);
            cmdLine05.Name = "cmdLine05";
            cmdLine05.Size = new Size(855, 46);
            cmdLine05.TabIndex = 4;
            // 
            // cmdLine06
            // 
            cmdLine06.AppendCrLf = true;
            cmdLine06.CommandText = "AT+CWMODE?";
            cmdLine06.Dock = DockStyle.Fill;
            cmdLine06.Location = new Point(7, 285);
            cmdLine06.Margin = new Padding(7, 5, 7, 5);
            cmdLine06.MinimumSize = new Size(594, 45);
            cmdLine06.Name = "cmdLine06";
            cmdLine06.Size = new Size(855, 46);
            cmdLine06.TabIndex = 5;
            // 
            // cmdLine07
            // 
            cmdLine07.AppendCrLf = true;
            cmdLine07.CommandText = "AT+CIFSR";
            cmdLine07.Dock = DockStyle.Fill;
            cmdLine07.Location = new Point(7, 341);
            cmdLine07.Margin = new Padding(7, 5, 7, 5);
            cmdLine07.MinimumSize = new Size(594, 45);
            cmdLine07.Name = "cmdLine07";
            cmdLine07.Size = new Size(855, 46);
            cmdLine07.TabIndex = 6;
            // 
            // cmdLine08
            // 
            cmdLine08.AppendCrLf = true;
            cmdLine08.CommandText = "AT+CWJAP?";
            cmdLine08.Dock = DockStyle.Fill;
            cmdLine08.Location = new Point(7, 397);
            cmdLine08.Margin = new Padding(7, 5, 7, 5);
            cmdLine08.MinimumSize = new Size(594, 45);
            cmdLine08.Name = "cmdLine08";
            cmdLine08.Size = new Size(855, 46);
            cmdLine08.TabIndex = 7;
            // 
            // cmdLine09
            // 
            cmdLine09.AppendCrLf = true;
            cmdLine09.CommandText = "AT+CIPSTATUS";
            cmdLine09.Dock = DockStyle.Fill;
            cmdLine09.Location = new Point(7, 453);
            cmdLine09.Margin = new Padding(7, 5, 7, 5);
            cmdLine09.MinimumSize = new Size(594, 45);
            cmdLine09.Name = "cmdLine09";
            cmdLine09.Size = new Size(855, 46);
            cmdLine09.TabIndex = 8;
            // 
            // cmdLine10
            // 
            cmdLine10.AppendCrLf = true;
            cmdLine10.CommandText = "AT+CWLAP";
            cmdLine10.Dock = DockStyle.Fill;
            cmdLine10.Location = new Point(7, 509);
            cmdLine10.Margin = new Padding(7, 5, 7, 5);
            cmdLine10.MinimumSize = new Size(594, 45);
            cmdLine10.Name = "cmdLine10";
            cmdLine10.Size = new Size(855, 46);
            cmdLine10.TabIndex = 9;
            // 
            // cmdLine11
            // 
            cmdLine11.AppendCrLf = true;
            cmdLine11.CommandText = "";
            cmdLine11.Dock = DockStyle.Fill;
            cmdLine11.Location = new Point(7, 565);
            cmdLine11.Margin = new Padding(7, 5, 7, 5);
            cmdLine11.MinimumSize = new Size(594, 45);
            cmdLine11.Name = "cmdLine11";
            cmdLine11.Size = new Size(855, 46);
            cmdLine11.TabIndex = 10;
            // 
            // cmdLine12
            // 
            cmdLine12.AppendCrLf = true;
            cmdLine12.CommandText = "";
            cmdLine12.Dock = DockStyle.Fill;
            cmdLine12.Location = new Point(7, 621);
            cmdLine12.Margin = new Padding(7, 5, 7, 5);
            cmdLine12.MinimumSize = new Size(594, 45);
            cmdLine12.Name = "cmdLine12";
            cmdLine12.Size = new Size(855, 46);
            cmdLine12.TabIndex = 11;
            // 
            // cmdLine13
            // 
            cmdLine13.AppendCrLf = true;
            cmdLine13.CommandText = "";
            cmdLine13.Dock = DockStyle.Fill;
            cmdLine13.Location = new Point(7, 677);
            cmdLine13.Margin = new Padding(7, 5, 7, 5);
            cmdLine13.MinimumSize = new Size(594, 45);
            cmdLine13.Name = "cmdLine13";
            cmdLine13.Size = new Size(855, 46);
            cmdLine13.TabIndex = 12;
            // 
            // cmdLine14
            // 
            cmdLine14.AppendCrLf = true;
            cmdLine14.CommandText = "";
            cmdLine14.Dock = DockStyle.Fill;
            cmdLine14.Location = new Point(7, 733);
            cmdLine14.Margin = new Padding(7, 5, 7, 5);
            cmdLine14.MinimumSize = new Size(594, 45);
            cmdLine14.Name = "cmdLine14";
            cmdLine14.Size = new Size(855, 46);
            cmdLine14.TabIndex = 13;
            // 
            // cmdLine15
            // 
            cmdLine15.AppendCrLf = true;
            cmdLine15.CommandText = "";
            cmdLine15.Dock = DockStyle.Fill;
            cmdLine15.Location = new Point(7, 789);
            cmdLine15.Margin = new Padding(7, 5, 7, 5);
            cmdLine15.MinimumSize = new Size(594, 45);
            cmdLine15.Name = "cmdLine15";
            cmdLine15.Size = new Size(855, 46);
            cmdLine15.TabIndex = 14;
            // 
            // cmdLine16
            // 
            cmdLine16.AppendCrLf = true;
            cmdLine16.CommandText = "";
            cmdLine16.Dock = DockStyle.Fill;
            cmdLine16.Location = new Point(7, 845);
            cmdLine16.Margin = new Padding(7, 5, 7, 5);
            cmdLine16.MinimumSize = new Size(594, 45);
            cmdLine16.Name = "cmdLine16";
            cmdLine16.Size = new Size(855, 46);
            cmdLine16.TabIndex = 15;
            // 
            // cmdLine17
            // 
            cmdLine17.AppendCrLf = true;
            cmdLine17.CommandText = "";
            cmdLine17.Dock = DockStyle.Fill;
            cmdLine17.Location = new Point(7, 901);
            cmdLine17.Margin = new Padding(7, 5, 7, 5);
            cmdLine17.MinimumSize = new Size(594, 45);
            cmdLine17.Name = "cmdLine17";
            cmdLine17.Size = new Size(855, 46);
            cmdLine17.TabIndex = 16;
            // 
            // cmdLine18
            // 
            cmdLine18.AppendCrLf = true;
            cmdLine18.CommandText = "";
            cmdLine18.Dock = DockStyle.Fill;
            cmdLine18.Location = new Point(7, 957);
            cmdLine18.Margin = new Padding(7, 5, 7, 5);
            cmdLine18.MinimumSize = new Size(594, 45);
            cmdLine18.Name = "cmdLine18";
            cmdLine18.Size = new Size(855, 46);
            cmdLine18.TabIndex = 17;
            // 
            // cmdLine19
            // 
            cmdLine19.AppendCrLf = true;
            cmdLine19.CommandText = "";
            cmdLine19.Dock = DockStyle.Fill;
            cmdLine19.Location = new Point(7, 1013);
            cmdLine19.Margin = new Padding(7, 5, 7, 5);
            cmdLine19.MinimumSize = new Size(594, 45);
            cmdLine19.Name = "cmdLine19";
            cmdLine19.Size = new Size(855, 46);
            cmdLine19.TabIndex = 18;
            // 
            // cmdLine20
            // 
            cmdLine20.AppendCrLf = true;
            cmdLine20.CommandText = "";
            cmdLine20.Dock = DockStyle.Fill;
            cmdLine20.Location = new Point(7, 1069);
            cmdLine20.Margin = new Padding(7, 5, 7, 5);
            cmdLine20.MinimumSize = new Size(594, 45);
            cmdLine20.Name = "cmdLine20";
            cmdLine20.Size = new Size(855, 46);
            cmdLine20.TabIndex = 19;
            // 
            // cmdLine21
            // 
            cmdLine21.AppendCrLf = true;
            cmdLine21.CommandText = "";
            cmdLine21.Dock = DockStyle.Fill;
            cmdLine21.Location = new Point(7, 1125);
            cmdLine21.Margin = new Padding(7, 5, 7, 5);
            cmdLine21.MinimumSize = new Size(594, 45);
            cmdLine21.Name = "cmdLine21";
            cmdLine21.Size = new Size(855, 46);
            cmdLine21.TabIndex = 20;
            // 
            // cmdLine22
            // 
            cmdLine22.AppendCrLf = true;
            cmdLine22.CommandText = "";
            cmdLine22.Dock = DockStyle.Fill;
            cmdLine22.Location = new Point(7, 1181);
            cmdLine22.Margin = new Padding(7, 5, 7, 5);
            cmdLine22.MinimumSize = new Size(594, 45);
            cmdLine22.Name = "cmdLine22";
            cmdLine22.Size = new Size(855, 46);
            cmdLine22.TabIndex = 21;
            // 
            // cmdLine23
            // 
            cmdLine23.AppendCrLf = true;
            cmdLine23.CommandText = "";
            cmdLine23.Dock = DockStyle.Fill;
            cmdLine23.Location = new Point(7, 1237);
            cmdLine23.Margin = new Padding(7, 5, 7, 5);
            cmdLine23.MinimumSize = new Size(594, 45);
            cmdLine23.Name = "cmdLine23";
            cmdLine23.Size = new Size(855, 46);
            cmdLine23.TabIndex = 22;
            // 
            // cmdLine24
            // 
            cmdLine24.AppendCrLf = true;
            cmdLine24.CommandText = "";
            cmdLine24.Dock = DockStyle.Fill;
            cmdLine24.Location = new Point(7, 1293);
            cmdLine24.Margin = new Padding(7, 5, 7, 5);
            cmdLine24.MinimumSize = new Size(594, 45);
            cmdLine24.Name = "cmdLine24";
            cmdLine24.Size = new Size(855, 46);
            cmdLine24.TabIndex = 23;
            // 
            // cmdLine25
            // 
            cmdLine25.AppendCrLf = true;
            cmdLine25.CommandText = "";
            cmdLine25.Dock = DockStyle.Fill;
            cmdLine25.Location = new Point(7, 1349);
            cmdLine25.Margin = new Padding(7, 5, 7, 5);
            cmdLine25.MinimumSize = new Size(594, 45);
            cmdLine25.Name = "cmdLine25";
            cmdLine25.Size = new Size(855, 46);
            cmdLine25.TabIndex = 24;
            // 
            // cmdLine26
            // 
            cmdLine26.AppendCrLf = true;
            cmdLine26.CommandText = "";
            cmdLine26.Dock = DockStyle.Fill;
            cmdLine26.Location = new Point(7, 1405);
            cmdLine26.Margin = new Padding(7, 5, 7, 5);
            cmdLine26.MinimumSize = new Size(594, 45);
            cmdLine26.Name = "cmdLine26";
            cmdLine26.Size = new Size(855, 46);
            cmdLine26.TabIndex = 25;
            // 
            // cmdLine27
            // 
            cmdLine27.AppendCrLf = true;
            cmdLine27.CommandText = "";
            cmdLine27.Dock = DockStyle.Fill;
            cmdLine27.Location = new Point(7, 1461);
            cmdLine27.Margin = new Padding(7, 5, 7, 5);
            cmdLine27.MinimumSize = new Size(594, 45);
            cmdLine27.Name = "cmdLine27";
            cmdLine27.Size = new Size(855, 46);
            cmdLine27.TabIndex = 26;
            // 
            // cmdLine28
            // 
            cmdLine28.AppendCrLf = true;
            cmdLine28.CommandText = "";
            cmdLine28.Dock = DockStyle.Fill;
            cmdLine28.Location = new Point(7, 1517);
            cmdLine28.Margin = new Padding(7, 5, 7, 5);
            cmdLine28.MinimumSize = new Size(594, 45);
            cmdLine28.Name = "cmdLine28";
            cmdLine28.Size = new Size(855, 46);
            cmdLine28.TabIndex = 27;
            // 
            // cmdLine29
            // 
            cmdLine29.AppendCrLf = true;
            cmdLine29.CommandText = "";
            cmdLine29.Dock = DockStyle.Fill;
            cmdLine29.Location = new Point(7, 1573);
            cmdLine29.Margin = new Padding(7, 5, 7, 5);
            cmdLine29.MinimumSize = new Size(594, 45);
            cmdLine29.Name = "cmdLine29";
            cmdLine29.Size = new Size(855, 46);
            cmdLine29.TabIndex = 28;
            // 
            // cmdLine30
            // 
            cmdLine30.AppendCrLf = true;
            cmdLine30.CommandText = "";
            cmdLine30.Dock = DockStyle.Fill;
            cmdLine30.Location = new Point(7, 1629);
            cmdLine30.Margin = new Padding(7, 5, 7, 5);
            cmdLine30.MinimumSize = new Size(594, 45);
            cmdLine30.Name = "cmdLine30";
            cmdLine30.Size = new Size(855, 46);
            cmdLine30.TabIndex = 29;
            // 
            // cmdLine31
            // 
            cmdLine31.AppendCrLf = true;
            cmdLine31.CommandText = "";
            cmdLine31.Dock = DockStyle.Fill;
            cmdLine31.Location = new Point(7, 1685);
            cmdLine31.Margin = new Padding(7, 5, 7, 5);
            cmdLine31.MinimumSize = new Size(594, 45);
            cmdLine31.Name = "cmdLine31";
            cmdLine31.Size = new Size(855, 46);
            cmdLine31.TabIndex = 30;
            // 
            // cmdLine32
            // 
            cmdLine32.AppendCrLf = true;
            cmdLine32.CommandText = "";
            cmdLine32.Dock = DockStyle.Fill;
            cmdLine32.Location = new Point(7, 1741);
            cmdLine32.Margin = new Padding(7, 5, 7, 5);
            cmdLine32.MinimumSize = new Size(594, 45);
            cmdLine32.Name = "cmdLine32";
            cmdLine32.Size = new Size(855, 46);
            cmdLine32.TabIndex = 31;
            // 
            // cmdLine33
            // 
            cmdLine33.AppendCrLf = true;
            cmdLine33.CommandText = "";
            cmdLine33.Dock = DockStyle.Fill;
            cmdLine33.Location = new Point(7, 1797);
            cmdLine33.Margin = new Padding(7, 5, 7, 5);
            cmdLine33.MinimumSize = new Size(594, 45);
            cmdLine33.Name = "cmdLine33";
            cmdLine33.Size = new Size(855, 46);
            cmdLine33.TabIndex = 32;
            // 
            // cmdLine34
            // 
            cmdLine34.AppendCrLf = true;
            cmdLine34.CommandText = "";
            cmdLine34.Dock = DockStyle.Fill;
            cmdLine34.Location = new Point(7, 1853);
            cmdLine34.Margin = new Padding(7, 5, 7, 5);
            cmdLine34.MinimumSize = new Size(594, 45);
            cmdLine34.Name = "cmdLine34";
            cmdLine34.Size = new Size(855, 46);
            cmdLine34.TabIndex = 33;
            // 
            // cmdLine35
            // 
            cmdLine35.AppendCrLf = true;
            cmdLine35.CommandText = "";
            cmdLine35.Dock = DockStyle.Fill;
            cmdLine35.Location = new Point(7, 1909);
            cmdLine35.Margin = new Padding(7, 5, 7, 5);
            cmdLine35.MinimumSize = new Size(594, 45);
            cmdLine35.Name = "cmdLine35";
            cmdLine35.Size = new Size(855, 46);
            cmdLine35.TabIndex = 34;
            // 
            // cmdLine36
            // 
            cmdLine36.AppendCrLf = true;
            cmdLine36.CommandText = "";
            cmdLine36.Dock = DockStyle.Fill;
            cmdLine36.Location = new Point(7, 1965);
            cmdLine36.Margin = new Padding(7, 5, 7, 5);
            cmdLine36.MinimumSize = new Size(594, 45);
            cmdLine36.Name = "cmdLine36";
            cmdLine36.Size = new Size(855, 46);
            cmdLine36.TabIndex = 35;
            // 
            // cmdLine37
            // 
            cmdLine37.AppendCrLf = true;
            cmdLine37.CommandText = "";
            cmdLine37.Dock = DockStyle.Fill;
            cmdLine37.Location = new Point(7, 2021);
            cmdLine37.Margin = new Padding(7, 5, 7, 5);
            cmdLine37.MinimumSize = new Size(594, 45);
            cmdLine37.Name = "cmdLine37";
            cmdLine37.Size = new Size(855, 46);
            cmdLine37.TabIndex = 36;
            // 
            // cmdLine38
            // 
            cmdLine38.AppendCrLf = true;
            cmdLine38.CommandText = "";
            cmdLine38.Dock = DockStyle.Fill;
            cmdLine38.Location = new Point(7, 2077);
            cmdLine38.Margin = new Padding(7, 5, 7, 5);
            cmdLine38.MinimumSize = new Size(594, 45);
            cmdLine38.Name = "cmdLine38";
            cmdLine38.Size = new Size(855, 46);
            cmdLine38.TabIndex = 37;
            // 
            // cmdLine39
            // 
            cmdLine39.AppendCrLf = true;
            cmdLine39.CommandText = "";
            cmdLine39.Dock = DockStyle.Fill;
            cmdLine39.Location = new Point(7, 2133);
            cmdLine39.Margin = new Padding(7, 5, 7, 5);
            cmdLine39.MinimumSize = new Size(594, 45);
            cmdLine39.Name = "cmdLine39";
            cmdLine39.Size = new Size(855, 46);
            cmdLine39.TabIndex = 38;
            // 
            // cmdLine40
            // 
            cmdLine40.AppendCrLf = true;
            cmdLine40.CommandText = "";
            cmdLine40.Dock = DockStyle.Fill;
            cmdLine40.Location = new Point(7, 2189);
            cmdLine40.Margin = new Padding(7, 5, 7, 5);
            cmdLine40.MinimumSize = new Size(594, 45);
            cmdLine40.Name = "cmdLine40";
            cmdLine40.Size = new Size(855, 46);
            cmdLine40.TabIndex = 39;
            // 
            // cmdLine41
            // 
            cmdLine41.AppendCrLf = true;
            cmdLine41.CommandText = "";
            cmdLine41.Dock = DockStyle.Fill;
            cmdLine41.Location = new Point(7, 2245);
            cmdLine41.Margin = new Padding(7, 5, 7, 5);
            cmdLine41.MinimumSize = new Size(594, 45);
            cmdLine41.Name = "cmdLine41";
            cmdLine41.Size = new Size(855, 46);
            cmdLine41.TabIndex = 40;
            // 
            // cmdLine42
            // 
            cmdLine42.AppendCrLf = true;
            cmdLine42.CommandText = "";
            cmdLine42.Dock = DockStyle.Fill;
            cmdLine42.Location = new Point(7, 2301);
            cmdLine42.Margin = new Padding(7, 5, 7, 5);
            cmdLine42.MinimumSize = new Size(594, 45);
            cmdLine42.Name = "cmdLine42";
            cmdLine42.Size = new Size(855, 46);
            cmdLine42.TabIndex = 41;
            // 
            // cmdLine43
            // 
            cmdLine43.AppendCrLf = true;
            cmdLine43.CommandText = "";
            cmdLine43.Dock = DockStyle.Fill;
            cmdLine43.Location = new Point(7, 2357);
            cmdLine43.Margin = new Padding(7, 5, 7, 5);
            cmdLine43.MinimumSize = new Size(594, 45);
            cmdLine43.Name = "cmdLine43";
            cmdLine43.Size = new Size(855, 46);
            cmdLine43.TabIndex = 42;
            // 
            // cmdLine44
            // 
            cmdLine44.AppendCrLf = true;
            cmdLine44.CommandText = "";
            cmdLine44.Dock = DockStyle.Fill;
            cmdLine44.Location = new Point(7, 2413);
            cmdLine44.Margin = new Padding(7, 5, 7, 5);
            cmdLine44.MinimumSize = new Size(594, 45);
            cmdLine44.Name = "cmdLine44";
            cmdLine44.Size = new Size(855, 46);
            cmdLine44.TabIndex = 43;
            // 
            // cmdLine45
            // 
            cmdLine45.AppendCrLf = true;
            cmdLine45.CommandText = "";
            cmdLine45.Dock = DockStyle.Fill;
            cmdLine45.Location = new Point(7, 2469);
            cmdLine45.Margin = new Padding(7, 5, 7, 5);
            cmdLine45.MinimumSize = new Size(594, 45);
            cmdLine45.Name = "cmdLine45";
            cmdLine45.Size = new Size(855, 46);
            cmdLine45.TabIndex = 44;
            // 
            // cmdLine46
            // 
            cmdLine46.AppendCrLf = true;
            cmdLine46.CommandText = "";
            cmdLine46.Dock = DockStyle.Fill;
            cmdLine46.Location = new Point(7, 2525);
            cmdLine46.Margin = new Padding(7, 5, 7, 5);
            cmdLine46.MinimumSize = new Size(594, 45);
            cmdLine46.Name = "cmdLine46";
            cmdLine46.Size = new Size(855, 46);
            cmdLine46.TabIndex = 45;
            // 
            // cmdLine47
            // 
            cmdLine47.AppendCrLf = true;
            cmdLine47.CommandText = "";
            cmdLine47.Dock = DockStyle.Fill;
            cmdLine47.Location = new Point(7, 2581);
            cmdLine47.Margin = new Padding(7, 5, 7, 5);
            cmdLine47.MinimumSize = new Size(594, 45);
            cmdLine47.Name = "cmdLine47";
            cmdLine47.Size = new Size(855, 46);
            cmdLine47.TabIndex = 46;
            // 
            // cmdLine48
            // 
            cmdLine48.AppendCrLf = true;
            cmdLine48.CommandText = "";
            cmdLine48.Dock = DockStyle.Fill;
            cmdLine48.Location = new Point(7, 2637);
            cmdLine48.Margin = new Padding(7, 5, 7, 5);
            cmdLine48.MinimumSize = new Size(594, 45);
            cmdLine48.Name = "cmdLine48";
            cmdLine48.Size = new Size(855, 46);
            cmdLine48.TabIndex = 47;
            // 
            // cmdLine49
            // 
            cmdLine49.AppendCrLf = true;
            cmdLine49.CommandText = "";
            cmdLine49.Dock = DockStyle.Fill;
            cmdLine49.Location = new Point(7, 2693);
            cmdLine49.Margin = new Padding(7, 5, 7, 5);
            cmdLine49.MinimumSize = new Size(594, 45);
            cmdLine49.Name = "cmdLine49";
            cmdLine49.Size = new Size(855, 46);
            cmdLine49.TabIndex = 48;
            // 
            // cmdLine50
            // 
            cmdLine50.AppendCrLf = true;
            cmdLine50.CommandText = "";
            cmdLine50.Dock = DockStyle.Fill;
            cmdLine50.Location = new Point(7, 2749);
            cmdLine50.Margin = new Padding(7, 5, 7, 5);
            cmdLine50.MinimumSize = new Size(594, 45);
            cmdLine50.Name = "cmdLine50";
            cmdLine50.Size = new Size(855, 46);
            cmdLine50.TabIndex = 49;
            // 
            // cmdLine51
            // 
            cmdLine51.AppendCrLf = true;
            cmdLine51.CommandText = "";
            cmdLine51.Dock = DockStyle.Fill;
            cmdLine51.Location = new Point(7, 2805);
            cmdLine51.Margin = new Padding(7, 5, 7, 5);
            cmdLine51.MinimumSize = new Size(594, 45);
            cmdLine51.Name = "cmdLine51";
            cmdLine51.Size = new Size(855, 46);
            cmdLine51.TabIndex = 50;
            // 
            // cmdLine52
            // 
            cmdLine52.AppendCrLf = true;
            cmdLine52.CommandText = "";
            cmdLine52.Dock = DockStyle.Fill;
            cmdLine52.Location = new Point(7, 2861);
            cmdLine52.Margin = new Padding(7, 5, 7, 5);
            cmdLine52.MinimumSize = new Size(594, 45);
            cmdLine52.Name = "cmdLine52";
            cmdLine52.Size = new Size(855, 46);
            cmdLine52.TabIndex = 51;
            // 
            // cmdLine53
            // 
            cmdLine53.AppendCrLf = true;
            cmdLine53.CommandText = "";
            cmdLine53.Dock = DockStyle.Fill;
            cmdLine53.Location = new Point(7, 2917);
            cmdLine53.Margin = new Padding(7, 5, 7, 5);
            cmdLine53.MinimumSize = new Size(594, 45);
            cmdLine53.Name = "cmdLine53";
            cmdLine53.Size = new Size(855, 46);
            cmdLine53.TabIndex = 52;
            // 
            // cmdLine54
            // 
            cmdLine54.AppendCrLf = true;
            cmdLine54.CommandText = "";
            cmdLine54.Dock = DockStyle.Fill;
            cmdLine54.Location = new Point(7, 2973);
            cmdLine54.Margin = new Padding(7, 5, 7, 5);
            cmdLine54.MinimumSize = new Size(594, 45);
            cmdLine54.Name = "cmdLine54";
            cmdLine54.Size = new Size(855, 46);
            cmdLine54.TabIndex = 53;
            // 
            // cmdLine55
            // 
            cmdLine55.AppendCrLf = true;
            cmdLine55.CommandText = "";
            cmdLine55.Dock = DockStyle.Fill;
            cmdLine55.Location = new Point(7, 3029);
            cmdLine55.Margin = new Padding(7, 5, 7, 5);
            cmdLine55.MinimumSize = new Size(594, 45);
            cmdLine55.Name = "cmdLine55";
            cmdLine55.Size = new Size(855, 46);
            cmdLine55.TabIndex = 54;
            // 
            // cmdLine56
            // 
            cmdLine56.AppendCrLf = true;
            cmdLine56.CommandText = "";
            cmdLine56.Dock = DockStyle.Fill;
            cmdLine56.Location = new Point(7, 3085);
            cmdLine56.Margin = new Padding(7, 5, 7, 5);
            cmdLine56.MinimumSize = new Size(594, 45);
            cmdLine56.Name = "cmdLine56";
            cmdLine56.Size = new Size(855, 46);
            cmdLine56.TabIndex = 55;
            // 
            // cmdLine57
            // 
            cmdLine57.AppendCrLf = true;
            cmdLine57.CommandText = "";
            cmdLine57.Dock = DockStyle.Fill;
            cmdLine57.Location = new Point(7, 3141);
            cmdLine57.Margin = new Padding(7, 5, 7, 5);
            cmdLine57.MinimumSize = new Size(594, 45);
            cmdLine57.Name = "cmdLine57";
            cmdLine57.Size = new Size(855, 46);
            cmdLine57.TabIndex = 56;
            // 
            // cmdLine58
            // 
            cmdLine58.AppendCrLf = true;
            cmdLine58.CommandText = "";
            cmdLine58.Dock = DockStyle.Fill;
            cmdLine58.Location = new Point(7, 3197);
            cmdLine58.Margin = new Padding(7, 5, 7, 5);
            cmdLine58.MinimumSize = new Size(594, 45);
            cmdLine58.Name = "cmdLine58";
            cmdLine58.Size = new Size(855, 46);
            cmdLine58.TabIndex = 57;
            // 
            // cmdLine59
            // 
            cmdLine59.AppendCrLf = true;
            cmdLine59.CommandText = "";
            cmdLine59.Dock = DockStyle.Fill;
            cmdLine59.Location = new Point(7, 3253);
            cmdLine59.Margin = new Padding(7, 5, 7, 5);
            cmdLine59.MinimumSize = new Size(594, 45);
            cmdLine59.Name = "cmdLine59";
            cmdLine59.Size = new Size(855, 46);
            cmdLine59.TabIndex = 58;
            // 
            // cmdLine60
            // 
            cmdLine60.AppendCrLf = true;
            cmdLine60.CommandText = "";
            cmdLine60.Dock = DockStyle.Fill;
            cmdLine60.Location = new Point(7, 3309);
            cmdLine60.Margin = new Padding(7, 5, 7, 5);
            cmdLine60.MinimumSize = new Size(594, 45);
            cmdLine60.Name = "cmdLine60";
            cmdLine60.Size = new Size(855, 46);
            cmdLine60.TabIndex = 59;
            // 
            // cmdLine61
            // 
            cmdLine61.AppendCrLf = true;
            cmdLine61.CommandText = "";
            cmdLine61.Dock = DockStyle.Fill;
            cmdLine61.Location = new Point(7, 3365);
            cmdLine61.Margin = new Padding(7, 5, 7, 5);
            cmdLine61.MinimumSize = new Size(594, 45);
            cmdLine61.Name = "cmdLine61";
            cmdLine61.Size = new Size(855, 46);
            cmdLine61.TabIndex = 60;
            // 
            // cmdLine62
            // 
            cmdLine62.AppendCrLf = true;
            cmdLine62.CommandText = "";
            cmdLine62.Dock = DockStyle.Fill;
            cmdLine62.Location = new Point(7, 3421);
            cmdLine62.Margin = new Padding(7, 5, 7, 5);
            cmdLine62.MinimumSize = new Size(594, 45);
            cmdLine62.Name = "cmdLine62";
            cmdLine62.Size = new Size(855, 46);
            cmdLine62.TabIndex = 61;
            // 
            // cmdLine63
            // 
            cmdLine63.AppendCrLf = true;
            cmdLine63.CommandText = "";
            cmdLine63.Dock = DockStyle.Fill;
            cmdLine63.Location = new Point(7, 3477);
            cmdLine63.Margin = new Padding(7, 5, 7, 5);
            cmdLine63.MinimumSize = new Size(594, 45);
            cmdLine63.Name = "cmdLine63";
            cmdLine63.Size = new Size(855, 46);
            cmdLine63.TabIndex = 62;
            // 
            // cmdLine64
            // 
            cmdLine64.AppendCrLf = true;
            cmdLine64.CommandText = "";
            cmdLine64.Dock = DockStyle.Fill;
            cmdLine64.Location = new Point(7, 3533);
            cmdLine64.Margin = new Padding(7, 5, 7, 5);
            cmdLine64.MinimumSize = new Size(594, 45);
            cmdLine64.Name = "cmdLine64";
            cmdLine64.Size = new Size(855, 46);
            cmdLine64.TabIndex = 63;
            // 
            // cmdLine65
            // 
            cmdLine65.AppendCrLf = true;
            cmdLine65.CommandText = "";
            cmdLine65.Dock = DockStyle.Fill;
            cmdLine65.Location = new Point(7, 3589);
            cmdLine65.Margin = new Padding(7, 5, 7, 5);
            cmdLine65.MinimumSize = new Size(594, 45);
            cmdLine65.Name = "cmdLine65";
            cmdLine65.Size = new Size(855, 46);
            cmdLine65.TabIndex = 64;
            // 
            // cmdLine66
            // 
            cmdLine66.AppendCrLf = true;
            cmdLine66.CommandText = "";
            cmdLine66.Dock = DockStyle.Fill;
            cmdLine66.Location = new Point(7, 3645);
            cmdLine66.Margin = new Padding(7, 5, 7, 5);
            cmdLine66.MinimumSize = new Size(594, 45);
            cmdLine66.Name = "cmdLine66";
            cmdLine66.Size = new Size(855, 46);
            cmdLine66.TabIndex = 65;
            // 
            // cmdLine67
            // 
            cmdLine67.AppendCrLf = true;
            cmdLine67.CommandText = "";
            cmdLine67.Dock = DockStyle.Fill;
            cmdLine67.Location = new Point(7, 3701);
            cmdLine67.Margin = new Padding(7, 5, 7, 5);
            cmdLine67.MinimumSize = new Size(594, 45);
            cmdLine67.Name = "cmdLine67";
            cmdLine67.Size = new Size(855, 46);
            cmdLine67.TabIndex = 66;
            // 
            // cmdLine68
            // 
            cmdLine68.AppendCrLf = true;
            cmdLine68.CommandText = "";
            cmdLine68.Dock = DockStyle.Fill;
            cmdLine68.Location = new Point(7, 3757);
            cmdLine68.Margin = new Padding(7, 5, 7, 5);
            cmdLine68.MinimumSize = new Size(594, 45);
            cmdLine68.Name = "cmdLine68";
            cmdLine68.Size = new Size(855, 46);
            cmdLine68.TabIndex = 67;
            // 
            // cmdLine69
            // 
            cmdLine69.AppendCrLf = true;
            cmdLine69.CommandText = "";
            cmdLine69.Dock = DockStyle.Fill;
            cmdLine69.Location = new Point(7, 3813);
            cmdLine69.Margin = new Padding(7, 5, 7, 5);
            cmdLine69.MinimumSize = new Size(594, 45);
            cmdLine69.Name = "cmdLine69";
            cmdLine69.Size = new Size(855, 46);
            cmdLine69.TabIndex = 68;
            // 
            // cmdLine70
            // 
            cmdLine70.AppendCrLf = true;
            cmdLine70.CommandText = "";
            cmdLine70.Dock = DockStyle.Fill;
            cmdLine70.Location = new Point(7, 3869);
            cmdLine70.Margin = new Padding(7, 5, 7, 5);
            cmdLine70.MinimumSize = new Size(594, 45);
            cmdLine70.Name = "cmdLine70";
            cmdLine70.Size = new Size(855, 46);
            cmdLine70.TabIndex = 69;
            // 
            // cmdLine71
            // 
            cmdLine71.AppendCrLf = true;
            cmdLine71.CommandText = "";
            cmdLine71.Dock = DockStyle.Fill;
            cmdLine71.Location = new Point(7, 3925);
            cmdLine71.Margin = new Padding(7, 5, 7, 5);
            cmdLine71.MinimumSize = new Size(594, 45);
            cmdLine71.Name = "cmdLine71";
            cmdLine71.Size = new Size(855, 46);
            cmdLine71.TabIndex = 70;
            // 
            // cmdLine72
            // 
            cmdLine72.AppendCrLf = true;
            cmdLine72.CommandText = "";
            cmdLine72.Dock = DockStyle.Fill;
            cmdLine72.Location = new Point(7, 3981);
            cmdLine72.Margin = new Padding(7, 5, 7, 5);
            cmdLine72.MinimumSize = new Size(594, 45);
            cmdLine72.Name = "cmdLine72";
            cmdLine72.Size = new Size(855, 46);
            cmdLine72.TabIndex = 71;
            // 
            // cmdLine73
            // 
            cmdLine73.AppendCrLf = true;
            cmdLine73.CommandText = "";
            cmdLine73.Dock = DockStyle.Fill;
            cmdLine73.Location = new Point(7, 4037);
            cmdLine73.Margin = new Padding(7, 5, 7, 5);
            cmdLine73.MinimumSize = new Size(594, 45);
            cmdLine73.Name = "cmdLine73";
            cmdLine73.Size = new Size(855, 46);
            cmdLine73.TabIndex = 72;
            // 
            // cmdLine74
            // 
            cmdLine74.AppendCrLf = true;
            cmdLine74.CommandText = "";
            cmdLine74.Dock = DockStyle.Fill;
            cmdLine74.Location = new Point(7, 4093);
            cmdLine74.Margin = new Padding(7, 5, 7, 5);
            cmdLine74.MinimumSize = new Size(594, 45);
            cmdLine74.Name = "cmdLine74";
            cmdLine74.Size = new Size(855, 46);
            cmdLine74.TabIndex = 73;
            // 
            // cmdLine75
            // 
            cmdLine75.AppendCrLf = true;
            cmdLine75.CommandText = "";
            cmdLine75.Dock = DockStyle.Fill;
            cmdLine75.Location = new Point(7, 4149);
            cmdLine75.Margin = new Padding(7, 5, 7, 5);
            cmdLine75.MinimumSize = new Size(594, 45);
            cmdLine75.Name = "cmdLine75";
            cmdLine75.Size = new Size(855, 46);
            cmdLine75.TabIndex = 74;
            // 
            // cmdLine76
            // 
            cmdLine76.AppendCrLf = true;
            cmdLine76.CommandText = "";
            cmdLine76.Dock = DockStyle.Fill;
            cmdLine76.Location = new Point(7, 4205);
            cmdLine76.Margin = new Padding(7, 5, 7, 5);
            cmdLine76.MinimumSize = new Size(594, 45);
            cmdLine76.Name = "cmdLine76";
            cmdLine76.Size = new Size(855, 46);
            cmdLine76.TabIndex = 75;
            // 
            // cmdLine77
            // 
            cmdLine77.AppendCrLf = true;
            cmdLine77.CommandText = "";
            cmdLine77.Dock = DockStyle.Fill;
            cmdLine77.Location = new Point(7, 4261);
            cmdLine77.Margin = new Padding(7, 5, 7, 5);
            cmdLine77.MinimumSize = new Size(594, 45);
            cmdLine77.Name = "cmdLine77";
            cmdLine77.Size = new Size(855, 46);
            cmdLine77.TabIndex = 76;
            // 
            // cmdLine78
            // 
            cmdLine78.AppendCrLf = true;
            cmdLine78.CommandText = "";
            cmdLine78.Dock = DockStyle.Fill;
            cmdLine78.Location = new Point(7, 4317);
            cmdLine78.Margin = new Padding(7, 5, 7, 5);
            cmdLine78.MinimumSize = new Size(594, 45);
            cmdLine78.Name = "cmdLine78";
            cmdLine78.Size = new Size(855, 46);
            cmdLine78.TabIndex = 77;
            // 
            // cmdLine79
            // 
            cmdLine79.AppendCrLf = true;
            cmdLine79.CommandText = "";
            cmdLine79.Dock = DockStyle.Fill;
            cmdLine79.Location = new Point(7, 4373);
            cmdLine79.Margin = new Padding(7, 5, 7, 5);
            cmdLine79.MinimumSize = new Size(594, 45);
            cmdLine79.Name = "cmdLine79";
            cmdLine79.Size = new Size(855, 46);
            cmdLine79.TabIndex = 78;
            // 
            // cmdLine80
            // 
            cmdLine80.AppendCrLf = true;
            cmdLine80.CommandText = "";
            cmdLine80.Dock = DockStyle.Fill;
            cmdLine80.Location = new Point(7, 4429);
            cmdLine80.Margin = new Padding(7, 5, 7, 5);
            cmdLine80.MinimumSize = new Size(594, 45);
            cmdLine80.Name = "cmdLine80";
            cmdLine80.Size = new Size(855, 46);
            cmdLine80.TabIndex = 79;
            // 
            // cmdLine81
            // 
            cmdLine81.AppendCrLf = true;
            cmdLine81.CommandText = "";
            cmdLine81.Dock = DockStyle.Fill;
            cmdLine81.Location = new Point(7, 4485);
            cmdLine81.Margin = new Padding(7, 5, 7, 5);
            cmdLine81.MinimumSize = new Size(594, 45);
            cmdLine81.Name = "cmdLine81";
            cmdLine81.Size = new Size(855, 46);
            cmdLine81.TabIndex = 80;
            // 
            // cmdLine82
            // 
            cmdLine82.AppendCrLf = true;
            cmdLine82.CommandText = "";
            cmdLine82.Dock = DockStyle.Fill;
            cmdLine82.Location = new Point(7, 4541);
            cmdLine82.Margin = new Padding(7, 5, 7, 5);
            cmdLine82.MinimumSize = new Size(594, 45);
            cmdLine82.Name = "cmdLine82";
            cmdLine82.Size = new Size(855, 46);
            cmdLine82.TabIndex = 81;
            // 
            // cmdLine83
            // 
            cmdLine83.AppendCrLf = true;
            cmdLine83.CommandText = "";
            cmdLine83.Dock = DockStyle.Fill;
            cmdLine83.Location = new Point(7, 4597);
            cmdLine83.Margin = new Padding(7, 5, 7, 5);
            cmdLine83.MinimumSize = new Size(594, 45);
            cmdLine83.Name = "cmdLine83";
            cmdLine83.Size = new Size(855, 46);
            cmdLine83.TabIndex = 82;
            // 
            // cmdLine84
            // 
            cmdLine84.AppendCrLf = true;
            cmdLine84.CommandText = "";
            cmdLine84.Dock = DockStyle.Fill;
            cmdLine84.Location = new Point(7, 4653);
            cmdLine84.Margin = new Padding(7, 5, 7, 5);
            cmdLine84.MinimumSize = new Size(594, 45);
            cmdLine84.Name = "cmdLine84";
            cmdLine84.Size = new Size(855, 46);
            cmdLine84.TabIndex = 83;
            // 
            // cmdLine85
            // 
            cmdLine85.AppendCrLf = true;
            cmdLine85.CommandText = "";
            cmdLine85.Dock = DockStyle.Fill;
            cmdLine85.Location = new Point(7, 4709);
            cmdLine85.Margin = new Padding(7, 5, 7, 5);
            cmdLine85.MinimumSize = new Size(594, 45);
            cmdLine85.Name = "cmdLine85";
            cmdLine85.Size = new Size(855, 46);
            cmdLine85.TabIndex = 84;
            // 
            // cmdLine86
            // 
            cmdLine86.AppendCrLf = true;
            cmdLine86.CommandText = "";
            cmdLine86.Dock = DockStyle.Fill;
            cmdLine86.Location = new Point(7, 4765);
            cmdLine86.Margin = new Padding(7, 5, 7, 5);
            cmdLine86.MinimumSize = new Size(594, 45);
            cmdLine86.Name = "cmdLine86";
            cmdLine86.Size = new Size(855, 46);
            cmdLine86.TabIndex = 85;
            // 
            // cmdLine87
            // 
            cmdLine87.AppendCrLf = true;
            cmdLine87.CommandText = "";
            cmdLine87.Dock = DockStyle.Fill;
            cmdLine87.Location = new Point(7, 4821);
            cmdLine87.Margin = new Padding(7, 5, 7, 5);
            cmdLine87.MinimumSize = new Size(594, 45);
            cmdLine87.Name = "cmdLine87";
            cmdLine87.Size = new Size(855, 46);
            cmdLine87.TabIndex = 86;
            // 
            // cmdLine88
            // 
            cmdLine88.AppendCrLf = true;
            cmdLine88.CommandText = "";
            cmdLine88.Dock = DockStyle.Fill;
            cmdLine88.Location = new Point(7, 4877);
            cmdLine88.Margin = new Padding(7, 5, 7, 5);
            cmdLine88.MinimumSize = new Size(594, 45);
            cmdLine88.Name = "cmdLine88";
            cmdLine88.Size = new Size(855, 46);
            cmdLine88.TabIndex = 87;
            // 
            // cmdLine89
            // 
            cmdLine89.AppendCrLf = true;
            cmdLine89.CommandText = "";
            cmdLine89.Dock = DockStyle.Fill;
            cmdLine89.Location = new Point(7, 4933);
            cmdLine89.Margin = new Padding(7, 5, 7, 5);
            cmdLine89.MinimumSize = new Size(594, 45);
            cmdLine89.Name = "cmdLine89";
            cmdLine89.Size = new Size(855, 46);
            cmdLine89.TabIndex = 88;
            // 
            // cmdLine90
            // 
            cmdLine90.AppendCrLf = true;
            cmdLine90.CommandText = "";
            cmdLine90.Dock = DockStyle.Fill;
            cmdLine90.Location = new Point(7, 4989);
            cmdLine90.Margin = new Padding(7, 5, 7, 5);
            cmdLine90.MinimumSize = new Size(594, 45);
            cmdLine90.Name = "cmdLine90";
            cmdLine90.Size = new Size(855, 46);
            cmdLine90.TabIndex = 89;
            // 
            // cmdLine91
            // 
            cmdLine91.AppendCrLf = true;
            cmdLine91.CommandText = "";
            cmdLine91.Dock = DockStyle.Fill;
            cmdLine91.Location = new Point(7, 5045);
            cmdLine91.Margin = new Padding(7, 5, 7, 5);
            cmdLine91.MinimumSize = new Size(594, 45);
            cmdLine91.Name = "cmdLine91";
            cmdLine91.Size = new Size(855, 46);
            cmdLine91.TabIndex = 90;
            // 
            // cmdLine92
            // 
            cmdLine92.AppendCrLf = true;
            cmdLine92.CommandText = "";
            cmdLine92.Dock = DockStyle.Fill;
            cmdLine92.Location = new Point(7, 5101);
            cmdLine92.Margin = new Padding(7, 5, 7, 5);
            cmdLine92.MinimumSize = new Size(594, 45);
            cmdLine92.Name = "cmdLine92";
            cmdLine92.Size = new Size(855, 46);
            cmdLine92.TabIndex = 91;
            // 
            // cmdLine93
            // 
            cmdLine93.AppendCrLf = true;
            cmdLine93.CommandText = "";
            cmdLine93.Dock = DockStyle.Fill;
            cmdLine93.Location = new Point(7, 5157);
            cmdLine93.Margin = new Padding(7, 5, 7, 5);
            cmdLine93.MinimumSize = new Size(594, 45);
            cmdLine93.Name = "cmdLine93";
            cmdLine93.Size = new Size(855, 46);
            cmdLine93.TabIndex = 92;
            // 
            // cmdLine94
            // 
            cmdLine94.AppendCrLf = true;
            cmdLine94.CommandText = "";
            cmdLine94.Dock = DockStyle.Fill;
            cmdLine94.Location = new Point(7, 5213);
            cmdLine94.Margin = new Padding(7, 5, 7, 5);
            cmdLine94.MinimumSize = new Size(594, 45);
            cmdLine94.Name = "cmdLine94";
            cmdLine94.Size = new Size(855, 46);
            cmdLine94.TabIndex = 93;
            // 
            // cmdLine95
            // 
            cmdLine95.AppendCrLf = true;
            cmdLine95.CommandText = "";
            cmdLine95.Dock = DockStyle.Fill;
            cmdLine95.Location = new Point(7, 5269);
            cmdLine95.Margin = new Padding(7, 5, 7, 5);
            cmdLine95.MinimumSize = new Size(594, 45);
            cmdLine95.Name = "cmdLine95";
            cmdLine95.Size = new Size(855, 46);
            cmdLine95.TabIndex = 94;
            // 
            // cmdLine96
            // 
            cmdLine96.AppendCrLf = true;
            cmdLine96.CommandText = "";
            cmdLine96.Dock = DockStyle.Fill;
            cmdLine96.Location = new Point(7, 5325);
            cmdLine96.Margin = new Padding(7, 5, 7, 5);
            cmdLine96.MinimumSize = new Size(594, 45);
            cmdLine96.Name = "cmdLine96";
            cmdLine96.Size = new Size(855, 46);
            cmdLine96.TabIndex = 95;
            // 
            // cmdLine97
            // 
            cmdLine97.AppendCrLf = true;
            cmdLine97.CommandText = "";
            cmdLine97.Dock = DockStyle.Fill;
            cmdLine97.Location = new Point(7, 5381);
            cmdLine97.Margin = new Padding(7, 5, 7, 5);
            cmdLine97.MinimumSize = new Size(594, 45);
            cmdLine97.Name = "cmdLine97";
            cmdLine97.Size = new Size(855, 46);
            cmdLine97.TabIndex = 96;
            // 
            // cmdLine98
            // 
            cmdLine98.AppendCrLf = true;
            cmdLine98.CommandText = "";
            cmdLine98.Dock = DockStyle.Fill;
            cmdLine98.Location = new Point(7, 5437);
            cmdLine98.Margin = new Padding(7, 5, 7, 5);
            cmdLine98.MinimumSize = new Size(594, 45);
            cmdLine98.Name = "cmdLine98";
            cmdLine98.Size = new Size(855, 46);
            cmdLine98.TabIndex = 97;
            // 
            // cmdLine99
            // 
            cmdLine99.AppendCrLf = true;
            cmdLine99.CommandText = "";
            cmdLine99.Dock = DockStyle.Fill;
            cmdLine99.Location = new Point(7, 5493);
            cmdLine99.Margin = new Padding(7, 5, 7, 5);
            cmdLine99.MinimumSize = new Size(594, 45);
            cmdLine99.Name = "cmdLine99";
            cmdLine99.Size = new Size(855, 46);
            cmdLine99.TabIndex = 98;
            // 
            // cmdLine100
            // 
            cmdLine100.AppendCrLf = true;
            cmdLine100.CommandText = "";
            cmdLine100.Dock = DockStyle.Fill;
            cmdLine100.Location = new Point(7, 5549);
            cmdLine100.Margin = new Padding(7, 5, 7, 5);
            cmdLine100.MinimumSize = new Size(594, 45);
            cmdLine100.Name = "cmdLine100";
            cmdLine100.Size = new Size(855, 46);
            cmdLine100.TabIndex = 99;
            // 
            // tableLayoutLogArea
            // 
            tableLayoutLogArea.ColumnCount = 1;
            tableLayoutLogArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutLogArea.Controls.Add(lblMonitorTitle, 0, 1);
            tableLayoutLogArea.Controls.Add(txtMonitor, 0, 2);
            tableLayoutLogArea.Controls.Add(panel1, 0, 0);
            tableLayoutLogArea.Dock = DockStyle.Fill;
            tableLayoutLogArea.Location = new Point(0, 0);
            tableLayoutLogArea.Margin = new Padding(3, 4, 3, 4);
            tableLayoutLogArea.Name = "tableLayoutLogArea";
            tableLayoutLogArea.RowCount = 3;
            tableLayoutLogArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            tableLayoutLogArea.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutLogArea.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutLogArea.Size = new Size(789, 944);
            tableLayoutLogArea.TabIndex = 0;
            // 
            // lblMonitorTitle
            // 
            lblMonitorTitle.AutoSize = true;
            lblMonitorTitle.Dock = DockStyle.Fill;
            lblMonitorTitle.Location = new Point(7, 154);
            lblMonitorTitle.Margin = new Padding(7, 4, 3, 0);
            lblMonitorTitle.Name = "lblMonitorTitle";
            lblMonitorTitle.Size = new Size(779, 32);
            lblMonitorTitle.TabIndex = 1;
            lblMonitorTitle.Text = "Received / transmitted frames monitor";
            lblMonitorTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMonitor
            // 
            txtMonitor.Dock = DockStyle.Fill;
            txtMonitor.Font = new Font("Consolas", 10F);
            txtMonitor.Location = new Point(7, 190);
            txtMonitor.Margin = new Padding(7, 4, 7, 8);
            txtMonitor.Name = "txtMonitor";
            txtMonitor.Size = new Size(775, 746);
            txtMonitor.TabIndex = 2;
            txtMonitor.Text = "";
            txtMonitor.WordWrap = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(tableLayoutMonitorSettings);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(783, 144);
            panel1.TabIndex = 9;
            // 
            // tableLayoutMonitorSettings
            // 
            tableLayoutMonitorSettings.BackColor = SystemColors.Control;
            tableLayoutMonitorSettings.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutMonitorSettings.ColumnCount = 4;
            tableLayoutMonitorSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutMonitorSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutMonitorSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutMonitorSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutMonitorSettings.Controls.Add(btnSaveMonitor, 2, 0);
            tableLayoutMonitorSettings.Controls.Add(panelMonitorSettingsTitle, 0, 0);
            tableLayoutMonitorSettings.Controls.Add(btnClearMonitor, 3, 2);
            tableLayoutMonitorSettings.Controls.Add(btnExportCommands, 3, 0);
            tableLayoutMonitorSettings.Controls.Add(btnImportCommands, 3, 1);
            tableLayoutMonitorSettings.Controls.Add(chkShowRx, 0, 2);
            tableLayoutMonitorSettings.Controls.Add(chkShowTx, 0, 1);
            tableLayoutMonitorSettings.Controls.Add(chkShowCR, 1, 2);
            tableLayoutMonitorSettings.Controls.Add(chkShowLF, 1, 1);
            tableLayoutMonitorSettings.Controls.Add(chkDelimiterRx, 2, 2);
            tableLayoutMonitorSettings.Controls.Add(chkDelimiterTx, 2, 1);
            tableLayoutMonitorSettings.Dock = DockStyle.Fill;
            tableLayoutMonitorSettings.Location = new Point(0, 0);
            tableLayoutMonitorSettings.Name = "tableLayoutMonitorSettings";
            tableLayoutMonitorSettings.RowCount = 3;
            tableLayoutMonitorSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutMonitorSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutMonitorSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutMonitorSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutMonitorSettings.Size = new Size(783, 144);
            tableLayoutMonitorSettings.TabIndex = 9;
            // 
            // btnSaveMonitor
            // 
            btnSaveMonitor.Anchor = AnchorStyles.None;
            btnSaveMonitor.Location = new Point(428, 5);
            btnSaveMonitor.Margin = new Padding(0);
            btnSaveMonitor.Name = "btnSaveMonitor";
            btnSaveMonitor.Size = new Size(120, 38);
            btnSaveMonitor.TabIndex = 10;
            btnSaveMonitor.Text = "Save Monitor";
            btnSaveMonitor.UseVisualStyleBackColor = true;
            // 
            // panelMonitorSettingsTitle
            // 
            panelMonitorSettingsTitle.BorderStyle = BorderStyle.FixedSingle;
            tableLayoutMonitorSettings.SetColumnSpan(panelMonitorSettingsTitle, 2);
            panelMonitorSettingsTitle.Controls.Add(label1);
            panelMonitorSettingsTitle.Dock = DockStyle.Fill;
            panelMonitorSettingsTitle.Location = new Point(1, 1);
            panelMonitorSettingsTitle.Margin = new Padding(0);
            panelMonitorSettingsTitle.Name = "panelMonitorSettingsTitle";
            panelMonitorSettingsTitle.Size = new Size(389, 46);
            panelMonitorSettingsTitle.TabIndex = 9;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(93, 8);
            label1.Name = "label1";
            label1.Size = new Size(200, 32);
            label1.TabIndex = 0;
            label1.Text = "Monitor Settings";
            // 
            // btnClearMonitor
            // 
            btnClearMonitor.Anchor = AnchorStyles.None;
            btnClearMonitor.Location = new Point(624, 100);
            btnClearMonitor.Margin = new Padding(0);
            btnClearMonitor.Name = "btnClearMonitor";
            btnClearMonitor.Size = new Size(120, 38);
            btnClearMonitor.TabIndex = 6;
            btnClearMonitor.Text = "Clear Monitor";
            btnClearMonitor.UseVisualStyleBackColor = true;
            // 
            // btnExportCommands
            // 
            btnExportCommands.Anchor = AnchorStyles.None;
            btnExportCommands.Location = new Point(624, 5);
            btnExportCommands.Margin = new Padding(0);
            btnExportCommands.Name = "btnExportCommands";
            btnExportCommands.Size = new Size(120, 38);
            btnExportCommands.TabIndex = 8;
            btnExportCommands.Text = "Export AT";
            btnExportCommands.UseVisualStyleBackColor = true;
            // 
            // btnImportCommands
            // 
            btnImportCommands.Anchor = AnchorStyles.None;
            btnImportCommands.Location = new Point(624, 52);
            btnImportCommands.Margin = new Padding(0);
            btnImportCommands.Name = "btnImportCommands";
            btnImportCommands.Size = new Size(120, 38);
            btnImportCommands.TabIndex = 7;
            btnImportCommands.Text = "Import AT";
            btnImportCommands.UseVisualStyleBackColor = true;
            // 
            // chkShowRx
            // 
            chkShowRx.Anchor = AnchorStyles.Left;
            chkShowRx.AutoSize = true;
            chkShowRx.Checked = true;
            chkShowRx.CheckState = CheckState.Checked;
            chkShowRx.Location = new Point(4, 107);
            chkShowRx.Margin = new Padding(3, 4, 3, 4);
            chkShowRx.Name = "chkShowRx";
            chkShowRx.Size = new Size(89, 24);
            chkShowRx.TabIndex = 1;
            chkShowRx.Text = "Show RX";
            chkShowRx.UseVisualStyleBackColor = true;
            // 
            // chkShowTx
            // 
            chkShowTx.Anchor = AnchorStyles.Left;
            chkShowTx.AutoSize = true;
            chkShowTx.Checked = true;
            chkShowTx.CheckState = CheckState.Checked;
            chkShowTx.Location = new Point(4, 59);
            chkShowTx.Margin = new Padding(3, 4, 3, 4);
            chkShowTx.Name = "chkShowTx";
            chkShowTx.Size = new Size(88, 24);
            chkShowTx.TabIndex = 0;
            chkShowTx.Text = "Show TX";
            chkShowTx.UseVisualStyleBackColor = true;
            // 
            // chkShowCR
            // 
            chkShowCR.Anchor = AnchorStyles.Left;
            chkShowCR.AutoSize = true;
            chkShowCR.Checked = true;
            chkShowCR.CheckState = CheckState.Checked;
            chkShowCR.Location = new Point(199, 107);
            chkShowCR.Margin = new Padding(3, 4, 3, 4);
            chkShowCR.Name = "chkShowCR";
            chkShowCR.Size = new Size(89, 24);
            chkShowCR.TabIndex = 2;
            chkShowCR.Text = "Show CR";
            chkShowCR.UseVisualStyleBackColor = true;
            // 
            // chkShowLF
            // 
            chkShowLF.Anchor = AnchorStyles.Left;
            chkShowLF.AutoSize = true;
            chkShowLF.Checked = true;
            chkShowLF.CheckState = CheckState.Checked;
            chkShowLF.Location = new Point(199, 59);
            chkShowLF.Margin = new Padding(3, 4, 3, 4);
            chkShowLF.Name = "chkShowLF";
            chkShowLF.Size = new Size(85, 24);
            chkShowLF.TabIndex = 3;
            chkShowLF.Text = "Show LF";
            chkShowLF.UseVisualStyleBackColor = true;
            // 
            // chkDelimiterRx
            // 
            chkDelimiterRx.Anchor = AnchorStyles.Left;
            chkDelimiterRx.AutoSize = true;
            chkDelimiterRx.Checked = true;
            chkDelimiterRx.CheckState = CheckState.Checked;
            chkDelimiterRx.Location = new Point(394, 107);
            chkDelimiterRx.Margin = new Padding(3, 4, 3, 4);
            chkDelimiterRx.Name = "chkDelimiterRx";
            chkDelimiterRx.Size = new Size(115, 24);
            chkDelimiterRx.TabIndex = 5;
            chkDelimiterRx.Text = "Delimiter RX";
            chkDelimiterRx.UseVisualStyleBackColor = true;
            // 
            // chkDelimiterTx
            // 
            chkDelimiterTx.Anchor = AnchorStyles.Left;
            chkDelimiterTx.AutoSize = true;
            chkDelimiterTx.Checked = true;
            chkDelimiterTx.CheckState = CheckState.Checked;
            chkDelimiterTx.Location = new Point(394, 59);
            chkDelimiterTx.Margin = new Padding(3, 4, 3, 4);
            chkDelimiterTx.Name = "chkDelimiterTx";
            chkDelimiterTx.Size = new Size(114, 24);
            chkDelimiterTx.TabIndex = 4;
            chkDelimiterTx.Text = "Delimiter TX";
            chkDelimiterTx.UseVisualStyleBackColor = true;
            // 
            // tabSerial
            // 
            tabSerial.Controls.Add(tableLayoutSerialTab);
            tabSerial.Location = new Point(4, 29);
            tabSerial.Margin = new Padding(3, 4, 3, 4);
            tabSerial.Name = "tabSerial";
            tabSerial.Padding = new Padding(14, 16, 14, 16);
            tabSerial.Size = new Size(192, 67);
            tabSerial.TabIndex = 1;
            tabSerial.Text = "Serial Port";
            tabSerial.UseVisualStyleBackColor = true;
            // 
            // tableLayoutSerialTab
            // 
            tableLayoutSerialTab.ColumnCount = 2;
            tableLayoutSerialTab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutSerialTab.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutSerialTab.Controls.Add(groupSerialBasics, 0, 0);
            tableLayoutSerialTab.Controls.Add(groupSerialOptions, 1, 0);
            tableLayoutSerialTab.Dock = DockStyle.Fill;
            tableLayoutSerialTab.Location = new Point(14, 16);
            tableLayoutSerialTab.Margin = new Padding(0);
            tableLayoutSerialTab.Name = "tableLayoutSerialTab";
            tableLayoutSerialTab.RowCount = 1;
            tableLayoutSerialTab.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutSerialTab.Size = new Size(164, 35);
            tableLayoutSerialTab.TabIndex = 0;
            // 
            // groupSerialBasics
            // 
            groupSerialBasics.Controls.Add(tableLayoutSerialBasics);
            groupSerialBasics.Dock = DockStyle.Fill;
            groupSerialBasics.Location = new Point(0, 0);
            groupSerialBasics.Margin = new Padding(0, 0, 12, 0);
            groupSerialBasics.Name = "groupSerialBasics";
            groupSerialBasics.Padding = new Padding(14, 16, 14, 16);
            groupSerialBasics.Size = new Size(70, 35);
            groupSerialBasics.TabIndex = 0;
            groupSerialBasics.TabStop = false;
            groupSerialBasics.Text = "Basic serial parameters";
            // 
            // tableLayoutSerialBasics
            // 
            tableLayoutSerialBasics.ColumnCount = 4;
            tableLayoutSerialBasics.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutSerialBasics.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            tableLayoutSerialBasics.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutSerialBasics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutSerialBasics.Controls.Add(lblPortName, 0, 1);
            tableLayoutSerialBasics.Controls.Add(cmbPortName, 1, 1);
            tableLayoutSerialBasics.Controls.Add(btnRefreshPorts, 2, 1);
            tableLayoutSerialBasics.Controls.Add(lblBaudRate, 0, 2);
            tableLayoutSerialBasics.Controls.Add(cmbBaudRate, 1, 2);
            tableLayoutSerialBasics.Controls.Add(lblDataBits, 0, 3);
            tableLayoutSerialBasics.Controls.Add(cmbDataBits, 1, 3);
            tableLayoutSerialBasics.Controls.Add(lblParity, 0, 4);
            tableLayoutSerialBasics.Controls.Add(cmbParity, 1, 4);
            tableLayoutSerialBasics.Controls.Add(lblStopBits, 0, 5);
            tableLayoutSerialBasics.Controls.Add(cmbStopBits, 1, 5);
            tableLayoutSerialBasics.Controls.Add(lblHandshake, 0, 6);
            tableLayoutSerialBasics.Controls.Add(cmbHandshake, 1, 6);
            tableLayoutSerialBasics.Dock = DockStyle.Fill;
            tableLayoutSerialBasics.Location = new Point(14, 36);
            tableLayoutSerialBasics.Margin = new Padding(3, 4, 3, 4);
            tableLayoutSerialBasics.Name = "tableLayoutSerialBasics";
            tableLayoutSerialBasics.RowCount = 10;
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialBasics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutSerialBasics.Size = new Size(42, 0);
            tableLayoutSerialBasics.TabIndex = 0;
            // 
            // lblPortName
            // 
            lblPortName.Anchor = AnchorStyles.Left;
            lblPortName.AutoSize = true;
            lblPortName.Location = new Point(3, 59);
            lblPortName.Name = "lblPortName";
            lblPortName.Size = new Size(76, 20);
            lblPortName.TabIndex = 0;
            lblPortName.Text = "Port name";
            lblPortName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbPortName
            // 
            cmbPortName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbPortName.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPortName.FormattingEnabled = true;
            cmbPortName.Location = new Point(163, 55);
            cmbPortName.Margin = new Padding(3, 4, 3, 4);
            cmbPortName.Name = "cmbPortName";
            cmbPortName.Size = new Size(244, 28);
            cmbPortName.TabIndex = 1;
            // 
            // btnRefreshPorts
            // 
            btnRefreshPorts.Anchor = AnchorStyles.None;
            btnRefreshPorts.Location = new Point(425, 50);
            btnRefreshPorts.Margin = new Padding(3, 4, 3, 4);
            btnRefreshPorts.Name = "btnRefreshPorts";
            btnRefreshPorts.Size = new Size(130, 38);
            btnRefreshPorts.TabIndex = 2;
            btnRefreshPorts.Text = "Refresh ports";
            btnRefreshPorts.UseVisualStyleBackColor = true;
            // 
            // lblBaudRate
            // 
            lblBaudRate.Anchor = AnchorStyles.Left;
            lblBaudRate.AutoSize = true;
            lblBaudRate.Location = new Point(3, 105);
            lblBaudRate.Name = "lblBaudRate";
            lblBaudRate.Size = new Size(73, 20);
            lblBaudRate.TabIndex = 3;
            lblBaudRate.Text = "Baud rate";
            lblBaudRate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbBaudRate
            // 
            cmbBaudRate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBaudRate.FormattingEnabled = true;
            cmbBaudRate.Items.AddRange(new object[] { "300", "600", "1200", "1800", "2400", "4800", "7200", "9600", "14400", "19200", "28800", "38400", "56000", "57600", "115200" });
            cmbBaudRate.Location = new Point(163, 101);
            cmbBaudRate.Margin = new Padding(3, 4, 3, 4);
            cmbBaudRate.Name = "cmbBaudRate";
            cmbBaudRate.Size = new Size(244, 28);
            cmbBaudRate.TabIndex = 4;
            // 
            // lblDataBits
            // 
            lblDataBits.Anchor = AnchorStyles.Left;
            lblDataBits.AutoSize = true;
            lblDataBits.Location = new Point(3, 151);
            lblDataBits.Name = "lblDataBits";
            lblDataBits.Size = new Size(69, 20);
            lblDataBits.TabIndex = 5;
            lblDataBits.Text = "Data bits";
            lblDataBits.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbDataBits
            // 
            cmbDataBits.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataBits.FormattingEnabled = true;
            cmbDataBits.Items.AddRange(new object[] { "5", "6", "7", "8" });
            cmbDataBits.Location = new Point(163, 147);
            cmbDataBits.Margin = new Padding(3, 4, 3, 4);
            cmbDataBits.Name = "cmbDataBits";
            cmbDataBits.Size = new Size(244, 28);
            cmbDataBits.TabIndex = 6;
            // 
            // lblParity
            // 
            lblParity.Anchor = AnchorStyles.Left;
            lblParity.AutoSize = true;
            lblParity.Location = new Point(3, 197);
            lblParity.Name = "lblParity";
            lblParity.Size = new Size(45, 20);
            lblParity.TabIndex = 7;
            lblParity.Text = "Parity";
            lblParity.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbParity
            // 
            cmbParity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbParity.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParity.FormattingEnabled = true;
            cmbParity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            cmbParity.Location = new Point(163, 193);
            cmbParity.Margin = new Padding(3, 4, 3, 4);
            cmbParity.Name = "cmbParity";
            cmbParity.Size = new Size(244, 28);
            cmbParity.TabIndex = 8;
            // 
            // lblStopBits
            // 
            lblStopBits.Anchor = AnchorStyles.Left;
            lblStopBits.AutoSize = true;
            lblStopBits.Location = new Point(3, 243);
            lblStopBits.Name = "lblStopBits";
            lblStopBits.Size = new Size(68, 20);
            lblStopBits.TabIndex = 9;
            lblStopBits.Text = "Stop bits";
            lblStopBits.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbStopBits
            // 
            cmbStopBits.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStopBits.FormattingEnabled = true;
            cmbStopBits.Items.AddRange(new object[] { "None", "One", "Two", "OnePointFive" });
            cmbStopBits.Location = new Point(163, 239);
            cmbStopBits.Margin = new Padding(3, 4, 3, 4);
            cmbStopBits.Name = "cmbStopBits";
            cmbStopBits.Size = new Size(244, 28);
            cmbStopBits.TabIndex = 10;
            // 
            // lblHandshake
            // 
            lblHandshake.Anchor = AnchorStyles.Left;
            lblHandshake.AutoSize = true;
            lblHandshake.Location = new Point(3, 289);
            lblHandshake.Name = "lblHandshake";
            lblHandshake.Size = new Size(82, 20);
            lblHandshake.TabIndex = 11;
            lblHandshake.Text = "Handshake";
            lblHandshake.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbHandshake
            // 
            cmbHandshake.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbHandshake.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHandshake.FormattingEnabled = true;
            cmbHandshake.Items.AddRange(new object[] { "None", "XOnXOff", "RequestToSend", "RequestToSendXOnXOff" });
            cmbHandshake.Location = new Point(163, 285);
            cmbHandshake.Margin = new Padding(3, 4, 3, 4);
            cmbHandshake.Name = "cmbHandshake";
            cmbHandshake.Size = new Size(244, 28);
            cmbHandshake.TabIndex = 12;
            // 
            // groupSerialOptions
            // 
            groupSerialOptions.Controls.Add(tableLayoutSerialOptions);
            groupSerialOptions.Dock = DockStyle.Fill;
            groupSerialOptions.Location = new Point(82, 0);
            groupSerialOptions.Margin = new Padding(0);
            groupSerialOptions.Name = "groupSerialOptions";
            groupSerialOptions.Padding = new Padding(14, 16, 14, 16);
            groupSerialOptions.Size = new Size(82, 35);
            groupSerialOptions.TabIndex = 1;
            groupSerialOptions.TabStop = false;
            groupSerialOptions.Text = "Port control and monitoring";
            // 
            // tableLayoutSerialOptions
            // 
            tableLayoutSerialOptions.ColumnCount = 3;
            tableLayoutSerialOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayoutSerialOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
            tableLayoutSerialOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutSerialOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutSerialOptions.Controls.Add(btnOpenPort, 0, 6);
            tableLayoutSerialOptions.Controls.Add(btnClosePort, 1, 6);
            tableLayoutSerialOptions.Controls.Add(lblReadTimeout, 0, 1);
            tableLayoutSerialOptions.Controls.Add(nudReadTimeout, 1, 1);
            tableLayoutSerialOptions.Controls.Add(lblWriteTimeout, 0, 2);
            tableLayoutSerialOptions.Controls.Add(nudWriteTimeout, 1, 2);
            tableLayoutSerialOptions.Controls.Add(lblRxMonitorFlushDelay, 0, 3);
            tableLayoutSerialOptions.Controls.Add(nudRxMonitorFlushDelay, 1, 3);
            tableLayoutSerialOptions.Controls.Add(chkRtsEnable, 0, 4);
            tableLayoutSerialOptions.Controls.Add(chkDtrEnable, 1, 4);
            tableLayoutSerialOptions.Dock = DockStyle.Fill;
            tableLayoutSerialOptions.Location = new Point(14, 36);
            tableLayoutSerialOptions.Margin = new Padding(3, 4, 3, 4);
            tableLayoutSerialOptions.Name = "tableLayoutSerialOptions";
            tableLayoutSerialOptions.RowCount = 11;
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutSerialOptions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutSerialOptions.Size = new Size(54, 0);
            tableLayoutSerialOptions.TabIndex = 0;
            // 
            // btnOpenPort
            // 
            btnOpenPort.Anchor = AnchorStyles.Left;
            btnOpenPort.Location = new Point(3, 280);
            btnOpenPort.Margin = new Padding(3, 4, 3, 4);
            btnOpenPort.Name = "btnOpenPort";
            btnOpenPort.Size = new Size(130, 38);
            btnOpenPort.TabIndex = 10;
            btnOpenPort.Text = "Open port";
            btnOpenPort.UseVisualStyleBackColor = true;
            // 
            // btnClosePort
            // 
            btnClosePort.Anchor = AnchorStyles.Left;
            btnClosePort.Location = new Point(153, 280);
            btnClosePort.Margin = new Padding(3, 4, 3, 4);
            btnClosePort.Name = "btnClosePort";
            btnClosePort.Size = new Size(130, 38);
            btnClosePort.TabIndex = 11;
            btnClosePort.Text = "Close port";
            btnClosePort.UseVisualStyleBackColor = true;
            // 
            // lblReadTimeout
            // 
            lblReadTimeout.Anchor = AnchorStyles.Left;
            lblReadTimeout.AutoSize = true;
            lblReadTimeout.Location = new Point(3, 59);
            lblReadTimeout.Name = "lblReadTimeout";
            lblReadTimeout.Size = new Size(132, 20);
            lblReadTimeout.TabIndex = 4;
            lblReadTimeout.Text = "Read timeout [ms]";
            lblReadTimeout.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudReadTimeout
            // 
            nudReadTimeout.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudReadTimeout.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudReadTimeout.Location = new Point(153, 55);
            nudReadTimeout.Margin = new Padding(3, 4, 3, 4);
            nudReadTimeout.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudReadTimeout.Name = "nudReadTimeout";
            nudReadTimeout.Size = new Size(174, 27);
            nudReadTimeout.TabIndex = 5;
            nudReadTimeout.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // lblWriteTimeout
            // 
            lblWriteTimeout.Anchor = AnchorStyles.Left;
            lblWriteTimeout.AutoSize = true;
            lblWriteTimeout.Location = new Point(3, 105);
            lblWriteTimeout.Name = "lblWriteTimeout";
            lblWriteTimeout.Size = new Size(134, 20);
            lblWriteTimeout.TabIndex = 6;
            lblWriteTimeout.Text = "Write timeout [ms]";
            lblWriteTimeout.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudWriteTimeout
            // 
            nudWriteTimeout.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudWriteTimeout.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudWriteTimeout.Location = new Point(153, 101);
            nudWriteTimeout.Margin = new Padding(3, 4, 3, 4);
            nudWriteTimeout.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudWriteTimeout.Name = "nudWriteTimeout";
            nudWriteTimeout.Size = new Size(174, 27);
            nudWriteTimeout.TabIndex = 7;
            nudWriteTimeout.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // lblRxMonitorFlushDelay
            // 
            lblRxMonitorFlushDelay.Anchor = AnchorStyles.Left;
            lblRxMonitorFlushDelay.AutoSize = true;
            lblRxMonitorFlushDelay.Location = new Point(3, 151);
            lblRxMonitorFlushDelay.Name = "lblRxMonitorFlushDelay";
            lblRxMonitorFlushDelay.Size = new Size(135, 20);
            lblRxMonitorFlushDelay.TabIndex = 8;
            lblRxMonitorFlushDelay.Text = "RX flush delay [ms]";
            lblRxMonitorFlushDelay.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudRxMonitorFlushDelay
            // 
            nudRxMonitorFlushDelay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudRxMonitorFlushDelay.Increment = new decimal(new int[] { 10, 0, 0, 0 });
            nudRxMonitorFlushDelay.Location = new Point(153, 147);
            nudRxMonitorFlushDelay.Margin = new Padding(3, 4, 3, 4);
            nudRxMonitorFlushDelay.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            nudRxMonitorFlushDelay.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudRxMonitorFlushDelay.Name = "nudRxMonitorFlushDelay";
            nudRxMonitorFlushDelay.Size = new Size(174, 27);
            nudRxMonitorFlushDelay.TabIndex = 9;
            nudRxMonitorFlushDelay.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // chkRtsEnable
            // 
            chkRtsEnable.Anchor = AnchorStyles.Left;
            chkRtsEnable.AutoSize = true;
            chkRtsEnable.Location = new Point(3, 195);
            chkRtsEnable.Margin = new Padding(3, 4, 3, 4);
            chkRtsEnable.Name = "chkRtsEnable";
            chkRtsEnable.Size = new Size(104, 24);
            chkRtsEnable.TabIndex = 1;
            chkRtsEnable.Text = "RTS Enable";
            chkRtsEnable.UseVisualStyleBackColor = true;
            // 
            // chkDtrEnable
            // 
            chkDtrEnable.Anchor = AnchorStyles.Left;
            chkDtrEnable.AutoSize = true;
            chkDtrEnable.Location = new Point(153, 195);
            chkDtrEnable.Margin = new Padding(3, 4, 3, 4);
            chkDtrEnable.Name = "chkDtrEnable";
            chkDtrEnable.Size = new Size(107, 24);
            chkDtrEnable.TabIndex = 0;
            chkDtrEnable.Text = "DTR Enable";
            chkDtrEnable.UseVisualStyleBackColor = true;
            // 
            // tabInfo
            // 
            tabInfo.Controls.Add(tableLayoutInfoMain);
            tabInfo.Location = new Point(4, 29);
            tabInfo.Margin = new Padding(3, 4, 3, 4);
            tabInfo.Name = "tabInfo";
            tabInfo.Padding = new Padding(14, 16, 14, 16);
            tabInfo.Size = new Size(1574, 960);
            tabInfo.TabIndex = 2;
            tabInfo.Text = "Info";
            tabInfo.UseVisualStyleBackColor = true;
            // 
            // tableLayoutInfoMain
            // 
            tableLayoutInfoMain.ColumnCount = 2;
            tableLayoutInfoMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430F));
            tableLayoutInfoMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutInfoMain.Controls.Add(groupAuthor, 0, 0);
            tableLayoutInfoMain.Controls.Add(groupPdfHelp, 1, 0);
            tableLayoutInfoMain.Dock = DockStyle.Fill;
            tableLayoutInfoMain.Location = new Point(14, 16);
            tableLayoutInfoMain.Margin = new Padding(3, 4, 3, 4);
            tableLayoutInfoMain.Name = "tableLayoutInfoMain";
            tableLayoutInfoMain.RowCount = 1;
            tableLayoutInfoMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutInfoMain.Size = new Size(1546, 928);
            tableLayoutInfoMain.TabIndex = 0;
            // 
            // groupAuthor
            // 
            groupAuthor.Controls.Add(btnEspModule);
            groupAuthor.Controls.Add(btnATcmd);
            groupAuthor.Controls.Add(btnAppInfo);
            groupAuthor.Controls.Add(lblVersion);
            groupAuthor.Controls.Add(lblAuthor);
            groupAuthor.Controls.Add(lblAppTitle);
            groupAuthor.Dock = DockStyle.Fill;
            groupAuthor.Location = new Point(0, 0);
            groupAuthor.Margin = new Padding(0, 0, 12, 0);
            groupAuthor.Name = "groupAuthor";
            groupAuthor.Padding = new Padding(18, 21, 18, 21);
            groupAuthor.Size = new Size(418, 928);
            groupAuthor.TabIndex = 0;
            groupAuthor.TabStop = false;
            groupAuthor.Text = "Project information";
            // 
            // btnEspModule
            // 
            btnEspModule.Location = new Point(24, 416);
            btnEspModule.Name = "btnEspModule";
            btnEspModule.Size = new Size(170, 38);
            btnEspModule.TabIndex = 6;
            btnEspModule.Text = "ESP8266";
            btnEspModule.UseVisualStyleBackColor = true;
            // 
            // btnATcmd
            // 
            btnATcmd.Location = new Point(24, 366);
            btnATcmd.Name = "btnATcmd";
            btnATcmd.Size = new Size(170, 38);
            btnATcmd.TabIndex = 5;
            btnATcmd.Text = "AT Commands";
            btnATcmd.UseVisualStyleBackColor = true;
            // 
            // btnAppInfo
            // 
            btnAppInfo.Location = new Point(24, 316);
            btnAppInfo.Name = "btnAppInfo";
            btnAppInfo.Size = new Size(170, 38);
            btnAppInfo.TabIndex = 4;
            btnAppInfo.Text = "Application Info";
            btnAppInfo.UseVisualStyleBackColor = true;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(24, 161);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(182, 20);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version: implementation 2";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(24, 123);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(206, 20);
            lblAuthor.TabIndex = 1;
            lblAuthor.Text = "Author: Constantin Marginean";
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.Location = new Point(22, 53);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(172, 32);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "ESP8266 CmA";
            // 
            // groupPdfHelp
            // 
            groupPdfHelp.Controls.Add(tableLayoutPdfHelp);
            groupPdfHelp.Dock = DockStyle.Fill;
            groupPdfHelp.Location = new Point(430, 0);
            groupPdfHelp.Margin = new Padding(0);
            groupPdfHelp.Name = "groupPdfHelp";
            groupPdfHelp.Padding = new Padding(14, 16, 14, 16);
            groupPdfHelp.Size = new Size(1116, 928);
            groupPdfHelp.TabIndex = 1;
            groupPdfHelp.TabStop = false;
            groupPdfHelp.Text = "Help file";
            // 
            // tableLayoutPdfHelp
            // 
            tableLayoutPdfHelp.ColumnCount = 3;
            tableLayoutPdfHelp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
            tableLayoutPdfHelp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPdfHelp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
            tableLayoutPdfHelp.Controls.Add(lblPdfPath, 0, 0);
            tableLayoutPdfHelp.Controls.Add(txtPdfPath, 1, 0);
            tableLayoutPdfHelp.Controls.Add(btnBrowseFile, 2, 0);
            tableLayoutPdfHelp.Controls.Add(btnOpenPdf, 2, 1);
            tableLayoutPdfHelp.Controls.Add(txtHelpNotes, 0, 2);
            tableLayoutPdfHelp.Controls.Add(panelColorSet, 0, 3);
            tableLayoutPdfHelp.Dock = DockStyle.Fill;
            tableLayoutPdfHelp.Location = new Point(14, 36);
            tableLayoutPdfHelp.Margin = new Padding(3, 4, 3, 4);
            tableLayoutPdfHelp.Name = "tableLayoutPdfHelp";
            tableLayoutPdfHelp.RowCount = 4;
            tableLayoutPdfHelp.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPdfHelp.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPdfHelp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPdfHelp.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPdfHelp.Size = new Size(1088, 876);
            tableLayoutPdfHelp.TabIndex = 0;
            // 
            // lblPdfPath
            // 
            lblPdfPath.Anchor = AnchorStyles.Left;
            lblPdfPath.AutoSize = true;
            lblPdfPath.Location = new Point(3, 15);
            lblPdfPath.Name = "lblPdfPath";
            lblPdfPath.Size = new Size(66, 20);
            lblPdfPath.TabIndex = 0;
            lblPdfPath.Text = "File path";
            lblPdfPath.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPdfPath
            // 
            txtPdfPath.Anchor = AnchorStyles.Left;
            txtPdfPath.Location = new Point(117, 13);
            txtPdfPath.Margin = new Padding(3, 7, 3, 4);
            txtPdfPath.Name = "txtPdfPath";
            txtPdfPath.PlaceholderText = "Select or type the local file path here...";
            txtPdfPath.Size = new Size(842, 27);
            txtPdfPath.TabIndex = 1;
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.Anchor = AnchorStyles.Left;
            btnBrowseFile.Location = new Point(965, 6);
            btnBrowseFile.Margin = new Padding(3, 5, 3, 4);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new Size(110, 38);
            btnBrowseFile.TabIndex = 2;
            btnBrowseFile.Text = "Browse File...";
            btnBrowseFile.UseVisualStyleBackColor = true;
            // 
            // btnOpenPdf
            // 
            btnOpenPdf.Anchor = AnchorStyles.Left;
            btnOpenPdf.Location = new Point(965, 56);
            btnOpenPdf.Margin = new Padding(3, 5, 3, 4);
            btnOpenPdf.Name = "btnOpenPdf";
            btnOpenPdf.Size = new Size(110, 38);
            btnOpenPdf.TabIndex = 3;
            btnOpenPdf.Text = "Open File";
            btnOpenPdf.UseVisualStyleBackColor = true;
            // 
            // txtHelpNotes
            // 
            tableLayoutPdfHelp.SetColumnSpan(txtHelpNotes, 3);
            txtHelpNotes.Dock = DockStyle.Fill;
            txtHelpNotes.Location = new Point(7, 104);
            txtHelpNotes.Margin = new Padding(7, 4, 7, 8);
            txtHelpNotes.Multiline = true;
            txtHelpNotes.Name = "txtHelpNotes";
            txtHelpNotes.ReadOnly = true;
            txtHelpNotes.ScrollBars = ScrollBars.Both;
            txtHelpNotes.Size = new Size(1074, 376);
            txtHelpNotes.TabIndex = 4;
            txtHelpNotes.Text = "PDF help area.\r\n\r\nUse Browse File to select a local file and Open File to launch it with the default viewer.\r\n\r\nImport/Export for AT commands is available in the Commands tab.";
            txtHelpNotes.WordWrap = false;
            // 
            // panelColorSet
            // 
            panelColorSet.BackColor = SystemColors.Control;
            tableLayoutPdfHelp.SetColumnSpan(panelColorSet, 3);
            panelColorSet.Controls.Add(monitorKeywordColorsControl);
            panelColorSet.Dock = DockStyle.Fill;
            panelColorSet.Location = new Point(3, 491);
            panelColorSet.Name = "panelColorSet";
            panelColorSet.Size = new Size(1082, 382);
            panelColorSet.TabIndex = 5;
            // 
            // monitorKeywordColorsControl
            // 
            monitorKeywordColorsControl.Dock = DockStyle.Fill;
            monitorKeywordColorsControl.Location = new Point(0, 0);
            monitorKeywordColorsControl.Margin = new Padding(0);
            monitorKeywordColorsControl.MinimumSize = new Size(320, 180);
            monitorKeywordColorsControl.Name = "monitorKeywordColorsControl";
            monitorKeywordColorsControl.Size = new Size(1082, 382);
            monitorKeywordColorsControl.TabIndex = 0;
            // 
            // statusMain
            // 
            statusMain.ImageScalingSize = new Size(20, 20);
            statusMain.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelBegin, toolStatusMode, toolStatusPort });
            statusMain.Location = new Point(0, 993);
            statusMain.Name = "statusMain";
            statusMain.Padding = new Padding(1, 0, 16, 0);
            statusMain.Size = new Size(1582, 26);
            statusMain.SizingGrip = false;
            statusMain.TabIndex = 1;
            statusMain.Text = "statusStrip1";
            // 
            // toolStripStatusLabelBegin
            // 
            toolStripStatusLabelBegin.Name = "toolStripStatusLabelBegin";
            toolStripStatusLabelBegin.Size = new Size(1374, 20);
            toolStripStatusLabelBegin.Spring = true;
            toolStripStatusLabelBegin.Text = " ";
            // 
            // toolStatusMode
            // 
            toolStatusMode.Name = "toolStatusMode";
            toolStatusMode.Size = new Size(95, 20);
            toolStatusMode.Text = "UI stage only";
            // 
            // toolStatusPort
            // 
            toolStatusPort.Name = "toolStatusPort";
            toolStatusPort.Size = new Size(96, 20);
            toolStatusPort.Text = "Serial: closed";
            // 
            // tableLayoutCommPortStatus
            // 
            tableLayoutCommPortStatus.BackColor = SystemColors.Control;
            tableLayoutCommPortStatus.ColumnCount = 19;
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 26F));
            tableLayoutCommPortStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
            tableLayoutCommPortStatus.Controls.Add(lblCommPinout, 0, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedDCD, 1, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextDCD, 2, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedRXD, 3, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextRXD, 4, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedTXD, 5, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextTXD, 6, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedDTR, 7, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextDTR, 8, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedGND, 9, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextGND, 10, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedDSR, 11, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextDSR, 12, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedRTS, 13, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextRTS, 14, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedCTS, 15, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextCTS, 16, 0);
            tableLayoutCommPortStatus.Controls.Add(lblLedRI, 17, 0);
            tableLayoutCommPortStatus.Controls.Add(lblTextRI, 18, 0);
            tableLayoutCommPortStatus.Dock = DockStyle.Bottom;
            tableLayoutCommPortStatus.Location = new Point(0, 1019);
            tableLayoutCommPortStatus.Margin = new Padding(0);
            tableLayoutCommPortStatus.Name = "tableLayoutCommPortStatus";
            tableLayoutCommPortStatus.Padding = new Padding(8, 3, 8, 3);
            tableLayoutCommPortStatus.RowCount = 1;
            tableLayoutCommPortStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutCommPortStatus.Size = new Size(1582, 26);
            tableLayoutCommPortStatus.TabIndex = 2;
            // 
            // lblCommPinout
            // 
            lblCommPinout.Anchor = AnchorStyles.Left;
            lblCommPinout.AutoSize = true;
            lblCommPinout.Location = new Point(11, 3);
            lblCommPinout.Margin = new Padding(3, 0, 8, 0);
            lblCommPinout.Name = "lblCommPinout";
            lblCommPinout.Size = new Size(130, 20);
            lblCommPinout.TabIndex = 0;
            lblCommPinout.Text = "Comm Port Status:";
            lblCommPinout.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedDCD
            // 
            lblLedDCD.Anchor = AnchorStyles.Left;
            lblLedDCD.BackColor = Color.RoyalBlue;
            lblLedDCD.BorderStyle = BorderStyle.FixedSingle;
            lblLedDCD.Location = new Point(161, 5);
            lblLedDCD.Margin = new Padding(3, 0, 6, 0);
            lblLedDCD.Name = "lblLedDCD";
            lblLedDCD.Size = new Size(15, 15);
            lblLedDCD.TabIndex = 1;
            // 
            // lblTextDCD
            // 
            lblTextDCD.Anchor = AnchorStyles.Left;
            lblTextDCD.AutoSize = true;
            lblTextDCD.Location = new Point(184, 3);
            lblTextDCD.Margin = new Padding(0);
            lblTextDCD.Name = "lblTextDCD";
            lblTextDCD.Size = new Size(40, 20);
            lblTextDCD.TabIndex = 2;
            lblTextDCD.Text = "DCD";
            lblTextDCD.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedRXD
            // 
            lblLedRXD.Anchor = AnchorStyles.Left;
            lblLedRXD.BackColor = Color.FromArgb(0, 192, 0);
            lblLedRXD.BorderStyle = BorderStyle.FixedSingle;
            lblLedRXD.Location = new Point(243, 5);
            lblLedRXD.Margin = new Padding(3, 0, 6, 0);
            lblLedRXD.Name = "lblLedRXD";
            lblLedRXD.Size = new Size(15, 15);
            lblLedRXD.TabIndex = 3;
            // 
            // lblTextRXD
            // 
            lblTextRXD.Anchor = AnchorStyles.Left;
            lblTextRXD.AutoSize = true;
            lblTextRXD.Location = new Point(266, 3);
            lblTextRXD.Margin = new Padding(0);
            lblTextRXD.Name = "lblTextRXD";
            lblTextRXD.Size = new Size(38, 20);
            lblTextRXD.TabIndex = 4;
            lblTextRXD.Text = "RXD";
            lblTextRXD.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedTXD
            // 
            lblLedTXD.Anchor = AnchorStyles.Left;
            lblLedTXD.BackColor = Color.FromArgb(0, 192, 0);
            lblLedTXD.BorderStyle = BorderStyle.FixedSingle;
            lblLedTXD.Location = new Point(325, 5);
            lblLedTXD.Margin = new Padding(3, 0, 6, 0);
            lblLedTXD.Name = "lblLedTXD";
            lblLedTXD.Size = new Size(15, 15);
            lblLedTXD.TabIndex = 5;
            // 
            // lblTextTXD
            // 
            lblTextTXD.Anchor = AnchorStyles.Left;
            lblTextTXD.AutoSize = true;
            lblTextTXD.Location = new Point(348, 3);
            lblTextTXD.Margin = new Padding(0);
            lblTextTXD.Name = "lblTextTXD";
            lblTextTXD.Size = new Size(37, 20);
            lblTextTXD.TabIndex = 6;
            lblTextTXD.Text = "TXD";
            lblTextTXD.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedDTR
            // 
            lblLedDTR.Anchor = AnchorStyles.Left;
            lblLedDTR.BackColor = Color.FromArgb(255, 128, 0);
            lblLedDTR.BorderStyle = BorderStyle.FixedSingle;
            lblLedDTR.Location = new Point(407, 5);
            lblLedDTR.Margin = new Padding(3, 0, 6, 0);
            lblLedDTR.Name = "lblLedDTR";
            lblLedDTR.Size = new Size(15, 15);
            lblLedDTR.TabIndex = 7;
            // 
            // lblTextDTR
            // 
            lblTextDTR.Anchor = AnchorStyles.Left;
            lblTextDTR.AutoSize = true;
            lblTextDTR.Location = new Point(430, 3);
            lblTextDTR.Margin = new Padding(0);
            lblTextDTR.Name = "lblTextDTR";
            lblTextDTR.Size = new Size(36, 20);
            lblTextDTR.TabIndex = 8;
            lblTextDTR.Text = "DTR";
            lblTextDTR.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedGND
            // 
            lblLedGND.Anchor = AnchorStyles.Left;
            lblLedGND.BackColor = Color.Silver;
            lblLedGND.BorderStyle = BorderStyle.FixedSingle;
            lblLedGND.Location = new Point(489, 5);
            lblLedGND.Margin = new Padding(3, 0, 6, 0);
            lblLedGND.Name = "lblLedGND";
            lblLedGND.Size = new Size(15, 15);
            lblLedGND.TabIndex = 9;
            // 
            // lblTextGND
            // 
            lblTextGND.Anchor = AnchorStyles.Left;
            lblTextGND.AutoSize = true;
            lblTextGND.Location = new Point(512, 3);
            lblTextGND.Margin = new Padding(0);
            lblTextGND.Name = "lblTextGND";
            lblTextGND.Size = new Size(41, 20);
            lblTextGND.TabIndex = 10;
            lblTextGND.Text = "GND";
            lblTextGND.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedDSR
            // 
            lblLedDSR.Anchor = AnchorStyles.Left;
            lblLedDSR.BackColor = Color.RoyalBlue;
            lblLedDSR.BorderStyle = BorderStyle.FixedSingle;
            lblLedDSR.Location = new Point(571, 5);
            lblLedDSR.Margin = new Padding(3, 0, 6, 0);
            lblLedDSR.Name = "lblLedDSR";
            lblLedDSR.Size = new Size(15, 15);
            lblLedDSR.TabIndex = 11;
            // 
            // lblTextDSR
            // 
            lblTextDSR.Anchor = AnchorStyles.Left;
            lblTextDSR.AutoSize = true;
            lblTextDSR.Location = new Point(594, 3);
            lblTextDSR.Margin = new Padding(0);
            lblTextDSR.Name = "lblTextDSR";
            lblTextDSR.Size = new Size(37, 20);
            lblTextDSR.TabIndex = 12;
            lblTextDSR.Text = "DSR";
            lblTextDSR.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedRTS
            // 
            lblLedRTS.Anchor = AnchorStyles.Left;
            lblLedRTS.BackColor = Color.FromArgb(255, 128, 0);
            lblLedRTS.BorderStyle = BorderStyle.FixedSingle;
            lblLedRTS.Location = new Point(653, 5);
            lblLedRTS.Margin = new Padding(3, 0, 6, 0);
            lblLedRTS.Name = "lblLedRTS";
            lblLedRTS.Size = new Size(15, 15);
            lblLedRTS.TabIndex = 13;
            // 
            // lblTextRTS
            // 
            lblTextRTS.Anchor = AnchorStyles.Left;
            lblTextRTS.AutoSize = true;
            lblTextRTS.Location = new Point(676, 3);
            lblTextRTS.Margin = new Padding(0);
            lblTextRTS.Name = "lblTextRTS";
            lblTextRTS.Size = new Size(33, 20);
            lblTextRTS.TabIndex = 14;
            lblTextRTS.Text = "RTS";
            lblTextRTS.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedCTS
            // 
            lblLedCTS.Anchor = AnchorStyles.Left;
            lblLedCTS.BackColor = Color.RoyalBlue;
            lblLedCTS.BorderStyle = BorderStyle.FixedSingle;
            lblLedCTS.Location = new Point(735, 5);
            lblLedCTS.Margin = new Padding(3, 0, 6, 0);
            lblLedCTS.Name = "lblLedCTS";
            lblLedCTS.Size = new Size(15, 15);
            lblLedCTS.TabIndex = 15;
            // 
            // lblTextCTS
            // 
            lblTextCTS.Anchor = AnchorStyles.Left;
            lblTextCTS.AutoSize = true;
            lblTextCTS.Location = new Point(758, 3);
            lblTextCTS.Margin = new Padding(0);
            lblTextCTS.Name = "lblTextCTS";
            lblTextCTS.Size = new Size(34, 20);
            lblTextCTS.TabIndex = 16;
            lblTextCTS.Text = "CTS";
            lblTextCTS.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblLedRI
            // 
            lblLedRI.Anchor = AnchorStyles.Left;
            lblLedRI.BackColor = Color.RoyalBlue;
            lblLedRI.BorderStyle = BorderStyle.FixedSingle;
            lblLedRI.Location = new Point(817, 5);
            lblLedRI.Margin = new Padding(3, 0, 6, 0);
            lblLedRI.Name = "lblLedRI";
            lblLedRI.Size = new Size(15, 15);
            lblLedRI.TabIndex = 17;
            // 
            // lblTextRI
            // 
            lblTextRI.Anchor = AnchorStyles.Left;
            lblTextRI.AutoSize = true;
            lblTextRI.Location = new Point(840, 3);
            lblTextRI.Margin = new Padding(0);
            lblTextRI.Name = "lblTextRI";
            lblTextRI.Size = new Size(22, 20);
            lblTextRI.TabIndex = 18;
            lblTextRI.Text = "RI";
            lblTextRI.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FormM
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 1045);
            Controls.Add(tabMain);
            Controls.Add(statusMain);
            Controls.Add(tableLayoutCommPortStatus);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1117, 838);
            Name = "FormM";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ESP8266 CmA";
            tabMain.ResumeLayout(false);
            tabCommands.ResumeLayout(false);
            splitCommands.Panel1.ResumeLayout(false);
            splitCommands.Panel2.ResumeLayout(false);
            ((ISupportInitialize)splitCommands).EndInit();
            splitCommands.ResumeLayout(false);
            panelCommandsScroll.ResumeLayout(false);
            panelCommandsScroll.PerformLayout();
            tableLayoutCommands.ResumeLayout(false);
            tableLayoutLogArea.ResumeLayout(false);
            tableLayoutLogArea.PerformLayout();
            panel1.ResumeLayout(false);
            tableLayoutMonitorSettings.ResumeLayout(false);
            tableLayoutMonitorSettings.PerformLayout();
            panelMonitorSettingsTitle.ResumeLayout(false);
            panelMonitorSettingsTitle.PerformLayout();
            tabSerial.ResumeLayout(false);
            tableLayoutSerialTab.ResumeLayout(false);
            groupSerialBasics.ResumeLayout(false);
            tableLayoutSerialBasics.ResumeLayout(false);
            tableLayoutSerialBasics.PerformLayout();
            groupSerialOptions.ResumeLayout(false);
            tableLayoutSerialOptions.ResumeLayout(false);
            tableLayoutSerialOptions.PerformLayout();
            ((ISupportInitialize)nudReadTimeout).EndInit();
            ((ISupportInitialize)nudWriteTimeout).EndInit();
            ((ISupportInitialize)nudRxMonitorFlushDelay).EndInit();
            tabInfo.ResumeLayout(false);
            tableLayoutInfoMain.ResumeLayout(false);
            groupAuthor.ResumeLayout(false);
            groupAuthor.PerformLayout();
            groupPdfHelp.ResumeLayout(false);
            tableLayoutPdfHelp.ResumeLayout(false);
            tableLayoutPdfHelp.PerformLayout();
            panelColorSet.ResumeLayout(false);
            statusMain.ResumeLayout(false);
            statusMain.PerformLayout();
            tableLayoutCommPortStatus.ResumeLayout(false);
            tableLayoutCommPortStatus.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblHandshake;
        private ComboBox cmbHandshake;
        private Panel panel1;
        private Button btnClearMonitor;
        private CheckBox chkDelimiterRx;
        private Button btnImportCommands;
        private CheckBox chkDelimiterTx;
        private CheckBox chkShowCR;
        private CheckBox chkShowRx;
        private CheckBox chkShowLF;
        private CheckBox chkShowTx;
        private Button btnExportCommands;
        private TableLayoutPanel tableLayoutMonitorSettings;
        private Panel panelMonitorSettingsTitle;
        private Label label1;
        private TableLayoutPanel tableLayoutCommPortStatus;
        private Label lblCommPinout;
        private Label lblLedDCD;
        private Label lblTextDCD;
        private Label lblLedRXD;
        private Label lblTextRXD;
        private Label lblLedTXD;
        private Label lblTextTXD;
        private Label lblLedDTR;
        private Label lblTextDTR;
        private Label lblLedDSR;
        private Label lblTextDSR;
        private Label lblLedRTS;
        private Label lblTextRTS;
        private Label lblLedCTS;
        private Label lblTextCTS;
        private Label lblLedRI;
        private Label lblTextRI;
        private Label lblLedGND;
        private Label lblTextGND;
        private ToolStripStatusLabel toolStripStatusLabelBegin;
        private Button btnSaveMonitor;
        private Button btnEspModule;
        private Panel panelColorSet;
        private MonitorKeywordColorsControl monitorKeywordColorsControl;
    }
}
