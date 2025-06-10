package com.aegis.controllers;

import com.aegis.dto.SyncRequestItem;
import com.aegis.models.SyncQueue;
import com.aegis.models.VaultEntry;
import com.aegis.services.SyncQueueService;
import com.aegis.services.VaultService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;

@RestController
@RequestMapping("/api/sync")
public class SyncController {

    @Autowired
    private VaultService vaultService;

    @Autowired
    private SyncQueueService syncQueueService;

    @PostMapping
    public ResponseEntity<?> sync(@RequestHeader("X-Master-Key") String base64MasterKey,
                                  @RequestBody List<SyncRequestItem> requestItems) {
        try {
            if (requestItems == null || requestItems.isEmpty()) {
                return ResponseEntity.badRequest().body("Request list is empty");
            }

            byte[] masterKey = java.util.Base64.getDecoder().decode(base64MasterKey);

            for (SyncRequestItem item : requestItems) {
                VaultEntry entry = item.getVaultEntry();
                if (entry == null || entry.getUser() == null) {
                    return ResponseEntity.badRequest().body("VaultEntry or User is missing in request item");
                }

                Long userId = entry.getUser().getId();

                VaultEntry existing = vaultService.findById(entry.getId()).orElse(null);

                switch (item.getOperationType()) {
                    case INSERT:
                        if (existing != null) {
                            return ResponseEntity.badRequest().body("Cannot insert: entry with id " + entry.getId() + " already exists");
                        }
                        vaultService.saveWithEncryption(entry, masterKey);
                        break;
                    case UPDATE:
                        if (existing != null) {
                            if (entry.getUpdatedAt() != null && existing.getUpdatedAt() != null &&
                                    entry.getUpdatedAt().isBefore(existing.getUpdatedAt())) {
                                continue;
                            }
                            vaultService.saveWithEncryption(entry, masterKey);
                        } else {
                            return ResponseEntity.badRequest().body("Cannot update: entry with id " + entry.getId() + " not found");
                        }
                        break;
                    case DELETE:
                        syncQueueService.applyClientChange(entry.getUser(), item.toChangeDTO());
                        break;
                    default:
                        return ResponseEntity.badRequest().body("Unknown operation type: " + item.getOperationType());
                }

                syncQueueService.markAsDone(userId, entry.getId());
            }

            return ResponseEntity.ok("Sync completed successfully");
        } catch (Exception e) {
            return ResponseEntity.status(500).body("Server error: " + e.getMessage());
        }
    }
}
