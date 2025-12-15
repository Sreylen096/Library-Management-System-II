using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ProjectLibrary.Repositories
{
    public class UserRepository
    {
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            string query = "SELECT * FROM vGetAllUser";

            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    users.Add(new User
                    {
                        UserID = reader["UserID"] != DBNull.Value ? Convert.ToInt32(reader["UserID"]) : 0,
                        UserName = reader["UserName"] != DBNull.Value ? reader["UserName"].ToString() : string.Empty,
                        Password = reader["UserPassword"] != DBNull.Value ? reader["UserPassword"].ToString() : string.Empty,
                        StaffID = reader["StaffID"] != DBNull.Value ? Convert.ToInt16(reader["StaffID"]) : (short)0,
                        StaffName = reader["StaffName"] != DBNull.Value ? reader["StaffName"].ToString() : string.Empty,
                        StaffPosition = reader["StaffPosition"] != DBNull.Value ? reader["StaffPosition"].ToString() : string.Empty
                    });
                }
            }

            return users;
        }

        public User GetUserByID(int userId)
        {
            return GetAllUsers().FirstOrDefault(u => u.UserID == userId);
        }

        public bool AddUser(User user)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spInsertUser", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserName", user.UserName);
                command.Parameters.AddWithValue("@UserPassword", user.Password);
                command.Parameters.AddWithValue("@StaffID", user.StaffID);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }

        public bool UpdateUser(User user)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spUpdateUserByUserID", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", user.UserID);
                command.Parameters.AddWithValue("@UserName", user.UserName);
                command.Parameters.AddWithValue("@UserPassword", user.Password);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }

        public bool DeleteUser(int userId)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spDeleteUser", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", userId);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();
                isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
            }

            return isSuccess;
        }
        public bool ValidateUser(string username, string password)
        {
            int result = 0;

            try
            {
                using (SqlCommand command = new SqlCommand("ValidateUser", Helper.Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    result = (int)command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error validating user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return result == 1;
        }
        public static void LoadStaffData(List<Staff> staffList, Guna2ComboBox cmb)
        {
            string query = "SELECT * FROM vGetStaffIDNamePosition";
            try
            {
                using (SqlCommand command = new SqlCommand(query, Helper.Connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        staffList.Add(new Staff
                        {
                            ID = reader.GetInt16(0),
                            StaffName = reader.GetString(1),
                            StaffPosition = reader.GetString(2)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Helper.HandleException(ex);
            }
            cmb.DataSource = staffList;
            cmb.DisplayMember = "ID";
            cmb.ValueMember = "ID";
        }


    }
}
