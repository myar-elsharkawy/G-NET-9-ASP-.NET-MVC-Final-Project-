using AutoMapper;
using GymManagment.BLL.Common;
using GymManagment.BLL.Services.Interfaces;
using GymManagment.BLL.ViewModels.Booking;
using GymManagment.BLL.ViewModels.Membership;
using GymManagment.BLL.ViewModels.Session;
using GymManagment.DAL.Models;
using GymManagment.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GymManagment.BLL.Services.Classes
{
    public class BookingService(IUnitOfWork _unitOfWork , IMapper mapper) : IBookingService
    {
        public async Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);
            if (session == null) return Result.NotFound("Session not found");

            // If Session is onGoing, then we cannot cancel the booking
            if(session.StartDate <= DateTime.Now) 
                return Result.Fail("Cannot cancel booking for an ongoing session");

            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.SessionId == sessionId && b.MemberId == memberId , tracking:true , ct:ct);

            if(booking == null) return Result.NotFound("Booking not found");

            _unitOfWork.BookingRepository.DeleteAsync(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to cancel booking");
        }

        public async Task<Result> CreateNewBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            // We need to have session and member
            var sesssion = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct);
            if(sesssion == null) 
                return Result.NotFound("Session not found");

            if(sesssion.StartDate <= DateTime.Now) 
                return Result.Fail("Cannot book for an ongoing session");

            // Member should have active membership
            var hasActiveMembership = await _unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now , ct);
            if (!hasActiveMembership) return Result.Fail("Member does not have an active membership");

            // Member can't be on 2 sessions
            var alreadyBooked = await _unitOfWork.BookingRepository.AnyAsync(b => b.MemberId == model.MemberId && b.SessionId == model.SessionId , ct);
            if(alreadyBooked) return Result.Fail("Member is already booked for this session");

            // fully booked
            var booked = await _unitOfWork.SessionRepository.CountOfBookedSlots(model.SessionId, ct);
            if(booked >= sesssion.Capacity) return Result.Fail("Session is fully booked");

            // if all is done
            _unitOfWork.BookingRepository.AddAsync(new Booking
            {
                MemberId = model.MemberId,
                SessionId = model.SessionId,
                IsAttended = false,
                CreatedAt = DateTime.Now
            });
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to create booking");

        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var bookings =await _unitOfWork.SessionRepository.GetSessionsWithTrainersAndCateogory(ct);
            if (!bookings.Any()) return null;

            var mappedSession = mapper.Map<IEnumerable<SessionViewModel>>(bookings);

            foreach(var item in mappedSession)
            {
                item.AvailableSlots = item.Capacity - await _unitOfWork.SessionRepository.CountOfBookedSlots(item.Id);
            }
            return mappedSession;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberFromDropDownAsync(int sessionId, CancellationToken ct = default)
        {
           // Get drop down list for members
           var bookings = await _unitOfWork.BookingRepository.GetAllAsync();
           var bookedMemberIds = bookings.Select(b => b.MemberId);
           var availableSlots = await _unitOfWork.GetRepository<Member>().GetAllAsync();

            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableSlots);
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOnGoingBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            // Create new session
            var bookings = await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);
            return bookings.Select(b => new MemberForSessionViewModel
            {
                MemberId = b.MemberId,
                SessionId = b.SessionId,
                MemberName = b.Member.Name,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm")                
            }).ToList();
        }

        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);
            return bookings.Select(b => new MemberForSessionViewModel
            {
                MemberId = b.MemberId,
                SessionId = b.SessionId,
                MemberName = b.Member.Name,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                IsAttended = b.IsAttended
            }).ToList();
        }

        public async Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
           // Is the member attended or not
           var booking = await  _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, tracking:true , ct:ct);

           if (booking == null) return Result.NotFound("Booking not found");

           booking.IsAttended = true;
           booking.UpdatedAt = DateTime.Now;
           _unitOfWork.BookingRepository.UpdateAsync(booking);
           var result = await _unitOfWork.SaveChangesAsync(ct);
           return result > 0 ? Result.Ok() : Result.Fail("Failed to mark attendance");
        }
    }
}
