package com.aegis.controllers;

import com.aegis.dto.DecryptRequest;
import com.aegis.dto.DecryptResponse;
import com.aegis.dto.VaultRequest;
import com.aegis.models.VaultEntry;
import com.aegis.services.VaultService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.Base64;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/vault")
public class VaultController {

    @Autowired
    private VaultService vaultService;

    @PostMapping
    public ResponseEntity<?> createVaultEntry(@RequestBody VaultRequest vaultRequest) {
        try {
            VaultEntry savedEntry = vaultService.saveFromRequest(vaultRequest);
            return ResponseEntity.ok(savedEntry);
        } catch (Exception e) {
            return ResponseEntity.badRequest()
                    .body(Map.of("error", "Ошибка при создании записи: " + e.getMessage()));
        }
    }

    @GetMapping("/{id}")
    public ResponseEntity<VaultEntry> getVaultEntryById(@PathVariable Long id) {
        Optional<VaultEntry> entryOpt = vaultService.findById(id);
        return entryOpt.map(ResponseEntity::ok)
                .orElseGet(() -> ResponseEntity.notFound().build());
    }

    @PutMapping("/{id}")
    public ResponseEntity<VaultEntry> updateVaultEntry(@PathVariable Long id,
                                                       @RequestBody VaultRequest vaultRequest) {
        try {
            VaultEntry updatedEntry = vaultService.updateFromRequest(id, vaultRequest);
            return ResponseEntity.ok(updatedEntry);
        } catch (Exception e) {
            return ResponseEntity.badRequest().build();
        }
    }

    @DeleteMapping("/{id}")
    public ResponseEntity<Void> deleteVaultEntry(@PathVariable Long id,
                                                 @RequestParam Long userId) {
        vaultService.deleteVaultEntryAndRelatedSync(id, userId);
        return ResponseEntity.noContent().build();
    }

    @GetMapping("/user/{userId}")
    public ResponseEntity<List<VaultEntry>> getVaultEntriesByUserId(@PathVariable Long userId) {
        List<VaultEntry> entries = vaultService.findByUserId(userId);
        return ResponseEntity.ok(entries);
    }

    @PostMapping("/{id}/decrypt")
    public ResponseEntity<DecryptResponse> decryptPasswordPost(@PathVariable Long id,
                                                               @RequestBody DecryptRequest request) {
        try {
            DecryptResponse response = vaultService.decryptPasswordById(id, request);
            if ("error".equals(response.getStatus())) {
                return ResponseEntity.badRequest().body(response);
            }
            return ResponseEntity.ok(response);
        } catch (Exception e) {
            return ResponseEntity.status(500)
                    .body(new DecryptResponse("error", null, e.getMessage()));
        }
    }
}
