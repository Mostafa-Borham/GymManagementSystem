using GymManagementSystem.Entities;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberRepository
    {
        public Task<IEnumerable<Member>> GetAll(CancellationToken ct = default);
    }
}
