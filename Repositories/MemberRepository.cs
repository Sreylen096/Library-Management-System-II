//using Microsoft.Data.SqlClient;
//using System;
//using System.Collections.Generic;
//using ProjectLibrary.Models;
//using System.Linq;
//using System.Data;

//namespace ProjectLibrary.Repositories
//{
//    public class MemberRepository : BaseRepository<Member>
//    {
//        public List<Member> GetAllMembers()
//        {
//            return GetAll("SELECT * FROM vGetAllMembers", reader => new Member
//            {
//                ID = Convert.ToInt32(reader["MemberID"]),
//                FirstName = reader["FirstName"].ToString(),
//                LastName = reader["LastName"].ToString(),
//                Gender = reader["Sex"].ToString(),
//                Bod = (DateTime)(reader["BirthDate"] != DBNull.Value ? Convert.ToDateTime(reader["BirthDate"]) : (DateTime?)null),
//                Province = reader["Province"].ToString(),
//                Khann = reader["Khann"].ToString(),
//                Sangkat = reader["Sangkat"].ToString(),
//                PhoneNumber = reader["PhoneNumber"].ToString()
//            });
//        }

//        public bool AddMember(Member member)
//        {
//            return ExecuteNonQuery("spInsertMember", command =>
//            {
//                command.Parameters.AddWithValue("@FirstName", member.FirstName);
//                command.Parameters.AddWithValue("@LastName", member.LastName);
//                command.Parameters.AddWithValue("@Gender", member.Gender);
//                command.Parameters.Add(new SqlParameter("@BirthDate", member.Bod));
//                command.Parameters.AddWithValue("@Province", member.Province);
//                command.Parameters.AddWithValue("@Khann", member.Khann);
//                command.Parameters.AddWithValue("@Sangkat", member.Sangkat);
//                command.Parameters.AddWithValue("@PhoneNumber", member.PhoneNumber);
//            });
//        }

//        //public bool UpdateMember(Member member)
//        //{
//        //    return ExecuteNonQuery("spUpdateMember", command =>
//        //    {
//        //        //command.Parameters.AddWithValue("@MemberID", member.ID);
//        //        //command.Parameters.AddWithValue("@FirstName", member.FirstName);
//        //        //command.Parameters.AddWithValue("@LastName", member.LastName);
//        //        //command.Parameters.AddWithValue("@Gender", member.Gender);
//        //        //command.Parameters.Add(new SqlParameter("@BirthDate", member.Bod));
//        //        //command.Parameters.AddWithValue("@Province", member.Province);
//        //        //command.Parameters.AddWithValue("@Khann", member.Khann);
//        //        //command.Parameters.AddWithValue("@Sangkat", member.Sangkat);
//        //        //command.Parameters.AddWithValue("@PhoneNumber", member.PhoneNumber);
//        //        command.Parameters.Add(new SqlParameter("@MemberID", member.ID));
//        //        command.Parameters.Add(new SqlParameter("@FirstName", member.FirstName));
//        //        command.Parameters.Add(new SqlParameter("@LastName", member.LastName));
//        //        command.Parameters.Add(new SqlParameter("@Sex", member.Gender));
//        //        command.Parameters.Add(new SqlParameter("@BirthDate", member.Bod));
//        //        command.Parameters.Add(new SqlParameter("@Sangkat", member.Sangkat));
//        //        command.Parameters.Add(new SqlParameter("@Khann", member.Khann));
//        //        command.Parameters.Add(new SqlParameter("@Province", member.Province));
//        //        command.Parameters.Add(new SqlParameter("@PhoneNumber", member.PhoneNumber));
//        //        command.Parameters.AddWithValue("@Photo", member.Photo != null ? (object)Person.ImageToByteArray(member.Photo) : DBNull.Value);
//        //    });
//        //}

//        public bool UpdateMember(Member member)
//        {
//            return ExecuteNonQuery("spUpdateMember", command =>
//            {
//                command.Parameters.Add(new SqlParameter("@MemberID", member.ID));
//                command.Parameters.Add(new SqlParameter("@FirstName", member.FirstName));
//                command.Parameters.Add(new SqlParameter("@LastName", member.LastName));
//                command.Parameters.Add(new SqlParameter("@Sex", member.Gender));
//                command.Parameters.Add(new SqlParameter("@BirthDate", member.Bod));
//                command.Parameters.Add(new SqlParameter("@Sangkat", member.Sangkat));
//                command.Parameters.Add(new SqlParameter("@Khann", member.Khann));
//                command.Parameters.Add(new SqlParameter("@Province", member.Province));
//                command.Parameters.Add(new SqlParameter("@PhoneNumber", member.PhoneNumber));

