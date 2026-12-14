using System.Diagnostics;

namespace ESP8266_CmA
{
    public partial class FormM
    {
        private const int MinimumInfoLeftPanelWidth = 240;
        private const int MaximumInfoLeftPanelWidth = 400;
        private const int MinimumInfoRightPanelWidth = 420;
        private const int MinimumInfoLayoutHeight = 560;

        private void InitializeInfoControls()
        {
            lblVersion.Text = "Version: 1.0.0";
            //lblInfoNote.Text = "This tab keeps project information and can open local documents or other files for command references or notes.";
            InitializeInfoLayout();
            InitializeMonitorKeywordColorPanel();
            txtHelpNotes.WordWrap = true;
            txtHelpNotes.ScrollBars = ScrollBars.Vertical;
            txtHelpNotes.Text =
                "Prezentare in limba romana:\r\n" +
                "ESP8266 CmA este o aplicatie Windows folosita pentru configurarea, testarea si monitorizarea modulelor ESP8266 prin comenzi AT. " +
                "Aplicatia a fost dezvoltata in principal pentru modulul ESP8266, dar poate fi folosita si pentru alte dispozitive care comunica serial prin RS232. " +
                "Aplicatia permite trimiterea rapida a comenzilor, urmarirea traficului TX/RX, salvarea sau importul listelor de comenzi si deschiderea documentatiei utile din proiect. " +
                "Pentru informatii detaliate accesati Application Info.\r\n\r\n" +
                "Presentation in English:\r\n" +
                "ESP8266 CmA is a Windows application used to configure, test and monitor ESP8266 modules through AT commands. " +
                "The application was mainly developed for the ESP8266 module, but it can also be used with other devices that communicate over RS232 serial links. " +
                "It provides quick command sending, TX/RX traffic monitoring, command list import/export, and fast access to the project documentation. " +
                "For detailed information, open Application Info.";

            string? defaultPdfPath = ResolveBundledPdfPath("app_info.pdf");
            if (!string.IsNullOrWhiteSpace(defaultPdfPath))
            {
                txtPdfPath.Text = defaultPdfPath;
            }
        }

        private void InitializeInfoLayout()
        {
            tabInfo.AutoScroll = true;
            tableLayoutInfoMain.Dock = DockStyle.None;
            tableLayoutInfoMain.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            txtPdfPath.Dock = DockStyle.Fill;
            btnBrowseFile.Anchor = AnchorStyles.Right;
            btnOpenPdf.Anchor = AnchorStyles.Right;

            tabInfo.Resize -= TabInfo_Resize;
            tabInfo.Resize += TabInfo_Resize;
            UpdateInfoLayout();
        }

        private void TabInfo_Resize(object? sender, EventArgs e)
        {
            UpdateInfoLayout();
        }

        private void UpdateInfoLayout()
        {
            if (_isUpdatingInfoLayout)
            {
                return;
            }

            _isUpdatingInfoLayout = true;
            try
            {
                int availableWidth = Math.Max(tabInfo.ClientSize.Width - tabInfo.Padding.Horizontal, 0);
                int availableHeight = Math.Max(tabInfo.ClientSize.Height - tabInfo.Padding.Vertical, 0);

                int preferredLeftPanelWidth = (int)Math.Round(availableWidth * 0.28);
                int leftPanelWidth = Math.Clamp(preferredLeftPanelWidth, MinimumInfoLeftPanelWidth, MaximumInfoLeftPanelWidth);
                int minimumLayoutWidth = leftPanelWidth + MinimumInfoRightPanelWidth;

                tableLayoutInfoMain.ColumnStyles[0].SizeType = SizeType.Absolute;
                tableLayoutInfoMain.ColumnStyles[0].Width = leftPanelWidth;

                tableLayoutInfoMain.Location = new Point(tabInfo.Padding.Left, tabInfo.Padding.Top);
                tableLayoutInfoMain.Size = new Size(
                    Math.Max(availableWidth, minimumLayoutWidth),
                    Math.Max(availableHeight, MinimumInfoLayoutHeight));
            }
            finally
            {
                _isUpdatingInfoLayout = false;
            }
        }

