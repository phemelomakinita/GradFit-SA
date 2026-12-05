
using GradFitSA.Models;

namespace GradFitSA.ViewModels;

public class OpportunityListViewModel
{
    public GraduateDetails Graduate { get; set; } = new();

    public List<Opportunity> Opportunities { get; set; } = new();

    public bool QualificationMatches(Opportunity opportunity)
    {
        return Normalize(Graduate.Qualification) ==
               Normalize(opportunity.RequiredQualification);
    }

    public bool SpecialisationMatches(Opportunity opportunity)
    {
        return Normalize(Graduate.Specialisation) ==
               Normalize(opportunity.RequiredSpecialisation);
    }

    public bool ExperienceMatches(Opportunity opportunity)
    {
        return Graduate.ExperienceYears.GetValueOrDefault() >=
               opportunity.MinimumExperienceYears;
    }

    public bool IsEligible(Opportunity opportunity)
    {
        return QualificationMatches(opportunity) &&
               SpecialisationMatches(opportunity) &&
               ExperienceMatches(opportunity);
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToLowerInvariant();
    }
}
