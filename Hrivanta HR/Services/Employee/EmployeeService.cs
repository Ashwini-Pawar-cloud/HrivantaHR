using Dapper;
using Hrivanta_HR.Services.Common;
using HrivantaHR.Models.Employee;

namespace HrivantaHR.Services.Employee
{
    public class EmployeeService
    {
        private readonly DatabaseService _databaseService;

        public EmployeeService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public List<EmployeeModel> GetAllEmployees()
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                            id,
                            employeecode AS EmployeeCode,
                            firstname AS FirstName,
                            lastname AS LastName,
                            email,
                            mobile,
                            department,
                            designation,
                            joiningdate AS JoiningDate,
                            isactive AS IsActive
                           FROM employee";

            return connection.Query<EmployeeModel>(sql).ToList();
        }
        public int AddEmployee(EmployeeModel employee)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"INSERT INTO employee
                   (
                        employeecode,
                        firstname,
                        lastname,
                        email,
                        mobile,
                        department,
                        designation,
                        joiningdate,
                        isactive
                   )
                   VALUES
                   (
                        @EmployeeCode,
                        @FirstName,
                        @LastName,
                        @Email,
                        @Mobile,
                        @Department,
                        @Designation,
                        @JoiningDate,
                        @IsActive
                   );";

            return connection.Execute(sql, employee);
        }
        public EmployeeModel? GetEmployeeById(long id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                        id,
                        employeecode,
                        firstname,
                        lastname,
                        email,
                        mobile,
                        department,
                        designation,
                        isactive
                   FROM employee
                   WHERE id=@Id";

            return connection.QueryFirstOrDefault<EmployeeModel>(
                sql,
                new { Id = id });
        }
        public void UpdateEmployee(EmployeeModel model)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"
        UPDATE employee
        SET
            employeecode = @EmployeeCode,
            firstname = @FirstName,
            lastname = @LastName,
            email = @Email,
            mobile = @Mobile,
            department = @Department,
            designation = @Designation,
            isactive = @IsActive
        WHERE id = @Id;";

            connection.Execute(sql, model);
        }
        public void DeleteEmployee(long id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = "DELETE FROM employee WHERE id=@Id";

            connection.Execute(sql, new { Id = id });
        }
    }
}