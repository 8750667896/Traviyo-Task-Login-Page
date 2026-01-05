using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Mvc;

namespace TraviyoTaskLoginPage.Controllers
{
    public class RoleController : Controller
    {
        string conStr = ConfigurationManager.ConnectionStrings["abc"].ConnectionString;

        
        public ActionResult AddRole()
        {
            return View();
        }

        
        public JsonResult ShowEmployee()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GetAll");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);

                return Json(JsonConvert.SerializeObject(dt), JsonRequestBehavior.AllowGet);
            }
        }

        
        public JsonResult ShowRoles()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procRole", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Action", "GetAll");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);

                return Json(JsonConvert.SerializeObject(dt), JsonRequestBehavior.AllowGet);
            }
        }

        
        [HttpPost]
        public JsonResult AssignRole(int empid, List<int> roleid)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                foreach (int r in roleid)
                {
                    SqlCommand cmd = new SqlCommand("procEmployeeRole", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Action", "AssignRole");
                    cmd.Parameters.AddWithValue("@EmpId", empid);
                    cmd.Parameters.AddWithValue("@RoleId", r);
                    cmd.ExecuteNonQuery();
                }

                return Json(new
                {
                    success = true,
                    message = "Roles Assigned Successfully"
                });
            }
        }

        
        public ActionResult AssignRoleForNew(int empId)
        {
            ViewBag.EmpId = empId;
            return View();
        }
    }
}
