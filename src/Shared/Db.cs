using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PeopleDesk
{
    /// <summary>Runs stored procedures. The connection is in PeopleDesk.config.</summary>
    public static class Db
    {
        public static DataTable Query(string procedure, params object[] parameters)
        {
            string connection = ConfigurationManager.ConnectionStrings["PeopleDesk"].ConnectionString;
            using (var con = new SqlConnection(connection))
            using (var cmd = new SqlCommand(procedure, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                for (int i = 0; i < parameters.Length; i += 2)
                {
                    cmd.Parameters.AddWithValue((string)parameters[i], parameters[i + 1]);
                }
                var table = new DataTable();
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    table.Load(reader);
                }
                return table;
            }
        }
    }
}
