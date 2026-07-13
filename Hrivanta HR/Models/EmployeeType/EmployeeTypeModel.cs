namespace HrivantaHR.Models.EmployeeType
{
    public class EmployeeTypeModel
    {
        public int EmployeeTypeId { get; set; }

        public string EmployeeTypeCode { get; set; } = "";

        public string EmployeeTypeName { get; set; } = "";

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}