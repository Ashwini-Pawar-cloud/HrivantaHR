using Dapper;
using Hrivanta_HR.Services.Common;
using HrivantaHR.Models.Account;

namespace HrivantaHR.Services.Account
{
    public class LoginService
    {
        private readonly DatabaseService _databaseService;

        public LoginService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        // 👇 ADD THE METHOD HERE
        public UserModel? ValidateUser(string username, string password)
        {
            using var connection = _databaseService.CreateConnection();

            string sql = @"SELECT
                                id,
                                username,
                                password,
                                fullname AS FullName,
                                email,
                                isactive AS IsActive
                           FROM user
                           WHERE username = @Username
                             AND password = @Password
                             AND isactive = 1;";

            return connection.QueryFirstOrDefault<UserModel>(
                sql,
                new
                {
                    Username = username,
                    Password = password
                });
        }
    }
}