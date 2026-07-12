# Developer Handover — PingCastle (beltoneam.local)

## Project Overview

PingCastle is an Active Directory security assessment tool by Netwrix (formerly Ping Castle SAS). It evaluates AD security posture through health checks, scanners, and exports, producing HTML/XML/JSON reports with 188+ security rules across 4 risk categories.

**Target Domain:** `beltoneam.local`
**Primary DC:** `EGHQPHDC01.beltoneam.local`

## Solution Structure

```
PingCastle.sln
├── PingCastle/              — Console app, GUI, health check engine (net10.0-windows)
├── PingCastleCommon/        — Shared library: scanners, exports, rules, reports, DI
└── PingCastleAutoUpdater/   — Configuration merge/orchestration tool
```

### Runtime & Framework

| Property | Value |
|---|---|
| Target Framework | `net10.0-windows` |
| SDK | .NET 10 |
| UI | WinForms (`UseWindowsForms=true`) |
| Runtime | `win-x64`, self-contained, single-file publish |
| Language Version | `latest` |
| Code Style | StyleCop.Analyzers 1.1.118 |

### Build

```bash
dotnet build PingCastle.sln -c Debug
```

Output: `PingCastle/bin/Debug/`
Published: `PingCastle/bin/Debug/publish/` (auto-publish via MSBuild `PublishAfterBuild` target)

## Architecture

### Entry Point & Task Orchestration

`Program.cs` → `Main()` → `InitializeServiceProvider()` → `Program.Run(args)`

```
Program.Run(args)
  ├── License validation (PingCastleLicense.dll)
  ├── ParseCommandLine(args)         — Populates requestedActions list
  ├── RunInteractiveMode()           — If no args (console state-machine menu)
  └── Execute each requestedAction   — Calls Tasks.cs methods
```

**`Tasks.cs`** is the central orchestrator. It holds dictionaries of actions and required settings:

| Task Method | CLI Flag | Required Settings |
|---|---|---|
| `AnalysisTask<HealthcheckData>()` | `--healthcheck` | Server |
| `AnalyzeTask()` (Entra ID) | `--entraid` | AzureADCredential |
| `ConsolidationTask<HealthcheckData>()` | `--hc-conso` | Directory |
| `CartoTask()` | `--carto` | Server |
| `ScannerTask()` | `--scanner <name>` | Scanner |
| `ExportTask()` | `--export <name>` | Export |
| `HealthCheckRulesTask()` | `--rules` | — |
| `RegenerateHtmlTask()` | `--regen-report` | File |
| `ReloadXmlReport()` | `--slim-report` | File |
| `GenerateDemoReportTask()` | `--demo-reports` | Directory |
| `GenerateFakeReport()` | `--generate-fake-reports` | Directory |
| `UploadAllReportInCurrentDirectory()` | `--upload-all-reports` | Directory |

### RuntimeSettings

`RuntimeSettings.cs` (PingCastleCommon) holds all CLI parameters:

| Property | CLI Flag | Purpose |
|---|---|---|
| `Server` | `--server` | Target domain/DC |
| `Port` | `--port` | LDAP port (default 0 = standard) |
| `User` / `Userdomain` / `Password` | `--user` / `--password` | Authentication |
| `IsPrivilegedMode` | `--privileged` | Include privileged checks |
| `EncryptReport` | `--encrypt` | Encrypt XML output |
| `JsonExport` | `--json` | Export JSON alongside XML |
| `AnalyzeReachableDomains` | `--reachable` | Discover reachable domains |
| `sendXmlTo` / `sendHtmlTo` / `sendAllTo` | `--sendXmlTo` etc. | Email recipients |
| `smtpLogin` / `smtpPassword` / `smtpTls` | `--smtplogin` etc. | SMTP configuration |
| `Scanner` (Type) | `--scanner` | Scanner type to run |
| `Export` (Type) | `--export` | Export type to run |
| `InputFile` / `InputDirectory` | Various | Input paths |
| `InteractiveMode` | (no args) | Console menu mode |
| `apiEndpoint` / `apiKey` | `--api-endpoint` / `--api-key` | Agent API |

### Interactive Mode

