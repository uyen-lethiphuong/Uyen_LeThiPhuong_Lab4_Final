using System.ComponentModel.DataAnnotations;

namespace Uyen_LeThiPhuong_Lab4.Models
{
    public class PredictionHistory
    {
        [Key]
        public int Id { get; set; }
        public float PassengerCount { get; set; }
        public float TripTimeInSecs { get; set; }
        public float TripDistance { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public float PredictedPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

