using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using MVC03.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC03.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private GymDBContext _dbcontext;
        public PlanRepository(GymDBContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async  Task<IEnumerable<Plan>> GetAllAsync(Expression<Func<Plan, bool>> ?predicate=null, CancellationToken ct = default)
        {
            IQueryable<Plan> query = _dbcontext.Plans;
            if (predicate is not null) query = query.Where(predicate);
            return await query.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanById(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FirstOrDefaultAsync(c => c.Id == id,ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbcontext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }

        }

        
    }
}