When launched without arguments, `RunInteractiveMode()` presents a console state-machine menu:

```
Main Menu
├── 1. Health Check (healthcheck)
├── 2. Entra ID Check (entraid)
├── 3. Consolidation (conso)
├── 4. Cartography (carto)
├── 5. Scanner (scanner)
├── 6. Export (export)
├── 7. Advanced Export (advanced-export)
├── 8. Advanced Report (advanced-report)
└── 0. Exit
```

Each option leads to sub-menus (scanner selection, server input, credential prompts, etc.) via `RuntimeSettings.EnsureDataCompleted()`.

### GUI Mode

Launched via `--gui` flag. WinForms application in `PingCastle/Forms/`.

## Static Configurable Settings

These are static class properties modified by CLI flags or code:

| Class | Property | CLI Flag | Default | Purpose |
|---|---|---|---|---|
| `ScannerBase` | `ScanningMode` | `--scmode-all/single/workstation/server/dc/file` | 0 | Scan scope |
| `LDAPConnection` | `PageSize` | `--pagesize` | 500 | LDAP page size |
| `ADConnection` | `RecordPerSeconds` | `--quota` | `int.MaxValue` | Rate limit |
| `ReportGenerator` | `MaxDepth` | `--max-depth` | 30 | Graph depth |
| `ReportGenerator` | `MaxNodes` | `--max-nodes` | 1000 | Graph node limit |
| `ReportBase` | `NoCspHeader` | `--no-csp-header` | false | CSP header |
| `HealthcheckAnalyzer` | `SkipNullSession` | `--skip-null-session` | false | Skip null session checks |
| `HealthcheckAnalyzer` | `SkipRPC` | `--skip-dc-rpc` | false | Skip DC RPC checks |
| `ReportHealthCheckSingle` | `MaxNumberUsersInHtmlReport` | `--no-enum-limit` | 100 | User list limit |
| `NullSessionScanner` | `NullSessionEnumerationLimit` | `--nslimit` | `int.MaxValue` | Null session enum limit |
| `ForeignUsersScanner` | `EnumInboundSid` | `--foreigndomain` | null | Foreign domain SID |
| `SmbScanner` | `DoNotTestSMBv1` | `--doNotTestSMBv1` | false | Skip SMBv1 |

## Factory Pattern — Scanner/Export Discovery

```
PingCastleFactoryRegistry (static)
  ├── RegisterAssembly(PingCastle.exe)
  └── RegisterAssembly(PingCastleCommon.dll)

PingCastleFactory
  ├── GetAllScanners() → Dictionary<string, Type>
  │     Discovers IScanner implementations from registered assemblies
  ├── GetAllExport() → Dictionary<string, Type>
  │     Discovers IExport implementations from registered assemblies
  ├── LoadScanner(Type) → IScanner
  │     DI resolution → Constructor injection → Property injection fallback
  └── LoadExport(Type) → IExport
        Parameterless constructor instantiation
```

**Registration** in `Program.InitializeServiceProvider()`:
```csharp
PingCastleFactoryRegistry.RegisterAssembly(typeof(Program).Assembly);      // PingCastle.exe
PingCastleFactoryRegistry.RegisterAssembly(typeof(IScanner).Assembly);     // PingCastleCommon
```

## Dependency Injection

`ConfigurationExtensions.cs` registers all services:

```csharp
services.AddPingCastleConfiguration(configuration);
  ├── AddPingCastleCommonOptions(configuration)   — Options from appsettings
  ├── AddPingCastleCommonServices()                — Rules, scanners, resource managers
  ├── IIdentityProvider → IdentityProvider
  ├── IWindowsNativeMethods → NativeMethods
  ├── IADConnectionFactory → ADConnectionFactory
  ├── RuntimeSettings (singleton)
  ├── Tasks (scoped)
  ├── Program (scoped)
  └── AddAllScanners() — Auto-registers all IScanner/ScannerBase types
```

**Options registered:**
- `LicenseOptions`, `EncryptionOptions`, `HoneyPotOptions`
- `InfrastructureOptions`, `CustomRulesOptions`, `SmtpOptions`, `BrandOptions`

