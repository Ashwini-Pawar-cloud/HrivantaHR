using Dapper;
using Hrivanta_HR.Services.Common;
using HrivantaHR.Models.Designation;

namespace HrivantaHR.Services.Designation
{
    public class DesignationService
    {
        private readonly DatabaseService _databaseService;

        public DesignationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<DesignationModel> GetAllDesignations()
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                            DesignationId,
                            DesignationCode,
                            DesignationName,
                            Description,
                            IsActive
                           FROM designation
                           ORDER BY DesignationName;";

            return connection.Query<DesignationModel>(sql).ToList();
        }

        public int AddDesignation(DesignationModel model)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"INSERT INTO designation
            (
                DesignationCode,
                DesignationName,
                Description,
                IsActive
            )
            VALUES
            (
                @DesignationCode,
                @DesignationName,
                @Description,
                @IsActive
            );";

            return connection.Execute(sql, model);
        }

        public DesignationModel? GetDesignationById(int id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                            DesignationId,
                            DesignationCode,
                            DesignationName,
                            Description,
                            IsActive
                           FROM designation
                           WHERE DesignationId=@Id;";

            return connection.QueryFirstOrDefault<DesignationModel>(
                sql,
                new { Id = id });
        }

        public void UpdateDesignation(DesignationModel model)
        {
            using var connection = _databaseService.CreateConnection();

            Console.WriteLine($"ID: {model.DesignationId}");
            Console.WriteLine($"Code: {model.DesignationCode}");

            string sql = @"UPDATE designation
                   SET
                        DesignationCode=@DesignationCode,
                        DesignationName=@DesignationName,
                        Description=@Description,
                        IsActive=@IsActive
                   WHERE DesignationId=@DesignationId;";

            Console.WriteLine(sql);

            connection.Execute(sql, model);
        }

        public void DeleteDesignation(int id)
        {
            using var connection = _databaseService.CreateConnection();

            connection.Execute(
                "DELETE FROM designation WHERE DesignationId=@Id",
                new { Id = id });
        }
    }
}