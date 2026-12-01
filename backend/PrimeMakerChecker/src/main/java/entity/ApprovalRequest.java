package entity;

import org.hibernate.annotations.Nationalized;
import enums.ApprovalStatus;
import enums.OperationType;
import jakarta.persistence.*;

import java.time.LocalDateTime;
import java.time.ZoneOffset;

@Entity
@Table(name = "APPROVAL_REQUEST")
public class ApprovalRequest {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @Nationalized
    @Column(name = "ENTITY_TYPE", nullable = false, length = 100)
    private String entityType;

    @Nationalized
    @Column(name = "ENTITY_ID", length = 100)
    private String entityId;

    @Enumerated(EnumType.STRING)
    @Column(name = "OPERATION", nullable = false, length = 20)
    private OperationType operation;

    @Nationalized
    @Column(name = "OLD_DATA", columnDefinition = "NVARCHAR(MAX)")
    private String oldData;

    @Nationalized
    @Column(name = "NEW_DATA", columnDefinition = "NVARCHAR(MAX)")
    private String newData;

    @Enumerated(EnumType.STRING)
    @Column(name = "STATUS", nullable = false, length = 20)
    private ApprovalStatus status = ApprovalStatus.PENDING;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "MAKER", nullable = false)
    private User maker;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CHECKER")
    private User checker;

    @Nationalized
    @Column(name = "REMARKS", length = 500)
    private String remarks;

    @Column(name = "CREATED_AT")
    private LocalDateTime createdAt;

    @Column(name = "REVIEW_AT")
    private LocalDateTime reviewedAt;

    @Column(name = "UPDATED_AT")
    private LocalDateTime updatedAt;

    @Version
    @Column(name = "VERSION", nullable = false)
    private Long version;

    @PrePersist
    protected void onCreate() {
        createdAt = LocalDateTime.now(ZoneOffset.UTC);
        updatedAt = createdAt;
    }

    @PreUpdate
    protected void onUpdate() {
        updatedAt = LocalDateTime.now(ZoneOffset.UTC);
    }
}
