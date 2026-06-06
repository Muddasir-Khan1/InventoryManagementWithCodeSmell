using InventoryManagementSystem_v1.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class AccountController : Controller
    {
        // CODE SMELL: controller talks to the database directly (no AccountService)
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["User"] = user.Username;
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ForgotPassword(string username)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                ViewBag.Error = "Username not found";
                return View();
            }

            // CODE SMELL: token generation logic inside the controller
            user.ResetToken = Guid.NewGuid().ToString();
            user.TokenExpiry = DateTime.Now.AddMinutes(15);
            db.SaveChanges();
            string token = user.ResetToken;

            ViewBag.Message = "Use this link to reset your password:";
            ViewBag.Link = Url.Action("ResetPassword", "Account", new { token = token }, Request.Url.Scheme);
            return View();
        }

        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.TokenExpiry > DateTime.Now);
            if (user == null)
            {
                ViewBag.Error = "Invalid or expired token";
                return View("ForgotPassword");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public ActionResult ResetPassword(string token, string newPassword)
        {
            // CODE SMELL: password reset logic inside the controller
            var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.TokenExpiry > DateTime.Now);
            if (user == null)
            {
                ViewBag.Error = "Invalid or expired token";
                return View("ForgotPassword");
            }

            user.Password = newPassword; // CODE SMELL: plain-text password
            user.ResetToken = null;
            user.TokenExpiry = null;
            db.SaveChanges();

            return RedirectToAction("Login");
        }
    }
}
