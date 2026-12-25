using System.ComponentModel.DataAnnotations;

namespace Mite.Api.DTOs
{
    public record GetStudentById
    {
        [Required(ErroMessage = "Student name is requred")]


    }
}