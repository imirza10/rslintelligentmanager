# Model Specification: Account

* **File:** `Rsl.Core.Models/Account.cs`
* **Type:** Class | Weak
* **Dependencies:** [`User.md`](./User.md)

## Properties
* **Id:** Gets or sets unique id.
    * **Type:** `int`
    * **DB-01 (Primary Key):** `true`
    * **DB-02 (Auto Increment):** `true`
* **Name:** Gets or sets the account name.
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
    * **Type:** Collection of [`AccountChampion`](./AccountChampion.md) objects