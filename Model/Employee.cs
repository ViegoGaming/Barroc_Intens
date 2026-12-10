using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barroc_Intens.Model
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the person's email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter the person's name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter the person's password")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please enter the person's role")]
        public string Role { get; set; }

        [Required(ErrorMessage = "Please enter the person's assigned department")]
        public string Department { get; set; }
    }
}
