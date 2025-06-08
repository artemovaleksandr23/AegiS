package com.aegis.services;

import com.aegis.models.SyncQueue;
import com.aegis.models.User;
import com.aegis.models.VaultEntry;
import com.aegis.repositories.SyncQueueRepository;
import com.aegis.repositories.VaultEntryRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;
import java.util.stream.Collectors;

import com.aegis.dto.SyncChangeDTO;

@Service
public class SyncQueueService {

    @Autowired
    private SyncQueueRepository syncQueueRepository;

    @Autowired
    private VaultEntryRepository vaultEntryRepository;


    public List<SyncQueue> findAll() {
        return syncQueueRepository.findAll();
    }

    public Optional<SyncQueue> findById(Long id) {
        return syncQueueRepository.findById(id);
    }

    public SyncQueue save(SyncQueue syncQueue) {
        if (syncQueue.getUser() != null && syncQueue.getVaultEntry() != null) {
            return syncQueueRepository.save(syncQueue);
        }
        throw new IllegalArgumentException("User and VaultEntry cannot be null");
    }


    public void deleteById(Long id) {
        syncQueueRepository.deleteById(id);
    }

    public List<SyncQueue> findByUserId(Long userId) {
        return syncQueueRepository.findByUserId(userId);
    }

    public List<SyncChangeDTO> getPendingChangesAfter(Long userId, LocalDateTime lastSync) {
        List<SyncQueue> pendingItems = syncQueueRepository.findByUserIdAndCreatedAtAfterAndSyncStatus(
                userId, lastSync, SyncQueue.SyncStatus.PENDING);

        return pendingItems.stream().map(syncQueue -> {
            SyncChangeDTO dto = new SyncChangeDTO();
            dto.setEntryId(syncQueue.getVaultEntry().getId());
            dto.setOperationType(syncQueue.getOperationType().name());
            dto.setVaultEntry(syncQueue.getVaultEntry());
            return dto;
        }).collect(Collectors.toList());
    }

    public void applyClientChange(User user, SyncChangeDTO change) {
        VaultEntry entry = change.getVaultEntry();
        if (entry == null) {
            throw new IllegalArgumentException("VaultEntry must not be null");
        }
        entry.setUser(user);

        switch (change.getOperationType()) {
            case "INSERT":
            case "UPDATE":
                vaultEntryRepository.save(entry);
                break;
            case "DELETE":
                vaultEntryRepository.deleteById(entry.getId());
                break;
            default:
                throw new IllegalArgumentException("Unknown operation type: " + change.getOperationType());
        }

        SyncQueue queueItem = new SyncQueue();
        queueItem.setUser(user);
        queueItem.setVaultEntry(entry);
        queueItem.setOperationType(SyncQueue.OperationType.valueOf(change.getOperationType()));
        queueItem.setSyncStatus(SyncQueue.SyncStatus.PENDING);
        queueItem.setLastAttempt(LocalDateTime.now());

        syncQueueRepository.save(queueItem);
    }
    public void markAsDone(Long userId, Long entryId, String operationType) {
        SyncQueue.OperationType opType = SyncQueue.OperationType.valueOf(operationType);
        SyncQueue existing = syncQueueRepository.findByUserIdAndVaultEntryIdAndOperationType(userId, entryId, opType);
        if (existing != null) {
            existing.setSyncStatus(SyncQueue.SyncStatus.DONE);
            existing.setLastAttempt(LocalDateTime.now());
            syncQueueRepository.save(existing);
        }
    }
    public void clearByUserId(Long userId) {
        List<SyncQueue> queue = syncQueueRepository.findByUserId(userId);
        syncQueueRepository.deleteAll(queue);
    }
}