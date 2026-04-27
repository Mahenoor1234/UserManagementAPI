using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Models;

public class CreateUserRequest
{
    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string PhoneNumber { get; set; } = string.Empty;

    [RegularExpression("^(Admin|User|Moderator)$", ErrorMessage = "Role must be Admin, User, or Moderator.")]
    public string Role { get; set; } = "User";
}
