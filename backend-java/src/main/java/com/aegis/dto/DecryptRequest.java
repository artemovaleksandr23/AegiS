package com.aegis.dto;

public class DecryptRequest {
    private String masterKeyBase64;

    public String getMasterKeyBase64() {
        return masterKeyBase64;
    }

    public void setMasterKeyBase64(String masterKeyBase64) {
        this.masterKeyBase64 = masterKeyBase64;
    }
}
