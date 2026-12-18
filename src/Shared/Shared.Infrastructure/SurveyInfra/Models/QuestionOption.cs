using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Common;

namespace Shared.Infrastructure.SurveyInfra.Models;

public class QuestionOption : BaseEntity<int>
{
    public int QuestionId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int Order { get; set; }

    // Navigation
    public Question? Question { get; set; }
}

public class QuestionOptionConfiguration : BaseEntityConfiguration<QuestionOption, int>
{
    public override void Configure(EntityTypeBuilder<QuestionOption> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.QuestionId)
            .IsRequired();

        builder.Property(x => x.Text)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Value)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Order)
            .IsRequired();
    }
}