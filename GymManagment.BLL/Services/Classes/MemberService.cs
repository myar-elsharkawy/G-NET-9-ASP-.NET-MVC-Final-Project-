using AutoMapper;
using Azure.Identity;
using GymManagment.BLL.Common;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Member;
using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Classes;
using GymManagment.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        //// DB Connection
        //private readonly IGenericRepository<Member> _memberRepo;
        //private readonly IGenericRepository<Membership> _membershipRepo;
        //private readonly IGenericRepository<Plan> _planRepo;
        //private readonly IGenericRepository<HealthRecord> _healthRecordRepo;
        //private readonly IGenericRepository<Booking> _bookingRepo;

        //public MemberService(IGenericRepository<Member> memberRepo , IGenericRepository<Membership> membershipRepo , IGenericRepository<Plan> planRepo , IGenericRepository<HealthRecord> healthRecordRepo , IGenericRepository<Booking> bookingRepo)
        //{
        //    _memberRepo = memberRepo;
        //    _membershipRepo = membershipRepo;
        //    _planRepo = planRepo;
        //    _healthRecordRepo = healthRecordRepo;
        //    _bookingRepo = bookingRepo;
        //}
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork , IMapper mapper , IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        
        
        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            // Email exist or not
            var EmailExist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email);
            // phone exist or not
            var PhoneExist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone);

            if (EmailExist) return Result.Validation("Email already exists");
            if (PhoneExist) return Result.Validation("Phone already exists");

            //Upload Photo
           // var storedPhotoName = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName , "MembersPhoto");
          //  if (string.IsNullOrWhiteSpace(storedPhotoName)) return Result.NotFound("No Photo");

            // Add member
                // CreateMemberVm -> Member
                var member = _mapper.Map<Member>(model);
           // member.Phone = storedPhotoName;

            _unitOfWork.GetRepository<Member>().AddAsync(member);
            var result = await _unitOfWork.SaveChangesAsync();
            if( result > 0){
                return Result.Ok();
            }
            else
            {
                //_attachmentService.Delete(storedPhotoName, "MembersPhoto");
                return Result.Fail("can't create member");
            }
        }
        
        public async Task<Result> DeleteMemberAsync(int memberId, CancellationToken ct)
        {
            // If memeber has active booking
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return Result.NotFound("This Member is not Found !");

            var hasActiveBooking = await _unitOfWork.GetRepository<Booking>().AnyAsync(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now); // exception 
            if (hasActiveBooking) return Result.Validation("Can't Delete the Member");

            _unitOfWork.GetRepository<Member>().DeleteAsync(member);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0 ? Result.Ok() : Result.Fail("Failed to Delete Member");
        }

        public async Task<Result<IEnumerable<MemberViewModel>>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct : ct);
            if (!members.Any()) return Result<IEnumerable<MemberViewModel>>.NotFound("There is no Members !");

            // Member -> view model
            //List<MemberViewModel> memberVM = new List<MemberViewModel>();

            //foreach (var member in members)
            //{
            //    var memberViewModel = new MemberViewModel
            //    {
            //        Id = member.Id,
            //        Name = member.Name,
            //        Email = member.Email,
            //        Phone = member.Phone,
            //        Photo = member.Photo,
            //        Gender = member.Gender.ToString()
            //    };
            //    memberVM.Add(memberViewModel);
            //}
            var mapped = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return Result<IEnumerable<MemberViewModel>>.Ok(mapped);
        }

        public async Task<Result<MemberViewModel?>> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default)
        {
            // Get member by id
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return Result<MemberViewModel?>.NotFound("Member Not Found");

            // Table -> Member
            // Return -> MemberViewModel
            var model = _mapper.Map<Member , MemberViewModel>(member);
            //    new MemberViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Photo = member.Photo,
            //    Gender = member.Gender.ToString(),
            //    DateOfBirth = member.DateOfBirth.ToShortDateString(),
            //    Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}"
            //};
            // check if member has plan or not
            var activeMembership = await _unitOfWork.GetRepository<Membership>().FirstOrDefaultAsync(x => x.MemberId == memberId && x.EndDate > DateTime.Now);

            if (activeMembership != null)
            {
                var activePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(activeMembership.PlanId, ct);
                model.PlanName = activePlan.Name;
                model.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                model.MembershipEndDate = activeMembership.EndDate.ToShortDateString();
            }

            return Result<MemberViewModel?>.Ok(model);
        }

        public async Task<Result<HealthRecordViewModel>> GetMemberHealthRecord(int memberId, CancellationToken ct = default)
        {
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x => x.MemberId == memberId , ct : ct);

            if (record == null) return Result<HealthRecordViewModel>.NotFound("No Health Record Found");

            else
            {
                // from HealthRecord to HealthRecordVM
                var mapped = _mapper.Map<HealthRecordViewModel>(record);
                return Result<HealthRecordViewModel>.Ok(mapped);
                //    new HealthRecordViewModel()
                //{
                //    Weight = record.Weight,
                //    Height = record.Height,
                //    BloodType = record.BloodType,
                //    Note = record.Note
                //};
            }
        }

        public async Task<Result<MemberToUpdateViewModel>> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return Result<MemberToUpdateViewModel>.NotFound("The Member Is Not Found");

            var mapped = _mapper.Map<MemberToUpdateViewModel>(member);
            return Result<MemberToUpdateViewModel>.Ok(mapped);
        //        new MemberToUpdateViewModel()
        //    {
        //        Name = member.Name,
        //        Email = member.Email,
        //        Phone = member.Phone,
        //        City = member.Address.City,
        //        Street = member.Address.Street,
        //        BuildingNumber = member.Address.BuildingNumber,
        //        Photo = member.Photo
        //    };
        }

        public async Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);

            // Check if other user has the same email or phone
            var EmailExist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email && x.Id != id);

            var PhoneExist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone && x.Id != id);

            if (EmailExist) return Result.Validation("Email Already Exist");
            if (PhoneExist) return Result.Validation("Phone Already Exist");

            // ViewModel -> Member
            //member.Phone = model.Phone;
            //member.Email = model.Email;
            //member.Address.City = model.City;
            //member.Address.Street = model.Street;
            //member.Address.BuildingNumber = model.BuildingNumber;
           // member.UpdatedAt = DateTime.Now; // log the time where it has been updated

            _mapper.Map<Member>(model);
            _unitOfWork.GetRepository<Member>().UpdateAsync(member);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0 ? Result.Ok() : Result.Fail("Canit Update the Member");
        }
    }
}
