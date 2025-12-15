using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Repositories
{
    public class ReportRepository
    {
        public DataTable ReadData(string query)
        {
            DataTable dt = new DataTable();
            try
            {
                using (var cmd = new SqlCommand(query, Helper.Connection))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "LoadData", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            return dt;
        }
        public (int BorrowReports, int ImportReports, int ReturnReports, int TotalReports) GetReportCounts()
        {
            int borrowReports = 0;
            int importReports = 0;
            int returnReports = 0;
            int totalReports = 0;

            // Define the SQL query to call the function
            string query = @"SELECT * FROM dbo.fnCountReports()";

            // Use a connection and command to execute the query
            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            // Execute the query and read the result
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read()) // Check if the query returns a row
                {
                    borrowReports = Convert.ToInt32(reader["BorrowReports"]);
                    importReports = Convert.ToInt32(reader["ImportReports"]);
                    returnReports = Convert.ToInt32(reader["ReturnReports"]);
                    totalReports = Convert.ToInt32(reader["TotalReports"]);
                }
            }
            // Return the counts as a tuple
            return (borrowReports, importReports, returnReports, totalReports);
        }
    }
}
