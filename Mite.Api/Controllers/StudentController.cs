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
    var students = await repository.GetAllAsync(); 
    var response = students.Select(s => new StudentResponse(s.Id, s.Name, sbyte.Grade));
    Return Ok(response);
    }
[HttpPost]
public async task<ActionResult<StudentResponse>>Create(CreateStudentRequest request )
    {
        var Student = new Student
        {
            Name = request.Name.Trim(),
            Grade = request.Grade.Trim()
        };
        await repository.AddAsync(student);
        var response = new StudentResponse(Student.Id, Student.Name, Student.Grade);
        return Created($"/api/students/{Student.Id}", respone);
    }

}

