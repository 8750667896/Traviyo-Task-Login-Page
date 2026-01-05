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
    public class HRController : Controller
    {
        string conStr = ConfigurationManager.ConnectionStrings["abc"].ConnectionString;

        public ActionResult HrDashboard()
        {

            if (Session["EmpId"] == null) return RedirectToAction("LoginEmployee", "Login");

            var roles = Session["Roles"] as List<string>;
            if (roles == null || !roles.Contains("HR"))
                return RedirectToAction("Dashboard", "Admin");

            return View();
        }

        public JsonResult GetHRDepartmentEmployees()
        {
            int hrDeptId = Convert.ToInt32(Session["DepartmentId"]);
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
                SELECT 
                    e.empid,
                    e.empname,
                    e.empemail,
                    d.deptname
                FROM tblEmpRegistration e
                JOIN tblDepartment d ON e.empdepartment = d.deptid
                WHERE e.empdepartment = @DeptId
            ";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@DeptId", hrDeptId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);

                var employees = dt.AsEnumerable()
                                  .Select(row => new
                                  {
                                      empid = row["empid"],
                                      empname = row["empname"],
                                      empemail = row["empemail"],
                                      deptname = row["deptname"]
                                  }).ToList();

                return Json(JsonConvert.SerializeObject(employees), JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetHREmployees()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"
            SELECT 
                e.empid,
                e.empname,
                e.empemail,
                d.deptname
            FROM tblEmpRegistration e
            JOIN tblDepartment d ON e.empdepartment = d.deptid
            JOIN tblEmployeeRole er ON e.empid = er.empId
            JOIN tblRole r ON er.roleId = r.RoleId
            WHERE r.RoleName = 'HR'
        ";

                SqlCommand cmd = new SqlCommand(query, con);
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
