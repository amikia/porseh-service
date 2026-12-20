using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedKernel.Common;

namespace Shared.Infrastructure.Survey.Models;

public class Response : BaseEntity<Guid>
{
    public Guid SurveyFormId { get; set; }
    public Guid? RespondentUserId { get; set; }
    public string? RespondentEmail { get; set; }
    public string? RespondentName { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public string? IPAddress { get; set; }
    public string? UserAgent { get; set; }

    // Navigation
    public SurveyForm? SurveyForm { get; set; }
    public ICollection<Answer> Answers { get; set; } = new List<Answer>();
}

public class ResponseConfiguration : BaseEntityConfiguration<Response, Guid>
{
    public override void Configure(EntityTypeBuilder<Response> builder)
    {
        base.Configure(builder);

        builder.Property(x => x.SurveyFormId)
            .IsRequired();

        builder.Property(x => x.RespondentUserId)
            .IsRequired(false);

        builder.Property(x => x.RespondentEmail)
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(x => x.RespondentName)
            .HasMaxLength(255)
            .IsRequired(false);

        builder.Property(x => x.CompletedAt)
            .IsRequired();

        builder.Property(x => x.IPAddress)
            .HasMaxLength(45)
            .IsRequired(false);

        builder.Property(x => x.UserAgent)
            .HasMaxLength(500)
            .IsRequired(false);

        // Relationships
        builder.HasMany(x => x.Answers)
            .WithOne(x => x.Response)
            .HasForeignKey(x => x.ResponseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}