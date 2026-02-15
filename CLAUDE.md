# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

ASP.NET Web API (.NET Framework 4.8) that generates Crystal Reports (.rpt) as PDF documents. Used in POS/enterprise reporting scenarios. The codebase and comments are in Spanish.

## Build & Run

- **Solution:** `APIReportsPOS.sln` (Visual Studio 2022+)
- **Build:** `MSBuild APIReportsPOS.sln` or Build Solution in Visual Studio
- **Run:** F5 in Visual Studio (IIS Express, port 53325)
- **Local URL:** `http://localhost:53325/`
- **Health check:** `GET /api/reports/health`
- **No test project exists** — no unit or integration tests

## Runtime Requirements

- .NET Framework 4.8
- SAP Crystal Reports Runtime 13.0.x (x64) must be installed on the machine
- SQL Server for database-connected reports
- IIS 7.0+ for production deployment

## Architecture

Three-layer service architecture inside a single project (`APIReportsPOS.API`):

```
Controllers/ReportController.cs   → HTTP endpoints (attribute routing, RoutePrefix "api/reports")
Services/ReportService.cs         → Core business logic (PDF generation via Crystal Reports API)
Helpers/ReportHelper.cs           → Parameter type conversion and validation
Helpers/DatabaseHelpers.cs        → Connection string parsing, Crystal Reports table logon
Models/ReportRequest.cs           → Input DTO (ReportPath, Parameters, ConnectionString, OutputFileName)
Models/ReportResponse.cs          → Output DTO
```

**Request flow:** Controller receives HTTP request → calls ReportService → ReportService resolves the .rpt file path, loads the ReportDocument, applies parameters via ReportHelper, configures DB connection via DatabaseHelpers, exports to PDF stream → Controller returns stream as HTTP response.

## Key Configuration (Web.config appSettings)

- `ReportsBasePath` — directory where .rpt files live (e.g., `D:\Reports\`)
- `DefaultConnectionString` — fallback SQL Server connection used when the request doesn't provide one

**Connection priority:** request body > Web.config default > embedded in .rpt file.

**Report path resolution:** if `ReportPath` is not absolute, it's combined with `ReportsBasePath`.

## API Endpoints (all under /api/reports)

| Route | Method | Purpose |
|---|---|---|
| `/health` | GET | Health check |
| `/generate` | GET | Download PDF (no params) |
| `/generate-with-params` | POST | Download PDF with params/connection |
| `/view` | GET | Inline PDF (no params) |
| `/view-with-params` | POST | Inline PDF with params/connection |
| `/validate` | GET | Check if .rpt file exists and is valid |
| `/parameters` | GET | List report parameter names |
| `/connection-info` | GET | Extract embedded connection info from .rpt |
| `/test-connection` | GET | Test a SQL Server connection string |

## Web API Configuration (App_Start/WebApiConfig.cs)

- Attribute routing enabled
- JSON as default formatter with camelCase naming
- XML formatter removed
- Startup in `Global.asax.cs` → registers WebApi, filters, MVC routes, bundles

## NuGet Packages (packages.config)

Critical dependencies: `CrystalReports.Engine 13.0.4003`, `Newtonsoft.Json 13.0.3`, `Microsoft.AspNet.WebApi 5.2.9`, `log4net 2.0.12`.

## Deployment

Publish from Visual Studio to folder → deploy to IIS. Application Pool must use .NET CLR v4.0 in Integrated mode. IIS_IUSRS needs read access to the reports directory.
