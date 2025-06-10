package com.aegis.controllers;

import com.aegis.dto.SyncRequestItem;
import com.aegis.models.SyncQueue;
import com.aegis.models.User;
import com.aegis.models.VaultEntry;
import com.aegis.services.SyncQueueService;
import com.aegis.services.UserService;
import com.aegis.services.VaultService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/api/sync-queue")
public class SyncQueueController {
    private static final Logger logger = LoggerFactory.getLogger(SyncQueueController.class);

    @Autowired
    private SyncQueueService syncQueueService;
    @Autowired
    private UserService userService;
    @Autowired
    private VaultService vaultEntryService;

    public static class SyncQueueRequest {
        public Long userId;
        public Long vaultEntryId;
        public SyncQueue.OperationType operationType;
        public SyncQueue.SyncStatus syncStatus;
    }

    @PostMapping
    public ResponseEntity<?> createSyncQueue(@RequestBody SyncQueueRequest req) {
        if (req.userId == null || req.vaultEntryId == null || req.operationType == null) {
            return ResponseEntity.badRequest().body("userId, vaultEntryId и operationType обязательны");
        }
        User user = userService.findById(req.userId).orElse(null);
        if (user == null) {
            return ResponseEntity.badRequest().body("Пользователь не найден");
        }
        VaultEntry entry = vaultEntryService.findById(req.vaultEntryId).orElse(null);
        if (entry == null) {
            return ResponseEntity.badRequest().body("VaultEntry не найден");
        }
        SyncQueue queue = new SyncQueue();
        queue.setUser(user);
        queue.setVaultEntry(entry);
        queue.setOperationType(req.operationType);
        queue.setSyncStatus(req.syncStatus != null ? req.syncStatus : SyncQueue.SyncStatus.PENDING);

        SyncQueue saved = syncQueueService.save(queue);
        return ResponseEntity.ok(saved);
    }


    @GetMapping("/{id}")
    public ResponseEntity<?> getSyncQueueById(@PathVariable Long id) {
        return syncQueueService.findById(id)
                .map(item -> ResponseEntity.ok(item))
                .orElseGet(() -> ResponseEntity.notFound().build());
    }

    @PutMapping("/{id}")
    public ResponseEntity<?> updateSyncQueue(
            @PathVariable Long id,
            @RequestBody SyncQueueRequest req) {

        return syncQueueService.findById(id).map(existing -> {
            if (req.operationType != null) {
                existing.setOperationType(req.operationType);
            }
            if (req.syncStatus != null) {
                existing.setSyncStatus(req.syncStatus);
            }
            // можно изменить привязку к пользователю/записи, если передали новые ID
            if (req.userId != null) {
                userService.findById(req.userId).ifPresent(existing::setUser);
            }
            if (req.vaultEntryId != null) {
                vaultEntryService.findById(req.vaultEntryId).ifPresent(existing::setVaultEntry);
            }
            SyncQueue saved = syncQueueService.save(existing);
            return ResponseEntity.ok(saved);
        }).orElseGet(() -> ResponseEntity.notFound().build());
    }

    @DeleteMapping("/{id}")
    public ResponseEntity<?> deleteSyncQueue(@PathVariable Long id) {
        if (syncQueueService.findById(id).isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        syncQueueService.deleteById(id);
        return ResponseEntity.noContent().build();
    }

    @GetMapping("/user/{userId}")
    public ResponseEntity<?> getSyncQueueByUserId(@PathVariable Long userId) {
        if (userService.findById(userId).isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        List<SyncQueue> list = syncQueueService.findByUserId(userId);
        return ResponseEntity.ok(list);
    }

    @DeleteMapping("/clear/{userId}")
    public ResponseEntity<?> clearSyncQueueForUser(@PathVariable Long userId) {
        if (userService.findById(userId).isEmpty()) {
            return ResponseEntity.notFound().build();
        }
        syncQueueService.clearByUserId(userId);
        return ResponseEntity.noContent().build();
    }
}