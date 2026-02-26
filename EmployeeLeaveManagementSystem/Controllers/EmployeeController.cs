using EmployeeLeaveManagementSystem.DAL;
using EmployeeLeaveManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class EmployeeController : Controller
    {
        LeaveDAL leaveDAL = new LeaveDAL();

        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult EmployeeDashboard()
        {
            try
            {
                if (Session["UserId"] == null)
                    return RedirectToAction("Login", "Account");

                int userId = Convert.ToInt32(Session["UserId"]);
                var dashboardData = leaveDAL.GetDashboardCounts(userId);

                ViewBag.UserName = Session["UserName"];

                return View(dashboardData);
            }
            catch (Exception ex)
            {
                // Log the error (ex.Message or use a logging framework)
                ViewBag.ErrorMessage = "Unable to load dashboard. Please try again later.";
                return View("Error"); // Make an Error.cshtml view to display friendly messages
            }
        }

        // GET: Apply Leave
        public ActionResult ApplyForLeave()
        {
            try
            {
                if (Session["UserId"] == null)
                    return RedirectToAction("Login", "Account");

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Unable to load leave application form.";
                return View("Error");
            }
        }

        // POST: Apply Leave
        [HttpPost]
        public ActionResult ApplyForLeave(LeaveDetail leave)
        {
            try
            {
                if (Session["UserId"] == null)
                    return RedirectToAction("Login", "Account");

                if (leave.FromDate > leave.ToDate)
                {
                    ViewBag.Message = "From Date cannot be greater than To Date.";
                    return View();
                }

                leave.UserId = Convert.ToInt32(Session["UserId"]);
                leave.Status = "Pending";
                leave.CreatedDate = DateTime.Now;

                bool result = leaveDAL.ApplyLeave(leave);

                if (result)
                    return RedirectToAction("MyLeaves");

                ViewBag.Message = "Something went wrong while applying for leave.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error occurred: " + ex.Message;
                return View();
            }
        }

        // GET: My Leaves
        public ActionResult MyLeaves()
        {
            try
            {
                if (Session["UserId"] == null)
                    return RedirectToAction("Login", "Account");

                int userId = Convert.ToInt32(Session["UserId"]);
                var leaves = leaveDAL.GetLeavesByUser(userId);

                return View(leaves);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Unable to load your leaves. Please try again later.";
                return View("Error");
            }
        }
    }
}