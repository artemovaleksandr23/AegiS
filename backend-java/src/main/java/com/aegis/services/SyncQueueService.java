package com.aegis.services;

import com.aegis.models.SyncQueue;
import com.aegis.repositories.SyncQueueRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Optional;

@Service
public class SyncQueueService {

    @Autowired
    private SyncQueueRepository syncQueueRepository;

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
}