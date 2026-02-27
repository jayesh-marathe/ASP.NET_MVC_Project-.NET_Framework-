using ASP.NET_MVC_Project__.NET_Framework_.Filters;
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
    [AuthFilter]
    [LogFilter]
    public class StudentController : Controller
    {
        SqlConnection con = new SqlConnection(
            ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString);

        public ActionResult Index()
        {
            List<StudentModel> list = new List<StudentModel>();

            con.Open();
            SqlCommand cmd = new SqlCommand("sp_Student_Select", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@TeacherId", Session["teacher"]);

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new StudentModel
                {
                    StudentId = Convert.ToInt32(dr["StudentId"]),
                    Name = dr["Name"].ToString(),
                    Age = Convert.ToInt32(dr["Age"]),
                    City = dr["City"].ToString()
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
        public ActionResult Create(StudentModel m)
        {
            if (ModelState.IsValid)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_Student_Insert", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", m.Name);
                cmd.Parameters.AddWithValue("@Age", m.Age);
                cmd.Parameters.AddWithValue("@City", m.City);
                cmd.Parameters.AddWithValue("@TeacherId", Session["teacher"]);

                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Index");
            }

            return View();
        }

        public ActionResult Edit(int id)
        {
            StudentModel m = new StudentModel();

            con.Open();
            SqlCommand cmd = new SqlCommand(
                "select * from Students where StudentId=@id", con);
            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                m.StudentId = Convert.ToInt32(dr["StudentId"]);
                m.Name = dr["Name"].ToString();
                m.Age = Convert.ToInt32(dr["Age"]);
                m.City = dr["City"].ToString();
            }

            con.Close();
            return View(m);
        }

        [HttpPost]
        public ActionResult Edit(StudentModel m)
        {
            if (ModelState.IsValid)
            {
                con.Open();

                SqlCommand cmd = new SqlCommand("sp_Student_Update", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", m.StudentId);
                cmd.Parameters.AddWithValue("@Name", m.Name);
                cmd.Parameters.AddWithValue("@Age", m.Age);
                cmd.Parameters.AddWithValue("@City", m.City);

                cmd.ExecuteNonQuery();
                con.Close();

                return RedirectToAction("Index");
            }

            return View(m);
        }

   
        public ActionResult Delete(int id)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("sp_Student_Delete", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("Index");
        }
    }
}