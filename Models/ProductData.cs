using Microsoft.ML.Data;

public class ProductData
{
    [LoadColumn(0)]
    public string? Category { get; set; }

    [LoadColumn(1)]
    public string? Brand { get; set; }

    [LoadColumn(2)]
    public float Price { get; set; }

    [LoadColumn(3), ColumnName("Label")]
    public string? Label { get; set; }
}
