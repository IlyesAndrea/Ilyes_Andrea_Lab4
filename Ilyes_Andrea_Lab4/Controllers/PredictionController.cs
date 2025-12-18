using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using PriceModel = Ilyes_Andrea_Lab4.PricePredictionModel;
using DurationModel = Ilyes_Andrea_Lab4.DurationPredictionModel;
namespace Ilyes_Andrea_Lab4.Controllers
{
    public class PredictionController : Controller
    {
        public IActionResult Price(PriceModel.ModelInput input)

        { // Load the model
            MLContext mlContext = new MLContext(); // Create predection engine related to the loaded train model
            ITransformer mlModel = mlContext.Model.Load(@"..\Ilyes_Andrea_Lab4\PricePredictionModel.mlnet", out var modelInputSchema); var predEngine = mlContext.Model.CreatePredictionEngine<PriceModel.ModelInput, PriceModel.ModelOutput>(mlModel);
            // Try model on sample data to predict fair price
            PriceModel.ModelOutput result = predEngine.Predict(input);
            ViewBag.Price = result.Score; return View(input);
        }
        public IActionResult Duration(DurationModel.ModelInput input)
        {
            MLContext mlContext = new MLContext();
            ITransformer mlModel = mlContext.Model.Load(@"..\Ilyes_Andrea_Lab4\DurationPredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<DurationModel.ModelInput, DurationModel.ModelOutput>(mlModel);
            DurationModel.ModelOutput result = predEngine.Predict(input);
            ViewBag.Duration = result.Score;
            return View("Duration", input);


        }
    }
}
