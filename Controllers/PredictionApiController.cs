using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Uyen_LeThiPhuong_Lab4.Data; // Đảm bảo đúng tên project của bạn
using Uyen_LeThiPhuong_Lab4.Models;

namespace Uyen_LeThiPhuong_Lab4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredictionApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PredictionApiController(AppDbContext context)
        {
            _context = context;
        }

        // Phương thức GET: Hiển thị tất cả dự đoán (Exercitiul 1)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PredictionHistory>>> GetPredictions()
        {
            return await _context.PredictionHistories.ToListAsync();
        }

        // Phương thức DELETE: Xóa theo ID (Exercitiul 1)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePrediction(int id)
        {
            var prediction = await _context.PredictionHistories.FindAsync(id);
            if (prediction == null) return NotFound();

            _context.PredictionHistories.Remove(prediction);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}