using System;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace AIApp
{
    public class TextAnalyzer
    {
        private readonly MLContext _mlContext;
        private ITransformer _model;

        public TextAnalyzer()
        {
            _mlContext = new MLContext();
            LoadModel();
        }

        public void TrainModel(string dataPath)
        {
            // Define data schema
            var data = _mlContext.Data.LoadFromTextFile<TextData>(dataPath, hasHeader: true, separatorChar: ',');
            var dataSplit = _mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            // Define pipeline
            var pipeline = _mlContext.Transforms.Text.FeaturizeText("Features", nameof(TextData.Text))
                          .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: nameof(TextData.Label), featureColumnName: "Features"));

            // Train the model
            _model = pipeline.Fit(dataSplit.TrainSet);

            // Evaluate
            var predictions = _model.Transform(dataSplit.TestSet);
            var metrics = _mlContext.BinaryClassification.Evaluate(predictions, nameof(TextData.Label));

            Console.WriteLine($"Accuracy: {metrics.Accuracy:P2}");
        }

        public string Predict(string input)
        {
            var predictor = _mlContext.Model.CreatePredictionEngine<TextData, TextPrediction>(_model);
            var prediction = predictor.Predict(new TextData { Text = input });
            return prediction.Prediction ? "Positive" : "Negative";
        }

        private void LoadModel()
        {
            // Optionally load pre-trained model
        }

        public class TextData
        {
            [LoadColumn(0)] public string Text { get; set; }
            [LoadColumn(1)] public bool Label { get; set; }
        }

        public class TextPrediction
        {
            [ColumnName("PredictedLabel")] public bool Prediction { get; set; }
            public float Score { get; set; }
        }
    }
}
