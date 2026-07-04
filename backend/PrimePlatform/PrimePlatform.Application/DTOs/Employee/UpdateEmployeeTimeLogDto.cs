using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimePlatform.Application.DTOs.Employee
{
    public class UpdateEmployeeTimeLogDto
    {
        public DateTime WorkDate { get; set; }

        public decimal HoursWorked { get; set; }

        public string WorkDescription { get; set; } = string.Empty;
    }
}
