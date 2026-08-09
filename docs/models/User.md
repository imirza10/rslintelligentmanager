# Model Specification: User

* **File:** `Rsl.Core.Models/User.cs`
* **Type:** Class | Strong

## Properties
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
* **PasswordHash:** Gets or sets the hashed password string.
    * **Type:** `string`
    * **DB-01 (Length):** `512`
    * **DB-02 (Nullable):** `false`
    * **DB-03 (Unique):** `false`
* **CreatedAt:** Gets or sets the creation date and time.
    * **Type:** `DateTime`
    * **DB-01 (Nullable):** `false`
    * **DB-02 (Default Value):** `Current Timestamp`
    * **DB-03 (Unique):** `false`