using System.ComponentModel.DataAnnotations;

namespace TaskManagementSystem.Models;

public class TaskDetails
{
    [Key]
    public int TaskId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(20, MinimumLength = 4, ErrorMessage = "Title must be between 4 and 20 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(99, ErrorMessage = "Description should be less than 100 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Due date is required.")]
    [DataType(DataType.Date)]
    public DateTime DueDate { get; set; }

    [Required(ErrorMessage = "Status is required.")]
    [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
    public string Status { get; set; } = string.Empty;

    [Required(ErrorMessage = "Assigned user is required.")]
    [Display(Name = "Assigned User")]
    public int AssignedUserId { get; set; }

    public string AssignedUsername { get; set; } = string.Empty;
}
