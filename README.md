# <img src="src/UI-UX/Logo/AegIS.jpg" alt="AegiS Logo" width="100"/> AegiS - Secure Password Manager for Windows

> **AegiS** - это защищенный кроссплатформенный менеджер паролей с локальным шифрованием и облачной синхронизацией. Ваши данные под надежной защитой.

[![Build Status](https://img.shields.io/badge/build-passing-brightgreen)](https://git.pmik.sibsutis.ru/V.Gasan/aegis/-/pipelines)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-6.0-purple.svg)](https://dotnet.microsoft.com)
[![WPF](https://img.shields.io/badge/WPF-Yes-blueviolet.svg)](https://docs.microsoft.com/en-us/dotnet/desktop/wpf)
[![SQLite](https://img.shields.io/badge/SQLite-3-green.svg)](https://sqlite.org)

## 🔥 Key Features

<div style="display: flex; justify-content: space-between; flex-wrap: wrap;">
  <div style="width: 48%;">
    <h3>🛡️ Безопасность</h3>
    <ul>
      <li>Защита главного ключа с помощью AES256</li>
      <li>Безопасное локальное хранилище (SQLite с шифрованием)</li>
      <li>Безопасный обмен паролями</li>
    </ul>
  </div>
  <div style="width: 48%;">
    <h3>⚡ Функциональность</h3>
    <ul>
      <li>Синхронизация между устройствами через защищенный API</li>
      <li>Безопасное хранение заметок</li>
      <li>Автономный доступ с локальной базой данных</li>
      <li>Автоматическое заполнение форм</li>
    </ul>
  </div>
</div>

## 🏗️ System Architecture

```mermaid
graph TD
    A[WPF-клиент] --> B[Локальная база данных SQLite]
    A --> C[Серверный API]
    B --> D[Зашифрованное хранилище]
    C --> E[Служба аутентификации]
    C --> F[Служба синхронизации]
    C --> G[Служба хранилища]
    D --> H[Шифрование]


    