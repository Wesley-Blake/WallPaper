global using System.Runtime.InteropServices;
global using Microsoft.Win32;
global using Windows.Storage;
global using Windows.System.UserProfile;

namespace WallPaper
{
    public class MainForm : Form
    {
        private string _selectedFilePath = string.Empty;
        private string _selectedDirectory = string.Empty;
        private static readonly string[] ImageExtentions = [".jpg", ".jpeg", ".png", ".bmp", ".gif"];
        private StyleEnum _wallpaperStyle = StyleEnum.Fit;
        private WallpaperTarget _target = WallpaperTarget.Desktop;
        private readonly Label _labelSelectedFilePath = new()
        {
            Text = "Selected File: ",
            AutoSize = true,
            Anchor = AnchorStyles.Left,
        };
        private readonly FlowLayoutPanel _gallery = new()
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Visible = true,
        };
        private readonly PictureBox _selectedPictureBox = new()
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            Visible = false,
        };
        public MainForm()
        {
            Text = "WallPaper Picker";
            ClientSize = new Size(800, 450);
            MinimumSize = new Size(700, 350);

            _selectedPictureBox.DoubleClick += (sender, e) => {
                _selectedPictureBox.Visible = false;
                _gallery.Visible = true;
                _labelSelectedFilePath.Text = "File name: ";
                _selectedFilePath = String.Empty;
            };
            Controls.Add(_gallery);
            Controls.Add(_selectedPictureBox);
            Controls.Add(CreateToolBar());
            Controls.Add(CreateBottomPanel());
        }
        private async Task LoadGalleryAsync()
        {
            int scale = 150;
            var files = Directory.EnumerateFiles(_selectedDirectory)
                .Where(f => ImageExtentions.Contains(Path.GetExtension(f),
                    StringComparer.OrdinalIgnoreCase));
            foreach (string file in files)
            {
                try
                {
                    PictureBox thumbnail = new()
                    {
                        Size = new Size(scale, scale),
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Cursor = Cursors.Hand,
                        Image = await Task.Run(() => CreateThumbnail(file, scale)),
                    };
                    thumbnail.Click += (sender, e) => SelectImage(file);
                    _gallery.Controls.Add(thumbnail);
                }
                catch { continue; }
            }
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
                Text = "Select Directory",
            };
            buttonFilePicker.Click += FindDirectory;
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
        private async void FindDirectory(object? sender, EventArgs e)
        {
            using FolderBrowserDialog dialog = new();
            if (dialog.ShowDialog() != DialogResult.OK) return;
            ClearGallery();
            _selectedDirectory = dialog.SelectedPath;
            await LoadGalleryAsync();
        }
        private static Bitmap CreateThumbnail(string path, int maxSize)
        {
            using Image original = Image.FromFile(path);
            double scale = Math.Min((double)maxSize / original.Width, (double)maxSize / original.Height);
            return new Bitmap(original,
                Math.Max(1, (int)(original.Width * scale)),
                Math.Max(1, (int)(original.Height * scale)
            ));
        }
        private void SelectImage(string file)
        {
            Image? oldImage = _selectedPictureBox.Image;
            _selectedPictureBox.Image = Image.FromFile(file);
            oldImage?.Dispose();

            _selectedFilePath = file;
            _gallery.Visible = false;
            _selectedPictureBox.Visible = true;
            _labelSelectedFilePath.Text = $"File name: {Path.GetFileName(file)}";
        }
        private void ClearGallery()
        {
            while (_gallery.Controls.Count > 0)
            {
                Control old = _gallery.Controls[0];
                (old as PictureBox)?.Image?.Dispose();
                old.Dispose();
            }
        }
        private async void SetWallpaper(object? sender, EventArgs e)
        {
            if (_selectedFilePath == string.Empty) return;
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