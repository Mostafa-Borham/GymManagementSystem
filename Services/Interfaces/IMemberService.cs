using GymManagementSystem.Entities;
using GymManagementSystem.ViewModels.Member;

namespace GymManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
    }
}
