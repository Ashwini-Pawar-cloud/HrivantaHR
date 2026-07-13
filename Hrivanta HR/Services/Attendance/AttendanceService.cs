using Dapper;
using Hrivanta_HR.Services.Common;
using HrivantaHR.Models.Attendance;
using HrivantaHR.Models.Employee;

namespace HrivantaHR.Services.Attendance
{
    public class AttendanceService
    {
        private readonly DatabaseService _databaseService;

        public AttendanceService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<AttendanceModel> GetAllAttendance()
        {
            string sql = @"
                SELECT
                    a.*,
                    CONCAT(e.FirstName,' ',e.LastName) AS EmployeeName,
                    e.EmployeeCode
                FROM Attendance a
                INNER JOIN Employee e
                    ON a.EmployeeId = e.Id
                ORDER BY a.AttendanceDate DESC";

            using var connection = _databaseService.CreateConnection();
            return connection.Query<AttendanceModel>(sql).ToList();
        }

        public AttendanceModel GetAttendanceById(long id)
        {
            string sql = @"
                SELECT
                    a.*,
                    CONCAT(e.FirstName,' ',e.LastName) AS EmployeeName,
                    e.EmployeeCode
                FROM Attendance a
                INNER JOIN Employee e
                    ON a.EmployeeId = e.Id
                WHERE a.Id=@Id";

            using var connection = _databaseService.CreateConnection();
            return connection.QueryFirstOrDefault<AttendanceModel>(sql, new { Id = id });
        }

        public void AddAttendance(AttendanceModel model)
        {
            string sql = @"
                INSERT INTO Attendance
                (
                    EmployeeId,
                    AttendanceDate,
                    CheckIn,
                    CheckOut,
                    WorkingHours,
                    Status,
                    Remarks
                )
                VALUES
                (
                    @EmployeeId,
                    @AttendanceDate,
                    @CheckIn,
                    @CheckOut,
                    @WorkingHours,
                    @Status,
                    @Remarks
                )";

            using var connection = _databaseService.CreateConnection();
            connection.Execute(sql, model);
        }

        public void UpdateAttendance(AttendanceModel model)
        {
            string sql = @"
                UPDATE Attendance
                SET
                    EmployeeId=@EmployeeId,
                    AttendanceDate=@AttendanceDate,
                    CheckIn=@CheckIn,
                    CheckOut=@CheckOut,
                    WorkingHours=@WorkingHours,
                    Status=@Status,
                    Remarks=@Remarks,
                    UpdatedDate=NOW()
                WHERE Id=@Id";

            using var connection = _databaseService.CreateConnection();
            connection.Execute(sql, model);
        }

        public void DeleteAttendance(long id)
        {
            using var connection = _databaseService.CreateConnection();

            connection.Execute(
                "DELETE FROM Attendance WHERE Id=@Id",
                new { Id = id });
        }

        public List<EmployeeModel> GetEmployees()
        {
            string sql = @"
                SELECT
                    Id,
                    FirstName,
                    LastName,
                    EmployeeCode
                FROM Employee
                WHERE IsActive = 1
                ORDER BY FirstName";

            using var connection = _databaseService.CreateConnection();
            return connection.Query<EmployeeModel>(sql).ToList();
        }
    }
}