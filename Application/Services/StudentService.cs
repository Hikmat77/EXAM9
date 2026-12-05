using System.Net;
using Application.DTOs.students;
using Application.Interfaces;
using Application.Responses;
using Domain.Interfaces;
using Domain.Models;
using Domain.Filters;

namespace Application.Services;

public class StudentService(IStudentRepository studentRepository) : IStudentService
{
    private IStudentRepository repository = studentRepository;

    public async Task<PagedResponse<StudentDto>> GetAllAsync(StudentFilter filter)
    {
        var students = await repository.GetStudentsAsync(filter);
        var items = students.Items.Select(x => new StudentDto()
        {
            Id = x.Id,
            FullName = x.FullName,
            Email = x.Email,
            Phone = x.Phone,
            GroupName = x.GroupName,
            BirthDate = x.BirthDate,
            CreatedAt = x.CreatedAt
        }).ToList();
        return new PagedResponse<StudentDto>(
            items,
            students.TotalCount,
            students.PageNumber,
            students.PageSize,
            "List of students.");
    }

    public async Task<ApiResponse<StudentDto>> GetByIdAsync(int id)
    {
        var student = await repository.GetStudentAsync(id);
        if (student == null)
        {
            return new ApiResponse<StudentDto>(HttpStatusCode.NotFound, "Student not found.");
        }
        var res = new StudentDto()
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            Phone = student.Phone,
            GroupName = student.GroupName,
            BirthDate = student.BirthDate,
            CreatedAt = student.CreatedAt
        };
        return new ApiResponse<StudentDto>(HttpStatusCode.OK, "Student with given id.", res);
    }

    public async Task<ApiResponse<string>> CreateAsync(CreateStudentDto request)
    {
        if (request.BirthDate is not DateOnly birthDate)
            return ApiResponse<string>.FailureResponse(
                HttpStatusCode.BadRequest, "Birth date is required.");

        var student = new Student()
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            GroupName = request.GroupName,
            BirthDate = birthDate
        };
        var res = await repository.AddStudentAsync(student);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.Created, "Added!")
        : new ApiResponse<string>(HttpStatusCode.InternalServerError, "Not added.");
    }

    public async Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto request)
    {
        if (request.BirthDate is not DateOnly birthDate)
            return ApiResponse<string>.FailureResponse(
                HttpStatusCode.BadRequest, "Birth date is required.");

        var student = new Student()
        {
            Id = id,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            GroupName = request.GroupName,
            BirthDate = birthDate
        };
        var res = await repository.UpdateStudentAsync(student);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Updated!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Student not found.");
    }

    public async Task<ApiResponse<string>> DeleteAsync(int id)
    {
        var res = await repository.DeleteStudentAsync(id);
        return res == true
        ? new ApiResponse<string>(HttpStatusCode.OK, "Deleted!")
        : new ApiResponse<string>(HttpStatusCode.NotFound, "Student not found.");
    }
}
