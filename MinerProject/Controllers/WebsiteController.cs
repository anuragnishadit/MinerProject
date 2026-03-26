using Microsoft.AspNetCore.Mvc;
using MinerProject.Models;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Diagnostics.Eventing.Reader;


namespace MinerProject.Controllers
{
    public class WebsiteController : Controller
    {
        DatabaseConnection _connection;

        public WebsiteController(DatabaseConnection connection)
        {
            _connection = connection;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Medicine()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ContactUs(IFormCollection form)
        {
            string a = form["name"];
            string b = form["email"];
            string c = form["message"];
            string cmd = "insert into Contact(name,email,message)values('" + a + "','" + b + "','" + c + "')";

            if (_connection.ExecuteIUD(cmd))
            {
                TempData["msg"] = "Data Inserted";
                return RedirectToAction("Contact");
            }
            else
            {
                TempData["msg"] = "Inserted Error";
                return RedirectToAction("Contact");
            }
        }
        public IActionResult ContactData()
        {
            string cmd = "select * from Contact";
            DataTable dt = _connection.ExecuteSelect(cmd);
            return View(dt);
        }

        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SaveData(IFormCollection form)
        {
            string a = form["name"];
            string b = form["email"];
            string c = form["password"];
            string d = form["confirmpassword"];
            string cmd = "insert into SignUp(name,email,password,confirmpassword)values('" + a + "','" + b + "','" + c + "','" + d + "')";
            if(_connection.ExecuteIUD(cmd))
            {
                TempData["msg"] = "Data Inserted";
                return RedirectToAction("Login");
            }
            else
            {
                TempData["msg"] = "Insert Error";
                return RedirectToAction("SignUp");
            }
        }
        public IActionResult ShowData()
        {
            string cmd = "select * from SignUp";
            DataTable dt = _connection.ExecuteSelect(cmd);
            return View(dt);
        }
        public IActionResult DeleteData(int id)
        {
            string cmd = "delete from SignUp where id = '" + id + "'";
            if (_connection.ExecuteIUD(cmd))
            {
                return RedirectToAction("ShowData");
            }
            else
            {
                return Content("Something went wrong");
            }
        }
        public IActionResult EditData(int id)
        {
            string cmd = "select * from SignUp where id = '" + id + "'";
            DataTable dt = _connection.ExecuteSelect(cmd);
            return View(dt);
        }
        public IActionResult UpDateData(IFormCollection form)
        {
            string a = form["id"];
            string b = form["name"];
            string c = form["email"];
            string d = form["password"];
            string e = form["confirmPassword"];
            string cmd = "update SignUp set name = '" + b + "',email='" + c + "';password ='" + d + "',confirmPassword ='" + e + "' where id='" + a + "'";
            if (_connection.ExecuteIUD(cmd))
            {
                return RedirectToAction("ShowData");

            }
            else
            {
                return Content("Something Went Wrong");
            }
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Logincode(IFormCollection form)
        {
            string a = form["email"];
            string b = form["password"];
            string cmd = "Select * from SignUp where email = '" + a + "' and password = '" + b + "'";
            DataTable dt = _connection.ExecuteSelect(cmd);
            if (dt.Rows.Count > 0)
            {
                HttpContext.Session.SetString("user", a);
                return RedirectToAction("LoginProfile");
            }
            else
            {
                return Content("Email Id and Password Incorrect");
            }
        }
        public IActionResult Logout(int id)
        {
            HttpContext.Session.Remove("user");
            return RedirectToAction("Index");
        }
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(IFormCollection form)
        {
            string a = form["pass1"];
            string b = form["pass2"];
            string c = form["pass3"];

            string d = HttpContext.Session.GetString("user");
            string cmd1 = "Select * from SignUp where email = '" + d + "' ";
            DataTable dt = _connection.ExecuteSelect(cmd1);
            if (dt.Rows[0]["password"].ToString().Equals(a))
            {
                if (b.Equals(c))
                {
                    string cmd2 = "update SignUp set password = '" + b + "' where email = '" + d + "'";
                    if (_connection.ExecuteIUD(cmd2))
                    {
                        TempData["msg"] = "Password Change";
                        return RedirectToAction("ShowData");
                    }
                    else
                    {
                        TempData["msg"] = "Password Change Error";
                        return RedirectToAction("ChangePassword");
                    }

                }
                else
                {
                    TempData["msg"] = "Not Matched New Password and Confirm Password";
                    return RedirectToAction("ChangePassword");
                }
            }
            else
            {
                TempData["msg"] = "Old Password Incorrect";
                return RedirectToAction("ChangePassword");
            }
        }
        public IActionResult LoginProfile()
        {
            if (HttpContext.Session.GetString("user") == null)
            {
                return RedirectToAction("login");
            }
            ViewBag.user = HttpContext.Session.GetString("user");
            string a = HttpContext.Session.GetString("user");
            string cmd = "Select * from SignUp where email = '" + a + "'";
            DataTable dt = _connection.ExecuteSelect(cmd);
            return View(dt);

        }
        public IActionResult BookNow()
        {
            return View();
        }
        [HttpPost]
        public IActionResult BookNow(IFormCollection form)
        {
            string a = form["name"];
            string b = form["phone"];
            string c = form["email"];
            string d = form["product"];
            string e = form["quantity"];
            string f = form["address"];
            string g = form["payment"];

            string cmd = "insert into BookNow(name,phone,email,product,quantity,address,payment)values('" + a + "','" + b + "','" + c + "','" + d + "','" + e + "','" + f + "','" + g + "')";

            if(_connection.ExecuteIUD(cmd))
            {
                TempData["msg"] = "Thank You !\r\nYour order has been placed successfully.\r\nWe’ll notify you once it’s shipped.";
                return RedirectToAction("Medicine");
            }
            else
            {
                TempData["msg"] = "Inserted Error";
                return RedirectToAction("BookNow");
            }

        }
        public IActionResult BookNowData()
        {
            string cmd = "select * from BookNow";
            DataTable dt = _connection.ExecuteSelect(cmd);
            return View(dt);
        }
     
       
    }
}
