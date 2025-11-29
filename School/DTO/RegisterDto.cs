using System.ComponentModel.DataAnnotations;

namespace School.DTO
{
    public class RegisterDto
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]  
        public string Email { get; set; }

        [Required]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Password must contain upper, lower case letters and at least 1 number")]
        public string Password { get; set; }

        [Required]
        [RegularExpression("Admin|Teacher|Student", ErrorMessage = "Role must be Admin, Teacher, or Student")]
        public string Role { get; set; }
    }
}
