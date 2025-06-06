package com.aegis.dto;

import java.time.LocalDateTime;
import java.util.List;

public class SyncResponseDTO {
    private List<SyncChangeDTO> changes;
    private LocalDateTime lastSyncTime;

    public SyncResponseDTO(List<SyncChangeDTO> changes, LocalDateTime lastSyncTime) {
        this.changes = changes;
        this.lastSyncTime = lastSyncTime;
    }

    public List<SyncChangeDTO> getChanges() {
        return changes;
    }

    public void setChanges(List<SyncChangeDTO> changes) {
        this.changes = changes;
    }

    public LocalDateTime getLastSyncTime() {
        return lastSyncTime;
    }

    public void setLastSyncTime(LocalDateTime lastSyncTime) {
        this.lastSyncTime = lastSyncTime;
    }
}