        private void BtnBrowseFile_Click(object? sender, EventArgs e)
        {
            string initialDirectory = ResolveDialogDirectory(_lastBrowseFilePath, txtPdfPath.Text, ResolvePdfDirectory());

            using OpenFileDialog dialog = new()
            {
                Filter = "All files (*.*)|*.*|PDF files (*.pdf)|*.pdf",
                Title = "Select local file",
                InitialDirectory = initialDirectory
            };

            if (File.Exists(_lastBrowseFilePath))
            {
                dialog.FileName = _lastBrowseFilePath;
            }
            else if (File.Exists(txtPdfPath.Text))
            {
                dialog.FileName = txtPdfPath.Text;
            }

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            txtPdfPath.Text = dialog.FileName;
            RememberLastPath(ref _lastBrowseFilePath, dialog.FileName);
            toolStatusMode.Text = $"File selected: {Path.GetFileName(dialog.FileName)}.";
        }

        private void BtnOpenPdf_Click(object? sender, EventArgs e)
        {
            string filePath = txtPdfPath.Text.Trim();
            if (filePath.Length == 0)
            {
                MessageBox.Show(this, "Select or type a file path first.", "Open File", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenLocalFile(filePath, "Open File");
        }

        private void BtnAppInfo_Click(object? sender, EventArgs e)
        {
            OpenBundledPdf("application info", "app_info.pdf");
        }

        private void BtnATcmd_Click(object? sender, EventArgs e)
        {
            OpenBundledPdf("AT commands", "AT_commands.pdf");
        }

        private void BtnEspModule_Click(object? sender, EventArgs e)
        {
            OpenBundledPdf("ESP8266", "ESP8266.pdf");
        }

        private void OpenBundledPdf(string documentLabel, params string[] fileNames)
        {
            string? filePath = ResolveBundledPdfPath(fileNames);
            if (string.IsNullOrWhiteSpace(filePath))
            {
                string pdfDirectory = ResolvePdfDirectory();
                string expectedFiles = string.Join(", ", fileNames.Select(static fileName => $"\"{fileName}\""));
                MessageBox.Show(
                    this,
                    $"Nu am gasit documentul {documentLabel} in folderul PDF_Files.\r\nCautat in: {pdfDirectory}\r\nFisiere asteptate: {expectedFiles}",
                    "Open PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                toolStatusMode.Text = $"Missing PDF: {documentLabel}.";
                return;
            }

            txtPdfPath.Text = filePath;
            RememberLastPath(ref _lastBrowseFilePath, filePath);
            OpenLocalFile(filePath, "Open PDF");
        }

        private void OpenLocalFile(string filePath, string dialogTitle)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show(this, "The selected file does not exist.", dialogTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Missing file.";
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });

                toolStatusMode.Text = $"Opened file: {Path.GetFileName(filePath)}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Open File failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                toolStatusMode.Text = "Open file failed.";
            }
        }

        private string? ResolveBundledPdfPath(params string[] fileNames)
        {
            string pdfDirectory = ResolvePdfDirectory();
            foreach (string fileName in fileNames)
            {
                string candidate = Path.Combine(pdfDirectory, fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        private string ResolvePdfDirectory()
        {
            if (File.Exists(txtPdfPath.Text))
            {
                string? directory = Path.GetDirectoryName(txtPdfPath.Text);
                if (!string.IsNullOrWhiteSpace(directory) && Directory.Exists(directory))
                {
                    return directory;
                }
            }

            DirectoryInfo? current = new(AppContext.BaseDirectory);
            while (current is not null)
            {
                string candidate = Path.Combine(current.FullName, "PDF_Files");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                current = current.Parent;
            }

            return AppContext.BaseDirectory;
        }
    }
}
