package dto.response;

import enums.*;

import java.time.LocalDateTime;

public record AuditLogResponse(
        Long id,
        Long requestId,
        Long performedBy,
        ActionType action,
        ApprovalStatus previousStatus,
        ApprovalStatus newStatus,
        String remarks,
        LocalDateTime createdAt
) {}
