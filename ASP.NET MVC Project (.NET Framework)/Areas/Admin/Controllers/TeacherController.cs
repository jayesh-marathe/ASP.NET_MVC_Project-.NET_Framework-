using ASP.NET_MVC_Project__.NET_Framework_.Filters;
using ASP.NET_MVC_Project__.NET_Framework_.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ASP.NET_MVC_Project__.NET_Framework_.Areas.Admin.Controllers
{
    [AdminFilter]
    public class TeacherController : Controller
    {
        // GET: Admin/Teacher
      
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString);

        public ActionResult Index()
        {
            List<TeacherModel> list = new List<TeacherModel>();

            con.Open();
            SqlCommand cmd = new SqlCommand("sp_Teacher_Select", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new TeacherModel
                {
                    TeacherId = Convert.ToInt32(dr["TeacherId"]),
                    Name = dr["Name"].ToString(),
                    Email = dr["Email"].ToString(),
                    IsAdmin = Convert.ToBoolean(dr["IsAdmin"])
                });
            }

            con.Close();
            return View(list);
        }

        public ActionResult Create()
            {
                return View();
            }

        [HttpPost]
        public ActionResult Create(TeacherModel m)
        {
            if (ModelState.IsValid)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_Teacher_Insert", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", m.Name);
                cmd.Parameters.AddWithValue("@Email", m.Email);
                cmd.Parameters.AddWithValue("@Password",
                    Helpers.CryptoHelper.HashPassword(m.Password));
                cmd.Parameters.AddWithValue("@IsAdmin", m.IsAdmin);

                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Index");
            }

            return View(m);
        }

        public ActionResult Delete(int id)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("sp_Teacher_Delete", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }



        public ActionResult Edit(int id)
        {
            TeacherModel m = new TeacherModel();

            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Teachers WHERE TeacherId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                m.TeacherId = Convert.ToInt32(dr["TeacherId"]);
                m.Name = dr["Name"].ToString();
                m.Email = dr["Email"].ToString();
                m.IsAdmin = Convert.ToBoolean(dr["IsAdmin"]);
            }

            con.Close();
            return View(m);
        }



        [HttpPost]
        public ActionResult Edit(TeacherModel m)
        {
            if (ModelState.IsValid)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_Teacher_Update", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", m.TeacherId);
                cmd.Parameters.AddWithValue("@Name", m.Name);
                cmd.Parameters.AddWithValue("@Email", m.Email);
                cmd.Parameters.AddWithValue("@Password",
                    Helpers.CryptoHelper.HashPassword(m.Password));
                cmd.Parameters.AddWithValue("@IsAdmin", m.IsAdmin);

                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Index");
            }

            return View(m);
        }



    }
    }
