using Microsoft.ML.Data;

namespace SalesAIChatbot.Models
{
    public class IntentTrainingData
    {
        [LoadColumn(0)]
        public string Question { get; set; }

        [LoadColumn(1)]
        public string Intent { get; set; }
    }
}