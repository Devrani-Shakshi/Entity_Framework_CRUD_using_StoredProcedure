using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Sp_EF_Crud.Context;
using Sp_EF_Crud.Models;
using System.Diagnostics;
using System.Reflection;

namespace Sp_EF_Crud.Controllers
{
    public class HomeController : Controller
    {
        private readonly DatabaseContext _db;
        public HomeController(DatabaseContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var data = _db.Employees.FromSqlRaw("sp_GetEmployees");
            if (data != null)
            {
                return View(data);
            }
            TempData["error"] = "No Data Found ";
            return View();
        }

        public IActionResult CreatePartial() => PartialView("_Create", new Employee());

        [HttpPost]
        public IActionResult Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Name = new SqlParameter("@Name", emp.Name);
                    var Email = new SqlParameter("@Email", emp.Email);
                    var Mobile = new SqlParameter("@Mobile", emp.Mobile);
                    var Dept = new SqlParameter("@Dept", emp.Dept);
                    _db.Database.ExecuteSqlRaw("EXEC sp_InsertEmployees @Name, @Email, @Mobile, @Dept", Name, Email, Mobile, Dept);

                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    var sqlException = ex.InnerException as SqlException ?? ex as SqlException;

                    if (sqlException != null)
                    {
                        ModelState.AddModelError(string.Empty, "Database Error: " + sqlException.Message);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An unexpected error occurred: " + ex.Message);
                    }
                }
            }
            return PartialView("_Create", emp);
        }
//Edit****************************************************************
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var employee = _db.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null) return NotFound();
            return PartialView("_Edit", employee);
        }

        [HttpPost]
        public IActionResult Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Id = new SqlParameter("@ID", emp.Id);
                    var Name = new SqlParameter("@Name", emp.Name);
                    var Email = new SqlParameter("@Email", emp.Email);
                    var Mobile = new SqlParameter("@Mobile", emp.Mobile);
                    var Dept = new SqlParameter("@Dept", emp.Dept);
                    _db.Database.ExecuteSqlRaw("EXEC sp_UpdateEmployee @Id , @Name, @Email, @Mobile, @Dept",Id , Name, Email, Mobile, Dept);
                    return Json(new { success = true });
                }
                catch (Exception ex)
                {
                    var sqlException = ex.InnerException as SqlException ?? ex as SqlException;

                    if (sqlException != null)
                    {
                        ModelState.AddModelError(string.Empty, "Database Error: " + sqlException.Message);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "An unexpected error occurred: " + ex.Message);
                    }
                }
            }
            return PartialView("_Edit", emp);
        }

        //Delete****************************************************************

        // delete
        [HttpPost]
        public async Task<IActionResult> Delete(int id, bool forceDelete = false)
        {
            //var salaries = await _db.GetAllSalaries();
            //var hasSalary = salaries.Any(x => x.EmployeeId == id);

            //if (hasSalary && !forceDelete)
            //{
            //    return Json(new
            //    {
            //        success = false,
            //        requireConfirmation = true,
            //        message = "This employee has a salary record. Do you want to delete both?"
            //    });
            //}

            //if (hasSalary && forceDelete)
            //{


            //    var salaryRecord = salaries.FirstOrDefault(x => x.EmployeeId == id);
            //    if (salaryRecord != null)
            //    {
            //        _db.DeleteSalary(salaryRecord.Id);
            //    }
            //}
            var Id = new SqlParameter("@Id", id);
            _db.Database.ExecuteSqlRaw("EXEC sp_DeleteEmployee @Id ", Id);
            return Json(new { success = true, message = "Deleted successfully!" });
        }






        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
