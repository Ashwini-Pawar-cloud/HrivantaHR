using System;

namespace HrivantaHR.Models.Attendance
{
    public class AttendanceModel
    {
        public long Id { get; set; }

        public long EmployeeId { get; set; }

        public string EmployeeName { get; set; }

        public string EmployeeCode { get; set; }

        public DateTime AttendanceDate { get; set; }

        public TimeSpan? CheckIn { get; set; }

        public TimeSpan? CheckOut { get; set; }

        public decimal? WorkingHours { get; set; }

        public string Status { get; set; }

        public string Remarks { get; set; }

        public bool IsActive { get; set; }
    }
}