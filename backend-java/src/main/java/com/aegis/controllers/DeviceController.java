package com.aegis.controllers;

import com.aegis.models.Device;
import com.aegis.models.User;
import com.aegis.services.DeviceService;
import com.aegis.services.UserService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/api/devices")
public class DeviceController {

    @Autowired
    private DeviceService deviceService;

    @Autowired
    private UserService userService;

    @PostMapping
    public Device createDevice(@RequestBody Device device) {
        // Проверка на наличие userId
        if (device.getUser() == null || device.getUser().getId() == null) {
            throw new RuntimeException("User ID is missing or invalid");
        }

        User user = userService.findById(device.getUser().getId())
                .orElseThrow(() -> new RuntimeException("User not found"));

        device.setUser(user);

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
}