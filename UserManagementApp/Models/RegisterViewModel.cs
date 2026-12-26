using System.ComponentModel.DataAnnotations;

namespace UserManagementApp.Models
{
    public class RegisterViewModel
    {
        [Required,StringLength(100)]
        public string Name { get; set; } = "";
        [Required,EmailAddress,StringLength(255)]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$", ErrorMessage = "Enter a valid e-mail, such as name@example.com")]
        public string Email { get; set; } = "";
        // Important: any non-empty password is allowed, even a single space
        [Required(AllowEmptyStrings = true), MinLength(1)]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

    }
}
