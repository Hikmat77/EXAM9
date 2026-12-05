using Application.DTOs.students;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(
    IStudentService studentService,
    ILogger<StudentsController> logger) : ControllerBase
{
    private IStudentService service = studentService;
    private ILogger<StudentsController> _logger = logger;

    [HttpGet]
    public async Task<PagedResponse<StudentDto>> GetStudents([FromQuery] StudentFilter filter)
    {
        _logger.LogInformation("GET api/Students {date}", DateTime.Now);
        return await service.GetAllAsync(filter);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ApiResponse<StudentDto>> GetStudent(int id)
    {
        _logger.LogInformation("GET api/Students/{id} {date}", id, DateTime.Now);
        var res = await service.GetByIdAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPost]
    [Authorize]
    public async Task<ApiResponse<string>> AddStudent(CreateStudentDto request)
    {
        _logger.LogInformation("POST api/Students {date}", DateTime.Now);
        var res = await service.CreateAsync(request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> UpdateStudent(int id, UpdateStudentDto request)
    {
        _logger.LogInformation("PUT api/Students/{id} {date}", id, DateTime.Now);
        var res = await service.UpdateAsync(id, request);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<string>> DeleteStudent(int id)
    {
        _logger.LogInformation("DELETE api/Students/{id} {date}", id, DateTime.Now);
        var res = await service.DeleteAsync(id);
        Response.StatusCode = (int)res.StatusCode;
        return res;
    }
}
