using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    public class ImageData
    {
        [LoadColumn(0)]
        public string ImagePath { get; set; } = string.Empty;

        [LoadColumn(1)]
        public string Label { get; set; } = string.Empty;
    }

    public class ModelInput
    {
        public byte[] Image { get; set; } = Array.Empty<byte>();
        public uint LabelAsKey { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class ImagePrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; } = string.Empty;

        public float[] Score { get; set; } = Array.Empty<float>();
    }

    public class ClassificationResult
    {
        public string PredictedLabel { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public string ConfidencePercent => $"{Confidence * 100:0.##}%";
    }

    public class FruitClassifierService
    {
        private readonly MLContext _mlContext;
        private static readonly string[] SupportedExtensions = { ".jpg", ".jpeg", ".png", ".bmp" };

        public FruitClassifierService()
        {
            _mlContext = new MLContext(seed: 1);
        }

        public void TrainAndSaveModel(string datasetFolderPath, string modelOutputPath)
        {
            if (string.IsNullOrWhiteSpace(datasetFolderPath) || !Directory.Exists(datasetFolderPath))
                throw new DirectoryNotFoundException("Veri seti klasörü bulunamadı.");

            if (string.IsNullOrWhiteSpace(modelOutputPath))
                throw new ArgumentException("Model kayıt yolu boş olamaz.", nameof(modelOutputPath));

            List<ImageData> images = LoadImagesFromDirectory(datasetFolderPath);
            if (images.Count < 3)
                throw new InvalidOperationException("Eğitim için yeterli görsel bulunamadı. Her meyve klasöründe görsel olduğundan emin olun.");

            IDataView fullData = _mlContext.Data.LoadFromEnumerable(images);
            IDataView shuffledData = _mlContext.Data.ShuffleRows(fullData, seed: 1);

            var preprocessingPipeline = _mlContext.Transforms.Conversion
                .MapValueToKey(outputColumnName: "LabelAsKey", inputColumnName: nameof(ImageData.Label))
                .Append(_mlContext.Transforms.LoadRawImageBytes(
                    outputColumnName: "Image",
                    imageFolder: datasetFolderPath,
                    inputColumnName: nameof(ImageData.ImagePath)));

            IDataView preprocessedData = preprocessingPipeline.Fit(shuffledData).Transform(shuffledData);

            var trainer = _mlContext.MulticlassClassification.Trainers
                .ImageClassification(new ImageClassificationTrainer.Options
                {
                    FeatureColumnName = "Image",
                    LabelColumnName = "LabelAsKey",
                    ValidationSet = preprocessedData,
                    Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                    Epoch = 20,
                    BatchSize = 10,
                    LearningRate = 0.01f
                })
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            ITransformer trainedModel = trainer.Fit(preprocessedData);

            string? outputDir = Path.GetDirectoryName(modelOutputPath);
            if (!string.IsNullOrWhiteSpace(outputDir))
                Directory.CreateDirectory(outputDir);

            _mlContext.Model.Save(trainedModel, preprocessedData.Schema, modelOutputPath);
        }

        public ClassificationResult PredictImage(string imagePath, string modelPath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
                throw new FileNotFoundException("Tahmin edilecek görsel dosyası bulunamadı.", imagePath);

            if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
                throw new FileNotFoundException("Eğitilmiş model dosyası bulunamadı. Önce modeli eğitin.", modelPath);

            ITransformer loadedModel = _mlContext.Model.Load(modelPath, out _);
            var predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, ImagePrediction>(loadedModel);

            byte[] imageBytes = File.ReadAllBytes(imagePath);
            var input = new ModelInput
            {
                Image = imageBytes,
                ImagePath = imagePath
            };

            ImagePrediction prediction = predictionEngine.Predict(input);
            float maxScore = prediction.Score.Length > 0 ? prediction.Score.Max() : 0f;

            return new ClassificationResult
            {
                PredictedLabel = prediction.PredictedLabel,
                Confidence = maxScore
            };
        }

        private List<ImageData> LoadImagesFromDirectory(string rootFolder)
        {
            var result = new List<ImageData>();
            string[] subDirectories = Directory.GetDirectories(rootFolder);

            foreach (string subDir in subDirectories)
            {
                string labelName = Path.GetFileName(subDir);
                var files = Directory.GetFiles(subDir)
                    .Where(f => SupportedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()));

                foreach (string file in files)
                {
                    result.Add(new ImageData
                    {
                        ImagePath = file,
                        Label = labelName
                    });
                }
            }

            return result;
        }
    }
}