using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Common;

namespace Shared.Infrastructure.SurveyInfra.Models;

public class Answer : BaseEntity<int>
{
    public int ResponseId { get; set; }
    public int QuestionId { get; set; }
    public string? TextValue { get; set; }
    public int? NumericValue { get; set; }
    public string? SelectedOption { get; set; }
    public string? SelectedOptions { get; set; } // JSON array for multi-select
    public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public Response? Response { get; set; }
    public Question? Question { get; set; }
}

public class AnswerConfiguration : BaseEntityConfiguration<Answer, int>
{
    public override void Configure(EntityTypeBuilder<Answer> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.ResponseId)
            .IsRequired();

        builder.Property(x => x.QuestionId)
            .IsRequired();

        builder.Property(x => x.TextValue)
            .HasMaxLength(4000)
            .IsRequired(false);

        builder.Property(x => x.NumericValue)
            .IsRequired(false);

        builder.Property(x => x.SelectedOption)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.SelectedOptions)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(x => x.AnsweredAt)
            .IsRequired();
    }
}