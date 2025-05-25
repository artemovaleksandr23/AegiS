package com.aegis.services;

import com.aegis.models.User;
import com.aegis.repositories.UserRepository;
import com.aegis.util.CryptoUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.crypto.bcrypt.BCrypt;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.Optional;

@Service
public class UserService {

    @Autowired
    private UserRepository userRepository;

    public User registerUser(User user) {
        if (user.getPlainPassword() == null) {
            throw new IllegalArgumentException("rawPassword cannot be null");
        }
        try {
            String hashedPassword = BCrypt.hashpw(user.getPlainPassword(), BCrypt.gensalt());
            user.setPasswordHash(hashedPassword);

            byte[] masterKey = CryptoUtils.generateMasterKey();
            byte[] encryptedMasterKey = CryptoUtils.encryptMasterKey(masterKey, user.getPlainPassword());
            user.setMasterKeyEncrypted(encryptedMasterKey);

            user.setPlainPassword(null); // очистить plainPassword из памяти

            return userRepository.save(user);
        } catch (Exception e) {
            throw new RuntimeException("Ошибка при шифровании masterKey", e);
        }
    }

    public Optional<User> authenticateUser(String email, String plainPassword) {
        Optional<User> userOpt = userRepository.findByEmail(email);
        if (userOpt.isPresent()) {
            User user = userOpt.get();
            if (BCrypt.checkpw(plainPassword, user.getPasswordHash())) {
                try {
                    byte[] masterKey = CryptoUtils.decryptMasterKey(user.getMasterKeyEncrypted(), plainPassword);
                    return Optional.of(user);
                } catch (Exception e) {
                    throw new RuntimeException("Не удалось расшифровать masterKey", e);
                }
            }
        }
        return Optional.empty();
    }

    public List<User> findAll() {
        return userRepository.findAll();
    }

    public Optional<User> findById(Long id) {
        return userRepository.findById(id);
    }

    public User save(User user) {
        return userRepository.save(user);
    }

    public void deleteById(Long id) {
        userRepository.deleteById(id);
    }
}
