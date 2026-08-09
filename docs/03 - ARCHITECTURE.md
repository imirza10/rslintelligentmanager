# bitXperts | Engineering Division

**Document ID:** BX-RSL-ARC-003  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends - Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts

---

## 1. High-Level Deployment & Communication Topography
The **bitXperts** ecosystem utilizes a hybrid-cloud and client-server architectural pattern to balance offline-first performance with cross-platform synchronization capabilities.

*   **Windows Desktop Client (.NET / WPF MVVM):** The primary engine. Operates locally with an embedded SQLite database for high-performance offline tracking, gear calculations, and background process automation. Optionally syncs state with the central backend API when online.
*   **Web Client (Angular / TypeScript) & Mobile Clients (Android / iOS):** Lightweight, presentation-focused layers that rely entirely on the central Web API and cloud database for account management and roster viewing.
*   **Shared Source of Truth (Remote Web Location):** A cloud-hosted JSON/CDN endpoint supplying dynamic champion synergy guides, stage strategies, and gear keeper/sell rules to all clients.

---

## 2. Code Reuse & Modular Strategy
To ensure maintainability and scalability, the architecture adheres to a strict modular decomposition strategy.

### 2.1 Core Shared Logic (.NET Class Library)
Stat calculations, leveling math, speed-tuning simulation logic, and data validation rules are encapsulated within shared C# libraries. This ensures consistency across the WPF desktop client, the backend API, and potential mobile service layers.

### 2.2 Cross-Platform Separation
Presentation and UI states are handled natively per client framework while consuming the same core business logic.
*   **WPF:** Windows Desktop Native UI.
*   **Angular:** Browser-based Web UI.
*   **MAUI/Flutter/Native:** Cross-platform/Native Mobile UI.

---

## 3. System Components Layout
| Component | Responsibility | Technology Stack |
| :--- | :--- | :--- |
| **Desktop Engine** | Automation, Local Storage, Calculations | .NET 10 / WPF / SQLite |
| **Backend API** | Auth, Sync, Metadata Distribution | ASP.NET Core Web API |
| **Web/Mobile** | Roster Viewing, Remote Account Management | Angular/MAUI / TypeScript |
| **Shared Layer** | Logic, Validation, Simulation Models | C# Class Library |

---

## Documentation Control & Revision History

| Version | Date | Author | Description of Change |
| :--- | :--- | :--- | :--- |
| 1.0.0 | August, 2026 | bitXperts Architecture Team | Initial system architecture and communication topography established. |