using Microsoft.ML;
using Microsoft.ML.Data;
using ProductApi.Models;
using System.IO;

namespace ProductApi.Services
{
    public class ProductMLService
    {
        private readonly MLContext _context;
        private readonly PredictionEngine<ProductData, ProductPrediction> _predictionEngine;

        public ProductMLService()
        {
            _context = new MLContext();

            // Load data
            var dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "products.csv");
            var data = _context.Data.LoadFromTextFile<ProductData>(
                path: dataPath,
                hasHeader: true,
                separatorChar: ',');

            // Build pipeline
            var pipeline = _context.Transforms.Conversion
                    .MapValueToKey("Label")
                .Append(_context.Transforms.Categorical.OneHotEncoding("Category"))
                .Append(_context.Transforms.Categorical.OneHotEncoding("Brand"))
                .Append(_context.Transforms.Concatenate("Features", "Category", "Brand", "Price"))
                .Append(_context.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                .Append(_context.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            // Train model
            var model = pipeline.Fit(data);

            // Create prediction engine
            _predictionEngine = _context.Model.CreatePredictionEngine<ProductData, ProductPrediction>(model);
        }

        public string Predict(ProductData input)
        {
            if (input == null) return "Invalid Input";

            var result = _predictionEngine.Predict(input);
            return result.PredictedLabel ?? "Unknown";
        }
    }
}
