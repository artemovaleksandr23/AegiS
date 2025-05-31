package com.aegis.util;

import javax.crypto.*;
import javax.crypto.spec.*;
import java.nio.ByteBuffer;
import java.security.*;
import java.security.spec.*;
import java.util.Arrays;
import java.util.logging.Logger;

public class CryptoUtils {

    private static final Logger LOGGER = Logger.getLogger(CryptoUtils.class.getName());

    private static final int SALT_LENGTH = 16;
    private static final int IV_LENGTH = 12;
    private static final int GCM_TAG_LENGTH = 128;
    private static final int KEY_SIZE = 256;
    private static final int ITERATIONS = 65536;
    private static final byte VERSION = 1;


    public static byte[] generateMasterKey() {
        byte[] key = new byte[KEY_SIZE / 8];
        new SecureRandom().nextBytes(key);
        return key;
    }

    public static byte[] encryptMasterKey(byte[] masterKey, String password) throws Exception {
        byte[] salt = generateRandomBytes(SALT_LENGTH);
        SecretKey key = deriveKeyFromPassword(password, salt);
        return encryptWithMetadata(masterKey, key, salt);
    }

    public static byte[] decryptMasterKey(byte[] encryptedData, String password) throws Exception {
        ByteBuffer buffer = ByteBuffer.wrap(encryptedData);
        byte version = buffer.get();
        if (version != VERSION) {
            throw new IllegalArgumentException("Unsupported encryption version: " + version);
        }

        byte[] salt = new byte[SALT_LENGTH]; buffer.get(salt);
        byte[] iv = new byte[IV_LENGTH]; buffer.get(iv);
        byte[] cipherText = new byte[buffer.remaining()]; buffer.get(cipherText);

        SecretKey key = deriveKeyFromPassword(password, salt);
        return decryptAESGCM(cipherText, key, iv);
    }

    public static byte[] encryptWithKey(byte[] data, byte[] rawKey) throws Exception {
        SecretKey key = new SecretKeySpec(rawKey, "AES");
        byte[] iv = generateRandomBytes(IV_LENGTH);
        byte[] cipherText = encryptAESGCM(data, key, iv);
        return wrapWithIvAndVersion(iv, cipherText);
    }

    public static byte[] decryptWithKey(byte[] encryptedData, byte[] rawKey) throws Exception {
        ByteBuffer buffer = ByteBuffer.wrap(encryptedData);
        byte version = buffer.get();
        if (version != VERSION) {
            throw new IllegalArgumentException("Unsupported encryption version: " + version);
        }

        byte[] iv = new byte[IV_LENGTH]; buffer.get(iv);
        byte[] cipherText = new byte[buffer.remaining()]; buffer.get(cipherText);

        SecretKey key = new SecretKeySpec(rawKey, "AES");
        return decryptAESGCM(cipherText, key, iv);
    }

    private static byte[] encryptWithMetadata(byte[] data, SecretKey key, byte[] salt) throws Exception {
        byte[] iv = generateRandomBytes(IV_LENGTH);
        byte[] cipherText = encryptAESGCM(data, key, iv);

        ByteBuffer buffer = ByteBuffer.allocate(1 + salt.length + iv.length + cipherText.length);
        buffer.put(VERSION);
        buffer.put(salt);
        buffer.put(iv);
        buffer.put(cipherText);
        return buffer.array();
    }

    private static byte[] encryptAESGCM(byte[] data, SecretKey key, byte[] iv) throws Exception {
        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        cipher.init(Cipher.ENCRYPT_MODE, key, new GCMParameterSpec(GCM_TAG_LENGTH, iv));
        return cipher.doFinal(data);
    }

    private static byte[] decryptAESGCM(byte[] cipherText, SecretKey key, byte[] iv) throws Exception {
        try {
            Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
            cipher.init(Cipher.DECRYPT_MODE, key, new GCMParameterSpec(GCM_TAG_LENGTH, iv));
            return cipher.doFinal(cipherText);
        } catch (AEADBadTagException e) {
            LOGGER.warning("Decryption failed: authentication tag mismatch.");
            throw new SecurityException("Invalid password or corrupted data.");
        }
    }

    private static SecretKey deriveKeyFromPassword(String password, byte[] salt) throws Exception {
        SecretKeyFactory factory = SecretKeyFactory.getInstance("PBKDF2WithHmacSHA256");
        KeySpec spec = new PBEKeySpec(password.toCharArray(), salt, ITERATIONS, KEY_SIZE);
        return new SecretKeySpec(factory.generateSecret(spec).getEncoded(), "AES");
    }

    private static byte[] generateRandomBytes(int length) {
        byte[] bytes = new byte[length];
        new SecureRandom().nextBytes(bytes);
        return bytes;
    }

    private static byte[] wrapWithIvAndVersion(byte[] iv, byte[] cipherText) {
        ByteBuffer buffer = ByteBuffer.allocate(1 + iv.length + cipherText.length);
        buffer.put(VERSION);
        buffer.put(iv);
        buffer.put(cipherText);
        return buffer.array();
    }
}