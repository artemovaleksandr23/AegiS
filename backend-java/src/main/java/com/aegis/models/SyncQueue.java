package com.aegis.models;

import javax.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "sync_queue")
public class SyncQueue {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @ManyToOne
    @JoinColumn(name = "user_id", nullable = false)
    private User user;

    @ManyToOne
    @JoinColumn(name = "entry_id", nullable = false)
    private VaultEntry vaultEntry;

    @Column(name = "operation_type", nullable = false)
    @Enumerated(EnumType.STRING)
    private OperationType operationType;

    @Column(name = "sync_status", nullable = false)
    @Enumerated(EnumType.STRING)
    private SyncStatus syncStatus;

    @Column(name = "last_attempt")
    private LocalDateTime lastAttempt;

    @Column(name = "created_at", updatable = false)
    private LocalDateTime createdAt;

    public SyncQueue() {}

    public SyncQueue(User user, VaultEntry vaultEntry, OperationType operationType, SyncStatus syncStatus) {
        this.user = user;
        this.vaultEntry = vaultEntry;
        this.operationType = operationType;
        this.syncStatus = syncStatus;
    }

    @PrePersist
    protected void onCreate() {
        createdAt = LocalDateTime.now();
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public User getUser() {
        return user;
    }

    public void setUser(User user) {
        this.user = user;
    }

    public VaultEntry getVaultEntry() {
        return vaultEntry;
    }

    public void setVaultEntry(VaultEntry vaultEntry) {
        this.vaultEntry = vaultEntry;
    }

    public OperationType getOperationType() {
        return operationType;
    }

    public void setOperationType(OperationType operationType) {
        this.operationType = operationType;
    }

    public SyncStatus getSyncStatus() {
        return syncStatus;
    }

    public void setSyncStatus(SyncStatus syncStatus) {
        this.syncStatus = syncStatus;
    }

    public LocalDateTime getLastAttempt() {
        return lastAttempt;
    }

    public void setLastAttempt(LocalDateTime lastAttempt) {
        this.lastAttempt = lastAttempt;
    }

    public LocalDateTime getCreatedAt() {
        return createdAt;
    }

    public void setCreatedAt(LocalDateTime createdAt) {
        this.createdAt = createdAt;
    }

    public enum OperationType {
        INSERT,
        UPDATE,
        DELETE
    }

    public enum SyncStatus {
        PENDING,
        DONE
    }
}