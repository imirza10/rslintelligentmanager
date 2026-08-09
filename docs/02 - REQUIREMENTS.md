# bitXperts | Engineering Division

**Document ID:** BX-RSL-SRS-002  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts

---

## 1. Project Overview & Business Requirements

### 1.1 Project Overview
The objective is develop a personal management and community-driven companion application for Raid: Shadow Legends. The application handles manual account management, inventory tracking (champions, artifacts, shards, soulstones, food resources), advanced progression calculators (speed tuning, 6-star prioritization, gear filtering), summon simulations, and dynamic meta suggestions powered by a shared remote source of truth.

### 1.2 Business Requirements
* **BR-01 (Value Delivery):** Provide a comprehensive personal management and community-driven companion application for Raid: Shadow Legends players to optimize resource management, roster tracking and tatical planning.
* **BR-02 (Safety & Compliance):** Ensure core tracking and calculation features operate entirely client-side via manual inputs and local data storage, shielding users from automated gameplay penalties while maintaining a clear disclaimer of independence from Plarium.
* **BR-03 (Extensibility):** Establish a modular foundation (Vertical Slice Architecture) that enables seamless integration of remote web data (shared source of truth) and potential future cross-platform scaling.
* **BR-04 (Multi-Platform Reach):** Enable users to access and manage their companion data seamlessly across Windows Desktop, Web browsers, Android, and iOS devices.
* **BR-05 (Automated Delivery):** Establish automated build, test, and release pipelines (CI/CD) to streamline updates across all client targets and installer distributions.

---

## 2. User Requirements
* **UR-01 (Account Management):** As a player, I want to add, remove, and switch between multiple game accounts and redeem associated promo codes.
* **UR-02 (Roster & Progression Tracking):** As a player, I want to manage factions, roles, rarities, and detailed champion statistics by origin, and receive smart 6-star upgrade recommendations.
* **UR-03 (Gear & Inventory Control):** As a player, I want to track artifacts and accessories, link them to champions, and evaluate items using a smart keeper/sell rules engine.
* **UR-04 (Summon & Meta Integration):** As a player, I want to execute 1x/10x summons, track mercy counters, and instantly fetch dynamic team guides from a remote source when a champion is pulled.
* **UR-05 (Advanced Calculations):** As a player, I want to simulate multi-turn speed tunes and calculate exact food and resource blueprints for target upgrades.
* **UR-06 (Automation & Simulation):** As a background worker/AI actor, I want to launch Plarium Play, switch accounts, launch the game client, and simulate automated workflow steps.

---

## 3. Product Requirements (Core Modules)
* **PR-01 (Accounts Module):** Multi-account profile switcher and promotional code tracking subsystem.
* **PR-02 (Champions Module):** Faction, rarity, role, and source-categorized statistic management system coupled with Faction Wars/Doom Tower matrix trackers.
* **PR-03 (Gear Module):** Artifact/accessory type manager, set advantage mapping, and automated keep/sell filtering rules engine.
* **PR-04 (Summons & Soulstones Module):** Shard/soulstone inventory, mercy counter tracking per rarity, 1x/10x summon simulation, and remote web metadata fetcher.
* **PR-05 (Calculators Module):** Resource/food leveling blueprint calculator and visual speed-tuning timeline simulator.
* **PR-06 (Automation & Simulator Module):** Background worker interface for Plarium Play process management, game client execution, step recording, and AI control hooks.
* **PR-07 (Cross-Platform Client Suite):** Multi-client applications sharing core business logic via .NET libraries (or web services).
* **PR-08 (Distribution & Packaging):** Automated desktop installer generation and mobile app bundle packaging.
* **PR-09 (CI/CD Pipeline):** GitHub Actions workflows for continuous integration, automated testing, and release artifact generation.

---

## 4. Functional Requirements

### 4.1 Account & Promo Codes Management
* **FR-ACC-01:** The system must allow users to add and remove game accounts.
* **FR-ACC-02:** The system must support tracking promo codes with specific details and associate them with accounts upon use.

