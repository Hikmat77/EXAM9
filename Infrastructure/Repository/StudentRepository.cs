using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class StudentRepository(AppDbContext appDbContext) : IStudentRepository
{
    private readonly AppDbContext _context = appDbContext;

    public async Task<bool> AddStudentAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        var student = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        if (student is null)
        {
            return false;
        }

        _context.Students.Remove(student);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<PagedResult<Student>> GetStudentsAsync(StudentFilter filter)
    {
        var query = _context.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            var fullName = filter.FullName.Trim();
            query = query.Where(x => x.FullName.Contains(fullName));
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            var email = filter.Email.Trim();
            query = query.Where(x => x.Email.Contains(email));
        }

        if (!string.IsNullOrWhiteSpace(filter.Phone))
        {
            var phone = filter.Phone.Trim();
            query = query.Where(x => x.Phone.Contains(phone));
        }

        if (!string.IsNullOrWhiteSpace(filter.GroupName))
        {
            var groupName = filter.GroupName.Trim();
            query = query.Where(x => x.GroupName.Contains(groupName));
        }

        var totalCount = await query.CountAsync();
        var skip = (int)Math.Min((long)(filter.PageNumber - 1) * filter.PageSize, int.MaxValue);
        var items = await query
            .OrderBy(x => x.Id)
            .Skip(skip)
            .Take(filter.PageSize)
            .ToListAsync();

        return new PagedResult<Student>(items, totalCount, filter.PageNumber, filter.PageSize);
    }

    public Task<Student?> GetStudentAsync(int id)
    {
        return _context.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdateStudentAsync(Student student)
    {
        var existingStudent = await _context.Students.FirstOrDefaultAsync(x => x.Id == student.Id);
        if (existingStudent is null)
        {
            return false;
        }

        existingStudent.FullName = student.FullName;
        existingStudent.Email = student.Email;
        existingStudent.Phone = student.Phone;
        existingStudent.GroupName = student.GroupName;
        existingStudent.BirthDate = student.BirthDate;

        await _context.SaveChangesAsync();
        return true;
    }
}
