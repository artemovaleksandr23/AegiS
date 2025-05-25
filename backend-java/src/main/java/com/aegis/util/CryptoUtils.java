package com.aegis.util;

import javax.crypto.*;
import javax.crypto.spec.*;
import java.nio.ByteBuffer;
import java.security.*;
import java.security.spec.*;

public class CryptoUtils {

    public static byte[] generateMasterKey() {
        byte[] key = new byte[32];
        new SecureRandom().nextBytes(key);
        return key;
    }

    public static byte[] encryptMasterKey(byte[] masterKey, String password) throws Exception {
        SecretKey key = deriveKeyFromPassword(password);
        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        byte[] iv = new byte[12]; new SecureRandom().nextBytes(iv);
        cipher.init(Cipher.ENCRYPT_MODE, key, new GCMParameterSpec(128, iv));
        byte[] encrypted = cipher.doFinal(masterKey);
        return ByteBuffer.allocate(iv.length + encrypted.length).put(iv).put(encrypted).array();
    }

    public static byte[] decryptMasterKey(byte[] encrypted, String password) throws Exception {
        SecretKey key = deriveKeyFromPassword(password);
        ByteBuffer buffer = ByteBuffer.wrap(encrypted);
        byte[] iv = new byte[12]; buffer.get(iv);
        byte[] cipherText = new byte[buffer.remaining()]; buffer.get(cipherText);
        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        cipher.init(Cipher.DECRYPT_MODE, key, new GCMParameterSpec(128, iv));
        return cipher.doFinal(cipherText);
    }

    public static SecretKey deriveKeyFromPassword(String password) throws Exception {
        byte[] salt = "some_salt_or_random".getBytes();
        SecretKeyFactory factory = SecretKeyFactory.getInstance("PBKDF2WithHmacSHA256");
        KeySpec spec = new PBEKeySpec(password.toCharArray(), salt, 65536, 256);
        return new SecretKeySpec(factory.generateSecret(spec).getEncoded(), "AES");
    }

    public static byte[] encryptWithKey(byte[] data, byte[] rawKey) throws Exception {
        SecretKey key = new SecretKeySpec(rawKey, "AES");
        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        byte[] iv = new byte[12]; new SecureRandom().nextBytes(iv);
        cipher.init(Cipher.ENCRYPT_MODE, key, new GCMParameterSpec(128, iv));
        byte[] encrypted = cipher.doFinal(data);
        return ByteBuffer.allocate(iv.length + encrypted.length).put(iv).put(encrypted).array();
    }

    public static byte[] decryptWithKey(byte[] encrypted, byte[] rawKey) throws Exception {
        SecretKey key = new SecretKeySpec(rawKey, "AES");
        ByteBuffer buffer = ByteBuffer.wrap(encrypted);
        byte[] iv = new byte[12]; buffer.get(iv);
        byte[] cipherText = new byte[buffer.remaining()]; buffer.get(cipherText);
        Cipher cipher = Cipher.getInstance("AES/GCM/NoPadding");
        cipher.init(Cipher.DECRYPT_MODE, key, new GCMParameterSpec(128, iv));
        return cipher.doFinal(cipherText);
    }
}
