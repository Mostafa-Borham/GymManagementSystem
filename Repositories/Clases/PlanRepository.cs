using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata.Ecma335;

namespace GymManagementSystem.Repositories.Clases
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _context;

        public PlanRepository(GymDbContext dbContext)
        {
            _context = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct = default)
        {
            return await _context.Plans.ToListAsync(ct);
        }
    }
}
