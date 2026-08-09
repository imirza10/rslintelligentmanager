# bitXperts | Engineering Division

**Document ID:** BX-RSL-TCH-005  
**Classification:** Internal Enterprise Standard / Confidential  
**Project:** Raid: Shadow Legends Intelligent Companion  
**Status:** Approved & Active  
**Author:** Engineering Team  
**Company:** bitXperts  

---

## 1. Core Technology Stack

| Tier / Domain | Technology / Framework | Purpose |
| :--- | :--- | :--- |
| **Desktop Client** | .NET (Latest LTS), WPF (Windows Presentation Foundation), MVVM | High-performance offline desktop companion, local automation, and desktop UI rendering. |
| **Local Storage** | SQLite, Entity Framework Core | Lightweight embedded local database for offline roster, account, and gear persistence. |
| **Backend API** | ASP.NET Core Web API | Centralized cloud synchronization hub and remote metadata distribution. |
| **Web Client** | Angular, TypeScript | Cross-platform web presentation layer for browser-based roster and account management. |
| **Mobile Clients** | .NET MAUI or Cross-Platform Mobile Frameworks | Native mobile device access for iOS and Android. |
| **Shared Core** | C# Class Library (.NET) | Encapsulation of shared calculation logic, speed-tuning rules, and validation models. |

---

## 2. DevOps, CI/CD & Governance

### 2.1 Version Control & Repository Structure
* **Hosting:** GitHub Enterprise repository structure with protected branch policies (`main`, `dev`, and feature branches).
* **Architecture Style:** Vertical Slice Architecture organizing code by business features rather than horizontal technical layers.

### 2.2 Continuous Integration & Deployment (CI/CD)
* **Pipeline Orchestration:** GitHub Actions workflows configured to trigger on pull requests, pushes, and tagged releases.
* **Automated Quality Checks:** Automated test suites executing unit validations for calculators, gear filters, and API contracts.
* **Artifact Generation & Packaging:** Automated builds producing standalone Windows installers (.msix / setup binaries), web static bundles, and mobile app packages.

---

## Document Control & Revision History

| Version | Date | Author | Description of Changes |
| :--- | :--- | :--- | :--- |
| 1.0.0 | August 2026 | bitXperts Architecture Team | Initial technology stack and CI/CD governance plan established. |