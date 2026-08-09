# bitXperts | Engineering Division

**Document ID:** BX-RSL-COD-CORE.MODELS  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends - Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts

---

## Document Revision History

| Version | Date | Author | Description / Changes |
| :--- | :--- | :--- | :--- |
| **1.0** | 2026-06-05 | Engineering Team | Initial core models schema design & documentation. |
| **1.1** | 2026-06-08 | Engineering Team | Added unified dynamic stat ledger and computed base stats properties. |
| **1.2** | 2026-08-08 | Engineering Team | Added enum definitions and document revision history control. |
| **1.3** | 2026-08-08 | Engineering Team | Split specification into modular, object-specific documentation files. |

---

## 1. Purpose
The purpose of this documentation suite is to provide a comprehensive overview of the core models used in the Raid: Shadow Legends Intelligent Companion project. 

## 2. Entity Relationship Matrix

| Source Entity | Target Entity | Relationship Type | Foreign Key Property | On Delete Behavior |
| :--- | :--- | :--- | :--- | :--- |
| `Account` | `User` | Many-to-One | `UserId` (Implicit/Explicit) | Cascade |
| `AccountChampion` | `Account` | Many-to-One | `AccountId` | Cascade |
| `AccountChampion` | `Champion` | Many-to-One | `ChampionId` | Restrict |
| `Champion` | `ChampionFaction` | Many-to-One | `FactionId` | Restrict |
| `Champion` | `ChampionRarity` | Many-to-One | `RarityId` | Restrict |

## 3. Core Models Index
* [`User.md`](./User.md) - System user authentication and identity record.
* [`Account.md`](./Account.md) - Game account credentials and roster mapping.
* [`Champion.md`](./Champion.md) - Global champion metadata, factions, and rarities.
* [`AccountChampion.md`](./AccountChampion.md) - User-owned champion instances with dynamic stat ledgers.