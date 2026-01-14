using Microsoft.AspNetCore.Http; // Để sửa lỗi IFormFile
using System.Collections.Generic; // Để sửa lỗi List<>
using Uyen_LeThiPhuong_Lab4;
using static Uyen_LeThiPhuong_Lab4.PricePredictionModel; // Thêm dòng này nếu ModelOutput nằm ở namespace ngoài (thường là tên project)

namespace Uyen_LeThiPhuong_Lab4.Models
{
    public class BatchPredictionViewModel
    {
        // File CSV người dùng tải lên
        public IFormFile? File { get; set; }

        // Danh sách kết quả dự đoán (ModelOutput là class đã có từ các bài trước)
        public List<ModelOutput>? Predictions { get; set; }

        // Thông báo lỗi nếu có
        public string? ErrorMessage { get; set; }
    }
}
