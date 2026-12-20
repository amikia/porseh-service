using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shared.Contracts.Survey.Enums;
using SharedKernel.Common;

namespace Shared.Infrastructure.Survey.Models;

public class Question : BaseEntity<int>
{
    public Guid SurveyFormId { get; set; }
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public int Order { get; set; }
    public bool IsRequired { get; set; } = true;
    public string? Placeholder { get; set; }
    public string? HelpText { get; set; }
    public int? MinValue { get; set; }
    public int? MaxValue { get; set; }
    public string? MinLabel { get; set; }
    public string? MaxLabel { get; set; }

    // Navigation
    public SurveyForm? SurveyForm { get; set; }
    public ICollection<QuestionOption> Options { get; set; } = new List<QuestionOption>();
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}

public class QuestionConfiguration : BaseEntityConfiguration<Question, int>
{
    public override void Configure(EntityTypeBuilder<Question> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.SurveyFormId)
            .IsRequired();

        builder.Property(x => x.Text)
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.Type)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.Order)
            .IsRequired();

        builder.Property(x => x.Placeholder)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.HelpText)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.MinValue)
            .IsRequired(false);

        builder.Property(x => x.MaxValue)
            .IsRequired(false);

        builder.Property(x => x.MinLabel)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.MaxLabel)
            .HasMaxLength(100)
            .IsRequired(false);


        // Relationships
        builder.HasMany(x => x.Options)
            .WithOne(x => x.Question)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Answers)
            .WithOne(x => x.Question)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}