using System.Collections.Generic;
using System.Threading.Tasks;
using MollymawkApp.Core.Entities;

namespace MollymawkApp.Core.Interfaces
{
    public interface IResultRepository
    {
        Task AddResultAsync(ModuleResult result);
        Task<List<ModuleResult>> GetResultsAsync();
        Task<List<ModuleResult>> GetLatestSessionResultsAsync(int count = 3);
    }
}
