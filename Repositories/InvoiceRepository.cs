using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProjectLibrary.Repositories
{
    public class InvoiceRepository
    {
        public bool AddInvoice(Invoice invoice)
        {
            int invoiceNo = 0;

            using (SqlCommand command = new SqlCommand("spInsertInvoice", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount);
                command.Parameters.AddWithValue("@MemberID", invoice.MemberID);
                command.Parameters.AddWithValue("@ReturnID", invoice.ReturnID);
                command.Parameters.AddWithValue("@StaffID", invoice.StaffID);

                SqlParameter outputParam = new SqlParameter("@InvoiceNo", SqlDbType.Int) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();

                invoiceNo = (int)outputParam.Value;
            }

            //return invoiceNo;
            return true;
        }

        public bool UpdateInvoice(Invoice invoice)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spUpdateInvoice", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@InvoiceNo", invoice.InvoiceNo);
                command.Parameters.AddWithValue("@MemberID", invoice.MemberID);
                command.Parameters.AddWithValue("@ReturnID", invoice.ReturnID);
                command.Parameters.AddWithValue("@StaffID", invoice.StaffID);

                command.ExecuteNonQuery();
                isSuccess = true;
            }

            return isSuccess;
        }

        public bool DeleteInvoice(int invoiceNo)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spDeleteInvoice", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@InvoiceNo", invoiceNo);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }

        public List<Invoice> GetAllInvoices()
        {
            List<Invoice> invoices = new List<Invoice>();
            string query = "SELECT * FROM vGetInvoices";

            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    invoices.Add(new Invoice
                    {
                        InvoiceNo = reader["InvoiceNo"] != DBNull.Value ? Convert.ToInt32(reader["InvoiceNo"]) : 0,
                        InvoiceDate = reader["InvoiceDate"] != DBNull.Value ? Convert.ToDateTime(reader["InvoiceDate"]) : DateTime.Now,
                        TotalAmount = reader["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(reader["TotalAmount"]) : 0.0m,
                        MemberID = reader["MemberID"] != DBNull.Value ? Convert.ToInt32(reader["MemberID"]) : 0,
                        ReturnID = (int)(reader["ReturnID"] != DBNull.Value ? Convert.ToInt32(reader["ReturnID"]) : (int?)null),
                        StaffID = reader["StaffID"] != DBNull.Value ? Convert.ToInt16(reader["StaffID"]) : (short)0,
                        StaffName = reader["StaffName"] != DBNull.Value ? reader["StaffName"].ToString() : null
                    });
                }
            }

            return invoices;
        }

        public Invoice GetInvoiceByNo(int invNo)
        {
            return GetAllInvoices().FirstOrDefault(m => m.InvoiceNo == invNo);
        }
    }
}
