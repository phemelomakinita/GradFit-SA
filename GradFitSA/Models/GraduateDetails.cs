using System.ComponentModel.DataAnnotations;

namespace GradFitSA.Models
{
    public class GraduateDetails
    {
        [Required(ErrorMessage = "Qualification is required.")]
        [StringLength(100)]
        public string Qualification { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialisation is required.")]
        [StringLength(100)]
        public string Specialisation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Experience is required.")]
        [Range(0, 50, ErrorMessage = "Experience must be between 0 and 50 years.")]
        public int? ExperienceYears { get; set; }
    }
}
