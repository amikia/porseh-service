using Shared.Infrastructure.Survey.Context;
using Shared.Infrastructure.Survey.Models;
using SharedKernel.GenericRepositories;

namespace Survey.DataAccess.Repositories;

public interface IResponseRepository : IRepository<Response, Guid>
{
}

public class ResponseRepository : Repository<Response, SurveyDbContext, Guid>, IResponseRepository
{
    public ResponseRepository(SurveyDbContext context) : base(context)
    {
    }
}