using LeaveManagementSystem.Domain.Common;

namespace LeaveManagementSystem.Domain.Entities;

public class LeaveBalance : BaseEntity
{
    public int EmployeeId { get; set; }

    public int LeaveTypeId { get; set; }

    public int RemainingDays { get; set; }

    public Employee? Employee { get; set; }

    public LeaveType? LeaveType { get; set; }
}