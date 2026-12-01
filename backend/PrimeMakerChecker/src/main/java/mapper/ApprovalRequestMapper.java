package mapper;

import dto.request.CreateApprovalRequest;
import dto.response.ApprovalResponse;
import entity.ApprovalRequest;
import org.springframework.stereotype.Component;

@Component
public class ApprovalRequestMapper {

    public ApprovalRequest toEntity(CreateApprovalRequest dto) {

        ApprovalRequest request = new ApprovalRequest();

        request.setEntityType(dto.entityType());
        request.setEntityId(dto.entityId());
        request.setOperation(dto.operation());
        request.setNewData(dto.newData());
        request.setRemarks(dto.remarks());

        return request;
    }

    public ApprovalResponse toResponse(ApprovalRequest request) {

        return new ApprovalResponse(
                request.getId(),
                request.getEntityType(),
                request.getEntityId(),
                request.getOperation(),
                request.getOldData(),
                request.getNewData(),
                request.getStatus(),
                request.getMaker().getId(),
                request.getChecker() != null
                        ? request.getChecker().getId()
                        : null,
                request.getRemarks(),
                request.getCreatedAt(),
                request.getReviewedAt(),
                request.getUpdatedAt()
        );
    }
}
