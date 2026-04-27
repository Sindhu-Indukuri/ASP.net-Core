using System;
using System.Collections.Generic;

using System.ComponentModel.DataAnnotations;

namespace EntityFramework2.Models;

public partial class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is mandatory")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3 to 50 characters")]

    public string? Name { get; set; }

    [Range(5, 28, ErrorMessage = "Age must be between 18 and 60")]

    public int? Age { get; set; }

    [Required]
    public string? Course { get; set; }
}
