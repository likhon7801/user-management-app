using System.ComponentModel.DataAnnotations;

namespace UserManagementApp.Models
{
    public class LoginViewModel
    {
        [Required, EmailAddress, StringLength(255)]
        public string Email { get; set; } = "";
        [Required(AllowEmptyStrings = true),MinLength(1)]
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }
}
