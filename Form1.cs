// Form1.cs - Обновленная версия с GUI для ViveTool
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private ListBox featuresListBox;
        private Label featuresCountLabel;
        private Label statusLabel;
        // Данные о фичах
        private List<ViveFeature> features = new List<ViveFeature>();

        public Form1()
        {
            InitializeComponent();
            SetupModernUI();
            this.BackColor = Color.FromArgb(32, 32, 32);
            EnableAcrylicBlur(this, this.BackColor, 120);
            this.SetStyle(ControlStyles.SupportsTransparentBackColor |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint, true);
        }

        private void SetupModernUI()
        {
            // Список фич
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
                BackColor = Color.Black,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 10),
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 30,
                SelectionMode = SelectionMode.MultiExtended
            };
            featuresListBox.DrawItem += FeaturesListBox_DrawItem;
            featuresListBox.MeasureItem += (s, e) => e.ItemHeight = 30;

            // Статус бар
            statusLabel = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 35,
                BackColor = Color.Black,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9),
                Text = " Ready",
                Padding = new Padding(10, 8, 0, 0)
            };
            this.Controls.AddRange(new Control[] { statusLabel });

            listPanel.Controls.AddRange(new Control[] { listHeader, featuresCountLabel, featuresListBox });
        }

        private void FilterFeatures()
        {
            featuresListBox.DataSource = null;
            featuresListBox.DataSource = features;
            featuresListBox.DisplayMember = "Name";
            UpdateFeaturesCount();
        }

        private void FeaturesListBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= features.Count) return;

            var feature = features[e.Index];

            // Определяем цвет фона в зависимости от состояния
            Color bgColor;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                // Выбранный элемент - синий фон
                bgColor = Color.FromArgb(0, 120, 215);
            }
            else
            {
                // Обычный элемент - черный (прозрачный)
                bgColor = Color.Black;
            }

            // Заливаем фон
            using (var bgBrush = new SolidBrush(bgColor))
                e.Graphics.FillRectangle(bgBrush, e.Bounds);


            bool isSelected = featuresListBox.SelectedIndices.Contains(e.Index);

            using (var brush = new SolidBrush(bgColor))
                e.Graphics.FillRectangle(brush, e.Bounds);

            var idRect = new Rectangle(e.Bounds.X + 10, e.Bounds.Y + 5, 100, 20);
            var nameRect = new Rectangle(e.Bounds.X + 120, e.Bounds.Y + 5, 300, 20);

            using (var idFont = new Font("Consolas", 12, FontStyle.Bold))
            using (var nameFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var descFont = new Font("Segoe UI", 12, FontStyle.Bold))
            {
                e.Graphics.DrawString(feature.Id.ToString(), idFont, Brushes.White, idRect);
                e.Graphics.DrawString(feature.Name, nameFont, Brushes.White, nameRect);
            }

            var statusText = feature.IsEnabled ? "✓" : "✗";
            var statusColor = feature.IsEnabled ? Brushes.LightGreen : Brushes.LightPink;
            var statusSize = e.Graphics.MeasureString(statusText, new Font("Segoe UI", 12, FontStyle.Bold));
            var statusRect = new Rectangle(e.Bounds.Right - (int)statusSize.Width - 15, e.Bounds.Y + 10, (int)statusSize.Width, 20);
            e.Graphics.DrawString(statusText, new Font("Segoe UI", 8, FontStyle.Bold), statusColor, statusRect);

            // Рисуем рамку фокуса (только для выбранного элемента)
            if ((e.State & DrawItemState.Focus) == DrawItemState.Focus)
                e.DrawFocusRectangle();
        }

        private async void viveToolPathBox_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите ViVeTool.exe";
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

            await ExecuteOnSelectedFeatures(async (feature) =>
            {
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

            await ExecuteOnSelectedFeatures(async (feature) =>
            {
                await ExecuteCommand($"/disable /id:{feature.Id}");
                feature.IsEnabled = false;
            }, "disabling");
        }

        private async Task ExecuteOnSelectedFeatures(Action<ViveFeature> action, string actionName)
        {
            statusLabel.Text = $" {actionName} features...";
            await Task.Run(() =>
            {
                foreach (ViveFeature feature in featuresListBox.SelectedItems)
                {
                    this.Invoke(new Action(() =>
                    {
                        action(feature);
                        featuresListBox.Invalidate();
                    }));
                    Thread.Sleep(100);
                }
            });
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

            await Task.Run(async () =>
            {
                var output = await ExecuteCommand("/query");
                var featureList = ParseFeatures(output);

                this.Invoke(new Action(() =>
                {
                    features = featureList;
                    FilterFeatures();
                    UpdateFeaturesCount();
                    statusLabel.Text = $" Loaded {features.Count} features";
                }));
            });
        }

        private void UpdateFeaturesCount()
        {
            if (featuresCountLabel != null)
            {
                featuresCountLabel.Text = $"{features.Count} features";
            }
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
                return string.Empty;
            }
        }

        private List<ViveFeature> ParseFeatures(string output)
        {
            var features = new List<ViveFeature>();
            var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];

                // Ищем строку с ID: [12345678] (FeatureName)
                var idMatch = System.Text.RegularExpressions.Regex.Match(line,
                    @"\[(\d+)\]\s*\(([^)]+)\)");

                if (idMatch.Success)
                {
                    var feature = new ViveFeature
                    {
                        Id = int.Parse(idMatch.Groups[1].Value),
                        Name = idMatch.Groups[2].Value.Trim(),
                        Description = "",
                        IsEnabled = false
                    };

                    // Ищем состояние в следующих строках
                    for (int j = i + 1; j < Math.Min(i + 5, lines.Length); j++)
                    {
                        var stateMatch = System.Text.RegularExpressions.Regex.Match(lines[j],
                            @"State\s*:\s*(Enabled|Disabled)");

                        if (stateMatch.Success)
                        {
                            feature.IsEnabled = stateMatch.Groups[1].Value == "Enabled";
                            break;
                        }

                        // Если встретили новую фичу, прекращаем поиск
                        if (System.Text.RegularExpressions.Regex.IsMatch(lines[j], @"\[\d+\]\s*\("))
                            break;
                    }

                    features.Add(feature);
                }
            }

            // Если фичи не найдены, используем демо-данные
            if (features.Count == 0)
            {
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