# Model Specification: AccountChampion

* **File:** `Rsl.Core.Models/AccountChampion.cs`
* **Type:** Class | Weak
* **Dependencies:** [`Account.md`](./Account.md), [`Champion.md`](./Champion.md)

## Properties
* **Id:** Gets or sets unique id.
    * **Type:** `string` (Guid)
    * **DB-01 (Primary Key):** `true`
* **AccountId:** Gets or sets the associated account id.
    * **Type:** `int`
    * **DB-01 (Foreign Key):** `true` (References [Account](./Account.md))
    * **DB-02 (Nullable):** `false`
* **ChampionId:** Gets or sets the associated champion definition id.
    * **Type:** `int`
    * **DB-01 (Foreign Key):** `true` (References [Champion](./Champion.md))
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
* **BaseStats:** Gets the projected base statistics computed in-memory from the stat modifier ledger.
    * **Type:** `ChampionStats` (Computed C# Property)