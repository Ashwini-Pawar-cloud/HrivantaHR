namespace HrivantaHR.Models.Employee
{
    public class EmployeeModel
    {
        public long Id { get; set; }

        public string EmployeeCode { get; set; } = "";

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Mobile { get; set; } = "";

        public string Department { get; set; } = "";

        public string Designation { get; set; } = "";

        public DateTime JoiningDate { get; set; }

        public bool IsActive { get; set; }
    }
}