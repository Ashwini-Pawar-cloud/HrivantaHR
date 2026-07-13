namespace HrivantaHR.Models.Designation
{
    public class DesignationModel
    {
        public int DesignationId { get; set; }

        public string DesignationCode { get; set; } = string.Empty;

        public string DesignationName { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}