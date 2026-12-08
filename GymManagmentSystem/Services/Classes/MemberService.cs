using AutoMapper;
using AutoMapper.Execution;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using MVC03.Repositories.Interfaces;
using MVC04.Repositories.Interfaces;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.Members;
using MVC04.ViewModel.Plan;

namespace MVC04.Services.Classes
{
    public class MemberService : IMemberService

    {
        
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IAttachmentService _attachment;

        public MemberService(IMemberRepository memberRepository, IMapper mapper,IMemberShipRepository memberShipRepository,IAttachmentService attachment)
        {
            
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
            _attachment = attachment;
        }
        private const string photosFolder = "MembersPictures";
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);
            if (!isOldEnough) return false;
            if (await _memberRepository.AnyAsync(e => e.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(e => e.Phone == model.Phone, ct)) return false;
            if (model.PhotoFile is null || model.PhotoFile.Length == 0) return false;

            await using var photoStream = model.PhotoFile.OpenReadStream();
            var photo = await _attachment.UploadAsync(photoStream, model.PhotoFile.FileName, photosFolder, ct);
            if (string.IsNullOrEmpty(photo)) return false;

            var member = _mapper.Map<GymManagmentSystem.Entities.Member>(model);
            member.Photo = photo;
            var result = await _memberRepository.AddAsync(member, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var viewmodels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return viewmodels;
        }

        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int MemberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(MemberId, now, ct);
            if (member is null) return null;
            var viewmodel= _mapper.Map<MemberDetailsViewModel>(member);
            var membership=member.MemberShips.FirstOrDefault();
            if(membership is not null)
                viewmodel.MembershipStatus=membership.Status;
            return viewmodel;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == MemberId, Tracking: true, ct: ct);
            if (member is null)
            {
                return false;
            }

            var now = DateTime.Now;
            var hasActiveMembership = await _memberShipRepository.AnyAsync(m => m.MemberId == MemberId && m.EndDate > now, ct);
            if (hasActiveMembership)
            {
                return false;
            }

          var result= await _memberRepository.DeleteAsync(member, ct) > 0;
            if (result && member.Photo is not null)
            {
                _attachment.Delete(member.Photo, photosFolder);
            }
            return result;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member= await _memberRepository.FirstOrDefaultAsync(m => m.Id == id,Tracking:true, ct: ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(E => E.Email == model.Email, ct)) return false;
            if (await _memberRepository.AnyAsync(E => E.Phone == model.Phone, ct)) return false;
            _mapper.Map(model, member);
            return await _memberRepository.UpdateAsync(ct)>0;
           
        }
    }
}
