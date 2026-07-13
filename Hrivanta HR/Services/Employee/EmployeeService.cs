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

            string sql = @"
SELECT

e.id,

e.employeecode AS EmployeeCode,

e.firstname AS FirstName,

e.lastname AS LastName,

e.email,

e.mobile,

e.departmentid AS DepartmentId,

d.DepartmentName AS Department,

e.designationid AS DesignationId,

dg.DesignationName AS Designation,

e.joiningdate AS JoiningDate,

e.isactive AS IsActive,
e.photo AS Photo

FROM employee e

LEFT JOIN department d
ON e.departmentid=d.DepartmentId

LEFT JOIN designation dg
ON e.designationid=dg.DesignationId

ORDER BY e.firstname;
";

            return connection.Query<EmployeeModel>(sql).ToList();
        }

        public int AddEmployee(EmployeeModel employee)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"
INSERT INTO employee
(
    employeecode,
    firstname,
    lastname,
    email,
    mobile,
    departmentid,
    designationid,
    joiningdate,
    isactive,
photo
)
VALUES
(
    @EmployeeCode,
    @FirstName,
    @LastName,
    @Email,
    @Mobile,
    @DepartmentId,
    @DesignationId,
    @JoiningDate,
    @IsActive,
@photo
);";

            return connection.Execute(sql, employee);
        }

        public EmployeeModel? GetEmployeeById(long id)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"
SELECT

e.id,

e.employeecode AS EmployeeCode,

e.firstname AS FirstName,

e.lastname AS LastName,

e.email,

e.mobile,

e.departmentid AS DepartmentId,

d.DepartmentName AS Department,

e.designationid AS DesignationId,

dg.DesignationName AS Designation,

e.joiningdate AS JoiningDate,

e.isactive AS IsActive,
e.photo AS Photo

FROM employee e

LEFT JOIN department d
ON e.departmentid=d.DepartmentId

LEFT JOIN designation dg
ON e.designationid=dg.DesignationId

WHERE e.id=@Id;
";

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
    departmentid = @DepartmentId,
    designationid = @DesignationId,
    joiningdate = @JoiningDate,
    isactive = @IsActive,
    photo = @Photo
WHERE id = @Id;";

            connection.Execute(sql, model);
        }
        public void DeleteEmployee(long id)
        {
            using var connection = _databaseService.CreateConnection();

            connection.Execute(
                "DELETE FROM employee WHERE id=@Id",
                new { Id = id });
        }
    }
}