using PrimePlatform.Domain.Enums;

namespace PrimePlatform.Application.DTOs;

public class UpdateLeaveRequestStatusDto
{
    public LeaveStatus Status { get; set; }
}