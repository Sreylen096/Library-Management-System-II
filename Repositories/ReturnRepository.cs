using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Repositories
{
    public class ReturnRepository
    {
        public DataTable GetReturnDetails(string query)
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
        public decimal GetBookPriceByBookCode(int bookCode)
        {
            decimal lateFee = 0;
            string query = "SELECT dbo.fnPriceByBookCode(@BookCode) AS Price";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, Helper.Connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@BookCode", bookCode));
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        lateFee = Convert.ToDecimal(result);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "LoadData", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return lateFee;
        }
        public decimal GetLateFeeByBookCode(int bookCode)
        {
            decimal lateFee = 0;
            string query = "SELECT dbo.fnGetLateFeeByBookCode(@BookCode) AS LateFee";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, Helper.Connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@BookCode", bookCode));
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        lateFee = Convert.ToDecimal(result);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "LoadData", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return lateFee;
        }
        public ReturnDetail GetBorrowAndDueDateByBorrowID(int borrowID, int bookCode)
        {
            ReturnDetail returnDetail = null;

            string query = "SELECT * FROM dbo.fnGetBorrowAndDueDateByBorrowID(@BorrowID, @BookCode)";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, Helper.Connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@BorrowID", borrowID));
                    cmd.Parameters.Add(new SqlParameter("@BookCode", bookCode));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            returnDetail = new ReturnDetail
                            {
                                BorrowDate = reader.GetDateTime(reader.GetOrdinal("BorrowDate")),
                                DueDate = reader.GetDateTime(reader.GetOrdinal("DueDate"))
                            };
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "LoadData", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return returnDetail;
        }
        public int InsertReturnWithDetails(Return r, DataTable returnDetail, out int rowsAffected)
        {
            int returnID = 0;
            rowsAffected = 0;

            try
            {
                using (SqlCommand cmd = new SqlCommand("spInsertReturnWithDetails", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@ReturnDate", SqlDbType.Date) { Value = r.ReturnDate });
                    cmd.Parameters.Add(new SqlParameter("@MemberID", SqlDbType.Int) { Value = r.MemberID });
                    cmd.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.SmallInt) { Value = r.StaffID });

                    SqlParameter tvpParam = cmd.Parameters.AddWithValue("@ReturnDetails", returnDetail);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.ReturnDetailType";

                    SqlParameter outputParam = new SqlParameter("@rowAffected", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    SqlParameter returnIDParam = new SqlParameter("@ReturnID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(returnIDParam);

                    // Execute the command
                    cmd.ExecuteNonQuery();

                    // Retrieve the output parameters
                    rowsAffected = Convert.ToInt32(outputParam.Value);
                    returnID = Convert.ToInt32(returnIDParam.Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Submitting", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return returnID;
        }
        public bool InsertExistedReturnDetail(ReturnDetail returnDetail)
        {
            bool isSuccess = false;

            try
            {
                using (SqlCommand command = new SqlCommand("spInsertReturnDetail", Helper.Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.Add(new SqlParameter("@ReturnID", SqlDbType.Int) { Value = returnDetail.ReturnID });
                    command.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = returnDetail.BorrowID });
                    command.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = returnDetail.BookCode });
                    command.Parameters.Add(new SqlParameter("@BookTitle", SqlDbType.NVarChar, 255) { Value = returnDetail.BookTitle });
                    command.Parameters.Add(new SqlParameter("@BorrowDate", SqlDbType.Date) { Value = returnDetail.BorrowDate });
                    command.Parameters.Add(new SqlParameter("@DueDate", SqlDbType.Date) { Value = returnDetail.DueDate });
                    command.Parameters.Add(new SqlParameter("@Ripped", SqlDbType.Bit) { Value = returnDetail.CheckRipped });
                    command.Parameters.Add(new SqlParameter("@FineAmount", SqlDbType.Money) { Value = returnDetail.FineAmount });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(outputParam);

                    // Execute the command
                    command.ExecuteNonQuery();

                    // Get the success status from the output parameter
                    isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Insert ReturnDetail: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSuccess;
        }
        public bool UpdateReturn(Return r)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spUpdateReturn", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@ReturnID", SqlDbType.Int) { Value = r.ReturnID });
                    cmd.Parameters.Add(new SqlParameter("@ReturnDate", SqlDbType.Date) { Value = r.ReturnDate });
                    cmd.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.SmallInt) { Value = r.StaffID });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    cmd.ExecuteNonQuery();

                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Submitting", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }
        public bool UpdateReturnDetail(ReturnDetail returnDetail)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spUpdateReturnDetail", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add input parameters
                    cmd.Parameters.Add(new SqlParameter("@ReturnID", SqlDbType.Int) { Value = returnDetail.ReturnID });
                    cmd.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = returnDetail.BookCode });
                    cmd.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = returnDetail.BorrowID });
                    cmd.Parameters.Add(new SqlParameter("@BookTitle", SqlDbType.NVarChar, 255) { Value = returnDetail.BookTitle });
                    cmd.Parameters.Add(new SqlParameter("@BorrowDate", SqlDbType.Date) { Value = returnDetail.BorrowDate });
                    cmd.Parameters.Add(new SqlParameter("@DueDate", SqlDbType.Date) { Value = returnDetail.DueDate });
                    cmd.Parameters.Add(new SqlParameter("@Ripped", SqlDbType.Bit) { Value = returnDetail.CheckRipped });
                    cmd.Parameters.Add(new SqlParameter("@FineAmount", SqlDbType.Money) { Value = returnDetail.FineAmount });

                    // Add output parameter
                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    // Execute the command
                    cmd.ExecuteNonQuery();

                    // Retrieve the output parameter value
                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Updating Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }
        public bool DeleteReturnDetail(int returnID, int bookCode)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spDeleteReturnDetail", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add input parameters
                    cmd.Parameters.Add(new SqlParameter("@ReturnID", SqlDbType.Int) { Value = returnID });
                    cmd.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = bookCode });

                    // Add output parameter
                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    // Execute the command
                    cmd.ExecuteNonQuery();

                    // Retrieve the output parameter value
                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Deleting Return Detail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }
        public bool DeleteReturn(int returnID)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spDeleteReturn", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add input parameter for ReturnID
                    cmd.Parameters.Add(new SqlParameter("@ReturnID", SqlDbType.Int) { Value = returnID });

                    // Add output parameter for success status
                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    // Execute the stored procedure
                    cmd.ExecuteNonQuery();

                    // Retrieve the output parameter value to check if the deletion was successful
                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Deleting Return", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }
    }
}