//                // Ensure Photo is correctly added as VARBINARY(MAX)
//                command.Parameters.Add(new SqlParameter("@Photo", SqlDbType.VarBinary, -1)
//                {
//                    Value = member.Photo != null ? (object)Person.ImageToByteArray(member.Photo) : DBNull.Value
//                });

//                // Add output parameter
//                var outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit)
//                {
//                    Direction = ParameterDirection.Output
//                };
//                command.Parameters.Add(outputParam);
//            },
//            command =>
//            {
//                // Read output parameter after execution
//                return Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
//            });
//        }


//        public bool DeleteMember(int memberId)
//        {
//            return ExecuteNonQuery("spDeleteMember", command =>
//            {
//                command.Parameters.AddWithValue("@MemberID", memberId);
//            });
//        }
//        public Member GetMemberByID(int memberId)
//        {
//            return GetAllMembers().FirstOrDefault(m => m.ID == memberId);
//        }
//        //public Member GetMemberByID(int memberId)
//        //{
//        //    return GetById("SELECT * FROM Members WHERE MemberID = @ID", memberId, reader => new Member
//        //    {
//        //        ID = Convert.ToInt32(reader["MemberID"]),
//        //        FirstName = reader["FirstName"].ToString(),
//        //        LastName = reader["LastName"].ToString(),
//        //        Gender = reader["Gender"].ToString(),
//        //        Bod = (DateTime)(reader["BirthDate"] != DBNull.Value ? Convert.ToDateTime(reader["BirthDate"]) : (DateTime?)null),
//        //        Province = reader["Province"].ToString(),
//        //        Khann = reader["Khann"].ToString(),
//        //        Sangkat = reader["Sangkat"].ToString(),
//        //        PhoneNumber = reader["PhoneNumber"].ToString()
//        //    });
//        //}

//        public List<Member> SearchMembers(string searchText)
//        {
//            return GetAll($"SELECT * FROM Members WHERE FirstName LIKE @Search OR LastName LIKE @Search", reader => new Member
//            {
//                ID = Convert.ToInt32(reader["MemberID"]),
//                FirstName = reader["FirstName"].ToString(),
//                LastName = reader["LastName"].ToString(),
//                Gender = reader["Gender"].ToString(),
//                Bod = (DateTime)(reader["BirthDate"] != DBNull.Value ? Convert.ToDateTime(reader["BirthDate"]) : (DateTime?)null),
//                Province = reader["Province"].ToString(),
//                Khann = reader["Khann"].ToString(),
//                Sangkat = reader["Sangkat"].ToString(),
//                PhoneNumber = reader["PhoneNumber"].ToString()
//            });
//        }
//        public (int TotalCount, int FemaleCount, int MaleCount) GetMemberCounts()
//        {
//            int totalCount = 0;
//            int femaleCount = 0;
//            int maleCount = 0;

//            string query = @"Select * from fnGetMemberCounts()";

//            using (SqlConnection connection = Helper.OpenConnection())
//            using (SqlCommand command = new SqlCommand(query, connection))
//            using (SqlDataReader reader = command.ExecuteReader())
//            {
//                if (reader.Read())
//                {
//                    totalCount = reader["TotalCount"] != DBNull.Value ? Convert.ToInt32(reader["TotalCount"]) : 0;
//                    femaleCount = reader["FemaleCount"] != DBNull.Value ? Convert.ToInt32(reader["FemaleCount"]) : 0;
//                    maleCount = reader["MaleCount"] != DBNull.Value ? Convert.ToInt32(reader["MaleCount"]) : 0;
//                }
//            }

//            return (totalCount, femaleCount, maleCount);
//        }
//    }
//}

