using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        private readonly FruitClassifierService _classifierService;
        private string _selectedDatasetPath = string.Empty;
        private readonly string _modelFilePath;

        public Form1()
        {
            InitializeComponent();
            _classifierService = new FruitClassifierService();
            _modelFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fruit_model.zip");

            ApplyModernTheme();

            btnSelectDataset.Click += BtnSelectDataset_Click;
            btnTrainModel.Click += BtnTrainModel_Click;
            btnSelectAndPredict.Click += BtnSelectAndPredict_Click;
        }

        private void ApplyModernTheme()
        {
            // Pencere genel ayarları (tam ekran ve boyutlandırılabilir)
            Text = "Meyve Görüntü Sınıflandırıcı • ML.NET";
            BackColor = Color.FromArgb(244, 246, 249);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            ClientSize = new Size(860, 460);
            MinimumSize = new Size(760, 420);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            StartPosition = FormStartPosition.CenterScreen;

            // Üst aksiyon butonları
            StyleButton(
                btnSelectDataset,
                "Veri Klasörü Seç",
                new Point(28, 22),
                new Size(185, 42),
                Color.FromArgb(51, 65, 85),
                Color.White,
                Color.FromArgb(30, 41, 59),
                AnchorStyles.Top | AnchorStyles.Left);

            StyleButton(
                btnTrainModel,
                "Modeli Eğit",
                new Point(225, 22),
                new Size(160, 42),
                Color.FromArgb(37, 99, 235),
                Color.White,
                Color.FromArgb(29, 78, 216),
                AnchorStyles.Top | AnchorStyles.Left);

            StyleButton(
                btnSelectAndPredict,
                "Görsel Seç ve Tahmin Et",
                new Point(397, 22),
                new Size(220, 42),
                Color.FromArgb(13, 148, 136),
                Color.White,
                Color.FromArgb(15, 118, 110),
                AnchorStyles.Top | AnchorStyles.Left);

            // Sol bilgi alanı
            lblStatus.AutoSize = false;
            lblStatus.Location = new Point(28, 92);
            lblStatus.Size = new Size(410, 52);
            lblStatus.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            if (string.IsNullOrWhiteSpace(lblStatus.Text) || lblStatus.Text.StartsWith("Durum"))
                lblStatus.Text = "Durum: Hazır";

            lblResult.AutoSize = false;
            lblResult.Location = new Point(28, 156);
            lblResult.Size = new Size(410, 44);
            lblResult.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblResult.ForeColor = Color.FromArgb(15, 23, 42);
            lblResult.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            if (string.IsNullOrWhiteSpace(lblResult.Text) || lblResult.Text.StartsWith("Tahmin"))
                lblResult.Text = "Tahmin: -";

            lblConfidence.AutoSize = false;
            lblConfidence.Location = new Point(28, 210);
            lblConfidence.Size = new Size(410, 40);
            lblConfidence.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblConfidence.ForeColor = Color.FromArgb(13, 148, 136);
            lblConfidence.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            if (string.IsNullOrWhiteSpace(lblConfidence.Text) || lblConfidence.Text.StartsWith("Guven") || lblConfidence.Text.StartsWith("Güven"))
                lblConfidence.Text = "Güven Skoru: -";

            // Sağ önizleme alanı (sabit 360x360 ideal kare)
            picPreview.Location = new Point(464, 78);
            picPreview.Size = new Size(360, 360);
            picPreview.BackColor = Color.White;
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        }

        private static void StyleButton(
            Button button,
            string text,
            Point location,
            Size size,
            Color backColor,
            Color foreColor,
            Color hoverColor,
            AnchorStyles anchor)
        {
            button.Text = text;
            button.Location = location;
            button.Size = size;
            button.Anchor = anchor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hoverColor;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
        }

        private void BtnSelectDataset_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "İçinde elma, muz ve portakal klasörlerinin bulunduğu ana veri klasörünü seçin",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _selectedDatasetPath = dialog.SelectedPath;
                lblStatus.Text = $"Durum: Klasör seçildi ({Path.GetFileName(_selectedDatasetPath)})";
            }
        }

        private async void BtnTrainModel_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_selectedDatasetPath) || !Directory.Exists(_selectedDatasetPath))
                {
                    MessageBox.Show(
                        "Lütfen önce 'Veri Klasörü Seç' butonu ile meyve klasörlerinin bulunduğu ana klasörü seçin.",
                        "Eksik Veri Klasörü",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                SetUiBusy(true, "Durum: Model eğitiliyor, lütfen bekleyin...");

                await Task.Run(() =>
                {
                    _classifierService.TrainAndSaveModel(_selectedDatasetPath, _modelFilePath);
                });

                lblStatus.Text = "Durum: Eğitim tamamlandı ve model kaydedildi.";
                MessageBox.Show(
                    "Model başarıyla eğitildi ve kaydedildi. Artık görsel seçip tahmin yapabilirsiniz.",
                    "Eğitim Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Durum: Eğitim sırasında hata oluştu.";
                MessageBox.Show(
                    $"Eğitim hatası:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                SetUiBusy(false);
            }
        }

        private void BtnSelectAndPredict_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(_modelFilePath))
                {
                    MessageBox.Show(
                        "Henüz eğitilmiş bir model bulunamadı. Lütfen önce 'Modeli Eğit' butonuna basın.",
                        "Model Bulunamadı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                using var openFileDialog = new OpenFileDialog
                {
                    Title = "Tahmin edilecek meyve görselini seçin",
                    Filter = "Görsel Dosyaları|*.jpg;*.jpeg;*.png;*.bmp"
                };

                if (openFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                string imagePath = openFileDialog.FileName;

                using (var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    picPreview.Image?.Dispose();
                    picPreview.Image = Image.FromStream(stream);
                }

                ClassificationResult result = _classifierService.PredictImage(imagePath, _modelFilePath);

                lblResult.Text = $"Tahmin: {result.PredictedLabel}";
                lblConfidence.Text = $"Güven Skoru: {result.ConfidencePercent}";
                lblStatus.Text = "Durum: Tahmin tamamlandı.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Durum: Tahmin sırasında hata oluştu.";
                MessageBox.Show(
                    $"Tahmin hatası:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void SetUiBusy(bool isBusy, string? statusText = null)
        {
            btnSelectDataset.Enabled = !isBusy;
            btnTrainModel.Enabled = !isBusy;
            btnSelectAndPredict.Enabled = !isBusy;
            Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;

            if (!string.IsNullOrWhiteSpace(statusText))
                lblStatus.Text = statusText;
        }
    }
}