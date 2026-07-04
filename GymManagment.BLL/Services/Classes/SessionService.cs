using AutoMapper;
using GymManagment.BLL.Common;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Session;
using GymManagment.DAL.Models;
using GymManagment.DAL.Models.Enums;
using GymManagment.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    public class SessionService : ISessionService

    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public SessionService(IUnitOfWork unitOfWork, IMapper mapper  )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct)
        {
            // Validations
            if (model.EndDate <= model.StartDate) return Result.Validation("End Date must be greater than start date");
            if (model.StartDate <= DateTime.Now) return Result.Validation("Start Date must be in the future"); ;
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity must be in 1 and 25");

            // Get Trainer
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer == null) return Result.NotFound("Trainer Not Found");

            // Get Category
            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (category == null) return Result.NotFound("Category Not Found");

            // Check if Trainer Speciality == Category Speciality
            var isValid = Enum.TryParse<Specialty>(category.CategoryName ,true , out var CategorySpecialty);
            if (isValid == false || trainer.Specialty != CategorySpecialty) return Result.Validation("Trainer and Category must be the same");

            // CreateSession => Session
            var session =  _mapper.Map<Session>(model);

            _unitOfWork.GetRepository<Session>().AddAsync(session);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0 ?  Result.Ok() : Result.Fail("Failed to create session");
        }

        public async Task<Result<IEnumerable<SessionViewModel>>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            // Session + Trainer + Category => Join Option - Eager loading (Include)
            var sessions = await _unitOfWork.SessionRepository.GetSessionsWithTrainersAndCateogory(ct);
            if (sessions == null || !sessions.Any()) return Result<IEnumerable<SessionViewModel>>.NotFound("No sessions found");

            var mappedSession = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            //    = sessions.Select(s => new SessionViewModel()
            //{
            //    Id = s.Id,
            //    Capacity = s.Capacity,
            //    CategoryName = s.Category.CategoryName,
            //    TrainerName = s.Trainer.Name,
            //    StartDate = s.StartDate,
            //    EndDate = s.EndDate,
            //    Description = s.Description
            //}
            

            // Booking Slots
            foreach (var session in mappedSession)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.CountOfBookedSlots(session.Id, ct);
            }
            return Result<IEnumerable<SessionViewModel>>.Ok(mappedSession);
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoryFromDropDown(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct:ct);
            var mapped = _mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
            return mapped;
        }

        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            // Get Session
            var session = await _unitOfWork.SessionRepository.GetSessionByIdWithTrainerandCategory(sessionId, ct);
            if (session == null) return Result<SessionViewModel>.NotFound("Session is Not Found");
            else
            {
                // Session => SessionViewModel
                var mappedSession = _mapper.Map<Session, SessionViewModel>(session);
                // Avaliable Slots
                mappedSession.AvailableSlots = mappedSession.Capacity - await _unitOfWork.SessionRepository.CountOfBookedSlots(sessionId, ct);
                return Result<SessionViewModel>.Ok(mappedSession);
            }
        }

        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null) return Result<UpdateSessionViewModel>.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now) return Result<UpdateSessionViewModel>.Fail("Can't Update Ongoing session");

            // Can't update session has already booked
            var bookingCount = await _unitOfWork.SessionRepository.CountOfBookedSlots(sessionId, ct);
            if (bookingCount > 0) return Result<UpdateSessionViewModel>.Fail("Can't Update Session already Booked");

            var mappedSession = _mapper.Map<Session, UpdateSessionViewModel>(session);
            return Result<UpdateSessionViewModel>.Ok(mappedSession);
        }

        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(id, ct);
            if (session == null) return Result.NotFound("No Sessions Found");

            if (session.StartDate < DateTime.Now) return Result.Fail("Can't Update Method Already Started");

            if (model.EndDate <= model.StartDate) return Result.Validation("End Date Must be Aft Start Date");

            var bookedCount = await _unitOfWork.SessionRepository.CountOfBookedSlots(id);
            if (bookedCount > 0) return Result.Fail("Can't Update Session Booked With Members");

            if (model.StartDate <= DateTime.Now) return Result.Validation("Start Date Must Be in the Future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer == null) return Result.NotFound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);
            var IsValid = Enum.TryParse<Specialty>(category?.CategoryName,true,out var CategorySpecialty);

            if (!IsValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Trainer and Category Not Match");

            // To Session
            //_mapper.Map<UpdateSessionViewModel, Session>(model);
            _mapper.Map(model, session); // Deal with it in reverse map
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepository.UpdateAsync(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Update Session");


        }
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerFromDropDown(CancellationToken ct = default)
        {
            var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();
            var mapped = _mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
            return mapped;
        }

        public async Task<Result> DeleteSessionAsync(int sessionId, CancellationToken ct)
        {
            // Do the Trainer Have sessions
            var session = await _unitOfWork.GetRepository<Session>().GetByIdAsync(sessionId, ct);
            if (session == null) return Result.NotFound("Session is not Found");
            //??
            var hasActiveBooking = await _unitOfWork.GetRepository<Session>().AnyAsync(s => s.Id == sessionId && s.SessionMember.Any());  
            if (hasActiveBooking) return Result.Validation("Can't Delete Session");

            _unitOfWork.GetRepository<Session>().DeleteAsync(session);
            var result = await _unitOfWork.SaveChangesAsync();
            return result > 0 ? Result.Ok() : Result.Fail("Can't Delete session");
        }
    }
}
