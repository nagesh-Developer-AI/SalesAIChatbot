using Microsoft.ML;
using SalesAIChatbot.Models;

namespace SalesAIChatbot.Services
{
    public class MLModelService
    {
        private readonly PredictionEngine<IntentData, ChatPrediction> _predictionEngine;

        public MLModelService()
        {
            var mlContext = new MLContext();

            var modelPath = Path.Combine(AppContext.BaseDirectory, "MLModels", "MLModel.zip");

            DataViewSchema schema;

            var model = mlContext.Model.Load(modelPath, out schema);

            _predictionEngine =
                mlContext.Model.CreatePredictionEngine<IntentData, ChatPrediction>(model);
        }

        


        public string PredictIntent(string message)
        {
            var input = new IntentData
            {
                Question = message,
                Intent = ""   // dummy value required for schema
            };

            var prediction = _predictionEngine.Predict(input);

            return prediction.Intent;
        }
    }
}