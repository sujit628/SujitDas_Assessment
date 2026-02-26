using EmployeeLeaveManagementSystem.DAL;
using EmployeeLeaveManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace EmployeeLeaveManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        UserDAL userDAL = new UserDAL();

        // GET: Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public ActionResult Register(User user)
        {
            try
            {
                user.CreatedDate = DateTime.Now;
                user.IsActive = true;
                user.Role = "Employee";

                // TODO: Hash password here if needed
                user.Password = user.Password;

                bool result = userDAL.RegisterUser(user);

                if (result)
                    return RedirectToAction("Login");

                ViewBag.Message = "Registration failed. Please try again.";
                return View();
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                ViewBag.Message = "An error occurred while registering: " + ex.Message;
                return View();
            }
        }

        // GET: Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public ActionResult Login(string email, string password, bool rememberMe = false)
        {
            try
            {
                
                User user = userDAL.LoginUser(email, password);

                if (user != null)
                {
                    // SESSION
                    Session["UserId"] = user.Id;
                    Session["UserName"] = user.Name;
                    Session["UserRole"] = user.Role;

                    // COOKIE (Remember Me)
                    if (rememberMe)
                    {
                        HttpCookie cookie = new HttpCookie("UserLogin");
                        cookie["UserId"] = user.Id.ToString();
                        cookie["UserName"] = user.Name;
                        cookie.Expires = DateTime.Now.AddDays(7);
                        Response.Cookies.Add(cookie);
                    }

                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("AdminDashboard", "Admin");
                    }
                    else
                    {
                        return RedirectToAction("EmployeeDashboard", "Employee");
                    }
                }

                ViewBag.Message = "Invalid Email or Password";
                return View();
            }
            catch (Exception ex)
            {
                // Log exception here if needed
                ViewBag.Message = "An error occurred while logging in: " + ex.Message;
                return View();
            }
        }

        // LOGOUT
        public ActionResult Logout()
        {
            try
            {
                // Clear Session
                Session.Clear();
                Session.Abandon();

                // Remove Forms Authentication (if used)
                FormsAuthentication.SignOut();

                // Clear all cookies
                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-1);
                }

                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "An error occurred while logging out: " + ex.Message;
                return View("Error"); 
            }
        }
    }
}