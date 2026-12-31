# <div align="center">SlothSec Risk Analysis Suite</div>

<div align="center">

[![.NET Build & Test](https://github.com/slothgina/CVSS-OWASP/actions/workflows/dotnet.yml/badge.svg)](https://github.com/slothgina/CVSS-OWASP/actions/workflows/dotnet.yml)

</div>


### <div align="center">CVSS v4.0 • OWASP AIVSS v1.0 • OWASP Risk Rating • Blazor Web App • WPF Desktop • ASP.NET Web API</div>

The **SlothSec Risk Analysis Suite** is a multi-project **.NET 10** security engineering platform built to evaluate classic application flaws alongside agentic AI risks using **CVSS v4.0**, **OWASP AIVSS v1.0**, and the **16-factor OWASP Risk Rating Methodology**. While the initial prototype began as my capstone for the **Code:You Software Development Program** (completed in September), I have continued expanding it independently into a full-stack multi-client scoring suite.

---

### <div align="center">Project Structure</div>

- **`SlothSec.RiskCore` (Core Scoring Engine):** Shared domain library implementing CVSS v4.0 base vector scoring (`AV`, `AC`, `AT`, `PR`, `UI`, `VC`, `VI`, `VA`, `SC`, `SI`, `SA`), OWASP AIVSS v1.0 agentic metrics (`LC`, `CP`, `AP`, `RH`, `ES`, Effect Classes `A0`–`A2`, Lookup Table 12), the 16-factor OWASP 3×3 Risk Matrix, and AbuseIP lookup.
- **`SlothSec.WebAPI` (ASP.NET Core REST API):** Exposes Swagger-documented endpoints (`/api/owasp/detailed`, `/api/aivss/calculate`, `/api/aivss/vector`).
- **`SlothSec.BlazorUI` (Blazor Web App — InteractiveServer):** Web dashboard with metric dropdowns, 0–9 sliders, AI vulnerability presets, and one-click Markdown/JSON report export.
- **`SlothSecDesktopApp` (Windows WPF Desktop Client):** Native MVVM desktop client with sliders, dropdowns, presets, clipboard copy, and JSON file export.
- **`SlothSec.ConsoleApp` (CLI Client):** Interactive command-line calculator with JSON export.
- **`SlothSec.RiskCore.Test` (Automated xUnit Suite):** Automated unit test suite (`16/16` passing) validating OWASP bands, CVSS vectors, and AIVSS score ranges.
- **`SecurityTrainingService` & Interactive Training Views (Cross-Platform Education):** Built-in training and remediation module available across Blazor (`/training`), WPF Desktop, CLI, and REST API (`/api/training/lessons`, `/api/training/scenarios`), featuring 10 plain-English framework guides (OWASP AIVSS v1.0, CVSS v4.0, OWASP Risk Rating, and AbuseIP triage), 4 interactive attack scenarios that load directly into the calculator, dynamic remediation checklists, and a 5-question team readiness quiz.


---

### <div align="center">How to Build & Run</div>

1. **Clone & Test:**
   ```bash
   git clone https://github.com
   cd CVSS-OWASP
   dotnet test
   ```
2. **Run Web API + Blazor UI (Two Terminals):**
   ```bash
   # Terminal 1 (Swagger at http://localhost:5214/swagger)
   dotnet run --project SlothSec.WebAPI

   # Terminal 2 (Blazor UI at http://localhost:5169)
   dotnet run --project SlothSec.BlazorUI
   ```
3. **Run WPF Desktop App or Console CLI:**
   ```bash
   dotnet run --project SlothSecDesktopApp
   dotnet run --project slothSec.ConsoleApp
   ```

---

### <div align="center">What I Learned & Next Steps</div>

Building and expanding this suite took me from my Code:You capstone into independent security software engineering—designing deterministic scoring engines, sharing a single domain library across Web, Desktop, and CLI clients, building an interactive Training & Remediation module, and automating regression testing with xUnit and GitHub Actions CI. Planned next steps include EF Core database persistence and multi-user authentication.

