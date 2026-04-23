using System.ComponentModel.DataAnnotations;

namespace FYP1.ViewModels
{
  public class LoginViewModel
  {
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string UserEmail { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string UserPassword { get; set; }
  }
}
