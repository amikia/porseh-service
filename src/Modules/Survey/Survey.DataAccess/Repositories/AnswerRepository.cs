using Shared.Infrastructure.Survey.Context;
using Shared.Infrastructure.Survey.Models;
using SharedKernel.GenericRepositories;

namespace Survey.DataAccess.Repositories;

public interface IAnswerRepository :IRepository<Answer, int>
{
}

public class AnswerRepository : Repository<Answer, SurveyDbContext, int>, IAnswerRepository
{
    public AnswerRepository(SurveyDbContext context) : base(context)
    {
    }
}