using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Survey.Models;

namespace Shared.Infrastructure.Survey.Context;

public class SurveyDbContext(DbContextOptions<SurveyDbContext> options) : DbContext(options)
{
    public DbSet<SurveyForm> SurveyForms { get; set; }
    public DbSet<Question> Questions { get; set; }
    public DbSet<QuestionOption> QuestionOptions { get; set; }
    public DbSet<Response> Responses { get; set; }
    public DbSet<Answer> Answers { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("SURVEY");

        // Apply only Survey configurations
        builder.ApplyConfiguration(new SurveyFormConfiguration());
        builder.ApplyConfiguration(new QuestionConfiguration());
        builder.ApplyConfiguration(new QuestionOptionConfiguration());
        builder.ApplyConfiguration(new ResponseConfiguration());
        builder.ApplyConfiguration(new AnswerConfiguration());
    }
}
