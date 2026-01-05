using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;

namespace TraviyoTaskLoginPage.Controllers
{
    public class AdminController : Controller
    {
        string conStr = ConfigurationManager.ConnectionStrings["abc"].ConnectionString;

        public ActionResult Dashboard()
        {

            if (Session["Roles"] == null || !((List<string>)Session["Roles"]).Contains("Admin"))
                return RedirectToAction("LoginEmployee", "Login");

            return View();
        }


        public JsonResult GetAllEmployees()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
            SELECT 
                e.empid,
                e.empname,
                e.empemail,
                d.deptname,
                ISNULL(STUFF(
                    (SELECT ', ' + r.RoleName
                     FROM tblEmployeeRole er
                     JOIN tblRole r ON er.roleId = r.RoleId
                     WHERE er.empId = e.empid
                     FOR XML PATH('')), 1, 2, ''), '') AS Roles
            FROM tblEmpRegistration e
            JOIN tblDepartment d ON e.empdepartment = d.deptid
        ";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);

                
                var employees = dt.AsEnumerable()
                                  .Select(row => new {
                                      empid = row["empid"],
                                      empname = row["empname"],
                                      empemail = row["empemail"],
                                      deptname = row["deptname"],
                                      Roles = row["Roles"]
                                  }).ToList();

                return Json(JsonConvert.SerializeObject(employees), JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetAllDepartments()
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
                return Json(JsonConvert.SerializeObject(dt), JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetAllRoles()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procRole", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "GetAll");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);
                return Json(JsonConvert.SerializeObject(dt), JsonRequestBehavior.AllowGet);
            }
        }
    }
}
