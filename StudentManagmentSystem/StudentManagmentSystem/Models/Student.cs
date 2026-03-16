using StudentManagmentSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace StudentManagement.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        public string Gender { get; set; }

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}