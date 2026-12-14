using System.Reflection;

namespace ESP8266_CmA
{
    internal sealed class SplashForm : Form
    {
        private readonly Label _statusLabel;
        private readonly PictureBox _logoBox;

        public SplashForm()
        {
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(247, 249, 252);
            ClientSize = new Size(704, 390);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ShowInTaskbar = false;
            TopMost = true;
            Padding = new Padding(18);

            Panel topAccent = new()
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Color.FromArgb(0, 96, 0)
            };

            Panel divider = new()
            {
                BackColor = Color.FromArgb(216, 224, 232),
                Location = new Point(332, 74),
                Size = new Size(1, 164)
            };

            _logoBox = new PictureBox
            {
                Location = new Point(18, 74),
                Size = new Size(276, 168),
                SizeMode = PictureBoxSizeMode.Zoom
            };

            LoadSplashImage();

            Label appTitle = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(20, 34, 52),
                Location = new Point(350, 78),
                Text = "ESP8266"
            };

            Panel titleAccent = new()
            {
                BackColor = Color.FromArgb(0, 112, 74),
                Location = new Point(356, 122),
                Size = new Size(92, 4)
            };

            Label appTag = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(150, 150, 150),
                Location = new Point(356, 134),
                Text = "@CmA2026"
            };

            Label statusCaption = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(110, 122, 136),
                Location = new Point(360, 172),
                Text = "STARTUP STATUS"
            };

            _statusLabel = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(72, 72, 72),
                Location = new Point(360, 190),
                MaximumSize = new Size(344, 0),
                Text = "Initializing application..."
            };

            Version? version = Assembly.GetExecutingAssembly().GetName().Version;
            string versionText = version is null
                ? "Version"
                : $"Version {version.Major}.{version.Minor}.{Math.Max(0, version.Build)}";

            Label appVersion = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(96, 96, 96),
                Location = new Point(362, 232),
                Text = versionText
            };

            Label waitHint = new()
            {
                AutoSize = true,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.FromArgb(0, 96, 0),
                Location = new Point(30, 278),
                Text = "Please wait..."
            };

            Controls.Add(topAccent);
            Controls.Add(divider);
            Controls.Add(_logoBox);
            Controls.Add(appTitle);
            Controls.Add(titleAccent);
            Controls.Add(appTag);
            Controls.Add(statusCaption);
            Controls.Add(_statusLabel);
            Controls.Add(appVersion);
            Controls.Add(waitHint);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _logoBox.Image?.Dispose();
            }

            base.Dispose(disposing);
        }

        public void SetStatus(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            _statusLabel.Text = text;
            _statusLabel.Refresh();
        }

        private void LoadSplashImage()
        {
            try
            {
                string? brandImagePath = ResolveBrandImagePath();
                if (!string.IsNullOrWhiteSpace(brandImagePath) && File.Exists(brandImagePath))
                {
                    using var stream = File.OpenRead(brandImagePath);
                    using var image = Image.FromStream(stream);
                    _logoBox.Image = new Bitmap(image);
                    return;
                }
            }
            catch
            {
                // Fall back to executable icon when the PNG cannot be loaded.
            }

            try
            {
                using var appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (appIcon is not null)
                {
                    _logoBox.Image = new Bitmap(appIcon.ToBitmap(), _logoBox.Size);
                }
            }
            catch
            {
                // Keep splash usable even if icon loading fails.
            }
        }

        private static string? ResolveBrandImagePath()
        {
            string baseDirectory = AppContext.BaseDirectory;
            string[] searchPaths =
            {
                Path.Combine(baseDirectory, "Assets", "ESP8266.png"),
                Path.Combine(baseDirectory, "ESP8266.png"),
                Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "Assets", "ESP8266.png"))
            };

            return searchPaths.FirstOrDefault(File.Exists);
        }
    }
}
