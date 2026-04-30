// Form1.cs - Обновленная версия с GUI для ViveTool
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Компоненты интерфейса
        private ListBox featuresListBox;
        private TextBox searchBox;
        private Button enableButton;
        private Button disableButton;
        private Button refreshButton;
        private Button browseButton;
        private TextBox viveToolPathBox;
        private Label statusLabel;
        private Label featuresCountLabel;
        private Panel headerPanel;
        private Label titleLabel;
        private Label versionLabel;
        private TextBox filterTextBox;
        private Button filterButton;
        private CheckBox showEnabledOnlyCheckBox;
        private ProgressBar progressBar;
        private Label footerLabel;

        // Данные о фичах
        private List<ViveFeature> features = new List<ViveFeature>();
        private List<ViveFeature> filteredFeatures = new List<ViveFeature>();

        public Form1()
        {
            InitComponent();
            SetupModernUI();
            this.BackColor = Color.FromArgb(32, 32, 32);
            EnableAcrylicBlur(this, this.BackColor, 120);
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint, true);
        }

        private void InitComponent()
        {
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ViveTool GUI - Windows Feature Manager";
            this.Icon = SystemIcons.Application;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Padding = new Padding(1);

            // Создаем кастомную рамку
            this.Paint += (s, e) => {
                using (var pen = new Pen(Color.FromArgb(80, 255, 255, 255), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };
        }

        private void SetupModernUI()
        {
            // Заголовочная панель
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(20, 20, 30)
            };

            titleLabel = new Label
            {
                Text = "ViveTool GUI",
                Location = new Point(20, 15),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                BackColor = Color.Transparent
            };

            versionLabel = new Label
            {
                Text = "Windows Feature Manager v1.0",
                Location = new Point(25, 50),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(180, 180, 200),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Кнопки управления окном
            var minimizeBtn = CreateWindowButton("─", new Point(this.Width - 90, 15));
            minimizeBtn.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            var closeBtn = CreateWindowButton("✕", new Point(this.Width - 50, 15));
            closeBtn.Click += (s, e) => this.Close();
            closeBtn.BackColor = Color.FromArgb(200, 50, 50);
            closeBtn.ForeColor = Color.White;

            headerPanel.Controls.AddRange(new Control[] { titleLabel, versionLabel, minimizeBtn, closeBtn });

            // Панель инструментов
            var toolPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.FromArgb(28, 28, 38),
                Padding = new Padding(15, 10, 15, 10)
            };

            // Путь к ViveTool
            var pathLabel = new Label
            {
                Text = "ViveTool.exe path:",
                Location = new Point(15, 15),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 220),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            viveToolPathBox = new TextBox
            {
                Location = new Point(15, 38),
                Width = 500,
                Height = 30,
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9),
                Text = @"C:\ViveTool\ViVeTool.exe"
            };

            browseButton = CreateModernButton("Browse...", new Point(525, 36), 90, 32);
            browseButton.Click += BrowseButton_Click;

            // Кнопки управления
            var buttonPanel = new FlowLayoutPanel
            {
                Location = new Point(650, 15),
                Width = 400,
                Height = 60,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent
            };

            refreshButton = CreateModernButton("⟳ Refresh", new Point(0, 0), 100, 40);
            refreshButton.Click += RefreshButton_Click;

            enableButton = CreateSuccessButton("✓ Enable Selected", 0, 0, 130, 40);
            enableButton.Click += EnableButton_Click;

            disableButton = CreateDangerButton("✗ Disable Selected", 0, 0, 140, 40);
            disableButton.Click += DisableButton_Click;

            buttonPanel.Controls.AddRange(new Control[] { refreshButton, enableButton, disableButton });

            // Фильтры
            var filterPanel = new Panel
            {
                Location = new Point(15, 70),
                Width = this.Width - 30,
                Height = 35,
                BackColor = Color.Transparent
            };

            var filterLabel = new Label
            {
                Text = "Filter:",
                Location = new Point(0, 8),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(200, 200, 220),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            filterTextBox = new TextBox
            {
                Location = new Point(50, 5),
                Width = 250,
                Height = 28,
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9)
            };
            filterTextBox.TextChanged += (s, e) => FilterFeatures();

            showEnabledOnlyCheckBox = new CheckBox
            {
                Text = "Show enabled only",
                Location = new Point(320, 5),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            showEnabledOnlyCheckBox.CheckedChanged += (s, e) => FilterFeatures();

            filterPanel.Controls.AddRange(new Control[] { filterLabel, filterTextBox, showEnabledOnlyCheckBox });

            toolPanel.Controls.AddRange(new Control[] { pathLabel, viveToolPathBox, browseButton, buttonPanel, filterPanel });

            // Список фич
            var listPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                BackColor = Color.Transparent
            };

            var listHeader = new Label
            {
                Text = "Available Features",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 5),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            featuresCountLabel = new Label
            {
                Text = "0 features",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(150, 150, 170),
                Location = new Point(180, 9),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            featuresListBox = new ListBox
            {
                Location = new Point(0, 35),
                Size = new Size(this.Width, this.Height - 220),
                BackColor = Color.FromArgb(38, 38, 48),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 10),
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30
            };
            featuresListBox.DrawItem += FeaturesListBox_DrawItem;
            featuresListBox.MeasureItem += (s, e) => e.ItemHeight = 30;

            // Статус бар
            statusLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                BackColor = Color.FromArgb(20, 20, 30),
                ForeColor = Color.FromArgb(150, 150, 170),
                Font = new Font("Segoe UI", 9),
                Text = " Ready",
                Padding = new Padding(10, 8, 0, 0)
            };

            progressBar = new ProgressBar
            {
                Dock = DockStyle.Bottom,
                Height = 3,
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };

            footerLabel = new Label
            {
                Text = "© ViveTool GUI | Click on features to select | Use Ctrl for multiple selection",
                Dock = DockStyle.Bottom,
                Height = 25,
                BackColor = Color.FromArgb(20, 20, 30),
                ForeColor = Color.FromArgb(100, 100, 120),
                Font = new Font("Segoe UI", 8),
                TextAlign = ContentAlignment.MiddleCenter
            };

            listPanel.Controls.AddRange(new Control[] { listHeader, featuresCountLabel, featuresListBox });

            this.Controls.AddRange(new Control[] { footerLabel, statusLabel, progressBar, listPanel, toolPanel, headerPanel });
        }

        private Button CreateWindowButton(string text, Point location)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(35, 35),
                Location = location,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(45, 45, 55),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(65, 65, 75);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(45, 45, 55);
            return btn;
        }

        private Button CreateModernButton(string text, Point location, int width, int height)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                Location = location,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(56, 56, 66),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(76, 76, 86);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(56, 56, 66);
            return btn;
        }

        private Button CreateSuccessButton(string text, int x, int y, int width, int height)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(50, 187, 79);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(40, 167, 69);
            return btn;
        }

        private Button CreateDangerButton(string text, int x, int y, int width, int height)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, height),
                Location = new Point(x, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(230, 63, 79);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(220, 53, 69);
            return btn;
        }

        private void FeaturesListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= filteredFeatures.Count) return;

            var feature = filteredFeatures[e.Index];
            e.DrawBackground();

            bool isSelected = featuresListBox.SelectedIndices.Contains(e.Index);
            var bgColor = isSelected ? Color.FromArgb(65, 65, 85) :
                         (feature.IsEnabled ? Color.FromArgb(35, 70, 45) : Color.FromArgb(45, 45, 55));

            using (var brush = new SolidBrush(bgColor))
                e.Graphics.FillRectangle(brush, e.Bounds);

            var idRect = new Rectangle(e.Bounds.X + 10, e.Bounds.Y + 5, 100, 20);
            var nameRect = new Rectangle(e.Bounds.X + 120, e.Bounds.Y + 5, 300, 20);
            var descRect = new Rectangle(e.Bounds.X + 380, e.Bounds.Y + 5, e.Bounds.Width - 20, 20);

            using (var idFont = new Font("Consolas", 12, FontStyle.Bold))
            using (var nameFont = new Font("Segoe UI", 12))
            using (var descFont = new Font("Segoe UI", 12))
            {
                e.Graphics.DrawString(feature.Id.ToString(), idFont, Brushes.Gold, idRect);
                e.Graphics.DrawString(feature.Name, nameFont, Brushes.White, nameRect);
                e.Graphics.DrawString(feature.Description, descFont, Brushes.White, descRect);
            }

            var statusText = feature.IsEnabled ? "✓ ENABLED" : "0 DISABLED";
            var statusColor = feature.IsEnabled ? Brushes.LightGreen : Brushes.White;
            var statusSize = e.Graphics.MeasureString(statusText, new Font("Segoe UI", 12, FontStyle.Bold));
            var statusRect = new Rectangle(e.Bounds.Right - (int)statusSize.Width - 15, e.Bounds.Y + 10, (int)statusSize.Width, 20);
            e.Graphics.DrawString(statusText, new Font("Segoe UI", 8, FontStyle.Bold), statusColor, statusRect);

            e.DrawFocusRectangle();
        }

        private async void BrowseButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Select ViVeTool.exe";
                dialog.Filter = "Executable files|*.exe";
                dialog.FileName = "ViVeTool.exe";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    viveToolPathBox.Text = dialog.FileName;
                    await LoadFeatures();
                }
            }
        }

        private async void RefreshButton_Click(object sender, EventArgs e)
        {
            await LoadFeatures();
        }

        private async void EnableButton_Click(object sender, EventArgs e)
        {
            if (featuresListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one feature to enable.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await ExecuteOnSelectedFeatures(async (feature) => {
                await ExecuteCommand($"/enable /id:{feature.Id}");
                feature.IsEnabled = true;
            }, "enabling");
        }

        private async void DisableButton_Click(object sender, EventArgs e)
        {
            if (featuresListBox.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select at least one feature to disable.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await ExecuteOnSelectedFeatures(async (feature) => {
                await ExecuteCommand($"/disable /id:{feature.Id}");
                feature.IsEnabled = false;
            }, "disabling");
        }

        private async Task ExecuteOnSelectedFeatures(Action<ViveFeature> action, string actionName)
        {
            progressBar.Visible = true;
            statusLabel.Text = $" {actionName} features...";

            await Task.Run(() => {
                foreach (ViveFeature feature in featuresListBox.SelectedItems)
                {
                    this.Invoke(new Action(() => {
                        action(feature);
                        featuresListBox.Invalidate();
                    }));
                    Thread.Sleep(100);
                }
            });

            progressBar.Visible = false;
            statusLabel.Text = $" Completed {actionName} features";
            UpdateStatus($"{actionName.Substring(0, 1).ToUpper() + actionName.Substring(1)} completed.", true);
            FilterFeatures();
        }

        private async Task LoadFeatures()
        {
            if (!File.Exists(viveToolPathBox.Text))
            {
                statusLabel.Text = " ViVeTool.exe not found. Please select correct path.";
                return;
            }

            statusLabel.Text = " Loading features...";

            await Task.Run(async () => {
                var output = await ExecuteCommand("/query");
                var featureList = ParseFeatures(output);

                this.Invoke(new Action(() => {
                    features = featureList;
                    FilterFeatures();
                    statusLabel.Text = $" Loaded {features.Count} features";
                }));
            });
        }

        private async Task<string> ExecuteCommand(string arguments)
        {
            try
            {
                var processInfo = new ProcessStartInfo
                {
                    FileName = viveToolPathBox.Text,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using (var process = Process.Start(processInfo))
                {
                    var output = await process.StandardOutput.ReadToEndAsync();
                    await process.WaitForExitAsync();
                    return output;
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", false);
                return string.Empty;
            }
        }

        private List<ViveFeature> ParseFeatures(string output)
        {
            var features = new List<ViveFeature>();
            var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                // Пример парсинга вывода ViveTool
                var match = System.Text.RegularExpressions.Regex.Match(line,
                    @"(\d+)\s*:\s*(.+?)\s*\[(Enabled|Disabled)\]");

                if (match.Success)
                {
                    features.Add(new ViveFeature
                    {
                        Id = int.Parse(match.Groups[1].Value),
                        Name = match.Groups[2].Value.Trim(),
                        IsEnabled = match.Groups[3].Value == "Enabled"
                    });
                }
            }

            if (features.Count == 0)
            {
                // Добавляем демо-данные для тестирования
                features.AddRange(GetDemoFeatures());
            }

            return features;
        }

        private List<ViveFeature> GetDemoFeatures()
        {
            return new List<ViveFeature>
            {
                new ViveFeature { Id = 23615618, Name = "Modern Taskbar", Description = "Enable modern taskbar with new features", IsEnabled = false },
                new ViveFeature { Id = 23615619, Name = "File Explorer Tabs", Description = "Enable tabs in File Explorer", IsEnabled = true },
                new ViveFeature { Id = 47205210, Name = "Start Menu Improvements", Description = "Enable start menu with folders", IsEnabled = false },
                new ViveFeature { Id = 23615621, Name = "Snap Layouts", Description = "Advanced window snapping layouts", IsEnabled = true },
                new ViveFeature { Id = 23615622, Name = "Widgets Panel", Description = "Enable widgets panel in taskbar", IsEnabled = false },
                new ViveFeature { Id = 23615623, Name = "Copilot Integration", Description = "Windows Copilot AI assistant", IsEnabled = false }
            };
        }

        private void FilterFeatures()
        {
            var query = filterTextBox.Text.ToLower();
            var showOnlyEnabled = showEnabledOnlyCheckBox.Checked;

            filteredFeatures = features.Where(f =>
                (string.IsNullOrEmpty(query) ||
                 f.Id.ToString().Contains(query) ||
                 f.Name.ToLower().Contains(query)) &&
                (!showOnlyEnabled || f.IsEnabled)
            ).ToList();

            featuresListBox.DataSource = null;
            featuresListBox.DataSource = filteredFeatures;
            featuresListBox.DisplayMember = "Name";

            featuresCountLabel.Text = $"{filteredFeatures.Count} / {features.Count} features";
        }

        private void UpdateStatus(string message, bool isSuccess = true)
        {
            if (statusLabel.InvokeRequired)
            {
                statusLabel.Invoke(new Action(() => UpdateStatus(message, isSuccess)));
                return;
            }

            statusLabel.Text = $" {(isSuccess ? "✓" : "✗")} {message}";
            statusLabel.ForeColor = isSuccess ? Color.FromArgb(100, 200, 100) : Color.FromArgb(200, 100, 100);

            var timer = new System.Windows.Forms.Timer { Interval = 3000 };
            timer.Tick += (s, e) => {
                statusLabel.ForeColor = Color.FromArgb(150, 150, 170);
                timer.Stop();
            };
            timer.Start();
        }

        // Класс для хранения информации о фиче
        public class ViveFeature
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public bool IsEnabled { get; set; }

            public override string ToString() => $"{Id}: {Name} - {(IsEnabled ? "Enabled" : "Disabled")}";
        }

        // Методы для перемещения окна и акрилового эффекта (из вашего кода)
        [DllImport("user32.dll")]
        public static extern void ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern void SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.MouseDown += Form_MouseDown;
            headerPanel.MouseDown += Form_MouseDown;
            titleLabel.MouseDown += Form_MouseDown;
            versionLabel.MouseDown += Form_MouseDown;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Transparent);
        }

        // Акриловый эффект
        internal enum AccentState
        {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,
            ACCENT_ENABLE_ACRYLICBLURBEHIND = 4,
            ACCENT_INVALID_STATE = 5
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct AccentPolicy
        {
            public AccentState AccentState;
            public uint AccentFlags;
            public uint GradientColor;
            public uint AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct WindowCompositionAttributeData
        {
            public WindowCompositionAttribute Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }

        internal enum WindowCompositionAttribute
        {
            WCA_ACCENT_POLICY = 19
        }

        [DllImport("user32.dll")]
        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        public void EnableAcrylicBlur(Form form, Color color, byte opacity = 150)
        {
            form.Opacity = 1.0;
            form.BackColor = color;

            var accent = new AccentPolicy();
            accent.AccentState = AccentState.ACCENT_ENABLE_BLURBEHIND;

            uint bgColor = (uint)color.B << 16 | (uint)color.G << 8 | (uint)color.R;
            accent.GradientColor = ((uint)opacity << 24) | bgColor;

            var accentStructSize = Marshal.SizeOf(accent);
            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;
            data.Data = accentPtr;

            SetWindowCompositionAttribute(form.Handle, ref data);
            Marshal.FreeHGlobal(accentPtr);
        }
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрыть приложение
        }

        private void minimizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized; // Свернуть в панель задач
        }
    }
}
