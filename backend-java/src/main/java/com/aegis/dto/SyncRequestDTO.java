package com.aegis.dto;

import java.time.LocalDateTime;

public class SyncRequestDTO {
    private LocalDateTime lastSyncTime;

    public LocalDateTime getLastSyncTime() {
        return lastSyncTime;
    }

    public void setLastSyncTime(LocalDateTime lastSyncTime) {
        this.lastSyncTime = lastSyncTime;
    }
}
