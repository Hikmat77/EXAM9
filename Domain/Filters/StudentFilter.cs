namespace Domain.Filters;

public class StudentFilter : PaginationParameters
{
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? GroupName { get; set; }
}
