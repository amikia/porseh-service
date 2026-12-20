using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shared.Infrastructure.Survey.Migrations;

/// <inheritdoc />
public partial class _20261220163416_survey : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "SURVEY");

        migrationBuilder.CreateTable(
            name: "SurveyForms",
            schema: "SURVEY",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                CreatedByUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Status = table.Column<int>(type: "int", nullable: false),
                PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                AllowAnonymousResponses = table.Column<bool>(type: "bit", nullable: false),
                MaxResponses = table.Column<int>(type: "int", nullable: true),
                ThemeColor = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                ShowProgressBar = table.Column<bool>(type: "bit", nullable: false),
                RandomizeQuestions = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                UpdatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SurveyForms", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Questions",
            schema: "SURVEY",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SurveyFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Type = table.Column<int>(type: "int", nullable: false),
                Order = table.Column<int>(type: "int", nullable: false),
                IsRequired = table.Column<bool>(type: "bit", nullable: false),
                Placeholder = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                HelpText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                MinValue = table.Column<int>(type: "int", nullable: true),
                MaxValue = table.Column<int>(type: "int", nullable: true),
                MinLabel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                MaxLabel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                UpdatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Questions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Questions_SurveyForms_SurveyFormId",
                    column: x => x.SurveyFormId,
                    principalSchema: "SURVEY",
                    principalTable: "SurveyForms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Responses",
            schema: "SURVEY",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SurveyFormId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                RespondentUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                RespondentEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                RespondentName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                IPAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true),
                UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                UpdatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Responses", x => x.Id);
                table.ForeignKey(
                    name: "FK_Responses_SurveyForms_SurveyFormId",
                    column: x => x.SurveyFormId,
                    principalSchema: "SURVEY",
                    principalTable: "SurveyForms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "QuestionOptions",
            schema: "SURVEY",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                QuestionId = table.Column<int>(type: "int", nullable: false),
                Text = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Value = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Order = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                UpdatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_QuestionOptions", x => x.Id);
                table.ForeignKey(
                    name: "FK_QuestionOptions_Questions_QuestionId",
                    column: x => x.QuestionId,
                    principalSchema: "SURVEY",
                    principalTable: "Questions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Answers",
            schema: "SURVEY",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ResponseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                QuestionId = table.Column<int>(type: "int", nullable: false),
                TextValue = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                NumericValue = table.Column<int>(type: "int", nullable: true),
                SelectedOption = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                SelectedOptions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                AnsweredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                UpdatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Answers", x => x.Id);
                table.ForeignKey(
                    name: "FK_Answers_Questions_QuestionId",
                    column: x => x.QuestionId,
                    principalSchema: "SURVEY",
                    principalTable: "Questions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Answers_Responses_ResponseId",
                    column: x => x.ResponseId,
                    principalSchema: "SURVEY",
                    principalTable: "Responses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Answers_QuestionId",
            schema: "SURVEY",
            table: "Answers",
            column: "QuestionId");

        migrationBuilder.CreateIndex(
            name: "IX_Answers_ResponseId",
            schema: "SURVEY",
            table: "Answers",
            column: "ResponseId");

        migrationBuilder.CreateIndex(
            name: "IX_QuestionOptions_QuestionId",
            schema: "SURVEY",
            table: "QuestionOptions",
            column: "QuestionId");

        migrationBuilder.CreateIndex(
            name: "IX_Questions_SurveyFormId",
            schema: "SURVEY",
            table: "Questions",
            column: "SurveyFormId");

        migrationBuilder.CreateIndex(
            name: "IX_Responses_SurveyFormId",
            schema: "SURVEY",
            table: "Responses",
            column: "SurveyFormId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Answers",
            schema: "SURVEY");

        migrationBuilder.DropTable(
            name: "QuestionOptions",
            schema: "SURVEY");

        migrationBuilder.DropTable(
            name: "Responses",
            schema: "SURVEY");

        migrationBuilder.DropTable(
            name: "Questions",
            schema: "SURVEY");

        migrationBuilder.DropTable(
            name: "SurveyForms",
            schema: "SURVEY");
    }
}
