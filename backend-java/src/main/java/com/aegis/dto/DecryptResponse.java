package com.aegis.dto;

public class DecryptResponse {
    private String status;
    private String password;
    private String message;

    public DecryptResponse() {}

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
