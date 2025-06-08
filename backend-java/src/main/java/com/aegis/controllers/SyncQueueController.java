package com.aegis.controllers;

import com.aegis.models.SyncQueue;
import com.aegis.models.User;
import com.aegis.models.VaultEntry;
import com.aegis.services.SyncQueueService;
import com.aegis.services.UserService;
import com.aegis.services.VaultService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/api/sync-queue")
public class SyncQueueController {

    @Autowired
    private SyncQueueService syncQueueService;

    @Autowired
    private UserService userService;

    @Autowired
    private VaultService vaultEntryService;

    @PostMapping
    public SyncQueue createSyncQueue(@RequestBody SyncQueue syncQueue) {
        if (syncQueue.getSyncStatus() == null) {
            syncQueue.setSyncStatus(SyncQueue.SyncStatus.PENDING);
        }

        User user = userService.findById(syncQueue.getUser().getId()).orElse(null);
        if (user == null) {
            throw new IllegalArgumentException("User not found");
        }

        VaultEntry vaultEntry = vaultEntryService.findById(syncQueue.getVaultEntry().getId()).orElse(null);
        if (vaultEntry == null) {
            throw new IllegalArgumentException("VaultEntry not found");
        }

        syncQueue.setUser(user);
        syncQueue.setVaultEntry(vaultEntry);

        return syncQueueService.save(syncQueue);
    }

    @GetMapping("/{id}")
    public SyncQueue getSyncQueueById(@PathVariable Long id) {
        return syncQueueService.findById(id).orElse(null);
    }

    @PutMapping("/{id}")
    public SyncQueue updateSyncQueue(@PathVariable Long id, @RequestBody SyncQueue updatedSyncQueue) {
        updatedSyncQueue.setId(id);
        return syncQueueService.save(updatedSyncQueue);
    }

    @DeleteMapping("/{id}")
    public void deleteSyncQueue(@PathVariable Long id) {
        syncQueueService.deleteById(id);
    }

    @GetMapping("/user/{userId}")
    public List<SyncQueue> getSyncQueueByUserId(@PathVariable Long userId) {
        return syncQueueService.findByUserId(userId);
    }
    @DeleteMapping("/clear/{userId}")
    public void clearSyncQueueForUser(@PathVariable Long userId) {
        syncQueueService.clearByUserId(userId);
    }
}
