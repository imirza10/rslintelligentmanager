# Model Specifications: Champion Domain

Covers master catalog definitions for champions, factions, and rarities.

---

## Champion
* **File:** `Rsl.Core.Models/Champion.cs`
* **Type:** Class | Weak
* **Dependencies:** `ChampionFaction`, `ChampionRarity`

### Properties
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

## ChampionFaction
* **File:** `Rsl.Core.Models/ChampionFaction.cs`
* **Type:** Class | Strong

### Properties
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

## ChampionRarity
* **File:** `Rsl.Core.Models/ChampionRarity.cs`
* **Type:** Class | Strong

### Properties
* **Id:** Gets or sets unique id.
    * **Type:** `int`
    * **DB-01 (Primary Key):** `true`
    * **DB-02 (Auto Increment):** `true`
* **Name:** Gets or sets the rarity's name.
    * **Type:** `string`
    * **DB-01 (Length):** `256`
    * **DB-02 (Nullable):** `false`
    * **DB-03 (Unique):** `true`