package com.aegis.dto;

import com.aegis.models.VaultEntry;

public class SyncRequestItem {
    public enum OperationType {
        INSERT, UPDATE, DELETE
    }

    private OperationType operationType;
    private VaultEntry vaultEntry;

    // Геттеры и сеттеры
    public OperationType getOperationType() {
        return operationType;
    }

    public void setOperationType(OperationType operationType) {
        this.operationType = operationType;
    }

    public VaultEntry getVaultEntry() {
        return vaultEntry;
    }

    public void setVaultEntry(VaultEntry vaultEntry) {
        this.vaultEntry = vaultEntry;
    }

    public SyncChangeDTO toChangeDTO() {
        SyncChangeDTO dto = new SyncChangeDTO();
        dto.setOperationType(this.getOperationType().name());
        dto.setVaultEntry(this.getVaultEntry());
        return dto;
    }
}
