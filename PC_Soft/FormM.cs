using System.ComponentModel;

namespace ESP8266_CmA
{
    public partial class FormM : Form
    {
        private const double DefaultCommandsMonitorSplitRatio = 0.5;
        private bool _runtimeReady;
        private bool _isBulkResizeLayoutSuspended;
        private bool _isApplyingCommandsMonitorSplit;
        private bool _isUpdatingInfoLayout;
        private double _commandsMonitorSplitRatio = DefaultCommandsMonitorSplitRatio;
        private string _lastMonitorSavePath = string.Empty;
        private string _lastCommandImportPath = string.Empty;
        private string _lastCommandExportPath = string.Empty;
        private string _lastBrowseFilePath = string.Empty;

        public FormM() : this(false)
        {
        }

        internal FormM(bool deferRuntimeInitialization)
        {
            InitializeComponent();
            ApplyWindowIcon();
            InitializePerformanceTuning();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            if (!deferRuntimeInitialization)
            {
                InitializeRuntime();
            }
        }

        internal void CompleteRuntimeInitialization(Action<string>? progressReporter)
        {
            if (_runtimeReady)
            {
                return;
            }

            InitializeRuntime(progressReporter);
        }

        private void InitializeCommandLineIndexes()
        {
            var commandLines = tableLayoutCommands.Controls
                .OfType<CommandLineControl>()
                .OrderBy(control => tableLayoutCommands.GetRow(control))
                .ToList();

            for (int i = 0; i < commandLines.Count; i++)
            {
                commandLines[i].LineIndex = (i + 1).ToString("D3");
            }
        }

        private void UpdateCommandsLayout()
        {
            if (tableLayoutCommands.ColumnStyles.Count == 0)
            {
                return;
            }

            int targetWidth = Math.Max(panelCommandsScroll.ClientSize.Width - 12, 300);
            tableLayoutCommands.SuspendLayout();
            tableLayoutCommands.Width = targetWidth;
            tableLayoutCommands.ColumnStyles[0].SizeType = SizeType.Absolute;
            tableLayoutCommands.ColumnStyles[0].Width = targetWidth;
            tableLayoutCommands.ResumeLayout();
        }

        private void ApplyDefaultCommandsMonitorSplit()
        {
            _commandsMonitorSplitRatio = DefaultCommandsMonitorSplitRatio;
            ApplyCommandsMonitorSplitRatio();
        }

        private void ApplyCommandsMonitorSplitRatio()
        {
            if (_isApplyingCommandsMonitorSplit)
            {
                return;
            }

            if (!TryGetCommandsMonitorWidthBounds(out int availableWidth, out int minimumPanel1, out int maximumPanel1))
            {
                return;
            }

            int targetDistance = (int)Math.Round(availableWidth * _commandsMonitorSplitRatio);
            targetDistance = Math.Clamp(targetDistance, minimumPanel1, maximumPanel1);

            if (splitCommands.SplitterDistance == targetDistance)
            {
                UpdateCommandsMonitorSplitRatioFromCurrent();
                return;
            }

            _isApplyingCommandsMonitorSplit = true;
            try
            {
                splitCommands.SplitterDistance = targetDistance;
            }
            finally
            {
                _isApplyingCommandsMonitorSplit = false;
            }

            UpdateCommandsMonitorSplitRatioFromCurrent();
        }

        private bool TryGetCommandsMonitorWidthBounds(out int availableWidth, out int minimumPanel1, out int maximumPanel1)
        {
            availableWidth = splitCommands.ClientSize.Width - splitCommands.SplitterWidth;
            if (availableWidth <= 0)
            {
                minimumPanel1 = 0;
                maximumPanel1 = 0;
                return false;
            }

            minimumPanel1 = splitCommands.Panel1MinSize;
            maximumPanel1 = availableWidth - splitCommands.Panel2MinSize;
            if (maximumPanel1 < minimumPanel1)
            {
                maximumPanel1 = minimumPanel1;
            }

            return true;
        }

        private void UpdateCommandsMonitorSplitRatioFromCurrent()
        {
            if (!TryGetCommandsMonitorWidthBounds(out int availableWidth, out _, out _))
            {
                return;
            }

            _commandsMonitorSplitRatio = Math.Clamp((double)splitCommands.SplitterDistance / availableWidth, 0d, 1d);
        }

        private void FormM_Shown(object? sender, EventArgs e)
        {
            ApplyDefaultCommandsMonitorSplit();
            Shown -= FormM_Shown;
        }

        private void SplitCommands_SplitterMoved(object? sender, SplitterEventArgs e)
        {
            if (_isApplyingCommandsMonitorSplit)
            {
                return;
            }

            UpdateCommandsMonitorSplitRatioFromCurrent();
        }

        private void SplitCommands_Resize(object? sender, EventArgs e)
        {
            if (tabMain.SelectedTab != tabCommands)
            {
                return;
            }

            ApplyCommandsMonitorSplitRatio();
        }

        private void TabMain_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (tabMain.SelectedTab != tabCommands)
            {
                return;
            }

            ApplyCommandsMonitorSplitRatio();
        }

        private void ApplyWindowIcon()
        {
            ShowIcon = true;
            ShowInTaskbar = true;

            try
            {
                using var executableIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (executableIcon is not null)
                {
                    Icon = (Icon)executableIcon.Clone();
                }
            }
            catch
            {
                // Keep default icon if icon loading fails.
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _signalRefreshTimer?.Dispose();
            _rxMonitorFlushTimer?.Dispose();
            _serialPortService.Dispose();
            base.OnFormClosed(e);
        }
    }
}
