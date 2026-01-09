using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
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
        public async Task<IActionResult> History(
            string? paymentType,
            float? minPrice,
            float? maxPrice,
            string? sortOrder,
            DateTime? startDate, 
            DateTime? endDate    
        ) 
        {

            var query = _context.PredictionHistories.AsQueryable();

            if (!string.IsNullOrEmpty(paymentType))
            {
                query = query.Where(p => p.PaymentType == paymentType);
            }

            if (minPrice.HasValue)
            {
                query = query.Where(p => p.PredictedPrice >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.PredictedPrice <= maxPrice.Value);
            }
            if (startDate.HasValue)
                query = query.Where(p => p.CreatedAt >= startDate.Value);
            if (endDate.HasValue)
                query = query.Where(p => p.CreatedAt <= endDate.Value.AddDays(1)); // Thêm 1 ngày để bao gồm cả ngày kết thúc
            query = sortOrder switch
            {
                "price_asc" => query.OrderBy(p => p.PredictedPrice),
                "price_desc" => query.OrderByDescending(p => p.PredictedPrice),
                "date_asc" => query.OrderBy(p => p.CreatedAt),      // Thêm cái này
                "date_desc" => query.OrderByDescending(p => p.CreatedAt), // Thêm cái này
                _ => query.OrderBy(p => p.PredictedPrice) //sortare default 
            };

            ViewBag.CurrentPaymentType = paymentType;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;
            ViewBag.CurrentSortOrder = sortOrder;

            var result = await query.ToListAsync();
            return View(result);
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













