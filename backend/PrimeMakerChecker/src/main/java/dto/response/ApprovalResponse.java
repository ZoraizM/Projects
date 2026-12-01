package dto.response;

import enums.*;

import java.time.LocalDateTime;

public record ApprovalResponse(
        Long id,
        String entityType,
        String entityId,
        OperationType operation,
        String oldData,
        String newData,
        ApprovalStatus status,
        Long makerId,
        Long checkerId,
        String remarks,
        LocalDateTime createdAt,
        LocalDateTime reviewedAt,
        LocalDateTime updatedAt
) {}