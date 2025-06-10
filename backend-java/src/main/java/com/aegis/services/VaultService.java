package com.aegis.services;

import com.aegis.dto.DecryptRequest;
import com.aegis.dto.DecryptResponse;
import com.aegis.dto.VaultRequest;
import com.aegis.models.VaultEntry;
import com.aegis.repositories.SyncQueueRepository;
import com.aegis.repositories.VaultEntryRepository;
import com.aegis.util.CryptoUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.nio.charset.StandardCharsets;
import java.util.Base64;
import java.util.List;
import java.util.Optional;

@Service
public class VaultService {
    private static final Logger logger = LoggerFactory.getLogger(VaultService.class);

    @Autowired
    private SyncQueueRepository syncQueueRepository;

    @Autowired
    private VaultEntryRepository vaultEntryRepository;

    @Transactional
    public VaultEntry saveWithEncryption(VaultEntry entry, byte[] masterKey) {
        try {
            if (masterKey == null || masterKey.length != 32) {
                throw new IllegalArgumentException("Master key должен быть 32 байта!");
            }
            if (entry.getPasswordPlain() != null) {
                logger.info("Encrypting password for entry titled: {}", entry.getTitle());
                byte[] encryptedPassword = CryptoUtils.encryptWithKey(
                        entry.getPasswordPlain().getBytes(StandardCharsets.UTF_8), masterKey);
                entry.setPasswordEncrypted(encryptedPassword);
                entry.setPasswordPlain(null);
            } else if (entry.getPasswordEncrypted() == null) {
                throw new IllegalArgumentException("Не указан пароль для шифрования, и поле passwordEncrypted пустое");
            }
            VaultEntry saved = vaultEntryRepository.save(entry);
            logger.info("Saved VaultEntry with id = {}", saved.getId());
            return saved;
        } catch (Exception e) {
            logger.error("Error encrypting password", e);
            throw new RuntimeException("Ошибка при шифровании пароля: " + e.getMessage(), e);
        }
    }

    @Transactional
    public VaultEntry update(VaultEntry entry) {
        if (entry.getId() == null) {
            throw new IllegalArgumentException("ID не может быть null при обновлении");
        }
        logger.info("Updating VaultEntry with id = {}", entry.getId());
        return vaultEntryRepository.save(entry);
    }

    public String decryptPassword(VaultEntry entry, byte[] masterKey) throws Exception {
        if (entry.getPasswordEncrypted() == null) return null;
        byte[] decryptedBytes = CryptoUtils.decryptWithKey(entry.getPasswordEncrypted(), masterKey);
        return new String(decryptedBytes, StandardCharsets.UTF_8);
    }

    public List<VaultEntry> findByUserId(Long userId) {
        return vaultEntryRepository.findByUserIdWithUser(userId);
    }

    public Optional<VaultEntry> findById(Long id) {
        return vaultEntryRepository.findByIdWithUser(id);
    }

    public void deleteById(Long id) {
        vaultEntryRepository.deleteById(id);
    }

    public List<VaultEntry> findAll() {
        return vaultEntryRepository.findAll();
    }

    @Transactional
    public VaultEntry saveFromRequest(VaultRequest vaultRequest) {
        VaultEntry entry = vaultRequest.getEntry();

        byte[] masterKey = Base64.getDecoder().decode(vaultRequest.getMasterKeyBase64());

        if (vaultRequest.getPassword() != null && !vaultRequest.getPassword().isEmpty()) {
            entry.setPasswordPlain(vaultRequest.getPassword());
        }

        return saveWithEncryption(entry, masterKey);
    }

    @Transactional
    public VaultEntry updateFromRequest(Long id, VaultRequest vaultRequest) {
        VaultEntry entry = vaultRequest.getEntry();
        entry.setId(id);

        byte[] masterKey = Base64.getDecoder().decode(vaultRequest.getMasterKeyBase64());

        if (vaultRequest.getPassword() != null && !vaultRequest.getPassword().isEmpty()) {
            entry.setPasswordPlain(vaultRequest.getPassword());
        }

        return saveWithEncryption(entry, masterKey);
    }

    public DecryptResponse decryptPasswordById(Long id, DecryptRequest request) {
        try {
            Optional<VaultEntry> entryOpt = findById(id);
            if (entryOpt.isEmpty()) {
                return new DecryptResponse("error", null, "VaultEntry not found");
            }
            VaultEntry entry = entryOpt.get();

            if (request.getMasterKeyBase64() == null) {
                return new DecryptResponse("error", null, "MasterKeyBase64 is null");
            }

            byte[] masterKey = Base64.getDecoder().decode(request.getMasterKeyBase64());

            if (entry.getPasswordEncrypted() == null) {
                return new DecryptResponse("error", null, "Encrypted password is null");
            }

            String password = decryptPassword(entry, masterKey);
            return new DecryptResponse("success", password, null);

        } catch (Exception e) {
            logger.error("Ошибка дешифровки для записи ID=" + id, e);
            String errMsg = e.getMessage() != null ? e.getMessage() : "Unknown error during decryption";
            return new DecryptResponse("error", null, errMsg);
        }
    }
    @Transactional
    public void deleteVaultEntryAndRelatedSync(Long vaultEntryId, Long userId) {
        syncQueueRepository.deleteByVaultEntryIdAndUserId(vaultEntryId, userId);

        vaultEntryRepository.deleteById(vaultEntryId);
    }
}