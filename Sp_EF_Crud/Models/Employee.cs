using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Sp_EF_Crud.Models;

public partial class Employee
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name should only contain letters")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [RegularExpression(@"^[a-z0-9._%+-]+@[a-z0-9.-]+\.(com|org|info|net|biz|co|tech|io)$",
    ErrorMessage = "Only lowercase emails with allowed domains (com,org,info,net,biz,co,tech,io etc.) are permitted.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mobile is required.")]
    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid Mobile format. it should be 10 digit n starts with  6,7,8,9")]
    public string? Mobile { get; set; }

    [Required(ErrorMessage = "Department is required.")]
    [StringLength(20, MinimumLength = 2, ErrorMessage = "Department must be between 3 and 20 characters.")]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Department must be characters Only ")]

    public string? Dept { get; set; }

    public virtual ICollection<Salary> Salaries { get; set; } = new List<Salary>();
}
