package com.aegis.repositories;

import com.aegis.models.SyncQueue;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

@Repository
public interface SyncQueueRepository extends JpaRepository<SyncQueue, Long> {
    List<SyncQueue> findByUserId(Long userId);

    List<SyncQueue> findByUserIdAndCreatedAtAfterAndSyncStatus(Long userId, LocalDateTime createdAt, SyncQueue.SyncStatus status);

    SyncQueue findByUserIdAndVaultEntryIdAndOperationType(Long userId, Long entryId, SyncQueue.OperationType opType);
}
