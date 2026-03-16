using Microsoft.ML.Data;

namespace SalesAIChatbot.Models
{
    public class ChatPrediction
    {
        [ColumnName("PredictedLabel")]
        public string Intent { get; set; } = string.Empty;

        public float[] Score { get; set; }
    }
}


