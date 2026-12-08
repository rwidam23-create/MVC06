using GymManagmentSystem.Entities;
using System.Linq.Expressions;

namespace MVC03.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan,bool>>? predicate=null,CancellationToken ct=default);
        Task<Plan?> GetPlanById(int id,CancellationToken ct=default);
        Task<int> UpdateAsync(CancellationToken ct=default);
    }
}
