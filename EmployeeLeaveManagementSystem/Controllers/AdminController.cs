using EmployeeLeaveManagementSystem.DAL;
using EmployeeLeaveManagementSystem.Models;
using System;
using System.Web.Mvc;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        LeaveDAL leaveDAL = new LeaveDAL();
        UserDAL userDAL = new UserDAL();
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }

        // Admin Dashboard - View All Leave Requests
        public ActionResult LeaveRequests()
        {
            try
            {
                if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
                    return RedirectToAction("Login", "Account");

                var leaves = leaveDAL.GetAllLeaves();
                return View(leaves);
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                ViewBag.ErrorMessage = "Unable to load leave requests. " + ex.Message;
                return View("General"); // Use your existing General.cshtml
            }
        }

        // Approve Leave
        public ActionResult Approve(int id)
        {
            try
            {
                if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
                    return RedirectToAction("Login", "Account");

                int adminId = Convert.ToInt32(Session["UserId"]);
                bool success = leaveDAL.UpdateLeaveStatus(id, "Approved", adminId);

                if (!success)
                {
                    ViewBag.ErrorMessage = "Could not approve the leave. Leave may not exist.";
                    return View("NotFound"); // Use NotFound.cshtml if leave id invalid
                }

                return RedirectToAction("AdminDashboard");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error approving leave: " + ex.Message;
                return View("General");
            }
        }

        // Reject Leave
        public ActionResult Reject(int id)
        {
            try
            {
                if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
                    return RedirectToAction("Login", "Account");

                int adminId = Convert.ToInt32(Session["UserId"]);
                bool success = leaveDAL.UpdateLeaveStatus(id, "Rejected", adminId);

                if (!success)
                {
                    ViewBag.ErrorMessage = "Could not reject the leave. Leave may not exist.";
                    return View("NotFound");
                }

                return RedirectToAction("AdminDashboard");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error rejecting leave: " + ex.Message;
                return View("General");
            }
        }

        // Admin Dashboard
        public ActionResult AdminDashboard(string status)
        {
            try
            {
                if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Admin")
                    return RedirectToAction("Login", "Account");

                var model = leaveDAL.GetAdminDashboardCounts();
                model.LeaveList = leaveDAL.GetAllLeaves(status);
                model.SelectedStatus = status;

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Unable to load dashboard: " + ex.Message;
                return View("General");
            }
        }

        // List all employees
        public ActionResult Employees()
        {
            if (Session["UserRole"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            var employees = userDAL.GetAllEmployees();
            return View(employees);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveEmployee(User user)
        {
            if (user.Id == 0)
            {
                // ADD
                user.Role = "Employee";
                user.IsActive = true;
                user.CreatedDate = DateTime.Now;
                user.Password = HashPassword(user.Password);

                userDAL.RegisterUser(user);
            }
            else
            {
                // EDIT
                user.UpdatedDate = DateTime.Now;
                userDAL.UpdateUser(user);
            }

            return RedirectToAction("Employees");
        }

        [HttpPost]
        public JsonResult ToggleUserStatus(int id)
        {
            if (Session["UserRole"]?.ToString() != "Admin")
                return Json(new { success = false });

            bool result = userDAL.ToggleUserStatus(id);

            if (result)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // Hash function for password
        private string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }
}