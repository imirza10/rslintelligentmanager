# bitXperts | Engineering Division

**Document ID:** BX-RSL-PRJ-001  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends - Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts

---

## 1. Executive Summary & Solution Vision
For the game **Raid: Shadow Legends**, **bitXperts** is developing an advanced, personal management and community-driven companion application. The objective of this application is to streamline resource management, inventory tracking, roster statistics, and tactical planning for players.

---

## 2. Core Operational Modules

### 2.1 Accounts

* Add and remove game account profiles.

### 2.2 Champions & Roster
* Add and remove champion factions.
* Configure champion rarities (Mythical, Legendary, Epic, Rare, Uncommon, Common).
* Manage champion roles (Attack, Defense, HP, Support).
* Register individual champions and associate them with specific accounts when pulled.
* Track champion statistics accross multiple sources: **Base Stats**, **Arena Bonuses**, **Live Arena (Area) Bonuses**, and **Relics**.

### 2.3 Artifacts & Accessories
* Add and remove artifact and accessory types.
* Configure artifact and accessory sets and set advantages/bonuses.
* Link and associate gear pieces with specific champions.
* Provide intelligent recommendations for the best artifacts suited for a given champion.

### 2.4 Shards & Summoning
* Manage shard types and individual shard inventories.
* Define and track mercy counters per shard type and champion rarity type.
* Support summon simulations for single (1x) and multi (10x) summons.
* Integrate a background worker that monitors gameplay and provides automated hints when summons are executed, eliminating the need for manual tracking.

### 2.5 Soulstones
* Add, remove and manage soul stone types and individual soulstones.

### 2.6 Promo Codes
* Manage promo codes with associated details.
* Associate redeemed promo codes with specific game accounts.

### 2.7 Simulator & Automation Engine
* The application's background worker will:
  * Launch Plarium Play and manage game sessions.
  * Add/remove existing accounts and switch between them seamlessly.
  * Automate the game launch process and wait for Raid Shadow Legends to load.
  * Configure and execute gameplay steps based on user-defined sequences.
  * Enable AI-driven control of the simulator for enhanced automation and efficiency.

---

## Documentation Control & Revision History

| Version | Date | Author | Description of Change |
| :--- | :--- | :--- | :--- |
| 1.0.0 | August, 2026 | bitXperts Architecture Team | Initial enterprise project charter and solution idea established. |