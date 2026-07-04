using PrimePlatform.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimePlatform.Domain.Entities
{
    public class Attendance : BaseEntity
    {
        public Guid EmployeeId { get; set; }

        public DateTime AttendanceDate { get; set; }

        public DateTime? ClockInTime { get; set; }

        public DateTime? ClockOutTime { get; set; }

        public decimal TotalHours { get; set; }

        public bool IsLate { get; set; }

        public Employee Employee { get; set; } = null!;
    }
}
