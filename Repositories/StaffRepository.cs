using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProjectLibrary.Repositories
{
    public class StaffRepository
    {
        public List<Staff> GetAllStaff()
        {
            List<Staff> staffList = new List<Staff>();
            string query = @"SELECT * FROM vGetAllStaff";

            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                command.CommandType = CommandType.Text;
                while (reader.Read())
                {
                    staffList.Add(new Staff()
                    {
                        ID = Convert.ToInt16(reader["StaffID"]),
                        FirstName = reader["FirstName"] != DBNull.Value ? reader["FirstName"].ToString() : null,
                        LastName = reader["LastName"] != DBNull.Value ? reader["LastName"].ToString() : null,
                        Gender = reader["Sex"] != DBNull.Value ? reader["Sex"].ToString() : null,
                        Bod = (DateTime)(reader["BirthDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["BirthDate"]) : null),
                        StaffPosition = reader["StaffPosition"] != DBNull.Value ? reader["StaffPosition"].ToString() : null,
                        HouseNo = reader["HouseNo"] != DBNull.Value ? reader["HouseNo"].ToString() : null,
                        StreetNo = reader["StreetNo"] != DBNull.Value ? reader["StreetNo"].ToString() : null,
                        Province = reader["Province"] != DBNull.Value ? reader["Province"].ToString() : null,
                        Village = reader["Village"] != DBNull.Value ? reader["Village"].ToString() : null,
                        Khann = reader["Khann"] != DBNull.Value ? reader["Khann"].ToString() : null,
                        Sangkat = reader["Sangkat"] != DBNull.Value ? reader["Sangkat"].ToString() : null,
                        PhoneNumber = reader["PersonalNumber"] != DBNull.Value ? reader["PersonalNumber"].ToString() : null,
                        Salary = reader["Salary"] != DBNull.Value ? Convert.ToDecimal(reader["Salary"]) : default(decimal),
                        HiredDate = (DateTime)(reader["HireDate"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(reader["HireDate"]) : null),
                        Photo = reader["Photo"] != DBNull.Value ? Person.ByteArrayToImage((byte[])reader["Photo"]) : null,
                        StopWork = reader["StopWork"] != DBNull.Value ? Convert.ToBoolean(reader["StopWork"]) : default(bool)
                    });
                }
            }
            return staffList;
        }

        public Staff GetStaffById(int staffId)
        {
            return GetAllStaff().FirstOrDefault(s => s.ID == staffId);
        }

        public bool AddStaff(Staff staff, byte[] photo)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spInsertStaff", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@sfn", staff.FirstName);
                command.Parameters.AddWithValue("@sln", staff.LastName);
                command.Parameters.AddWithValue("@ss", staff.Gender);
                command.Parameters.AddWithValue("@sp", staff.StaffPosition);
                command.Parameters.AddWithValue("@sbd", staff.Bod);
                command.Parameters.AddWithValue("@hn", staff.HouseNo);
                command.Parameters.AddWithValue("@StrNo", staff.StreetNo);
                command.Parameters.AddWithValue("@Village", staff.Village);
                command.Parameters.AddWithValue("@Sangkat", staff.Sangkat);
                command.Parameters.AddWithValue("@Khann", staff.Khann);
                command.Parameters.AddWithValue("@Province", staff.Province);
                command.Parameters.AddWithValue("@PersonalNumber", staff.PhoneNumber);
                command.Parameters.AddWithValue("@Salary", staff.Salary);
                command.Parameters.AddWithValue("@HiredDate", staff.HiredDate);
                command.Parameters.AddWithValue("@Photo", staff.Photo != null ? (object)Person.ImageToByteArray(staff.Photo) : DBNull.Value);
                command.Parameters.AddWithValue("@StopWork", staff.StopWork);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();

                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }
            return isSuccess;
        }
        public bool UpdateStaff(Staff staff, byte[] photo)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spUpdateStaffById", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@sID", staff.ID);
                command.Parameters.AddWithValue("@sfn", staff.FirstName);
                command.Parameters.AddWithValue("@sln", staff.LastName);
                command.Parameters.AddWithValue("@ss", staff.Gender);
                command.Parameters.AddWithValue("@sbd", staff.Bod);
                command.Parameters.AddWithValue("@sp", staff.StaffPosition);
                command.Parameters.AddWithValue("@hn", staff.HouseNo);
                command.Parameters.AddWithValue("@StrNo", staff.StreetNo);
                command.Parameters.AddWithValue("@Village", staff.Village);
                command.Parameters.AddWithValue("@Sangkat", staff.Sangkat);
                command.Parameters.AddWithValue("@Khann", staff.Khann);
                command.Parameters.AddWithValue("@Province", staff.Province);
                command.Parameters.AddWithValue("@PersonalNumber", staff.PhoneNumber);
                command.Parameters.AddWithValue("@Salary", staff.Salary);
                command.Parameters.AddWithValue("@HiredDate", staff.HiredDate);
                command.Parameters.AddWithValue("@Photo", staff.Photo != null ? (object)Person.ImageToByteArray(staff.Photo) : DBNull.Value);
                command.Parameters.AddWithValue("@StopWork", staff.StopWork);


                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);
                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }
            return isSuccess;
        }

        public bool DeleteStaff(int staffId)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spDeleteStaff", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@StaffID", staffId);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }
        public (int TotalCount, int FemaleCount, int MaleCount) GetStaffCounts()
        {
            int totalCount = 0;
            int femaleCount = 0;
            int maleCount = 0;

            // Define the SQL query to call the function
            string query = @"SELECT * FROM dbo.fnGetStaffCounts()";

            // Use a connection and command to execute the query
            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            // Execute the query and read the result
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read()) // Check if the query returns a row
                {
                    totalCount = reader["TotalCount"] != DBNull.Value ? Convert.ToInt32(reader["TotalCount"]) : 0;
                    femaleCount = reader["FemaleCount"] != DBNull.Value ? Convert.ToInt32(reader["FemaleCount"]) : 0;
                    maleCount = reader["MaleCount"] != DBNull.Value ? Convert.ToInt32(reader["MaleCount"]) : 0;
                }
            }

            // Return the counts as a tuple
            return (totalCount, femaleCount, maleCount);
        }
    }
}
