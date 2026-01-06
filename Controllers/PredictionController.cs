using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Để dùng ToListAsync
using Microsoft.ML;
using Uyen_LeThiPhuong_Lab4.Data;      // Namespace chứa AppDbContext
using Uyen_LeThiPhuong_Lab4.Models;
namespace Uyen_LeThiPhuong_Lab4.Controllers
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
            // Trả về view rỗng lần đầu truy cập
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Price(PricePredictionModel.ModelInput input)
        {
            // Sử dụng phương thức sinh tự động (khuyên dùng vì dễ hơn code trong PDF):
            var predEngine = PricePredictionModel.PredictEngine;
            var result = PricePredictionModel.Predict(input);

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

        // Action hiển thị lịch sử (Bài tập 2)
        [HttpGet]
        public async Task<IActionResult> History()
        {
            var history = await _context.PredictionHistories
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(history);
        }
        /// Action để hiển thị Form
        [HttpGet]
        public IActionResult Duration()
        {
            return View();
        }

        // Action để xử lý kết quả
        [HttpPost]
        public async Task<IActionResult> Duration(TimePredictionModel.ModelInput input)
        {
            // Sử dụng Model mới để dự đoán
            var result = TimePredictionModel.Predict(input);

            // Lưu kết quả vào ViewBag
            ViewBag.Time = result.Score;

            // Trả về view với input để hiển thị lại form và kết quả
            return View(input);
        }
    }
}







