using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.SurveyInfra.Models;

namespace Shared.Infrastructure.SurveyInfra.Context;

public class SurveyDbContext(DbContextOptions<SurveyDbContext> options) : DbContext(options)
{
    public DbSet<Survey> Surveys { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionOption> QuestionOptions { get; set; }
    public DbSet<Response> Responses { get; set; }
    public DbSet<Answer> Answers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasDefaultSchema("SURVEY");

        builder.ApplyConfigurationsFromAssembly(typeof(SurveyDbContext).Assembly);
    }
}
