using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Diagnostics.Contracts;
namespace MinerProject.Models
{
    public class DatabaseConnection
    {
        SqlConnection con;
        public DatabaseConnection(IConfiguration configuration)
        {
            con = new SqlConnection(configuration.GetConnectionString("myconnection"));
            con.Open();
        }
        public bool ExecuteIUD(string query)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            int row = cmd.ExecuteNonQuery();
            con.Close();
            return row > 0;
        }
        public DataTable ExecuteSelect(string query)
        {
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
