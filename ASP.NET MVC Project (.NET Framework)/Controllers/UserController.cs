using ASP.NET_MVC_Project__.NET_Framework_.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace ASP.NET_MVC_Project__.NET_Framework_.Controllers
{
    public class UserController : Controller
    {
        string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        public ActionResult Index()
        {
            List<UserModel> list = new List<UserModel>();

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_User_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    UserModel u = new UserModel();
                    u.Id = Convert.ToInt32(dr["Id"]);
                    u.Name = dr["Name"].ToString();
                    u.Email = dr["Email"].ToString();
                    u.Gender = dr["Gender"].ToString();
                    u.Country = dr["Country"].ToString();
                    list.Add(u);
                }
            }

            return View(list);
        }



        public ActionResult Create(int? id)
        {
            UserModel u = new UserModel();

            if (id != null)
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    SqlCommand cmd = new SqlCommand("sp_User_SelectById", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        u.Id = Convert.ToInt32(dr["Id"]);
                        u.Name = dr["Name"].ToString();
                        u.Email = dr["Email"].ToString();
                        u.Password = dr["Password"].ToString();
                        u.Gender = dr["Gender"].ToString();
                        u.Hobbies = dr["Hobbies"].ToString();
                        u.Country = dr["Country"].ToString();
                        u.About = dr["About"].ToString();
                    }
                }
            }

            return View(u);
        }



        [HttpPost]
        public ActionResult Create(UserModel data, string[] Hobbies)
        {
            string hobbyData = "";

            if (Hobbies != null)
                hobbyData = string.Join(",", Hobbies);

            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd;

                if (data.Id == 0)
                {
                    cmd = new SqlCommand("sp_User_Insert", con);
                }
                else
                {
                    cmd = new SqlCommand("sp_User_Update", con);
                    cmd.Parameters.AddWithValue("@Id", data.Id);
                }

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", data.Name);
                cmd.Parameters.AddWithValue("@Email", data.Email);
                cmd.Parameters.AddWithValue("@Password", data.Password);
                cmd.Parameters.AddWithValue("@Gender", data.Gender);
                cmd.Parameters.AddWithValue("@Hobbies", hobbyData);
                cmd.Parameters.AddWithValue("@Country", data.Country);
                cmd.Parameters.AddWithValue("@About", data.About);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }



        public ActionResult Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("sp_User_Delete", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}