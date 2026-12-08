using AutoMapper;
using AutoMapper.Execution;
using MVC04.ViewModel.Members;
using GymManagmentSystem.Entities;
using MVC04.Services.Interfaces;
using MVC04.ViewModel.MemberShip;

namespace MVC04.Profiles

    

{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
        }
        private void MapMember()
        {
            CreateMap<GymManagmentSystem.Entities.Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<GymManagmentSystem.Entities.Member, MemberDetailsViewModel>()
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
    .ForMember(dest => dest.PlanName, opt => opt.MapFrom(s => s.MemberShips.Select(ms => ms.Plan.Name).FirstOrDefault()))
    .ForMember(dest => dest.MembershipStartDate,
        o => o.MapFrom(s => s.MemberShips.Any()
            ? s.MemberShips.First().StartDate.ToShortDateString() : null))
    .ForMember(dest => dest.MembershipEndDate,
        o => o.MapFrom(s => s.MemberShips.Any()
            ? s.MemberShips.First().EndDate.ToShortDateString() : null))
    .ForMember(dest => dest.MembershipStatus, o => o.Ignore());


            CreateMap<CreateMemberViewModel, GymManagmentSystem.Entities.Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber=src.BuildingNumber,
                    City=src.City,
                    Street=src.Street,
                }
                    ));
            CreateMap<GymManagmentSystem.Entities.Member, UpdateMemberViewModel>()
                 .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                 .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                 .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));

            CreateMap<UpdateMemberViewModel, GymManagmentSystem.Entities.Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
            .AfterMap((src, dest) =>
            {
                dest.Address.BuildingNumber = src.BuildingNumber;
                dest.Address.City = src.City;
                dest.Address.Street = src.Street;
                dest.UpdatedAt = DateTime.Now;
            }
            );
        }

        private void MapMemberShip()
        {
            CreateMap<MemberShip,MemberShipViewModel>()
             .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));
            CreateMap<GymManagmentSystem.Entities.Member, MemberSelectListViewModel>();
            CreateMap<GymManagmentSystem.Entities.Plan, PlanSelectListViewModel>();
        }
    }


    }

