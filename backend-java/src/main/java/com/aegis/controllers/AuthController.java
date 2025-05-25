package com.aegis.controllers;

import com.aegis.models.User;
import com.aegis.repositories.UserRepository;
import com.aegis.util.CryptoUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.web.bind.annotation.*;

import java.util.Base64;
import java.util.HashMap;
import java.util.Map;
import java.util.Optional;

@RestController
@RequestMapping("/api/auth")
public class AuthController {
    private static final Logger logger = LoggerFactory.getLogger(AuthController.class);

    @Autowired
    private UserRepository userRepository;

    @Autowired
    private PasswordEncoder passwordEncoder;

    @PostMapping("/register")
    public String register(@RequestBody User user) {
        if (userRepository.findByEmail(user.getEmail()).isPresent()) {
            return "Email already registered";
        }

        try {
            String rawPassword = user.getPlainPassword();  // правильное поле с незашифрованным паролем
            if (rawPassword == null || rawPassword.isEmpty()) {
                return "Password cannot be empty";
            }
            String encodedPassword = passwordEncoder.encode(rawPassword);
            user.setPasswordHash(encodedPassword);

            byte[] masterKey = CryptoUtils.generateMasterKey();
            byte[] encryptedMasterKey = CryptoUtils.encryptMasterKey(masterKey, rawPassword);
            user.setMasterKeyEncrypted(encryptedMasterKey);

            userRepository.save(user);
            return "Registration successful";

        } catch (Exception e) {
            logger.error("Error during user registration", e);
            return "Registration failed: " + e.getMessage();
        }
    }

    @PostMapping("/login")
    public Map<String, String> login(@RequestBody User loginRequest) {
        Optional<User> userOpt = userRepository.findByEmail(loginRequest.getEmail());
        Map<String, String> response = new HashMap<>();

        if (userOpt.isPresent()) {
            User user = userOpt.get();
            String rawPassword = loginRequest.getPlainPassword();
            if (passwordEncoder.matches(rawPassword, user.getPasswordHash())) {
                try {
                    byte[] decryptedMasterKey = CryptoUtils.decryptMasterKey(user.getMasterKeyEncrypted(), rawPassword);
                    String masterKeyBase64 = Base64.getEncoder().encodeToString(decryptedMasterKey);

                    response.put("message", "Login successful");
                    response.put("userId", user.getId().toString());
                    response.put("masterKeyBase64", masterKeyBase64);
                    return response;
                } catch (Exception e) {
                    logger.error("Failed to decrypt masterKey on login", e);
                    response.put("message", "Login failed: error decrypting master key");
                    return response;
                }
            }
        }
        response.put("message", "Invalid email or password");
        return response;
    }
}

