using Microsoft.ML.Data;

public class ProductPrediction
{
    [ColumnName("PredictedLabel")]
    public string? PredictedLabel { get; set; }
}