using Microsoft.Data.SqlClient;
using ProjectLibrary.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace ProjectLibrary.Repositories
{
    public class MemberRepository
    {
        public List<Member> GetAllMembers()
        {
            List<Member> members = new List<Member>();
            string query = "SELECT * FROM vGetAllMembers";

            try
            {
                using (SqlCommand command = new SqlCommand(query, Helper.Connection))
                {
                    command.CommandType = CommandType.Text;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            members.Add(new Member
                            {
                                ID = Convert.ToInt32(reader["MemberID"]),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Gender = reader["Sex"].ToString(),
                                Bod = (DateTime)(reader["BirthDate"] != DBNull.Value ? Convert.ToDateTime(reader["BirthDate"]) : (DateTime?)null),
                                Province = reader["Province"].ToString(),
                                Khann = reader["Khann"].ToString(),
                                Sangkat = reader["Sangkat"].ToString(),
                                PhoneNumber = reader["PhoneNumber"].ToString(),
                                Photo = reader["Photo"] != DBNull.Value ? Person.ByteArrayToImage((byte[])reader["Photo"]) : null
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error Fetching Members: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return members;
        }
        public bool AddMember(Member member, byte[] photo)
        {
            bool isSuccess = false;
            //byte[] photoData = member.Photo != null ? Person.ImageToByteArray(member.Photo) : null;

            try
            {
                using (SqlCommand command = new SqlCommand("spInsertMember", Helper.Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@FirstName", member.FirstName));
                    command.Parameters.Add(new SqlParameter("@LastName", member.LastName));
                    command.Parameters.Add(new SqlParameter("@Sex", member.Gender));
                    command.Parameters.Add(new SqlParameter("@BirthDate", member.Bod));
                    command.Parameters.Add(new SqlParameter("@Sangkat", member.Sangkat));
                    command.Parameters.Add(new SqlParameter("@Khann", member.Khann));
                    command.Parameters.Add(new SqlParameter("@Province", member.Province));
                    command.Parameters.Add(new SqlParameter("@PhoneNumber", member.PhoneNumber));
                    command.Parameters.AddWithValue("@Photo", member.Photo != null ? (object)Person.ImageToByteArray(member.Photo) : DBNull.Value);
                    //command.Parameters.Add(new SqlParameter("@Photo", (object)photo ?? DBNull.Value));

                    SqlParameter outputParam = new SqlParameter("@OutputMessage", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(outputParam);

                    command.ExecuteNonQuery();
                    isSuccess = Convert.ToBoolean(command.Parameters["@OutputMessage"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error Adding Member: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSuccess;
        }
        public Member GetMemberByID(int memberId)
        {
            return GetAllMembers().FirstOrDefault(m => m.ID == memberId);
        }
        public bool UpdateMember(Member member, byte[] photo)
        {
            bool isSuccess = false;

            try
            {
                using (SqlCommand command = new SqlCommand("spUpdateMember", Helper.Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@MemberID", member.ID));
                    command.Parameters.Add(new SqlParameter("@FirstName", member.FirstName));
                    command.Parameters.Add(new SqlParameter("@LastName", member.LastName));
                    command.Parameters.Add(new SqlParameter("@Sex", member.Gender));
                    command.Parameters.Add(new SqlParameter("@BirthDate", member.Bod));
                    command.Parameters.Add(new SqlParameter("@Sangkat", member.Sangkat));
                    command.Parameters.Add(new SqlParameter("@Khann", member.Khann));
                    command.Parameters.Add(new SqlParameter("@Province", member.Province));
                    command.Parameters.Add(new SqlParameter("@PhoneNumber", member.PhoneNumber));
                    command.Parameters.AddWithValue("@Photo", member.Photo != null ? (object)Person.ImageToByteArray(member.Photo) : DBNull.Value);
                    //command.Parameters.Add(new SqlParameter("@Photo", (object)photo ?? DBNull.Value));

                    SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit) { Direction = ParameterDirection.Output };
                    command.Parameters.Add(outputParam);

                    command.ExecuteNonQuery();
                    isSuccess = Convert.ToBoolean(command.Parameters["@isSuccess"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error Updating Member: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSuccess;
        }
        public bool DeleteMember(int memberId)
        {
            bool isSuccess = false;

            using (SqlCommand command = new SqlCommand("spDeleteMember", Helper.Connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@MemberID", memberId);

                SqlParameter outputParam = new SqlParameter("@isSuccess", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputParam);

                command.ExecuteNonQuery();

                isSuccess = Convert.ToBoolean(outputParam.Value);
            }

            return isSuccess;
        }
        public (int TotalCount, int FemaleCount, int MaleCount) GetMemberCounts()
        {
            int totalCount = 0;
            int femaleCount = 0;
            int maleCount = 0;

            string query = @"Select * from fnGetMemberCounts()";

            using (SqlCommand command = new SqlCommand(query, Helper.Connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    totalCount = reader["TotalCount"] != DBNull.Value ? Convert.ToInt32(reader["TotalCount"]) : 0;
                    femaleCount = reader["FemaleCount"] != DBNull.Value ? Convert.ToInt32(reader["FemaleCount"]) : 0;
                    maleCount = reader["MaleCount"] != DBNull.Value ? Convert.ToInt32(reader["MaleCount"]) : 0;
                }
            }

            return (totalCount, femaleCount, maleCount);
        }
    }
}
