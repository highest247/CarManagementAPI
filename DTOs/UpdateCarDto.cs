using System.ComponentModel.DataAnnotations;

namespace CarManagementAPI.DTOs
{
    public class UpdateCarDto
    {

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@".*\S.*")]
        public string Make { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@".*\S.*")]
        public string Model { get; set; } = string.Empty;
        [Range(1886, 2100)]
        public int Year { get; set; }
        [Range(0, 1000000000)]
        public decimal Price { get; set; }
        [Range(0, 10000000)]
        public int Mileage { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        [RegularExpression(@".*\S.*")]
        public string Color { get; set; } = string.Empty;
    }
}
