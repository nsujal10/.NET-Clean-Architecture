using LeaveManagementSystem.Domain.Common;
using LeaveManagementSystem.Domain.Enums;

namespace LeaveManagementSystem.Domain.Entities;

public class LeaveRequest : BaseEntity
{
    public int EmployeeId { get; set; }

    public int LeaveTypeId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public int NumberOfDays { get; set; }

    public string Reason { get; set; } = string.Empty;

    public LeaveStatus Status { get; set; }
        = LeaveStatus.Pending;

    public Employee? Employee { get; set; }

    public LeaveType? LeaveType { get; set; }
}