using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sp_EF_Crud.Models;

public partial class Salary
{
    [Key]
    public int SalaryId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Employee name is required")]
    [StringLength(100)]
    public string? Name { get; set; }


    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    [SalaryDateRange] 
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Salary amount is required")]
    [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0 less than 1000000 ")]
    [Column(TypeName = "decimal(18, 2)")]
    public decimal? Amount { get; set; }

    [ForeignKey("EmployeeId")]
    public virtual Employee Employee { get; set; } = null!;

    [NotMapped]
    public IEnumerable<SelectListItem> Employeelist{ get; set; }


  //  public List<SelectListItem>? Employeelist { get; set; }

}
public class SalaryDateRangeAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime date)
        {
            if (date.Year < 2000)
                return new ValidationResult("Date cannot be before the year 2000.");

            if (date > DateTime.Now)
                return new ValidationResult("Date cannot be in the future.");
        }
        return ValidationResult.Success;
    }
}
