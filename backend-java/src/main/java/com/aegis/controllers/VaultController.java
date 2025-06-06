package com.aegis.controllers;

import com.aegis.models.User;
import com.aegis.models.VaultEntry;
import com.aegis.repositories.UserRepository;
import com.aegis.services.VaultService;
import com.aegis.util.CryptoUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.Arrays;
import java.util.Base64;
import java.util.List;

@RestController
@RequestMapping("/api/vault")
public class VaultController {

    @Autowired
    private VaultService vaultService;

    @Autowired
    private UserRepository userRepository;

    @PostMapping
    public VaultEntry createVaultEntry(@RequestBody VaultRequest request) throws Exception {
        VaultEntry entry = request.getEntry();

        if (entry.getUser() == null || entry.getUser().getId() == null) {
            throw new RuntimeException("User ID must be specified in the VaultEntry");
        }

        User user = userRepository.findById(entry.getUser().getId())
                .orElseThrow(() -> new RuntimeException("User not found"));

        byte[] decryptedMasterKey = CryptoUtils.decryptMasterKey(user.getMasterKeyEncrypted(), request.getPassword());
        byte[] masterKeyFromRequest = Base64.getDecoder().decode(request.getMasterKeyBase64());

        if (!Arrays.equals(decryptedMasterKey, masterKeyFromRequest)) {
            throw new RuntimeException("Master key does not match the user");
        }

        entry.setUser(user);
        return vaultService.saveWithEncryption(entry, masterKeyFromRequest);
    }

    @PutMapping("/{id}")
    public VaultEntry updateVaultEntry(@PathVariable Long id, @RequestBody VaultRequest request) {
        VaultEntry updatedEntry = request.getEntry();

        VaultEntry existingEntry = vaultService.findById(id)
                .orElseThrow(() -> new RuntimeException("VaultEntry not found with id: " + id));

        existingEntry.setTitle(updatedEntry.getTitle());
        existingEntry.setUsername(updatedEntry.getUsername());
        existingEntry.setUrl(updatedEntry.getUrl());
        existingEntry.setNotes(updatedEntry.getNotes());

        if (updatedEntry.getUser() == null || updatedEntry.getUser().getId() == null) {
            throw new RuntimeException("User ID must be specified in the VaultEntry");
        }

        User user = userRepository.findById(updatedEntry.getUser().getId())
                .orElseThrow(() -> new RuntimeException("User not found with id: " + updatedEntry.getUser().getId()));

        existingEntry.setUser(user);

        if (updatedEntry.getPasswordPlain() != null && !updatedEntry.getPasswordPlain().isEmpty()) {
            existingEntry.setPasswordPlain(updatedEntry.getPasswordPlain());
        } else {
            existingEntry.setPasswordPlain(null);
        }

        byte[] masterKey = Base64.getDecoder().decode(request.getMasterKeyBase64());
        return vaultService.saveWithEncryption(existingEntry, masterKey);
    }

    @GetMapping("/{id}")
    public VaultEntry getVaultEntryById(@PathVariable Long id) {
        return vaultService.findById(id).orElse(null);
    }

    @GetMapping("/user/{userId}")
    public List<VaultEntry> getVaultEntriesByUser(@PathVariable Long userId) {
        return vaultService.findByUserId(userId);
    }

    @DeleteMapping("/{id}")
    public void deleteVaultEntry(@PathVariable Long id) {
        vaultService.deleteById(id);
    }


    @PostMapping("/{id}/decrypt")
    public DecryptResponse decryptPasswordPost(@PathVariable Long id, @RequestBody DecryptRequest request) {
        try {
            VaultEntry entry = vaultService.findById(id)
                    .orElseThrow(() -> new RuntimeException("VaultEntry not found"));
            byte[] masterKey = Base64.getDecoder().decode(request.getMasterKeyBase64());
            String password = vaultService.decryptPassword(entry, masterKey);
            return new DecryptResponse("success", password, null);
        } catch (Exception e) {
            return new DecryptResponse("error", null, e.getMessage());
        }
    }

    public static class DecryptRequest {
        private String masterKeyBase64;

        public String getMasterKeyBase64() {
            return masterKeyBase64;
        }

        public void setMasterKeyBase64(String masterKeyBase64) {
            this.masterKeyBase64 = masterKeyBase64;
        }
    }

    public static class DecryptResponse {
        private String status;
        private String password;
        private String message;

        public DecryptResponse(String status, String password, String message) {
            this.status = status;
            this.password = password;
            this.message = message;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }

        public String getPassword() {
            return password;
        }

        public void setPassword(String password) {
            this.password = password;
        }

        public String getMessage() {
            return message;
        }

        public void setMessage(String message) {
            this.message = message;
        }
    }

    public static class VaultRequest {
        private VaultEntry entry;
        private String masterKeyBase64;

        public String getPassword() {
            return password;
        }

        public void setPassword(String password) {
            this.password = password;
        }

        private String password;

        public VaultEntry getEntry() {
            return entry;
        }

        public void setEntry(VaultEntry entry) {
            this.entry = entry;
        }

        public String getMasterKeyBase64() {
            return masterKeyBase64;
        }

        public void setMasterKeyBase64(String masterKeyBase64) {
            this.masterKeyBase64 = masterKeyBase64;
        }
    }
}
