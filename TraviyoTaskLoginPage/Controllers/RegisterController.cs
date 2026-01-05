using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using TraviyoTaskLoginPage.Models;

namespace TraviyoTaskLoginPage.Controllers
{
    public class RegisterController : Controller
    {
        string conStr = ConfigurationManager.ConnectionStrings["abc"].ConnectionString;
        public ActionResult AddEmployee()
        {
            return View();
        }

        [HttpPost]
        public JsonResult RegisterEmployee(tblEmployees obj)
        {
            int newEmpId = 0;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "Insert");
                cmd.Parameters.AddWithValue("@EmpName", obj.Name);
                cmd.Parameters.AddWithValue("@EmpEmail", obj.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", Common.PasswordHelper.Hash(obj.Password));
                cmd.Parameters.AddWithValue("@EmpDepartment", obj.Department);

                con.Open();
                newEmpId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return Json(new
            {
                success = true,
                empId = newEmpId,
                message = "Employee registered successfully"
            });
        }




        public JsonResult ShowDepartment()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "ShowDepartment");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);
                var data = JsonConvert.SerializeObject(dt);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult ShowRoles()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "ShowRoles");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);
                var data = JsonConvert.SerializeObject(dt);
                return Json(data, JsonRequestBehavior.AllowGet);
            }
        }



    }
}