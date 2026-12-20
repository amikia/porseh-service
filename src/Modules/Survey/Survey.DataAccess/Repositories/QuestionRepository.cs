using Shared.Infrastructure.Survey.Context;
using Shared.Infrastructure.Survey.Models;
using SharedKernel.GenericRepositories;

namespace Survey.DataAccess.Repositories;

public interface IQuestionRepository : IRepository<QuestionOption, int>
{
}

public class QuestionRepository : Repository<QuestionOption, SurveyDbContext, int>, IQuestionOptionRepository
{
    public QuestionRepository(SurveyDbContext context) : base(context)
    {
    }
}