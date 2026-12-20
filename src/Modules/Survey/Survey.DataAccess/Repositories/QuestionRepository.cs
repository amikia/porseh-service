using Shared.Infrastructure.Survey.Context;
using Shared.Infrastructure.Survey.Models;
using SharedKernel.GenericRepositories;

namespace Survey.DataAccess.Repositories;

public interface IQuestionRepository : IRepository<Question, int>
{
}

public class QuestionRepository : Repository<Question, SurveyDbContext, int>, IQuestionRepository
{
    public QuestionRepository(SurveyDbContext context) : base(context)
    {
    }
}