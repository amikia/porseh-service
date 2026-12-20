using Shared.Infrastructure.Survey.Context;
using Shared.Infrastructure.Survey.Models;
using SharedKernel.GenericRepositories;

namespace Survey.DataAccess.Repositories;

public interface IQuestionOptionRepository : IRepository<QuestionOption, int>
{
}

public class QuestionOptionRepository : Repository<QuestionOption, SurveyDbContext, int>, IQuestionOptionRepository
{
    public QuestionOptionRepository(SurveyDbContext context) : base(context)
    {
    }
}