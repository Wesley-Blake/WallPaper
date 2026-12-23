global using System.Runtime.InteropServices;
global using Microsoft.Win32;
global using Windows.Storage;
global using Windows.System.UserProfile;

namespace WallPaper
{
    public class MainForm : Form
    {
        private string _selectedFilePath = string.Empty;
        private StyleEnum _wallpaperStyle = StyleEnum.Fit;
        private WallpaperTarget _target = WallpaperTarget.Desktop;
        private readonly PictureBox _pictureBox = new()
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
        };
        private readonly Label _labelSelectedFilePath = new()
        {
            Text = "Selected File: ",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
        };
        public MainForm()
        {
            Text = "WallPaper Picker";
            ClientSize = new Size(800, 450);
            MinimumSize = new Size(500, 280);

            Controls.Add(_pictureBox);
            Controls.Add(CreateToolBar());
            Controls.Add(CreateBottomPanel());
        }
        private FlowLayoutPanel CreateToolBar()
        {
            FlowLayoutPanel toolBar = new()
            {
                Dock = DockStyle.Top,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
            };
            Button buttonFilePicker = new()
            {
                Text = "File Picker",
            };
            buttonFilePicker.Click += FindFile;
            toolBar.Controls.Add(buttonFilePicker);
            toolBar.Controls.Add(_labelSelectedFilePath);
            return toolBar;
        }
        private FlowLayoutPanel CreateBottomPanel()
        {
            FlowLayoutPanel bottomPanel = new()
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
            };
            Button buttonSaveAndApply = new()
            {
                Text = "Save and Apply",
                AutoSize = true,
            };
            buttonSaveAndApply.Click += SetWallpaper;
            bottomPanel.Controls.Add(buttonSaveAndApply);
            ComboBox comboBox = new()
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Anchor = AnchorStyles.Right,
            };
            foreach (WallpaperTarget target in Enum.GetValues<WallpaperTarget>())
            {
                comboBox.Items.Add(target);
            }
            comboBox.SelectedItem = _target;
            comboBox.SelectedIndexChanged += (sender, e) => { if (comboBox.SelectedItem is WallpaperTarget target) _target = target; };
            bottomPanel.Controls.Add(comboBox);
            foreach (StyleEnum style in Enum.GetValues<StyleEnum>())
            {
                RadioButton radioButton = new()
                {
                    Text = style.ToString(),
                    AutoSize = true,
                    Checked = style == _wallpaperStyle,
                    Anchor = AnchorStyles.Right,
                };
                radioButton.CheckedChanged += (sender, e) => { if (radioButton.Checked) _wallpaperStyle = style; };
                bottomPanel.Controls.Add(radioButton);
            }
            return bottomPanel;
        }
        private void FindFile(object? sender, EventArgs e)
        {
            using System.Windows.Forms.OpenFileDialog openFileDialog = new()
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif",
                Title = "Select an Image File"
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                _selectedFilePath = openFileDialog.FileName;
                _pictureBox.Image = Image.FromFile(_selectedFilePath);
                _labelSelectedFilePath.Text = $"Selected File: {Path.GetFileName(_selectedFilePath)}";
            }
        }
        private async void SetWallpaper(object? sender, EventArgs e)
        {
            try
            {
                if (_target is WallpaperTarget.Desktop or WallpaperTarget.Both)
                    WallpaperService.ApplyDesktop(_selectedFilePath, _wallpaperStyle);
                if (_target is WallpaperTarget.LockScreen or WallpaperTarget.Both)
                    await WallpaperService.ApplyLockScreen(_selectedFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}