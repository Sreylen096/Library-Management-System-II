using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectLibrary.Repositories
{
    public class BorrowRepository
    {
        // Method to get Borrow details based on a custom query
        public DataTable GetBorrowDetails(string query)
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

        // Method to insert a Borrow record with book details
        public int InsertBorrowWithDetails(Borrow borrow, DataTable bookDetailsTable, out int rowsAffected)
        {
            int borrowID = 0;
            rowsAffected = 0;

            try
            {
                using (SqlCommand cmd = new SqlCommand("spInsertBorrowWithDetails", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@BorrowDate", SqlDbType.Date) { Value = borrow.BorrowDate });
                    cmd.Parameters.Add(new SqlParameter("@MemberID", SqlDbType.Int) { Value = borrow.MemberID });
                    cmd.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.SmallInt) { Value = borrow.StaffID });

                    SqlParameter tvpParam = cmd.Parameters.AddWithValue("@BookDetails", bookDetailsTable);
                    tvpParam.SqlDbType = SqlDbType.Structured;
                    tvpParam.TypeName = "dbo.BookDetailsType";

                    SqlParameter outputParam = new SqlParameter("@rowAffected", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);

                    borrowID = (int)cmd.ExecuteScalar();
                    object outputValue = outputParam.Value;
                    if (outputValue != DBNull.Value)
                    {
                        rowsAffected = Convert.ToInt32(outputValue);
                    }
                    else
                    {
                        rowsAffected = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Submitting", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return borrowID;
        }

        // Method to update a Borrow record
        public bool UpdateBorrow(Borrow borrow)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spUpdateBorrow", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = borrow.BorrowID });
                    cmd.Parameters.Add(new SqlParameter("@BorrowDate", SqlDbType.Date) { Value = borrow.BorrowDate });
                    cmd.Parameters.Add(new SqlParameter("@StaffID", SqlDbType.SmallInt) { Value = borrow.StaffID });
                    cmd.Parameters.Add(new SqlParameter("@MemberID", SqlDbType.Int) { Value = borrow.MemberID });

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

        // Method to update a BorrowDetail (book details within a borrow record)
        public bool UpdateBorrowDetail(BorrowDetail borrowDetail)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spUpdateBorrowDetail", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = borrowDetail.BorrowId });
                    cmd.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = borrowDetail.BookCode });
                    cmd.Parameters.Add(new SqlParameter("@BookTitle", SqlDbType.NVarChar) { Value = borrowDetail.BookTitle });
                    cmd.Parameters.Add(new SqlParameter("@DueDate", SqlDbType.Date) { Value = borrowDetail.DueDate });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);
                    cmd.ExecuteNonQuery();
                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Updating Borrow Detail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }

        // Method to delete a BorrowDetail (book details from a borrow record)
        public bool DeleteBorrowDetail(int borrowID, int bookCode)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spDeleteBorrowDetail", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = borrowID });
                    cmd.Parameters.Add(new SqlParameter("@BookCode", SqlDbType.Int) { Value = bookCode });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);
                    cmd.ExecuteNonQuery();
                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Deleting Borrow Detail", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }

        // Method to delete a Borrow record
        public bool DeleteBorrow(int borrowID)
        {
            bool isSuccess = false;
            try
            {
                using (SqlCommand cmd = new SqlCommand("spDeleteBorrow", Helper.Connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add(new SqlParameter("@BorrowID", SqlDbType.Int) { Value = borrowID });

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    cmd.Parameters.Add(outputParam);
                    cmd.ExecuteNonQuery();
                    isSuccess = Convert.ToBoolean(cmd.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Deleting Borrow", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return isSuccess;
        }

        public static byte GetBorowedBookCount(int memberID)
        {
            byte borrowedBookCount = 0;
            string query = "SELECT dbo.fnGetBorrowedBookByMemberID(@MemberID) AS BorrowedBook";
            try
            {
                using (SqlCommand cmd = new SqlCommand(query, Helper.Connection))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Add(new SqlParameter("@MemberID", memberID));
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        borrowedBookCount = Convert.ToByte(result);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "LoadData", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return borrowedBookCount;
        }

    }
}
