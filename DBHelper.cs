using System.Data;
using Npgsql;
using System.Configuration;

namespace WindowsFormsApp1
{
    public static class DBHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["PostgreConnection"].ConnectionString;

        public static DataTable ExecuteQuery(string query, NpgsqlParameter[] parameters = null)
        {
            using (NpgsqlConnection conn = new NpgsqlConnection(connectionString))
            {
                conn.Open();
                using (NpgsqlCommand cmd = new NpgsqlCommand(query, conn))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());
                    return dt;
                }
            }
        }

        public static bool ValidateUser(string login, string password, out string fullName, out string role)
        {
            fullName = "";
            role = "";

            string query = "SELECT fio, role FROM users WHERE login = @login AND password = @password";
            NpgsqlParameter[] parameters = {
                new NpgsqlParameter("@login", login),
                new NpgsqlParameter("@password", password)
            };

            DataTable dt = ExecuteQuery(query, parameters);

            if (dt.Rows.Count == 1)
            {
                fullName = dt.Rows[0]["fio"].ToString();
                role = dt.Rows[0]["role"].ToString();
                return true;
            }
            return false;
        }
    }
}