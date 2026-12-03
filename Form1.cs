using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly FruitClassifierService _classifierService = new FruitClassifierService("fruit_model.zip");
        private string _selectedDatasetFolder = string.Empty;
        private string _selectedImagePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
            ApplyModernTheme();
        }

        private void ApplyModernTheme()
        {
            Text = "YMH219 - Meyve Görüntü Sınıflandırıcı (ML.NET)";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(820, 560);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            picPreview.Size = new Size(360, 360);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.BackColor = Color.White;
            picPreview.BorderStyle = BorderStyle.FixedSingle;

            StyleButton(btnSelectDataset, Color.FromArgb(37, 99, 235));
            StyleButton(btnTrainModel, Color.FromArgb(22, 163, 74));
            StyleButton(btnSelectAndPredict, Color.FromArgb(79, 70, 229));

            lblResult.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(17, 24, 39);
        }

        private static void StyleButton(Button? button, Color backColor)
        {
            if (button == null)
            {
                return;
            }

            button.BackColor = backColor;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void btnSelectDataset_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "İçinde etiketli alt klasörlerin (elma, muz, portakal vb.) bulunduğu veri klasörünü seçin",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
            {
                _selectedDatasetFolder = dialog.SelectedPath;
                lblStatus.Text = $"Durum: Veri klasörü seçildi ({_selectedDatasetFolder})";
            }
        }

        private async void btnTrainModel_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_selectedDatasetFolder) || !Directory.Exists(_selectedDatasetFolder))
            {
                MessageBox.Show(
                    "Lütfen önce geçerli bir veri klasörü seçin.",
                    "Eksik Veri Klasörü",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            SetButtonsEnabled(false);
            lblStatus.Text = "Durum: Model eğitiliyor (MobileNetV2)...";

            try
            {
                await Task.Run(() => _classifierService.TrainAndSaveModel(_selectedDatasetFolder));
                lblStatus.Text = "Durum: Model eğitildi ve 'fruit_model.zip' kaydedildi.";
                MessageBox.Show(
                    "Model eğitimi tamamlandı.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Durum: Eğitim hatası - {ex.Message}";
                MessageBox.Show(
                    ex.Message,
                    "Eğitim Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetButtonsEnabled(true);
            }
        }

        private void btnSelectAndPredict_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Sınıflandırılacak Meyve Görselini Seçin",
                Filter = "Görsel Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != DialogResult.OK || string.IsNullOrWhiteSpace(dialog.FileName))
            {
                return;
            }

            try
            {
                LoadPreviewImage(dialog.FileName);
                _selectedImagePath = dialog.FileName;

                if (!_classifierService.IsModelLoaded)
                {
                    lblStatus.Text = "Durum: Görsel yüklendi, önce modeli eğitin.";
                    lblResult.Text = "Tahmin: -";
                    lblConfidence.Text = "Güven Skoru: -";
                    return;
                }

                ClassificationResult result = _classifierService.PredictImage(_selectedImagePath);
                lblResult.Text = $"Tahmin: {result.PredictedLabel}";
                lblConfidence.Text = $"Güven Skoru: %{result.Confidence:F2}";
                lblStatus.Text = "Durum: Tahmin tamamlandı.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Durum: Tahmin hatası - {ex.Message}";
                MessageBox.Show(
                    ex.Message,
                    "Tahmin Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadPreviewImage(string imagePath)
        {
            Image? previousImage = picPreview.Image;
            using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
            using var tempImage = Image.FromStream(stream);
            picPreview.Image = new Bitmap(tempImage);
            previousImage?.Dispose();
        }

        private void SetButtonsEnabled(bool enabled)
        {
            btnSelectDataset.Enabled = enabled;
            btnTrainModel.Enabled = enabled;
            btnSelectAndPredict.Enabled = enabled;
        }
    }
}