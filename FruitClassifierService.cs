using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Vision;

namespace YMH219_ImageClassifier
{
    public class ImageData
    {
        public string ImagePath { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class ClassificationResult
    {
        public string PredictedLabel { get; set; } = string.Empty;
        public float[] Score { get; set; } = Array.Empty<float>();
        public float Confidence => Score.Length > 0 ? Score.Max() * 100f : 0f;
    }

    public class FruitClassifierService
    {
        private readonly MLContext _mlContext;
        private readonly string _modelPath;
        private ITransformer? _trainedModel;
        private PredictionEngine<ImageData, ClassificationResult>? _predictionEngine;

        private static readonly string[] SupportedExtensions =
        {
            ".jpg", ".jpeg", ".png", ".bmp"
        };

        public FruitClassifierService(string modelPath = "fruit_model.zip")
        {
            _mlContext = new MLContext(seed: 42);
            _modelPath = modelPath;
        }

        public bool IsModelLoaded => _trainedModel != null || File.Exists(_modelPath);

        public List<ImageData> LoadImagesFromFolder(string rootFolderPath)
        {
            if (string.IsNullOrWhiteSpace(rootFolderPath) || !Directory.Exists(rootFolderPath))
            {
                throw new DirectoryNotFoundException("Seçilen veri klasörü bulunamadı.");
            }

            var images = Directory
                .EnumerateFiles(rootFolderPath, "*.*", SearchOption.AllDirectories)
                .Where(file => SupportedExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                .Select(file =>
                {
                    string? parentDir = Path.GetDirectoryName(file);
                    string label = string.IsNullOrWhiteSpace(parentDir)
                        ? string.Empty
                        : Path.GetFileName(parentDir);

                    return new ImageData
                    {
                        ImagePath = file,
                        Label = label
                    };
                })
                .Where(item => !string.IsNullOrWhiteSpace(item.Label) &&
                               !string.Equals(item.Label, Path.GetFileName(rootFolderPath), StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (images.Count < 3)
            {
                throw new InvalidOperationException("Eğitim için yeterli sayıda etiketli görüntü bulunamadı (en az 3 görsel gereklidir).");
            }

            int distinctCategoryCount = images
                .Select(x => x.Label)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            if (distinctCategoryCount < 2)
            {
                throw new InvalidOperationException("Eğitim için en az 2 farklı kategori (alt klasör) ve etiketli görsel gereklidir.");
            }

            return images;
        }

        public void TrainAndSaveModel(string rootFolderPath)
        {
            List<ImageData> images = LoadImagesFromFolder(rootFolderPath);
            IDataView dataView = _mlContext.Data.LoadFromEnumerable(images);

            var options = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = "Image",
                LabelColumnName = "LabelAsKey",
                Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
                Epoch = 10,
                BatchSize = 10,
                LearningRate = 0.01f
            };

            var pipeline = _mlContext.Transforms.Conversion
                .MapValueToKey(outputColumnName: "LabelAsKey", inputColumnName: nameof(ImageData.Label))
                .Append(_mlContext.Transforms.LoadRawImageBytes(
                    outputColumnName: "Image",
                    imageFolder: null,
                    inputColumnName: nameof(ImageData.ImagePath)))
                .Append(_mlContext.MulticlassClassification.Trainers.ImageClassification(options))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: nameof(ClassificationResult.PredictedLabel),
                    inputColumnName: "PredictedLabel"));

            _trainedModel = pipeline.Fit(dataView);
            _mlContext.Model.Save(_trainedModel, dataView.Schema, _modelPath);

            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageData, ClassificationResult>(_trainedModel);
        }

        public ClassificationResult PredictImage(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                throw new FileNotFoundException("Tahmin edilecek görüntü dosyası bulunamadı.", imagePath);
            }

            if (_predictionEngine == null)
            {
                if (!File.Exists(_modelPath))
                {
                    throw new InvalidOperationException("Eğitilmiş model bulunamadı. Lütfen önce modeli eğitin.");
                }

                _trainedModel = _mlContext.Model.Load(_modelPath, out _);
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageData, ClassificationResult>(_trainedModel);
            }

            return _predictionEngine.Predict(new ImageData { ImagePath = imagePath });
        }
    }
}