### 4.2 Champion & Roster Management
* **FR-CHP-01:** The system must allow users to add and remove factions, champion rarities, and champion roles.
* **FR-CHP-02:** The system must allow users to add and remove individual champions and associate them with specific accounts when pulled.
* **FR-CHP-03:** The system must track detailed champion statistics categorized by source such as: Base Stats, Artifact additions, Arena Bonuses, Live Arena (Area) Bonuses, and Relics.
* **FR-CHP-04:** The system must feature an intelligent progression advisor that evaluates the user's manual roster against stage requirements to recommend optimal targets for 6-star upgrades.
* **FR-CHP-05:** The system must provide a Faction Wars and Doom Tower matrix tracker to highlight owned champions meeting specific room or faction requirements.

### 4.3 Artifacts, Accessories & Gear Optimization
* **FR-ART-01:** The system must allow users to add, remove, and manage artifact and accessory types, sets, and set advantages.  FR-ART-02: The system must allow users to associate artifacts and accessories with specific champions.
* **FR-ART-03:** The system must provide recommendations for the best artifacts suited for a given champion.
* **FR-ART-04:** The system must feature a smart gear rules engine to evaluate and grade incoming artifacts as "Keep" or "Sell" based on customizable substat matrices.

### 4.4 Shards, Soulstones & Summoning System
* **FR-SHD-01:** The system must support adding and removing shard types, individual shards, soulstone types, and soulstones.
* **FR-SHD-02:** The system must track and define mercy counters per shard type and per champion rarity type.
* **FR-SHD-03:** The system must support summoning simulations for single (1x) and multi (10x) summons.
* **FR-SHD-04:** The system must fetch dynamic champion synergy guides and stage-based team suggestions from a remote shared source of truth instantly upon champion registration.

### 4.5 Advanced Calculations & Resource Management
* **FR-RES-01:** The system must include a resource and "food" calculator to blueprint required experience brews and lower-rank champions needed for target upgrades.
* **FR-SPD-01:** The system must feature a visual speed-tuning timeline calculator to simulate turn-order rotations and skill loops for Clan Boss and PvP setups.

### 4.6 Automation & Simulator Engine
* **FR-AUT-01:** The application's background worker must be capable of launching Plarium Play, adding/removing created accounts, and switching between them.
* **FR-AUT-02:** The system must launch Raid: Shadow Legends by clicking the play button and waiting for the game executable to load.  FR-AUT-03: The system must allow users to add, remove, and simulate gameplay steps.
* **FR-AUT-04:** The system must allow an AI module to control the simulator interface and hint back when execution states (such as summons) occur.

---

## 5. Non-Functional Requirements (NFRs)
* **NFR-01 (Data Storage):** All local roster, account, and inventory data must be persisted via a lightweight embedded database (SQLite) stored locally in the user application data directory.
* **NFR-02 (Data Backup & Portability):** The system must provide data import and export utilities (e.g., JSON or database backup files) to allow users to securely backup their local state or migrate data across devices.
* **NFR-03 (Performance & Responsiveness):** UI rendering in WPF must remain fluid, completing optimization calculations (such as speed tuning and gear filtering) in under 500 milliseconds.
* **NFR-04 (Architecture & Decoupling):** The application must be structured using Vertical Slice Architecture, ensuring feature modules are isolated and depend only on shared core abstractions to support future web API extraction.
* **NFR-05 (Configuration Management):** The application must maintain a global configuration file handling user preferences, UI themes, file path bindings for the Plarium Play client (for automation), and remote web API endpoints.
* **NFR-06 (Reliability):** The background process automation worker must handle unexpected game client crashes gracefully without corrupting the local SQLite state file.
* **NFR-07 (Backend & Data Sync):** While local SQLite storage can remain for the offline desktop companion, multi-platform support requires a lightweight Web API service layer to securely sync accounts and rosters across web and mobile clients.
* **NFR-08 (CI/CD Automation):** Code pushes and tagged releases on GitHub must trigger automated workflows to build binaries, run test suites, compile desktop installers, and package mobile/web artifacts.
* **NFR-09 (Installer & Code Signing):** Desktop installers (such as MSIX or standalone setup packages) must be structured for clean user installation, with provisions for local directory permissions.---

---

## Document Control & Revision History

| Version | Date | Author | Description of Changes |
| :--- | :--- | :--- | :--- |
| 1.0.0 | August 2026 | bitXperts Architecture Team | Initial formal SRS baseline requirements established. |