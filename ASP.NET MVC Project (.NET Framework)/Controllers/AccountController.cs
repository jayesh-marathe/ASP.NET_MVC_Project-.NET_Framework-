using ASP.NET_MVC_Project__.NET_Framework_.Helpers;
using ASP.NET_MVC_Project__.NET_Framework_.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ASP.NET_MVC_Project__.NET_Framework_.Controllers
{
    public class AccountController : Controller
    {
        // GET: Account
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString);

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(TeacherModel m)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_Teacher_Login", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Email", m.Email);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                string dbPass = dr["Password"].ToString();
                string inputPass = CryptoHelper.HashPassword(m.Password);

                if (dbPass == inputPass)
                {
                    Session["teacher"] = dr["TeacherId"].ToString();
                    Session["admin"] = dr["IsAdmin"].ToString();
                    Session["name"] = dr["Name"].ToString();

                    bool isAdmin = Convert.ToBoolean(dr["IsAdmin"]);

                    if (isAdmin)
                    {
                        return RedirectToAction("Index", "Teacher", new { area = "Admin" });
                    }
                    else
                    {
                        return RedirectToAction("Index", "Student");
                    }
                }
            }

            ViewBag.msg = "Invalid login";
            con.Close();
            return View();
        }

        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(TeacherModel m)
        {
            if (ModelState.IsValid)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_Teacher_Insert", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", m.Name);
                cmd.Parameters.AddWithValue("@Email", m.Email);
                cmd.Parameters.AddWithValue("@Password",
                    CryptoHelper.HashPassword(m.Password));
                cmd.Parameters.AddWithValue("@IsAdmin", false);

                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Login");
            }

            return View();
        }

        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}