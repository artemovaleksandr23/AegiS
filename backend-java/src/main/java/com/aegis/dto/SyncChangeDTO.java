package com.aegis.dto;

import com.aegis.models.VaultEntry;

public class SyncChangeDTO {
    private Long entryId;
    private String operationType;
    private VaultEntry vaultEntry;

    public Long getEntryId() {
        return entryId;
    }

    public void setEntryId(Long entryId) {
        this.entryId = entryId;
    }

    public String getOperationType() {
        return operationType;
    }

    public void setOperationType(String operationType) {
        this.operationType = operationType;
    }

    public VaultEntry getVaultEntry() {
        return vaultEntry;
    }

    public void setVaultEntry(VaultEntry vaultEntry) {
        this.vaultEntry = vaultEntry;
    }
}
