using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProjectLibrary.Repositories
{
    public class SupplierRepository
    {
        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> suppliers = new List<Supplier>();
            string query = "SELECT * FROM vGetAllSuppliers";

            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    suppliers.Add(new Supplier
                    {
                        SupplierID = reader["SupplierID"] != DBNull.Value ? Convert.ToByte(reader["SupplierID"]) : (byte)0,
                        SupplierName = reader["SupplierName"] != DBNull.Value ? reader["SupplierName"].ToString() : string.Empty,
                        SupplierAddr = reader["SupplierAddress"] != DBNull.Value ? reader["SupplierAddress"].ToString() : string.Empty,
                        SupPhone = reader["PhoneNumber"] != DBNull.Value ? reader["PhoneNumber"].ToString() : string.Empty
                    });
                }
            }
            return suppliers;
        }
        public List<Supplier> GetAllSuppliers(string searchTerm = "")
        {
            List<Supplier> suppliers = new List<Supplier>();
            string query = "SELECT * FROM vGetAllSuppliers";

            // Add a WHERE clause to filter by supplier name or phone number if the search term is not empty
            if (!string.IsNullOrEmpty(searchTerm))
            {
                query += " WHERE SupplierName LIKE @SearchTerm OR PhoneNumber LIKE @SearchTerm";
            }

            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            {
                // If there is a search term, add the parameter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    command.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");
                }

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        suppliers.Add(new Supplier
                        {
                            SupplierID = reader["SupplierID"] != DBNull.Value ? Convert.ToByte(reader["SupplierID"]) : (byte)0,
                            SupplierName = reader["SupplierName"] != DBNull.Value ? reader["SupplierName"].ToString() : string.Empty,
                            SupplierAddr = reader["SupplierAddress"] != DBNull.Value ? reader["SupplierAddress"].ToString() : string.Empty,
                            SupPhone = reader["PhoneNumber"] != DBNull.Value ? reader["PhoneNumber"].ToString() : string.Empty
                        });
                    }
                }
            }

            return suppliers;
        }


        public Supplier GetSupplierByID(byte supplierId)
        {
            return GetAllSuppliers().FirstOrDefault(m => m.SupplierID == supplierId);
        }
        public Supplier GetSupplierByName(string name)
        {
            return GetAllSuppliers().FirstOrDefault(m => m.SupplierName == name);
        }

        public bool AddSupplier(Supplier supplier)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spInsertSupplier", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                command.Parameters.AddWithValue("@SupplierAddress", supplier.SupplierAddr);
                command.Parameters.AddWithValue("@PhoneNumber", supplier.SupPhone);

                SqlParameter outputParam = new SqlParameter("@OutputMessage", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@OutputMessage"].Value);
            }

            return isSuccess;
        }

        public bool UpdateSupplier(Supplier supplier)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spUpdateSupplierByID", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", supplier.SupplierID);
                command.Parameters.AddWithValue("@SupplierName", supplier.SupplierName);
                command.Parameters.AddWithValue("@SupplierAddress", supplier.SupplierAddr);
                command.Parameters.AddWithValue("@PhoneNumber", supplier.SupPhone);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }

        public bool DeleteSupplier(byte supplierId)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spDeleteSupplier", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", supplierId);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }
    }
}
