using System.ComponentModel.DataAnnotations;

namespace Mite.Api.DTOs
{
    public record CreateStudentRequest
    {
        [Required(ErrorMessage = "Student name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; init; } = string.Empty;

        [Required(ErrorMessage = "Grade is required.")]
        [StringLength(20, ErrorMessage = "Grade cannot exceed 20 characters.")]
        public string Grade { get; init; } = string.Empty;
    }
}
