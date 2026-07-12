# GUI Parameter Guide — beltoneam.local

This guide covers all GUI tabs and their beltoneam.local-specific values.

## Tab 1: Connection

| Parameter | Value | Notes |
|---|---|---|
| Server | `EGHQPHDC01.beltoneam.local` | Primary DC, or use `beltoneam.local` for auto-discovery |
| Port | `0` (default) | Standard LDAP/LDAPS. Use `636` for LDAPS, `389` for LDAP |

**beltoneam.local notes:**
- `EGHQPHDC01.beltoneam.local` — Primary Domain Controller
- `EGHQPHDC02.beltoneam.local` — Secondary DC (if available)
- Using just `beltoneam.local` triggers DNS-based DC discovery

## Tab 2: Authentication

| Parameter | Value | Notes |
|---|---|---|
| User | `beltoneam\mostafa.basha` | Format: `DOMAIN\username` |
| Domain | `beltoneam` | NetBIOS domain name |
| Password | *(prompted)* | Entered at runtime, stored in SecureString |

**beltoneam.local notes:**
- Account `beltoneam\mostafa.basha` requires Domain Admin or Account Operator privileges for full health check
- For minimal checks, Domain User is sufficient
- Password is never stored in logs or reports

## Tab 3: Task Selection

| Task | CLI Equivalent | Description |
|---|---|---|
| healthcheck | `--healthcheck` | Full AD security assessment |
| entraid | `--entraid` | Microsoft Entra ID (Azure AD) assessment |
| conso | `--hc-conso` | Consolidate multiple XML reports |
| carto | `--carto` | Domain cartography / trust mapping |
| scanner | `--scanner <name>` | Run a specific security scanner |
| export | `--export <name>` | Export AD data (users, computers, etc.) |

**Recommended for beltoneam.local:** Start with `healthcheck` for initial assessment.

## Tab 4: Healthcheck Options

| Parameter | CLI Flag | Default | Recommended for beltoneam.local |
|---|---|---|---|
| Privileged Mode | `--privileged` | Off | **On** — Enables checks requiring high-level AD access |
| Date in Filename | `--datefile` | Off | **On** — Appends date to report filename |
| Encrypt Report | `--encrypt` | Off | On — Encrypts XML report with RSA |
| JSON Export | `--json` | Off | On — Generates JSON alongside XML |
| No Enum Limit | `--no-enum-limit` | Off | On — Removes 100-item display limit |
| Reachable Domains | `--reachable` | Off | On — Discovers reachable domains via trust |
| Max Depth | `--max-depth 30` | 30 | 30 — Graph traversal depth limit |
| Max Nodes | `--max-nodes 1000` | 1000 | 1000 — Maximum graph nodes |

**beltoneam.local recommended command line:**
```
PingCastle.exe --healthcheck --server beltoneam.local --user beltoneam\mostafa.basha --privileged --datefile --encrypt --json --reachable --max-depth 30 --max-nodes 1000
```

## Tab 5: Output

| Parameter | CLI Flag | Description |
|---|---|---|
| Send XML To | `--sendXmlTo <email>` | Email XML report |
| Send HTML To | `--sendHtmlTo <email>` | Email HTML report |
| Send All To | `--sendAllTo <email>` | Email all reports |
| SMTP Login | `--smtplogin <login>` | SMTP authentication login |
| SMTP Password | `--smtppass <pass>` | SMTP authentication password |
| SMTP TLS | `--smtptls` | Enable TLS for SMTP |
| Log File | `--log` | Enable file logging |

**beltoneam.local recommended:**
```
--sendAllTo security@beltoneam.local --smtplogin relay@beltoneam.local --smtptls --log
```

## Tab 6: Advanced

| Parameter | CLI Flag | Values | Description |
|---|---|---|---|
| Protocol | `--protocol` | `ADWSThenLDAP`, `ADWSOnly`, `LDAPOnly`, `LDAPThenADWS` | Connection protocol selection |
| Scanning Mode | `--scmode-*` | `all`, `single`, `workstation`, `server`, `dc`, `file` | Target scope for scanners |
| NS Limit | `--nslimit <N>` | Integer | Null session enumeration limit |
| Foreign Domain | `--foreigndomain <domain>` | Domain name/SID | Enumerate inbound SIDs |
| Services | `--services <list>` | Comma-separated | Additional services to check |
| Page Size | `--pagesize 500` | Integer | LDAP page size (default: 500) |
| Quota | `--quota <N>` | Integer | Records per second rate limit |

**beltoneam.local recommended:**
```
--protocol ADWSThenLDAP --pagesize 500 --quota 500
```

### Protocol Selection Guide

| Protocol | Use Case |
|---|---|
| `ADWSThenLDAP` | **Default** — Tries ADWS first, falls back to LDAP |
| `ADWSOnly` | Force ADWS (requires AD Web Services) |
| `LDAPOnly` | Force LDAP (for non-ADWS environments) |
| `LDAPThenADWS` | Try LDAP first, fall back to ADWS |

