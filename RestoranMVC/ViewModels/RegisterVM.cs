using System.ComponentModel.DataAnnotations;

namespace RestoranMVC.ViewModels
{
    public class RegisterVM
    {
        [Required,MinLength(3),MaxLength(256)]
        public string FullName { get; set; }
        [Required, MinLength(3), MaxLength(256)]

        public string UserName { get; set; }

        [Required,EmailAddress]
        public string Email { get; set; }

        [Required,DataType(DataType.Password)]
        public string Password { get; set; }

        [Required, DataType(DataType.Password),Compare(nameof(Password))]

        public string ConfirmPassword { get; set; }
    }
}
