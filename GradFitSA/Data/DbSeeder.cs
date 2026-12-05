
using GradFitSA.Models;

namespace GradFitSA.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        // Avoid inserting duplicates every time the app starts.
        if (context.Opportunities.Any())
        {
            return;
        }

        var opportunities = new List<Opportunity>
        {
            new Opportunity
            {
                Title = "Graduate Software Developer",
                CompanyName = "TechNova Solutions",
                RequiredQualification = "BSc Information Technology",
                RequiredSpecialisation = "Software Engineering",
                MinimumExperienceYears = 0,
                Description = "Entry-level opportunity for graduates interested in C# and .NET development."
            },

            new Opportunity
            {
                Title = "Junior .NET Developer",
                CompanyName = "CodeBridge Technologies",
                RequiredQualification = "BSc Computer Science",
                RequiredSpecialisation = "Software Development",
                MinimumExperienceYears = 1,
                Description = "Junior development role involving C#, ASP.NET Core and SQL."
            },

            new Opportunity
            {
                Title = "IT Graduate Intern",
                CompanyName = "DigitalPath Africa",
                RequiredQualification = "Diploma or Degree in Information Technology",
                RequiredSpecialisation = "Information Technology",
                MinimumExperienceYears = 0,
                Description = "Graduate internship providing practical experience in software and IT support."
            }
        };

        context.Opportunities.AddRange(opportunities);
        context.SaveChanges();
    }
}
