using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Mvc;
using TraviyoTaskLoginPage.Models;

namespace TraviyoTaskLoginPage.Controllers
{
    public class LoginController : Controller
    {
        string conStr = ConfigurationManager.ConnectionStrings["abc"].ConnectionString;

        public ActionResult LoginEmployee()
        {
            return View();
        }

        [HttpPost]
        public JsonResult LoginEmployee(tblEmployees obj)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("procEmployee", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@action", "Login");
                cmd.Parameters.AddWithValue("@EmpEmail", obj.Email);
                cmd.Parameters.AddWithValue("@PasswordHash", Common.PasswordHelper.Hash(obj.Password));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                con.Open();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {

                    Session["EmpId"] = dt.Rows[0]["empid"];
                    Session["EmpName"] = dt.Rows[0]["empname"];
                    Session["EmpEmail"] = dt.Rows[0]["empemail"];
                    Session["Department"] = dt.Rows[0]["deptname"];

                    
                    List<string> roles = new List<string>();
                    using (SqlConnection con1 = new SqlConnection(conStr))
                    {
                        SqlCommand cmd1 = new SqlCommand("procEmployeeRole", con1);
                        cmd1.CommandType = CommandType.StoredProcedure;
                        cmd1.Parameters.AddWithValue("@Action", "GetRolesByEmp");
                        cmd1.Parameters.AddWithValue("@EmpId", dt.Rows[0]["empid"]);

                        SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                        DataTable dtRoles = new DataTable();
                        con1.Open();
                        da1.Fill(dtRoles);

                        foreach (DataRow row in dtRoles.Rows)
                        {
                            roles.Add(row["RoleName"].ToString());
                        }
                    }
                    Session["Roles"] = roles;


                    if (roles.Count == 0)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Role not assigned. Please contact admin."
                        });
                    }



                    string redirectUrl = "/Home/Index"; 
                    if (roles.Contains("Admin"))
                    {
                        redirectUrl = "/Admin/Dashboard";
                    }
                    else if (roles.Contains("HR"))
                    {
                        redirectUrl = "/HR/HrDashboard";
                    }

                    return Json(new { success = true, message = "Login Successful", redirectUrl = redirectUrl });
                }
                else
                {
                    return Json(new { success = false, message = "Invalid Credentials" });
                }
            }
        }


        public ActionResult Logout()
        {
            
            Session.Clear();
            Session.Abandon();

            
            if (Request.Cookies[".ASPXAUTH"] != null)
            {
                var cookie = new HttpCookie(".ASPXAUTH")
                {
                    Expires = DateTime.Now.AddDays(-1)
                };
                Response.Cookies.Add(cookie);
            }

            
            return RedirectToAction("LoginEmployee", "Login");
        }

    }
}
