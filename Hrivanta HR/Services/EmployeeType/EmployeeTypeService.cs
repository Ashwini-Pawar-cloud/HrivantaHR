using Dapper;
using Hrivanta_HR.Services.Common;
using HrivantaHR.Models.EmployeeType;

namespace HrivantaHR.Services.EmployeeType
{
    public class EmployeeTypeService
    {
        private readonly DatabaseService _databaseService;

        public EmployeeTypeService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<EmployeeTypeModel> GetAllEmployeeTypes()
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                            EmployeeTypeId,
                            EmployeeTypeCode,
                            EmployeeTypeName,
                            Description,
                            IsActive
                           FROM employeetype
                           ORDER BY EmployeeTypeName;";

            return connection.Query<EmployeeTypeModel>(sql).ToList();
        }

        public EmployeeTypeModel? GetEmployeeTypeById(int id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                            EmployeeTypeId,
                            EmployeeTypeCode,
                            EmployeeTypeName,
                            Description,
                            IsActive
                           FROM employeetype
                           WHERE EmployeeTypeId=@Id;";

            return connection.QueryFirstOrDefault<EmployeeTypeModel>(
                sql,
                new { Id = id });
        }

        public int AddEmployeeType(EmployeeTypeModel model)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"INSERT INTO employeetype
                           (
                               EmployeeTypeCode,
                               EmployeeTypeName,
                               Description,
                               IsActive
                           )
                           VALUES
                           (
                               @EmployeeTypeCode,
                               @EmployeeTypeName,
                               @Description,
                               @IsActive
                           );";

            return connection.Execute(sql, model);
        }

        public void UpdateEmployeeType(EmployeeTypeModel model)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"UPDATE employeetype
                           SET
                                EmployeeTypeCode=@EmployeeTypeCode,
                                EmployeeTypeName=@EmployeeTypeName,
                                Description=@Description,
                                IsActive=@IsActive
                           WHERE EmployeeTypeId=@EmployeeTypeId;";

            connection.Execute(sql, model);
        }

        public void DeleteEmployeeType(int id)
        {
            using var connection = _databaseService.CreateConnection();

            connection.Execute(
                "DELETE FROM employeetype WHERE EmployeeTypeId=@Id",
                new { Id = id });
        }
    }
}