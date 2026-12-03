namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnSelectDataset = new Button();
            btnTrainModel = new Button();
            btnSelectAndPredict = new Button();
            lblStatus = new Label();
            lblResult = new Label();
            lblConfidence = new Label();
            picPreview = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // btnSelectDataset
            // 
            btnSelectDataset.Location = new Point(0, 0);
            btnSelectDataset.Name = "btnSelectDataset";
            btnSelectDataset.Size = new Size(124, 29);
            btnSelectDataset.TabIndex = 0;
            btnSelectDataset.Text = "Veri Klasorü Seç";
            btnSelectDataset.UseVisualStyleBackColor = true;
            // 
            // btnTrainModel
            // 
            btnTrainModel.Location = new Point(154, 0);
            btnTrainModel.Name = "btnTrainModel";
            btnTrainModel.Size = new Size(113, 29);
            btnTrainModel.TabIndex = 1;
            btnTrainModel.Text = "Modeli Eğit";
            btnTrainModel.UseVisualStyleBackColor = true;
            // 
            // btnSelectAndPredict
            // 
            btnSelectAndPredict.Location = new Point(318, 0);
            btnSelectAndPredict.Name = "btnSelectAndPredict";
            btnSelectAndPredict.Size = new Size(187, 29);
            btnSelectAndPredict.TabIndex = 2;
            btnSelectAndPredict.Text = "Görsel Seç ve Tahmin Et";
            btnSelectAndPredict.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(0, 85);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(96, 20);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Durum: Hazır";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(0, 143);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(69, 20);
            lblResult.TabIndex = 4;
            lblResult.Text = "Tahmin: -";
            
            // 
            // lblConfidence
            // 
            lblConfidence.AutoSize = true;
            lblConfidence.Location = new Point(0, 216);
            lblConfidence.Name = "lblConfidence";
            lblConfidence.Size = new Size(104, 20);
            lblConfidence.TabIndex = 5;
            lblConfidence.Text = "Güven Skoru: -";
            // 
            // picPreview
            // 
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(320, 85);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(185, 119);
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabIndex = 6;
            picPreview.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(picPreview);
            Controls.Add(lblConfidence);
            Controls.Add(lblResult);
            Controls.Add(lblStatus);
            Controls.Add(btnSelectAndPredict);
            Controls.Add(btnTrainModel);
            Controls.Add(btnSelectDataset);
            Name = "Form1";
            Text = "Form 1";
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSelectDataset;
        private Button btnTrainModel;
        private Button btnSelectAndPredict;
        private Label lblStatus;
        private Label lblResult;
        private Label lblConfidence;
        private PictureBox picPreview;
    }
}
