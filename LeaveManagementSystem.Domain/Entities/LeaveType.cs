using LeaveManagementSystem.Domain.Common;

namespace LeaveManagementSystem.Domain.Entities;

public class LeaveType : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public int TotalDays { get; set; }

    public ICollection<LeaveBalance> LeaveBalances
    {
        get;
        set;
    } = new List<LeaveBalance>();

    public ICollection<LeaveRequest> LeaveRequests
    {
        get;
        set;
    } = new List<LeaveRequest>();
}