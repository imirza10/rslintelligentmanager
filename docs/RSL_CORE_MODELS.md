# bitXperts | Engineering Division

**Document ID:** BX-RSL-COD-CORE.MODELS  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends - Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts

---

## 1. Purpose
The purpose of this document is to provide a comprehensive overview of the core models used in the Raid: Shadow Legends Intelligent Companion project. It outlines the architecture, design principles, and implementation details of the models that form the backbone of the system.

---

## 2. Entity Relationship Matrix

| Source Entity | Target Entity | Relationship Type | Foreign Key Property | On Delete Behavior |
| :--- | :--- | :--- | :--- | :--- |
| `Account` | `User` | Many-to-One | `UserId` (Implicit/Explicit) | Cascade |
| `AccountChampion` | `Account` | Many-to-One | `AccountId` | Cascade |
| `AccountChampion` | `Champion` | Many-to-One | `ChampionId` | Restrict |
| `Champion` | `ChampionFaction` | Many-to-One | `FactionId` | Restrict |
| `Champion` | `ChampionRarity` | Many-to-One | `RarityId` | Restrict |

---

## 3. Enumerations

### StatType (Enum)
Defines the distinct game attributes tracked across champions and modifiers.
* **Values:** `Hp`, `Atk`, `Def`, `Spd`, `CritRate`, `CritDmg`, `Resistance`, `Accuracy`.

### StatSource (Enum / Entity)
Defines the origin of a stat modification.
* **Values:** `Base`, `Artifacts`, `Masteries`, `AreaBonus`, `Blessings`.

---

## 4. Objects & Models

### Account
* **Type:** Class | Weak
* **Dependencies:**
    * [User](#user)
* **Properties:**
    * **Id:** Gets or sets unique id.
        * **Type:** `int`
        * **DB-01 (Primary Key):** `true`
        * **DB-02 (Auto Increment):** `true`
    * **Name:** Gets or sets the name.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `true`
    * **PlariumName:** Gets or sets the Plarium name.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `true`
        * **DB-03 (Unique):** `true`
    * **PlariumPassword:** Gets or sets the Plarium password.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `true`
        * **DB-03 (Unique):** `false`
    * **CreatedAt:** Gets or sets the creation date and time.
        * **Type:** `DateTime`
        * **DB-01 (Nullable):** `false`
        * **DB-02 (Default Value):** `Current Timestamp`
        * **DB-03 (Unique):** `false`
    * **Roster:** Gets the roster of champions associated with the account.
        * **Type:** Collection of [AccountChampion](#accountchampion) objects

---

### AccountChampion
* **Type:** Class | Weak
* **Dependencies:**
    * [Account](#account)
    * [Champion](#champion)
* **Properties:**
    * **Id:** Gets or sets unique id.
        * **Type:** `string` (Guid)
        * **DB-01 (Primary Key):** `true`
    * **AccountId:** Gets or sets the associated account id.
        * **Type:** `int`
        * **DB-01 (Foreign Key):** `true` (References [Account](#account))
        * **DB-02 (Nullable):** `false`
    * **ChampionId:** Gets or sets the associated champion definition id.
        * **Type:** `int`
        * **DB-01 (Foreign Key):** `true` (References [Champion](#champion))
        * **DB-02 (Nullable):** `false`
    * **Level:** Gets or sets the champion's level.
        * **Type:** `int`
        * **DB-01 (Nullable):** `false`
    * **Rank:** Gets or sets the champion's rank.
        * **Type:** `int`
        * **DB-01 (Nullable):** `false`
    * **Star:** Gets or sets the champion's star level.
        * **Type:** `int`
        * **DB-01 (Nullable):** `false`
    * **DuplicateCount:** Gets or sets the duplicate count/fusion tracking.
        * **Type:** `int`
        * **DB-01 (Nullable):** `false`
    * **StatModifiers:** Gets the dynamic ledger of stat modifiers (Base stats, gear, masteries).
        * **Type:** Collection of `AccountChampionStatModifier` objects
    * **BaseStats:** Gets the projected base statistics computed from the stat modifier ledger.
        * **Type:** `ChampionStats` (Computed Property)

---

### Champion
* **Type:** Class | Weak
* **Dependencies:**
    * [ChampionFaction](#championfaction)
    * [ChampionRarity](#championrarity)
* **Properties:**
    * **Id:** Gets or sets unique id.
        * **Type:** `int`
        * **DB-01 (Primary Key):** `true`
        * **DB-02 (Auto Increment):** `true`
    * **Name:** Gets or sets the champion's name.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `true`

---

### ChampionFaction
* **Type:** Class | Strong
* **Properties:**
    * **Id:** Gets or sets unique id.
        * **Type:** `int`
        * **DB-01 (Primary Key):** `true`
        * **DB-02 (Auto Increment):** `true`
    * **Name:** Gets or sets the faction's name.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `true`

---

### ChampionRarity
* **Type:** Class | Strong
* **Properties:**
    * **Id:** Gets or sets unique id.
        * **Type:** `int`
        * **DB-01 (Primary Key):** `true`
        * **DB-02 (Auto Increment):** `true`
    * **Name:** Gets or sets the rarity's name.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `true`

---

### User
* **Type:** Class | Strong
* **Properties:**
    * **Id:** Gets or sets unique id.
        * **Type:** `int`
        * **DB-01 (Primary Key):** `true`
        * **DB-02 (Auto Increment):** `true`
    * **Username:** Gets or sets the username.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `true`
    * **Email:** Gets or sets the email address.
        * **Type:** `string`
        * **DB-01 (Length):** `256`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `true`
    * **PasswordHash:** Gets or sets the hashed password.
        * **Type:** `string`
        * **DB-01 (Length):** `512`
        * **DB-02 (Nullable):** `false`
        * **DB-03 (Unique):** `false`
    * **CreatedAt:** Gets or sets the creation date and time.
        * **Type:** `DateTime`
        * **DB-01 (Nullable):** `false`
        * **DB-02 (Default Value):** `Current Timestamp`
        * **DB-03 (Unique):** `false

---
## Document Revision History

| Version | Date | Author | Description / Changes |
| :--- | :--- | :--- | :--- |
| **1.0** | 2026-06-05 | Engineering Team | Initial core models schema design & documentation. |
| **1.1** | 2026-06-08 | Engineering Team | Added unified dynamic stat ledger and computed base stats properties. |
| **1.2** | 2026-08-08 | Engineering Team | Added enum definitions and document revision history control. |
| **1.3** | 2026-08-08 | Engineering Team | Added Entity Relationship Matrix and Database Indexing guidelines. |