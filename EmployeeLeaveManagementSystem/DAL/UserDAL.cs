using EmployeeLeaveManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeLeaveManagementSystem.DAL
{
    public class UserDAL
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public bool RegisterUser(User user)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_RegisterUser_U", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@U_Name", SqlDbType.NVarChar, 100).Value = user.Name;
                        cmd.Parameters.Add("@U_Role", SqlDbType.NVarChar, 10).Value = user.Role ?? (object)DBNull.Value;
                        cmd.Parameters.Add("@U_Email", SqlDbType.NVarChar, 50).Value = user.Email;
                        cmd.Parameters.Add("@U_Password", SqlDbType.NVarChar, 50).Value = user.Password;
                        cmd.Parameters.Add("@U_Phone", SqlDbType.NVarChar, 20).Value = (object)user.Phone ?? DBNull.Value;
                        cmd.Parameters.Add("@U_CreatedDate", SqlDbType.DateTime2).Value = user.CreatedDate;
                        cmd.Parameters.Add("@U_IsActive", SqlDbType.Bit).Value = user.IsActive;

                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception if needed
                return false;
            }
        }

        public User LoginUser(string email, string password)
        {
            User user = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_LoginUser_U", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@U_Email", SqlDbType.NVarChar, 50).Value = email;
                        cmd.Parameters.Add("@U_Password", SqlDbType.NVarChar, 256).Value = password;

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                user = new User
                                {
                                    Id = Convert.ToInt32(reader["U_Id"]),
                                    Name = reader["U_Name"].ToString(),
                                    Role = reader["U_Role"].ToString(),
                                    Email = reader["U_Email"].ToString(),
                                    IsActive = Convert.ToBoolean(reader["U_IsActive"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception if needed
                user = null;
            }

            return user;
        }
    

        // Get all employees
        public List<User> GetAllEmployees()
        {
            List<User> list = new List<User>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users_U WHERE U_Role='Employee'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new User
                    {
                        Id = Convert.ToInt32(reader["U_Id"]),
                        Name = reader["U_Name"].ToString(),
                        Email = reader["U_Email"].ToString(),
                        Phone = reader["U_Phone"].ToString(),
                        IsActive = Convert.ToBoolean(reader["U_IsActive"])
                    });
                }
            }
            return list;
        }

        // Get user by Id
        public User GetUserById(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users_U WHERE U_Id=@Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new User
                    {
                        Id = Convert.ToInt32(reader["U_Id"]),
                        Name = reader["U_Name"].ToString(),
                        Email = reader["U_Email"].ToString(),
                        Phone = reader["U_Phone"].ToString(),
                        IsActive = Convert.ToBoolean(reader["U_IsActive"])
                    };
                }
            }
            return null;
        }

        // Update user
        public bool UpdateUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Users_U SET 
                             U_Name=@Name, 
                             U_Email=@Email, 
                             U_Phone=@Phone, 
                             U_UpdatedDate=@UpdatedDate
                             WHERE U_Id=@Id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Phone", (object)user.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdatedDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@Id", user.Id);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ToggleUserStatus(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ToggleUserStatus", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@U_Id", id);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();

                    return rows > 0;
                }
            }
        }
    }
}