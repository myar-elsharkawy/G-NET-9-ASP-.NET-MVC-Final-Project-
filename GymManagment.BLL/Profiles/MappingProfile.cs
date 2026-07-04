using AutoMapper;

using GymManagment.BLL.ViewModels.Member;
using GymManagment.BLL.ViewModels.Membership;
using GymManagment.BLL.ViewModels.Plan;
using GymManagment.BLL.ViewModels.Session;
using GymManagment.BLL.ViewModels.Trainer;
using GymManagment.DAL.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.BLL.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberProfiles();
            SessionProfiles();
            PlanProfiles();
            TrainerProfiles();
            MembershipProfiles();
        }
        private void MemberProfiles()
        {
        
           CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Address , opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}") )
                .ForMember(dest => dest.DateOfBirth , opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<HealthRecord, HealthRecordViewModel>();// ReverseMap();

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.City , opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street , opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.BuildingNumber , opt => opt.MapFrom(src => src.Address.BuildingNumber));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Photo , opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src,dest) => 
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                });

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address() { 
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }))
                .ForMember(dest => dest.HealthRecord , opt => opt.MapFrom(src => new HealthRecord()));
            CreateMap<Member, MemberViewModel>();
        }

        private void SessionProfiles()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Category, CategorySelectViewModel>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
            //CreateMap<UpdateSessionViewModel, Session>();
        }       

        private void PlanProfiles() { 
            CreateMap<Plan , PlanViewModel>();
            CreateMap<Plan, UpdatePlanViewModel>();
            CreateMap<UpdatePlanViewModel , Plan>();
        }

        private void TrainerProfiles() {
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    City = src.City,
                    Street = src.Street
                }));
            CreateMap<Trainer, TrainerViewModel>();
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"));
            CreateMap<Trainer,TrainerToUpdateViewModel>()
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber));
            CreateMap<TrainerToUpdateViewModel , Trainer>()
                .ForMember(dest => dest.Gender, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                });

        }

        private void MembershipProfiles()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dist => dist.StartDate, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<CreateMembershipViewModel, Membership>();
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
    }
}
