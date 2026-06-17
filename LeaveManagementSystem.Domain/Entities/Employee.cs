using LeaveManagementSystem.Domain.Common;

namespace LeaveManagementSystem.Domain.Entities;

public class Employee : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<LeaveRequest> LeaveRequests
    {
        get;
        set;
    } = new List<LeaveRequest>();

    public ICollection<LeaveBalance> LeaveBalances
    {
        get;
        set;
    } = new List<LeaveBalance>();
}