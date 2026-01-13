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

        [HttpGet]
        public async Task<IActionResult> Dashboard(DateTime? fromDate, DateTime? toDate)
        {
            // 2. Tạo query khởi đầu (chưa chạy lệnh SQL ngay)
            var query = _context.PredictionHistories.AsQueryable();
            // 3. Áp dụng bộ lọc NẾU người dùng có chọn ngày
            if (fromDate.HasValue)
            {
                // Tạo biến startDate bên ngoài để EF Core dễ hiểu
                var startDate = fromDate.Value.Date;
                query = query.Where(p => p.CreatedAt >= startDate);
            }

            if (toDate.HasValue)
            {
                // Để lấy được dữ liệu của cả ngày "Đến ngày", ta lấy < ngày hôm sau
                // Ví dụ: chọn đến ngày 10/01, ta lấy < ngày 11/01 lúc 00:00:00
                var endDate = toDate.Value.Date.AddDays(1);
                query = query.Where(p => p.CreatedAt < endDate);
            }

            // 1. Tính tổng số dự đoán
            var totalPredictions = await query.CountAsync();

            // 2. Tính giá trung bình và số lượng theo loại thanh toán (CASH, CARD...)
            var paymentTypeStats = await query
              .GroupBy(p => p.PaymentType)
                .Select(g => new PaymentTypeStat
                {
                    PaymentType = g.Key,
                    AveragePrice = g.Average(x => x.PredictedPrice),
                    Count = g.Count()
                })
                .ToListAsync();

            // 3. Chuẩn bị dữ liệu cho biểu đồ (Phân bố giá)
            // Lấy tất cả giá dự đoán ra để xử lý
            var allPredictions = await query
                 .Select(p => p.PredictedPrice)
                .ToListAsync();

            // Tạo các nhóm (buckets) thủ công như đề bài
            var buckets = new List<PriceBucketStat>
        {
            new PriceBucketStat { Label = "0 - 10" },
            new PriceBucketStat { Label = "10 - 20" },
            new PriceBucketStat { Label = "20 - 30" },
            new PriceBucketStat { Label = "30 - 50" },
            new PriceBucketStat { Label = "> 50" }
        };

            // Duyệt qua từng giá và xếp vào nhóm tương ứng
            foreach (var price in allPredictions)
            {
                if (price < 10) buckets[0].Count++;
                else if (price < 20) buckets[1].Count++;
                else if (price < 30) buckets[2].Count++;
                else if (price < 50) buckets[3].Count++;
                else buckets[4].Count++;
            }

            // 4. Đưa dữ liệu vào ViewModel
            var vm = new DashboardViewModel
            {
                TotalPredictions = totalPredictions,
                PaymentTypeStats = paymentTypeStats,
                PriceBuckets = buckets
            };

            return View(vm);
        }
    }
}














