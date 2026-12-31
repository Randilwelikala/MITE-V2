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
    public async Task<ActionResult<IEnumerable<StudentResponse>>> GetAll()

    {
        var students = await repository.GetAllAsync();
        var response = students.Select(s => new StudentResponse(s.Id, s.Name, s.Grade));
        return Ok(response);
    }
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> GetById(int id)
    {
        var student = await repository.GetByIdAsync(id);
        if (student is null)
        {
            return NotFound();
        }
        var response = new StudentResponse(student.Id, student.Name, student.Grade);
        return Ok(response);
    }



    [HttpPost]
    public async Task<ActionResult<StudentResponse>> Create(CreateStudentRequest request)
    {
        var student = new Student
        var
        {
            Name = request.Name.Trim(),
            Grade = request.Grade.Trim()
        };
        await repository.AddAsync(student);
        var response = new StudentResponse(student.Id, student.Name, student.Grade);
        return Created($"/api/students/{student.Id}", response);
    }


    [HttpPut("{id:int}")]
    public async Task<ActionResult<StudentResponse>> Update(int id, UpdateStudentRequest request)
    {
        var student = await repository.GetByIdAsync(id);
        if (student is null)
            return NotFound();
        {
            student.Name = request.Name.Trim();
            student.Grade = request.Grade.Trim();
        }
        ;
        await repository.UpdateAsync(student);
        var response = new StudentResponse(student.Id, student.Name, student.Grade);
        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<StudentResponse>> Delete(String name, DeleteStudentRequest request)
    {

    }
    

}

