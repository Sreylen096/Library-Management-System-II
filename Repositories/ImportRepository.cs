using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Repositories
{
    public class ImportRepository
    {
        public DataTable GetImportDetails(string query)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, Helper.Connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dataTable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dataTable;
        }
        public int InsertImportWithDetails(Import import, DataTable importDetailsTable, out int rowsAffected)
        {
            int importID = 0;
            rowsAffected = 0;

            try
            {
                using (SqlCommand cmd = new SqlCommand("spInsertImportWithDetails", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@ImportDate", SqlDbType.Date) { Value = import.ImportDate });
                    cmd.Parameters.Add(new SqlParameter("@TotalAmount", SqlDbType.Money) { Value = import.TotalAmount });
                    cmd.Parameters.Add(new SqlParameter("@SupplierID", SqlDbType.Int) { Value = import.SupplierID });
                    cmd.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.SmallInt) { Value = import.StaffID });

                    SqlParameter tvpParam = cmd.Parameters.AddWithValue("@ImportDetails", importDetailsTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.tbImportDetailType";

                    SqlParameter outputParam = new SqlParameter("@rowAffected", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    SqlParameter importIDParam = new SqlParameter("@ImportID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(importIDParam);
                    cmd.ExecuteNonQuery();
                    rowsAffected = Convert.ToInt32(outputParam.Value);
                    importID = Convert.ToInt32(importIDParam.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Submitting", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return importID;
        }
        public bool InsertExistedImportDetail(ImportDetail impD)
        {
            bool isSuccess = false;

            try
            {
                using (SqlCommand command = new SqlCommand("spInsertImportDetail", Helper.Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.Add(new SqlParameter("@ImportID", SqlDbType.Int) { Value = impD.ImportID });
                    command.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = impD.BookCode });
                    command.Parameters.Add(new SqlParameter("@BookTitle", SqlDbType.NVarChar, 255) { Value = impD.BookTitle });
                    command.Parameters.Add(new SqlParameter("@ImportQty", SqlDbType.TinyInt) { Value = impD.ImportQty });
                    command.Parameters.Add(new SqlParameter("@UnitPrice", SqlDbType.Money) { Value = impD.UnitPrice });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(outputParam);

                    command.ExecuteNonQuery();

                    isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Insert ImportDetail : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSuccess;
        }
        public bool UpdateImport(Import imp)
        {
            bool isSuccess = false;

            try
            {
                using (SqlCommand command = new SqlCommand("spUpdateImport", Helper.Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ImportID", SqlDbType.Int) { Value = imp.ImportID });
                    command.Parameters.Add(new SqlParameter("@ImportDate", SqlDbType.Date) { Value = imp.ImportDate });
                    command.Parameters.Add(new SqlParameter("@SupplierID", SqlDbType.TinyInt) { Value = imp.SupplierID });
                    command.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.SmallInt) { Value = imp.StaffID });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(outputParam);

                    command.ExecuteNonQuery();

                    isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update Import : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSuccess;
        }
        public bool UpdateImportDetail(ImportDetail importDetail)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spUpdateImportDetail", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Adding parameters for stored procedure
                    cmd.Parameters.Add(new SqlParameter("@ImportID", SqlDbType.Int) { Value = importDetail.ImportID });
                    cmd.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = importDetail.BookCode });
                    cmd.Parameters.Add(new SqlParameter("@BookTitle", SqlDbType.NVarChar) { Value = importDetail.BookTitle });
                    cmd.Parameters.Add(new SqlParameter("@NewImportQty", SqlDbType.TinyInt) { Value = importDetail.ImportQty });
                    cmd.Parameters.Add(new SqlParameter("@NewUnitPrice", SqlDbType.Money) { Value = importDetail.UnitPrice });

                    // Define the output parameter
                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    // Execute the stored procedure
                    cmd.ExecuteNonQuery();

                    // Retrieve the value of the output parameter
                    isSuccess = Convert.ToBoolean(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Updating Import Detail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }
        public bool DeleteImportDetail(int importID, int bookCode)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spDeleteImportDetail", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add ImportID and BookCode parameters
                    cmd.Parameters.Add(new SqlParameter("@ImportID", SqlDbType.Int) { Value = importID });
                    cmd.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = bookCode });

                    // Define the output parameter
                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    // Execute the stored procedure
                    cmd.ExecuteNonQuery();

                    // Retrieve the value of the output parameter
                    isSuccess = Convert.ToBoolean(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Deleting Import Detail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }

        public bool DeleteImport(int importID)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spDeleteImport", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add ImportID parameter
                    cmd.Parameters.Add(new SqlParameter("@ImportID", SqlDbType.Int) { Value = importID });

                    // Define the output parameter
                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    // Execute the stored procedure
                    cmd.ExecuteNonQuery();

                    // Retrieve the value of the output parameter
                    isSuccess = Convert.ToBoolean(outputParam.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Deleting Import", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }

    }
}
