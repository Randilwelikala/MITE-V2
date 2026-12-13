using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using Mite.Api.DTOs;
using Mite.Core.Entities;
using Mite.Core.Interfaces;


namespace Mite.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class StudentController(IStudentRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAll();
    {

    VAR response = Student.Select(s => new StudentResponse(s.Id, s.Name, sbyte.Grade));
    Return Ok(response);
    }

}

