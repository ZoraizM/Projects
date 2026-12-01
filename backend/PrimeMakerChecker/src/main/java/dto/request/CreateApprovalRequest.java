package dto.request;
import enums.OperationType;

public record CreateApprovalRequest(
        String entityType,
        String entityId,
        OperationType operation,
        String newData,
        String remarks
) {}
