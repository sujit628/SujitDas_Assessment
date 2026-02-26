using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using EmployeeLeaveManagementSystem.Models;

namespace EmployeeLeaveManagementSystem.DAL
{
    public class LeaveDAL
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public bool ApplyLeave(LeaveDetail leave)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ApplyLeave", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add("@L_Reason", SqlDbType.NVarChar, 500).Value = leave.Reason;
                        cmd.Parameters.Add("@L_FromDate", SqlDbType.Date).Value = leave.FromDate;
                        cmd.Parameters.Add("@L_ToDate", SqlDbType.Date).Value = leave.ToDate;
                        cmd.Parameters.Add("@L_UserId", SqlDbType.Int).Value = leave.UserId;
                        cmd.Parameters.Add("@L_Status", SqlDbType.NVarChar, 20).Value = leave.Status;
                        cmd.Parameters.Add("@L_CreatedDate", SqlDbType.DateTime2).Value = leave.CreatedDate;

                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<LeaveDetail> GetLeavesByUser(int userId)
        {
            List<LeaveDetail> list = new List<LeaveDetail>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetLeavesByUser", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@L_UserId", SqlDbType.Int).Value = userId;

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new LeaveDetail
                                {
                                    Id = Convert.ToInt32(reader["L_Id"]),
                                    Reason = reader["L_Reason"].ToString(),
                                    FromDate = Convert.ToDateTime(reader["L_FromDate"]),
                                    ToDate = Convert.ToDateTime(reader["L_ToDate"]),
                                    UserId = Convert.ToInt32(reader["L_UserId"]),
                                    Status = reader["L_Status"].ToString(),
                                    CreatedDate = Convert.ToDateTime(reader["L_CreatedDate"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
            }

            return list;
        }

        public DashboardViewModel GetDashboardCounts(int userId)
        {
            DashboardViewModel model = new DashboardViewModel();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetLeaveDashboardCount", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@L_UserId", SqlDbType.Int).Value = userId;

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                model.TotalLeaves = reader["TotalLeaves"] != DBNull.Value ? Convert.ToInt32(reader["TotalLeaves"]) : 0;
                                model.PendingLeaves = reader["PendingLeaves"] != DBNull.Value ? Convert.ToInt32(reader["PendingLeaves"]) : 0;
                                model.ApprovedLeaves = reader["ApprovedLeaves"] != DBNull.Value ? Convert.ToInt32(reader["ApprovedLeaves"]) : 0;
                                model.RejectedLeaves = reader["RejectedLeaves"] != DBNull.Value ? Convert.ToInt32(reader["RejectedLeaves"]) : 0;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
            }

            return model;
        }

        public List<LeaveDetail> GetAllLeaves()
        {
            List<LeaveDetail> list = new List<LeaveDetail>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetAllLeaves", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new LeaveDetail
                                {
                                    Id = Convert.ToInt32(reader["L_Id"]),
                                    Reason = reader["L_Reason"].ToString(),
                                    FromDate = Convert.ToDateTime(reader["L_FromDate"]),
                                    ToDate = Convert.ToDateTime(reader["L_ToDate"]),
                                    Status = reader["L_Status"].ToString(),
                                    UserName = reader["U_Name"].ToString(),
                                    CreatedDate = Convert.ToDateTime(reader["L_CreatedDate"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
            }

            return list;
        }

        public bool UpdateLeaveStatus(int leaveId, string status, int approvedBy)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_UpdateLeaveStatus", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@L_Id", leaveId);
                        cmd.Parameters.AddWithValue("@L_Status", status);
                        cmd.Parameters.AddWithValue("@L_ApprovedBy", approvedBy);
                        cmd.Parameters.AddWithValue("@L_UpdatedDate", DateTime.Now);

                        conn.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
                return false;
            }
        }

        public AdminDashboardViewModel GetAdminDashboardCounts()
        {
            AdminDashboardViewModel model = new AdminDashboardViewModel();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_AdminLeaveDashboardCount", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                model.TotalLeaves = Convert.ToInt32(reader["TotalLeaves"]);
                                model.PendingLeaves = Convert.ToInt32(reader["PendingLeaves"]);
                                model.ApprovedLeaves = Convert.ToInt32(reader["ApprovedLeaves"]);
                                model.RejectedLeaves = Convert.ToInt32(reader["RejectedLeaves"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
            }

            return model;
        }

        public List<LeaveDetail> GetAllLeaves(string status = null)
        {
            List<LeaveDetail> list = new List<LeaveDetail>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_GetAllLeaves", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (string.IsNullOrEmpty(status))
                            cmd.Parameters.AddWithValue("@Status", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@Status", status);

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                list.Add(new LeaveDetail
                                {
                                    Id = Convert.ToInt32(reader["L_Id"]),
                                    Reason = reader["L_Reason"].ToString(),
                                    FromDate = Convert.ToDateTime(reader["L_FromDate"]),
                                    ToDate = Convert.ToDateTime(reader["L_ToDate"]),
                                    Status = reader["L_Status"].ToString(),
                                    UserName = reader["U_Name"].ToString(),
                                    CreatedDate = Convert.ToDateTime(reader["L_CreatedDate"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log exception
            }

            return list;
        }
    }
}