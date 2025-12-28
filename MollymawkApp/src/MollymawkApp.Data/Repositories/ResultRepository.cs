using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MollymawkApp.Core.Entities;
using MollymawkApp.Core.Interfaces;

namespace MollymawkApp.Data.Repositories
{
    public class ResultRepository : IResultRepository
    {
        private readonly MollymawkDbContext _context;

        public ResultRepository(MollymawkDbContext context)
        {
            _context = context;
        }

        public async Task AddResultAsync(ModuleResult result)
        {
            _context.ModuleResults.Add(result);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ModuleResult>> GetResultsAsync()
        {
            return await _context.ModuleResults.OrderByDescending(x => x.CompletedAt).ToListAsync();
        }

        public async Task<List<ModuleResult>> GetLatestSessionResultsAsync(int count = 3)
        {
            return await _context.ModuleResults
                .OrderByDescending(r => r.CompletedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
