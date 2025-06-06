package com.aegis.controllers;

import com.aegis.models.Device;
import com.aegis.models.User;
import com.aegis.services.DeviceService;
import com.aegis.services.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import javax.servlet.http.HttpServletRequest;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.Instant;
import java.time.LocalDateTime;
import java.util.List;

@RestController
@RequestMapping("/api/devices")
public class DeviceController {

    @Autowired
    private DeviceService deviceService;

    @Autowired
    private UserService userService;

    @PostMapping
    public Device createDevice(@RequestBody Device device, HttpServletRequest request) {
        if (device.getUser() == null || device.getUser().getId() == null) {
            throw new RuntimeException("User ID is missing or invalid");
        }

        User user = userService.findById(device.getUser().getId())
                .orElseThrow(() -> new RuntimeException("User not found"));

        device.setUser(user);

        String userAgent = request.getHeader("User-Agent");
        String ipAddress = request.getRemoteAddr();

        if (userAgent != null) {
            String deviceName = parseUserAgent(userAgent);
            device.setDeviceName(deviceName);
        } else {
            device.setDeviceName("Unknown Device");
        }

        device.setDeviceToken(generateDeviceToken(userAgent, ipAddress));

        return deviceService.save(device);
    }

    @GetMapping("/{id}")
    public Device getDeviceById(@PathVariable Long id) {
        return deviceService.findById(id).orElse(null);
    }

    @PutMapping("/{id}")
    public Device updateDevice(@PathVariable Long id, @RequestBody Device updatedDevice) {
        updatedDevice.setId(id);
        return deviceService.save(updatedDevice);
    }

    @DeleteMapping("/{id}")
    public void deleteDevice(@PathVariable Long id) {
        deviceService.deleteById(id);
    }

    @GetMapping("/user/{userId}")
    public List<Device> getDevicesByUserId(@PathVariable Long userId) {
        return deviceService.findByUserId(userId);
    }

    private String parseUserAgent(String userAgent) {
        if (userAgent.contains("Windows")) {
            return "Computer (Windows)";
        } else if (userAgent.contains("Macintosh")) {
            return "Computer (Mac OS)";
        } else if (userAgent.contains("Android")) {
            return "Mobile (Android)";
        } else if (userAgent.contains("iPhone")) {
            return "Mobile (iPhone)";
        } else if (userAgent.contains("iPad")) {
            return "Tablet (iPad)";
        } else {
            return "Unknown Device";
        }
    }

    private String generateDeviceToken(String userAgent, String ip) {
        String input = (userAgent != null ? userAgent : "") + ip + Instant.now().toString();
        try {
            MessageDigest digest = MessageDigest.getInstance("SHA-256");
            byte[] hash = digest.digest(input.getBytes(StandardCharsets.UTF_8));
            StringBuilder hexString = new StringBuilder();
            for (byte b : hash) {
                hexString.append(String.format("%02x", b));
            }
            return hexString.toString();
        } catch (NoSuchAlgorithmException e) {
            throw new RuntimeException("Error generating device token", e);
        }
    }
    @PatchMapping("/{id}/sync")
    public Device updateLastSyncTime(@PathVariable Long id) {
        Device device = deviceService.findById(id)
                .orElseThrow(() -> new RuntimeException("Device not found"));
        device.setLastSyncTime(LocalDateTime.now());
        return deviceService.save(device);
    }
}
