using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Sp_EF_Crud.Context;
using Sp_EF_Crud.Models;
using System.Threading.Tasks;

public class SalaryController : Controller
{
    private readonly DatabaseContext _db;
    public SalaryController(DatabaseContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var data = await _db.Salaries.FromSqlRaw("EXEC SP_GetAllSalaries").ToListAsync();
        if (data != null && data.Any())
        {
            return View(data);
        }

        TempData["error"] = "No Data Found";
        return View(new List<Salary>());
    }

    [HttpGet]
    public async Task<IActionResult> CreatePartialSalary()
    {
        try
        {
            var model = new Salary();
            await EmployeeDropdownResults(model);
            // CRITICAL: You must pass 'model' here
            return PartialView("_CreateSalary", model);
        }
        catch (Exception ex)
        {
            // This will let you see the error in the browser response
            return StatusCode(500, ex.Message);
        }
    }


    public async Task EmployeeDropdownResults(Salary model)
    {
        var employees = await _db.EmployeeDropdownResults
            .FromSqlRaw("EXEC GetEmployeeListForDropdown")
            .ToListAsync();

  
        if (employees == null || !employees.Any())
        {
            model.Employeelist = new List<SelectListItem>();
            return;
        }

        // 3. Map the SP results to SelectListItems
        model.Employeelist = employees.Select(e => new SelectListItem
        {
            Value = e.Id.ToString(),
            // Ensure your EmployeeDropdownResult model has Name and Email properties
            Text = $"{e.Name }"
        }).ToList();
        TempData["success"]=model.Employeelist.Any();
    }



    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var sal = await _db.Salaries.FirstOrDefaultAsync(e => e.SalaryId == id);
        if (sal == null) return NotFound();

        return PartialView("_salaryEdit", sal);
    }


    [HttpPost]
    public async Task<IActionResult> Edit(Salary sal)
    {
        var errors = ModelState.Values.SelectMany(v => v.Errors);
        ModelState.Remove("Name");
        ModelState.Remove("Employee");
        if (ModelState.IsValid)
        {
            try
            {
                var Id = new SqlParameter("@SalaryId", sal.SalaryId);
                var Amount = new SqlParameter("@Amount", sal.Amount);
                var Date = new SqlParameter("@Date", sal.Date);
                _db.Database.ExecuteSqlRaw("EXEC SP_UpdateSalaryy @SalaryId , @Amount, @Date", Id, Amount, Date);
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
        return PartialView("_salaryEdit", sal);
    }


    [HttpPost]
    public async Task<IActionResult> DeleteSalary(int Id)
    {
        var errors = ModelState.Values.SelectMany(v => v.Errors);

            try
            {
                var id = new SqlParameter("@SalaryId",Id);

                _db.Database.ExecuteSqlRaw("EXEC SP_DeleteSalary @SalaryId ", id);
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
        
        return View("Index");
    }


}
