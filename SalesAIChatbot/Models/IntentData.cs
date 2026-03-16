//using Microsoft.ML.Data;

//namespace SalesAIChatbot.Models
//{
//    public class IntentData
//    {
//        [ColumnName("Question")]
//        public string Question { get; set; }
//    }
//}


using Microsoft.ML.Data;

namespace SalesAIChatbot.Models
{
    public class IntentData
    {
        [ColumnName("Question")]
        public string Question { get; set; } = string.Empty;

        [ColumnName("Intent")]
        public string Intent { get; set; } = string.Empty;   // required by model schema
    }
}