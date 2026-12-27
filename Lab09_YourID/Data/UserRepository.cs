using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ShopEase
{
    sealed class UserRepository
    {
        private SqlConnection Connect()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["ShopEase"].ConnectionString);
        }

        private static SqlParameter P(string key, string value)
        {
            return new SqlParameter(key, SqlDbType.NVarChar, 100) { Value = value };
        }

        public User Login(string username, string password, out string error)
        {
            const string sql = @"SELECT u.UserId,u.FullName,u.Username,u.Role,u.Status,s.ShopName,s.Location
                FROM dbo.Users u LEFT JOIN dbo.Shops s ON s.OwnerId=u.UserId
                WHERE u.Username=@username AND u.PasswordHash=@hash";
            error = "";
            using (var con = Connect())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add(P("@username", username));
                cmd.Parameters.Add(P("@hash", PasswordHasher.Hash(password)));
                con.Open();
                using (var row = cmd.ExecuteReader())
                {
                    if (!row.Read()) { error = "Wrong username or password."; return null; }
                    switch (row["Status"].ToString())
                    {
                        case "Pending": error = "Pending Super Admin approval."; return null;
                        case "Active": break;
                        default: error = "Account suspended. Contact the Super Admin."; return null;
                    }
                    int id = (int)row["UserId"];
                    string name = row["FullName"].ToString();
                    string login = row["Username"].ToString();
                    // Map the database record. Each subclass chooses its own form.
                    switch (row["Role"].ToString())
                    {
                        case "Customer": return new Customer(id, name, login);
                        case "SuperAdmin": return new SuperAdmin(id, name, login);
                        case "ShopOwner":
                            return new ShopOwner(id, name, login, row["ShopName"].ToString(),
                                row["Location"].ToString());
                        default: error = "Unknown role."; return null;
                    }
                }
            }
        }

        private DataTable Query(string sql, params SqlParameter[] args)
        {
            using (var con = Connect())
            using (var cmd = new SqlCommand(sql, con))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(args);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public DataRow Duplicates(string username, string email)
        {
            return Query(@"SELECT
                (SELECT COUNT(*) FROM dbo.Users WHERE Username=@username) AS UsernameCount,
                (SELECT COUNT(*) FROM dbo.Users WHERE Email=@email) AS EmailCount",
                P("@username", username), P("@email", email)).Rows[0];
        }

        public void Register(string name, string username, string email, string phone,
            string password, bool owner, string shop, string location)
        {
            const string sql = @"SET XACT_ABORT ON;
                BEGIN TRANSACTION;
                INSERT dbo.Users(FullName,Username,Email,Phone,PasswordHash,Role,Status)
                VALUES(@name,@username,@email,@phone,@hash,@role,@status);
                DECLARE @id int = SCOPE_IDENTITY();
                IF @role=N'ShopOwner'
                    INSERT dbo.Shops(OwnerId,ShopName,Location) VALUES(@id,@shop,@location);
                COMMIT TRANSACTION;";
            using (var con = Connect())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(new[] { P("@name", name), P("@username", username),
                    P("@email", email), P("@phone", phone), P("@hash", PasswordHasher.Hash(password)),
                    P("@role", owner ? "ShopOwner" : "Customer"), P("@status", owner ? "Pending" : "Active"),
                    P("@shop", shop), P("@location", location) });
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ListUsers(string term, string role, string status)
        {
            if (!(Session.CurrentUser is SuperAdmin)) throw new UnauthorizedAccessException();
            return Query(@"SELECT u.UserId, u.FullName, u.Username, u.Email, u.Phone,
                    u.Role, u.Status, ISNULL(s.ShopName, N'') AS ShopName, u.CreatedAt
                FROM dbo.Users u
                LEFT JOIN dbo.Shops s ON s.OwnerId = u.UserId
                WHERE (@role=N'All' OR u.Role=@role)
                  AND (@status=N'All' OR u.Status=@status)
                  AND (@term=N'' OR u.FullName LIKE @pattern
                                  OR u.Username LIKE @pattern
                                  OR u.Email LIKE @pattern)
                ORDER BY u.UserId",
                P("@term", term),
                P("@pattern", "%" + term + "%"),
                P("@role", role),
                P("@status", status));
        }

        public bool ChangeStatus(int id, bool approve)
        {
            if (!(Session.CurrentUser is SuperAdmin)) return false;
            const string sql = @"UPDATE dbo.Users SET Status=@status
                WHERE UserId=@id AND Role<>N'SuperAdmin' AND Status<>@status
                AND EXISTS (SELECT 1 FROM dbo.Users WHERE UserId=@admin
                    AND Role=N'SuperAdmin' AND Status=N'Active')";
            using (var con = Connect())
            using (var cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@admin", Session.CurrentUser.Id);
                cmd.Parameters.Add(P("@status", approve ? "Active" : "Suspended"));
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}