## Scanners (16 total)

| Scanner | Class | Description |
|---|---|---|
| ACL | `ACLScanner` | ACL enumeration |
| Antivirus | `AntivirusScanner` | AV detection |
| Bluekeep | `BluekeepScanner` | CVE-2019-0708 |
| Consistency | `ConsistencyScanner` | AD consistency |
| Foreign Users | `ForeignUsersScanner` | Cross-domain SID |
| LAPS/BitLocker | `LAPSBitLocker` | LAPS status |
| Local Admins | `localAdminsScanner` | Local admin check |
| MS17-010 | `ms17_010scanner` | EternalBlue |
| Null Session | `NullSessionScanner` | Null session check |
| Null Trust | `nullsessionTrustScanner` | Trust null session |
| OXID Binding | `OxidBindingScanner` | OXID resolver |
| Remote | `RemoteScanner` | Remote access |
| Replication | `ReplicationScanner` | AD replication |
| Spooler | `SpoolerScanner` | Print spooler |
| ZeroLogon | `ZeroLogonScanner` | CVE-2020-1472 |
| SMB Protocol | `Smb2ProtocolTest` | SMB2 testing |

## Exports (IExport pattern)

```
IExport interface
  ├── Initialize(RuntimeSettings)
  ├── Export(string filename)
  ├── Name { get; }
  ├── Description { get; }
  └── QueryForAdditionalParameterInInteractiveMode()

ExportBase abstract class
  ├── Implements IExport
  ├── Holds RuntimeSettings Settings
  └── Provides DisplayAdvancement() helper
```

**Built-in exports:** `users`, `computers`, `changes` (in PingCastle/Exports/)

## Security Rules (188+)

**4 Risk Categories** (`RiskRuleCategory`):
1. **StaleObjects** — Stale accounts, passwords, OS
2. **PrivilegedAccounts** — Admin misconfigurations
3. **Trusts** — Trust relationship issues
4. **Anomalies** — Configuration anomalies

**Rules are decorated with:**
```csharp
[RuleModel("HC-xxx", RiskRuleCategory.xxx, RiskModelCategory.xxx)]
[RuleMaturityLevel(N)]
[RuleMitreAttackTechnique(MitreAttackTechnique.xxx)]
```

**Rule computation types:** `TriggerOnThreshold`, `TriggerOnPresence`, `PerDiscover`, `PerDiscoverWithAMinimumOf`, `TriggerIfLessThan`

## Report Types (8)

| Report Class | Output | Purpose |
|---|---|---|
| `ReportHealthCheckSingle` | `ad_hc_<domain>.html` | Single domain health check |
| `ReportHealthCheckConsolidation` | `ad_hc_summary.html` | Multi-domain summary |
| `ReportHealthCheckMapBuilder` | `ad_hc_*_node_map.html` | Trust graph visualization |
| `ReportHealthCheckRules` | `ad_hc_rules_list.html` | Rule reference |
| `ReportNetworkMap` | `ad_hc_hilbert_map.html` | Hilbert network map |
| `ReportBenchmark` | Benchmark HTML | Comparison report |
| `ReportCloud` | `pingcastlecloud_<tenant>.html` | Entra ID report |
| `ReportCloudCompared` | Comparison HTML | Entra ID comparison |

## CLI Argument Parsing

`Program.ParseCommandLine(string[] args)` in `Program.cs:454-1090`

Process: Iterates `args[]`, matches against `switch` cases, populates `RuntimeSettings` and `requestedActions` list. After parsing, validates required settings via `RuntimeSettings.EnsureDataCompleted()`.

## Key Entry Points

| File | Line | Purpose |
|---|---|---|
| `Program.cs:93` | `Main()` | Entry point |
| `Program.cs:129` | `InitializeServiceProvider()` | DI setup |
| `Program.cs:454` | `ParseCommandLine()` | CLI parsing |
| `Program.cs:163` | `Run()` | Main execution |
| `Tasks.cs:69` | Constructor | DI injection |
| `Tasks.cs:301` | `AnalysisTask<T>()` | Health check execution |
| `HealthcheckAnalyzer.cs:47` | Class definition | Core analysis engine |