### Scanning Mode Reference

| Mode | CLI Flag | Scope |
|---|---|---|
| All | `--scmode-all` | All computers in domain |
| Single | `--scmode-single` | One computer only |
| Workstation | `--scmode-workstation` | Workstations only |
| Server | `--scmode-server` | Servers only |
| DC | `--scmode-dc` | Domain controllers only |
| File | `--scmode-file <path>` | Import targets from file |

## Tab 7: Identity Audit

The Identity Audit section provides 20 dedicated reports for identity and access management auditing.

### User Reports (13)

| # | Report | Description |
|---|---|---|
| 1 | Password Never Expires | Users with `DONT_EXPIRE_PASSWORD` flag |
| 2 | Service Accounts Interactive Logon | Service accounts with interactive logon capability |
| 3 | Admin Password Never Expires | Admin accounts with non-expiring passwords |
| 4 | Admin Inactive | Admin accounts inactive > threshold days |
| 5 | Users Inactive | User accounts inactive > threshold days |
| 6 | Orphan Users | Users without matching Entra ID account |
| 7 | Orphan Admins | Admin users without matching cloud account |
| 8 | Disabled Users | Disabled user accounts |
| 9 | Locked Users | Locked-out user accounts |
| 10 | Password Not Required | Users with `PASSWD_NOTREQD` flag |
| 11 | Reversible Encryption | Users with `ENCRYPTED_TEXT_PWD_ALLOWED` |
| 12 | SID History | Users with SID History entries |
| 13 | No Kerberos Pre-Auth | Accounts with `DONT_REQUIRE_PREAUTH` |

### Computer Reports (7)

| # | Report | Description |
|---|---|---|
| 14 | Computers Inactive | Computers inactive > threshold days |
| 15 | Disabled Computers | Disabled computer accounts |
| 16 | Stale Computers 180d | Computers not logged in for 180+ days |
| 17 | Servers | Server inventory |
| 18 | Workstations | Workstation inventory |
| 19 | No LAPS | Computers without LAPS password |
| 20 | Clusters | Failover cluster detection |

### Identity Audit Configuration

| Parameter | Default | Description |
|---|---|---|
| Output Directory | `./identity_audit/` | Report output location |
| Inactive Days Threshold | 30 | Days before account considered inactive |
| Quick Select: All User | — | Select all 13 user reports |
| Quick Select: All Computer | — | Select all 7 computer reports |
| Quick Select: All | — | Select all 20 reports |
| Quick Select: Critical Only | — | Password Never Expires, Admin Inactive, No LAPS |
| Quick Select: Access Review | — | Disabled Users, Locked Users, Orphan Users |
| Quick Select: Compliance | — | Password Not Required, Reversible Encryption, SID History |
| Quick Select: Inventory | — | Servers, Workstations, Clusters |
| Quick Select: Cleanup | — | Stale Computers, Inactive Users, Disabled Accounts |
| Quick Select: Admin Audit | — | Admin Password Never Expires, Admin Inactive, Orphan Admins |

### Identity Audit beltoneam.local Examples

**Full identity audit:**
```
PingCastle.exe --healthcheck --server beltoneam.local --user beltoneam\mostafa.basha --privileged
```

**Quick admin audit:**
```
PingCastle.exe --export users --server beltoneam.local --user beltoneam\mostafa.basha
```

## Quick-Start Scenarios for beltoneam.local

### 1. Initial Security Assessment
```
PingCastle.exe --healthcheck --server beltoneam.local --user beltoneam\mostafa.basha --privileged --datefile
```

### 2. Full Assessment with All Outputs
```
PingCastle.exe --healthcheck --server beltoneam.local --user beltoneam\mostafa.basha --privileged --datefile --encrypt --json --reachable --log
```

### 3. Automated Email Report
```
PingCastle.exe --healthcheck --server beltoneam.local --user beltoneam\mostafa.basha --privileged --datefile --sendAllTo security@beltoneam.local --smtplogin relay@beltoneam.local --smtptls
```

### 4. Domain Cartography
```
PingCastle.exe --carto --server beltoneam.local --user beltoneam\mostafa.basha --reachable
```

### 5. Null Session Scan
```
PingCastle.exe --scanner nullsession --server beltoneam.local --scmode-all
```

### 6. LAPS Compliance Check
```
PingCastle.exe --scanner LAPS --server beltoneam.local --user beltoneam\mostafa.basha --scmode-server
```

### 7. Export All Users
```
PingCastle.exe --export users --server beltoneam.local --user beltoneam\mostafa.basha --level Full
```

### 8. Entra ID Assessment
```
PingCastle.exe --entraid --tenantid <tenant-id> --clientid <client-id> --private-key <key-path> --thumbprint <cert-thumbprint>
```

### 9. Consolidation of Multiple Reports
```
PingCastle.exe --hc-conso --xmls C:\Reports\beltoneam --sendAllTo security@beltoneam.local
```
