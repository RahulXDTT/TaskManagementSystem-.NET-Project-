using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models;

public class UserDetails
{
    [Key]
    public int UserId { get; set; }

    [Required(ErrorMessage = "Username is required.")]
    [StringLength(35, ErrorMessage = "Username cannot exceed 35 characters.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(20, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 20 characters.")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [StringLength(50, ErrorMessage = "Email cannot exceed 50 characters.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;
}
