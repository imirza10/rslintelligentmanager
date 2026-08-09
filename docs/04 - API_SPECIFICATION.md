# bitXperts | Engineering Division
**Document ID:** BX-RSL-API-004  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts  

---

## 1. API Overview
This blueprint defines the RESTful interface for the **bitXperts** backend service, facilitating synchronization, authentication, and metadata distribution across Web and Mobile clients[cite: 1, 2].

---
API Contract Specification (OpenAPI / REST Blueprint)
-------------------------------------------------
Below is the core REST API contract blueprint defining how Web and Mobile clients communicate with the backend services.

## 2. Service Endpoints

### 2.1 Authentication & Accounts
*   **`POST /api/v1/auth/sync`**
    *   **Description:** Authenticates user session and syncs local profile states.
    *   **Payload:** `{ "deviceId": "string", "accountName": "string" }`
    *   **Response:** `{ "token": "string", "syncedAt": "timestamp" }`

### 2.2 Champions & Roster
*   **`GET /api/v1/champions/meta`**
    *   **Description:** Fetches the remote "source of truth" synergy guides and stage team suggestions.
    *   **Response:** Array of meta rules, optimal stage teams, and synergy ratings.
*   **`POST /api/v1/roster/sync`**
    *   **Description:** Synchronizes newly pulled champions and roster updates to the cloud.
    *   **Payload:** `{ "accountId": "string", "championId": "string", "rarity": "string", "stats": { ... } }`
*   **`GET /api/v1/roster/{accountId}`**
    *   **Description:** Fetches all champions owned by an account, including categorized stats.
*   **`POST /api/v1/roster/{accountId}/champions`**
    *   **Description:** Registers a newly pulled champion.
*   **`GET /api/v1/roster/{accountId}/progression-advice`**
    *   **Description:** Executes intelligent progression algorithm for 6-star prioritization.
		´
### 2.3 Gear & Artifacts
*   **`GET /api/v1/gear/sets`**
    *   **Description:** Retrieves available artifact types, sets, and bonuses.
*   **`POST /api/v1/gear/evaluate-rules`**
    *   **Description:** Runs items through the smart keeper/sell rules engine.
    *   **Payload:** `{ "set": "string", "rarity": "string", "substats": [...] }`
*   **`POST /api/v1/gear/assign`**
    *   **Description:** Links gear piece to a specific champion instance.
		
### 2.4 Shards, Mercy & Summoning
*   **`GET /api/v1/summons/mercy/{accountId}`**
    *   **Description:** Tracks mercy counters per shard type and rarity.
*   **`POST /api/v1/summons/simulate`**
    *   **Description:** Simulates 1x or 10x summon sequence.
*   **`GET /api/v1/summons/meta-sync/{championId}`**
    *   **Description:** Fetches dynamic synergy guides upon registration.
		
### 2.5 Advanced Calculations
*   **`POST /api/v1/calculators/food`**
    *   **Description:** Calculates food/resource blueprints for upgrades.
*   **`POST /api/v1/calculators/speed-tune`**
    *   **Description:** Simulates multi-turn speed tuning and skill loops.

---

## Document Control & Revision History
| Version | Date | Author | Description of Changes |
| :--- | :--- | :--- | :--- |
| 1.0.0 | August 2026 | bitXperts Architecture Team | Initial API contract blueprint and endpoint definitions established. |