using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Models
{
    public class Address
    {
        public int ProID { get; set; }
        public string ProName { get; set; }
        public int DisID { get; set; }
        public string DisName { get; set; }
        public int ComID { get; set; }
        public string ComName { get; set; }
        public Address(string provinceName, string districtName, string communeName)
        {
            ProName = provinceName;
            DisName = districtName;
            ComName = communeName;
        }
        public static bool InsertAddress(Address addr)
        {
            try
            {
                using (SqlConnection connection = Helper.Connection)
                using (SqlCommand command = new SqlCommand("spInsertAddress", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ProvinceName", SqlDbType.NVarChar, 255) { Value = (object)addr.ProName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@DistrictName", SqlDbType.NVarChar, 255) { Value = (object)addr.DisName ?? DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@CommuneName", SqlDbType.NVarChar, 255) { Value = (object)addr.ComName ?? DBNull.Value });

                    command.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Inserting Address: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
