using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp_MVC01.Models;

namespace GymManagment.DAL.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        // JoinDate == CreatedAt of BaseEntitiy

        #region Realtionships
        public HealthRecord HealthRecord { get; set; } = default;

        public ICollection<Membership> MembershipPlans { get; set; }

        public ICollection<Booking> MemberSession { get; set; }
        #endregion
    }
}
