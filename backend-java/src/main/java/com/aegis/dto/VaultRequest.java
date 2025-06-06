package com.aegis.dto;

import com.aegis.models.VaultEntry;

public class VaultRequest {
    private VaultEntry entry;
    private String masterKeyBase64;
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

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }
}
