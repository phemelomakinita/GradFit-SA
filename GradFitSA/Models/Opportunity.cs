
using System.ComponentModel.DataAnnotations;

namespace GradFitSA.Models;

public class Opportunity
{
    public int OpportunityId { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string RequiredQualification { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string RequiredSpecialisation { get; set; } = string.Empty;

    [Range(0, 50)]
    public int MinimumExperienceYears { get; set; }

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;
}
