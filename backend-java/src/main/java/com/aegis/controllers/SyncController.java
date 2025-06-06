package com.aegis.controllers;

import com.aegis.dto.SyncRequestItem;
import com.aegis.models.SyncQueue;
import com.aegis.models.VaultEntry;
import com.aegis.services.SyncQueueService;
import com.aegis.services.VaultService;
import org.springframework.beans.factory.annotation.Autowired;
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
    public void sync(@RequestHeader("X-Master-Key") String base64MasterKey,
                     @RequestBody List<SyncRequestItem> requestItems) throws Exception {

        byte[] masterKey = java.util.Base64.getDecoder().decode(base64MasterKey);

        for (SyncRequestItem item : requestItems) {
            VaultEntry entry = item.getVaultEntry();
            Long userId = entry.getUser().getId();

            switch (item.getOperationType()) {
                case INSERT, UPDATE -> vaultService.saveWithEncryption(entry, masterKey);
                case DELETE -> vaultService.deleteById(entry.getId());
                default -> throw new IllegalArgumentException("Unknown operation type: " + item.getOperationType());
            }

            syncQueueService.markAsDone(userId, entry.getId(), item.getOperationType().name());
        }
    }
}
