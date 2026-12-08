using AutoMapper;
using GymManagmentSystem.Entities;
using MVC03.Repositories.Interfaces;
using MVC04.Repositories.Interfaces;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.MemberShip;

namespace MVC04.Services.Classes
{
    public class MemberShipService:IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MemberShipService(IMemberShipRepository memberShipRepository,IMapper mapper,IPlanRepository planRepository,IMemberRepository memberRepository)
        {

            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<bool> CancelMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membeship = await _memberShipRepository.FirstOrDefaultAsync(p => p.MemberId == memberId &&p.EndDate>now,Tracking:true,ct:ct);
            if (membeship is null) return false;
            int affected;
            if (membeship.StartDate > now)
            {
                affected = await _memberShipRepository.DeleteAsync(membeship, ct) ;
            }
            else 
            {
                membeship.EndDate = now;
                membeship.UpdatedAt = now;
                affected = await _memberRepository.UpdateAsync(ct);

            }
            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
            var plan = await _planRepository.GetPlanById(model.PlanId, ct);
                
            if(plan is null || !plan.IsActive) return false;

            var now= DateTime.Now;
            var StartDate = model.StartDate ?? now;
            if (StartDate.Date < now.Date) 
            return false;
            var LatestEndDate = await _memberShipRepository.GetLatestEndDateAsync(model.MemberId, now, ct);
            if (LatestEndDate.HasValue && StartDate < LatestEndDate.Value)
                StartDate = LatestEndDate.Value;
            var entity = new MemberShip
            {
                MemberId=model.MemberId,
                PlanId=model.PlanId,
                CreatedAt=now,
                StartDate=StartDate,
                EndDate=StartDate.AddDays(plan.DurationDays)
            };
            return await _memberShipRepository.AddAsync(entity, ct) > 0;

        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct)
        {
            var memberships = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
