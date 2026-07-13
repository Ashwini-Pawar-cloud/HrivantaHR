using Dapper;
using Hrivanta_HR.Services.Common;
using HrivantaHR.Models.Department;

namespace HrivantaHR.Services.Department
{
    public class DepartmentService
    {
        private readonly DatabaseService _databaseService;

        public DepartmentService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<DepartmentModel> GetAllDepartments()
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                                DepartmentId,
                                DepartmentCode,
                                DepartmentName,
                                Description,
                                IsActive
                           FROM Department
                           ORDER BY DepartmentName;";

            return connection.Query<DepartmentModel>(sql).ToList();
        }

        public DepartmentModel? GetDepartmentById(int id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                                DepartmentId,
                                DepartmentCode,
                                DepartmentName,
                                Description,
                                IsActive
                           FROM Department
                           WHERE DepartmentId=@Id;";

            return connection.QueryFirstOrDefault<DepartmentModel>(
                sql,
                new { Id = id });
        }

        public int AddDepartment(DepartmentModel model)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"INSERT INTO Department
                           (
                                DepartmentCode,
                                DepartmentName,
                                Description,
                                IsActive
                           )
                           VALUES
                           (
                                @DepartmentCode,
                                @DepartmentName,
                                @Description,
                                @IsActive
                           );";

            return connection.Execute(sql, model);
        }

        public void UpdateDepartment(DepartmentModel model)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"UPDATE Department
                           SET
                                DepartmentCode=@DepartmentCode,
                                DepartmentName=@DepartmentName,
                                Description=@Description,
                                IsActive=@IsActive
                           WHERE DepartmentId=@DepartmentId;";

            connection.Execute(sql, model);
        }

        public void DeleteDepartment(int id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"DELETE FROM Department
                           WHERE DepartmentId=@Id;";

            connection.Execute(sql, new { Id = id });
        }
    }
}