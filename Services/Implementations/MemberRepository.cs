using GymManagementSystem.Entities;
using GymManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Services.Implementations
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _context;
        public MemberRepository(GymDbContext context)
        {
            _context = context;
        }

        public  async Task<IEnumerable<Member>> GetAll(CancellationToken ct = default)
        {
            return await _context.Members.ToListAsync(ct);
        }
    }
}
