using Application.DTOs.students;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IStudentService
{
    Task<PagedResponse<StudentDto>> GetAllAsync(StudentFilter filter);
    Task<ApiResponse<StudentDto>> GetByIdAsync(int id);
    Task<ApiResponse<string>> CreateAsync(CreateStudentDto request);
    Task<ApiResponse<string>> UpdateAsync(int id, UpdateStudentDto request);
    Task<ApiResponse<string>> DeleteAsync(int id);
}
