package mapper;

import dto.response.AuditLogResponse;
import entity.AuditLog;
import org.springframework.stereotype.Component;

@Component
public class AuditLogMapper {

    public AuditLogResponse toResponse(AuditLog log) {

        return new AuditLogResponse(
                log.getId(),
                log.getApprovalRequest().getId(),
                log.getPerformedBy().getId(),
                log.getAction(),
                log.getPreviousStatus(),
                log.getNewStatus(),
                log.getRemarks(),
                log.getCreatedAt()
        );
    }
}