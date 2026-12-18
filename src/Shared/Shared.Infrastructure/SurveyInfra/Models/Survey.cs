using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Contracts.Survey.Enums;
using SharedKernel.Common;

namespace Shared.Infrastructure.SurveyInfra.Models;

public class Survey : BaseEntity<int>
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedByUserId { get; set; }
    public SurveyStatus Status { get; set; } = SurveyStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public bool AllowAnonymousResponses { get; set; } = true;
    public int? MaxResponses { get; set; }
    public string? ThemeColor { get; set; } = "#007bff";
    public bool ShowProgressBar { get; set; } = true;
    public bool RandomizeQuestions { get; set; } = false;

    // Navigation
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<Response> Responses { get; set; } = new List<Response>();
}

public class SurveyConfiguration : BaseEntityConfiguration<Survey, int>
{
    public override void Configure(EntityTypeBuilder<Survey> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsRequired(false);

        builder.Property(x => x.CreatedByUserId)
            .IsRequired();

        builder.Property(x => x.PublishedAt)
            .IsRequired(false);

        builder.Property(x => x.ClosedAt)
            .IsRequired(false);

        builder.Property(x => x.MaxResponses)
            .IsRequired(false);

        builder.Property(x => x.ThemeColor)
            .HasMaxLength(7);


        // Relationships
        builder.HasMany(x => x.Questions)
            .WithOne(x => x.Survey)
            .HasForeignKey(x => x.SurveyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Responses)
            .WithOne(x => x.Survey)
            .HasForeignKey(x => x.SurveyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}