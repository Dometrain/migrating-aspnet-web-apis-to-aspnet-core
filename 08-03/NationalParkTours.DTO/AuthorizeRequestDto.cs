using System.ComponentModel.DataAnnotations;

namespace NationalParkTours.DTO
{
    public class AuthorizeRequestDto
    {
        [Required]
        [MaxLength(32)]
        public string AppToken { get; set; }

        [Required]
        [MinLength(32), MaxLength(32)]
        public string AppSecret { get; set; }
    }
}