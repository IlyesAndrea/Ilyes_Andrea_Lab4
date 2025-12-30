using Ilyes_Andrea_Lab4.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using DurationModel = Ilyes_Andrea_Lab4.DurationPredictionModel;
using PriceModel = Ilyes_Andrea_Lab4.PricePredictionModel;
using Ilyes_Andrea_Lab4.Data;

namespace Ilyes_Andrea_Lab4.Controllers
{

     public class PredictionController : Controller
    {

        private readonly AppDbContext _context;

        public PredictionController(AppDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Price()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Price(PriceModel.ModelInput input)

        {

            if (!ModelState.IsValid)
            {
                return View(input);
            }
                                           
            // Load the model
            MLContext mlContext = new MLContext(); // Create predection engine related to the loaded train model
             ITransformer mlModel = mlContext.Model.Load(@"..\Ilyes_Andrea_Lab4\PricePredictionModel.mlnet", out var modelInputSchema); 
             var predEngine = mlContext.Model.CreatePredictionEngine<PriceModel.ModelInput, PriceModel.ModelOutput>(mlModel);
             // Try model on sample data to predict fair price
             PriceModel.ModelOutput result = predEngine.Predict(input);
             ViewBag.Price = result.Score;

            var history = new PredictionHistory
            {
                PassengerCount = input.Passenger_count,
                TripTimeInSecs = input.Trip_time_in_secs,
                TripDistance = input.Trip_distance,
                PaymentType = input.Payment_type,
                PredictedPrice = result.Score,
                CreatedAt = DateTime.Now
            };
            _context.PredictionHistories.Add(history);
            await _context.SaveChangesAsync();

            return View(input);
        }

        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
            return View(history);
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
