using Shared.Infrastructure.Survey.Context;
using Shared.Infrastructure.Survey.Models;
using SharedKernel.GenericRepositories;

namespace Survey.DataAccess.Repositories;

public interface ISurveyFormRepository : IRepository<SurveyForm, Guid>
{
}
public class SurveyFormRepository : Repository<SurveyForm, SurveyDbContext, Guid>, ISurveyFormRepository
{
    public SurveyFormRepository(SurveyDbContext context) : base(context)
    {
    }
}