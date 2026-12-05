using Microsoft.EntityFrameworkCore;
using GradFitSA.Models;

namespace GradFitSA.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {

    }

    public DbSet<Opportunity> Opportunities { get; set; }
}
