using System.ComponentModel.DataAnnotations;

namespace NationalParkTours.API.DataAccess.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        public int TourId { get; set; }

        [Required]
        [StringLength(200)]
        public string CustomerFullName { get; set; }

        [Required]
        [StringLength(15)]
        public string CustomerPhone { get; set; }

        public Tour Tour { get; set; }
    }
}
