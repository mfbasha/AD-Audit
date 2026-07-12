# SIEM Detection Rules — beltoneam.local

Detection rules mapped to all 20 identity audit reports with KQL queries, CrowdStrike queries, and priority matrix.

---

## Log Sources

| Source | System | Location | Purpose |
|---|---|---|---|
| DC Security Event Log | `EGHQPHDC01.beltoneam.local` | Primary DC | Authentication, group changes, account modifications |
| DC Security Event Log | `EGHQPHDC02.beltoneam.local` | Secondary DC | Authentication, group changes, account modifications |
| Microsoft Defender for Endpoint | All workstations/servers | Beltoneam endpoints | Process execution, file access, network connections |
| CrowdStrike Falcon | All workstations/servers | Beltoneam endpoints | Behavioral detection, IOA/IOC |
| Entra ID Audit Logs | beltoneam.onmicrosoft.com | Azure tenant | Cloud identity changes, sign-in logs |

---

## Event ID Quick Reference

| Event ID | Name | Category | Relevance |
|---|---|---|---|
| **4624** | Successful Logon | Authentication | Logon type analysis, service account abuse |
| **4625** | Failed Logon | Authentication | Brute force, password spraying |
| **4662** | AD Object Access | Object Access | DCSync detection, sensitive object access |
| **4722** | Account Enabled | Account Management | Account re-enablement monitoring |
| **4725** | Account Disabled | Account Management | Account disablement tracking |
| **4728** | Member Added to Security-Enabled Global Group | Group Membership | Privilege escalation |
| **4732** | Member Added to Security-Enabled Local Group | Group Membership | Local admin additions |
| **4738** | User Account Changed | Account Management | Attribute modifications |
| **4740** | Account Locked Out | Account Management | Brute force / password spray |
| **4756** | Member Added to Security-Enabled Universal Group | Group Membership | Enterprise admin additions |
| **4765** | SID History Added | Security Policy Change | SID History injection |
| **4768** | Kerberos TGT Request | Authentication | AS-REP Roasting, Kerberoasting |
| **4769** | Kerberos Service Ticket Request | Authentication | Kerberoasting, Golden Ticket |

---

## Detection Rules

### Detection 1: Password Never Expires

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-1-password-never-expires)

**Event IDs:** 4738 (User Account Changed)
**Priority:** P2 — Medium

#### Microsoft Sentinel (KQL)

```kql
// Detect when PasswordNeverExpires is set to true
SecurityEvent
| where EventID == 4738
| where Account !~ "SYSTEM"
| where tolower(TargetUserName) !endswith "$"
| extend TargetDomain = extract(@"^([^\\]+)\\", 1, TargetUserName)
| where TargetDomain =~ "beltoneam"
| where Properties has "%%2090"  // UserAccountControl change
| where Properties has "65536"   // DONT_EXPIRE_PASSWORD bit
| project TimeGenerated, Account, TargetUserName, Activity, Properties
| sort by TimeGenerated desc
```

#### CrowdStrike Falcon

```sql
// Search for PasswordNeverExpires attribute changes
event_simpleName=AuthActivityAuthEvent
| where EventCode==4738
| where UserDomain="BELTONEAM"
| search Properties="*65536*"
| table timestamp, ActorUserId, ActorUserName, TargetUserName, Properties
```

---

### Detection 2: Service Account Interactive Logon

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-2-service-accounts-interactive-logon)

**Event IDs:** 4624 (Logon Type 2, 10, 11)
**Priority:** P1 — High

#### Microsoft Sentinel (KQL)

```kql
// Detect service accounts performing interactive logon
SecurityEvent
| where EventID == 4624
| where LogonType in (2, 10, 11)  // Interactive, RemoteInteractive, CachedInteractive
| where Account !~ "SYSTEM"
| where tolower(Account) matches regex @"^(svc|service|sql|crm|app|web|api|test)"
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, Computer, LogonType, IpAddress, IpAddressUsedForLogon
| sort by TimeGenerated desc
```

#### CrowdStrike Falcon

```sql
// Detect service account interactive logons
event_simpleName=UserLogon
| where LogonType in ("2", "10", "11")
| where UserDomain="BELTONEAM"
| where UserName=~"svc*|service*|sql*|crm*|app*"
| table timestamp, UserName, ComputerName, LogonType, RemoteAddressIP
```

---

### Detection 3: Admin Password Never Expires

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-3-admin-password-never-expires)

**Event IDs:** 4738 (Account Change), 4728/4732/4756 (Group Membership)
**Priority:** P0 — Critical

#### Microsoft Sentinel (KQL)

```kql
// Detect admin accounts with PasswordNeverExpires
IdentityInfo
| where AccountGroupName in ("Domain Admins", "Enterprise Admins", "Schema Admins", "Administrators")
| where AccountDomain =~ "beltoneam"
| join kind=inner (
    SecurityEvent
    | where EventID == 4738
    | where Properties has "65536"
) on $left.AccountName == $right.TargetUserName
| project TimeGenerated, AccountName, AccountGroupName, Activity
```

---

### Detection 4: Admin Inactive

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-4-admin-inactive)

**Event IDs:** 4624 (Logon), 4768/4769 (Kerberos)
**Priority:** P2 — Medium

#### Microsoft Sentinel (KQL)

```kql
// Find admin accounts with no logon activity in 30+ days
let threshold = 30d;
IdentityInfo
| where AccountGroupName in ("Domain Admins", "Enterprise Admins", "Schema Admins")
| where AccountDomain =~ "beltoneam"
| join kind=leftouter (
    SecurityEvent
    | where EventID in (4624, 4768, 4769)
    | summarize LastLogon = max(TimeGenerated) by Account
) on $left.AccountName == $right.Account
| where LastLogon < ago(threshold) or isnull(LastLogon)
| project AccountName, AccountGroupName, LastLogon
```

---

### Detection 5: Users Inactive

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-5-users-inactive)

**Event IDs:** 4624 (Logon)
**Priority:** P3 — Low

#### Microsoft Sentinel (KQL)

```kql
// Find users with no logon activity in 30+ days
let threshold = 30d;
IdentityInfo
| where AccountDomain =~ "beltoneam"
| where AccountType == "User"
| join kind=leftouter (
    SecurityEvent
    | where EventID == 4624
    | summarize LastLogon = max(TimeGenerated) by Account
) on $left.AccountName == $right.Account
| where LastLogon < ago(threshold) or isnull(LastLogon)
| project AccountName, LastLogon, DisplayName
| sort by LastLogon asc
```

---

### Detection 6: Orphan Users

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-6-orphan-users)

**Event IDs:** N/A (Audit comparison)
**Priority:** P3 — Low

#### Microsoft Sentinel (KQL)

```kql
// Detect users in AD but not in Entra ID (sync gap)
IdentityInfo
| where AccountDomain =~ "beltoneam"
| where AccountType == "User"
| where CloudProvidedAccount == ""
| project AccountName, DisplayName, AccountUpn
| sort by AccountName
```

---

### Detection 7: Orphan Admins

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-7-orphan-admins)

**Event IDs:** 4728/4732/4756 (Group Membership)
**Priority:** P1 — High

#### Microsoft Sentinel (KQL)

```kql
// Detect on-prem admin accounts without cloud identity
IdentityInfo
| where AccountGroupName in ("Domain Admins", "Enterprise Admins", "Schema Admins")
| where AccountDomain =~ "beltoneam"
| where CloudProvidedAccount == ""
| project AccountName, AccountGroupName, DisplayName
| sort by AccountGroupName, AccountName
```

---

### Detection 8: Disabled Users

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-8-disabled-users)

**Event IDs:** 4725 (Account Disabled)
**Priority:** P3 — Info

#### Microsoft Sentinel (KQL)

```kql
// Monitor disabled user accounts
SecurityEvent
| where EventID == 4725
| where Account !~ "SYSTEM"
| where tolower(TargetUserName) !endswith "$"
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, TargetUserName, Activity
| sort by TimeGenerated desc
```

---

### Detection 9: Locked Users

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-9-locked-users)

**Event IDs:** 4740 (Account Locked)
**Priority:** P1 — High

#### Microsoft Sentinel (KQL)

```kql
// Detect account lockouts (potential password spray)
SecurityEvent
| where EventID == 4740
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, TargetUserName, TargetDomainName, Computer
| sort by TimeGenerated desc
```

#### CrowdStrike Falcon

```sql
// Detect account lockouts
event_simpleName=AccountLockout
| where UserDomain="BELTONEAM"
| table timestamp, UserName, ComputerName, LockoutCount
```

---

### Detection 10: Password Not Required

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-10-password-not-required)

**Event IDs:** 4738 (Account Change)
**Priority:** P0 — Critical

#### Microsoft Sentinel (KQL)

```kql
// Detect when PASSWD_NOTREQD is set
SecurityEvent
| where EventID == 4738
| where Properties has "32"  // PASSWD_NOTREQD bit
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, TargetUserName, Properties
| sort by TimeGenerated desc
```

---

### Detection 11: Reversible Encryption

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-11-reversible-encryption)

**Event IDs:** 4738 (Account Change)
**Priority:** P1 — High

#### Microsoft Sentinel (KQL)

```kql
// Detect ENCRYPTED_TEXT_PWD_ALLOWED being set
SecurityEvent
| where EventID == 4738
| where Properties has "128"  // ENCRYPTED_TEXT_PWD_ALLOWED bit
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, TargetUserName, Properties
| sort by TimeGenerated desc
```

---

### Detection 12: SID History

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-12-sid-history)

**Event IDs:** 4765 (SID History Added)
**Priority:** P0 — Critical

#### Microsoft Sentinel (KQL)

```kql
// Detect SID History additions
SecurityEvent
| where EventID == 4765
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| extend SIDHistory = iff(EventData has "SidHistory", tostring(parse_xml(EventData).EventData.Data[9]."#text"), "")
| project TimeGenerated, Account, TargetUserName, SIDHistory, Computer
| sort by TimeGenerated desc
```

#### CrowdStrike Falcon

```sql
// Detect SID History additions
event_simpleName=SecurityPolicyChange
| where EventCode==4765
| where UserDomain="BELTONEAM"
| table timestamp, ActorUserId, ActorUserName, TargetUserName, Properties
```

---

### Detection 13: No Kerberos Pre-Auth (AS-REP Roasting)

**SIEM Cross-Reference:** [IDENTITY_AUDIT_REFERENCE.md](IDENTITY_AUDIT_REFERENCE.md#report-13-no-kerberos-pre-auth)

**Event IDs:** 4768 (Kerberos TGT Request with PreAuth type 0)
**Priority:** P0 — Critical

#### Microsoft Sentinel (KQL)

```kql
// Detect AS-REP Roasting (Kerberos TGT without pre-auth)
SecurityEvent
| where EventID == 4768
| where ClientAddress != "::1"
| where tolower(ServiceName) == "krbtgt"
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| where Status == "0x0"  // Success
| extend PreAuthType = tostring(split(EventData, "Pre-Authentication Type")[1])
| where PreAuthType == "0"  // No pre-auth
| project TimeGenerated, Account, ClientAddress, Computer
| sort by TimeGenerated desc
```

#### CrowdStrike Falcon

```sql
// Detect AS-REP Roasting attempts
event_simpleName=KerberosTicketRequest
| where EventCode==4768
| where PreAuthType="0"
| where UserDomain="BELTONEAM"
| where ServiceName="krbtgt"
| table timestamp, UserName, ClientAddress, ComputerName
```

---

## Attack-Specific Detections

### DCSync

**Event IDs:** 4662 (Replicating Directory Changes/All)
**Priority:** P0 — Critical

```kql
// Microsoft Sentinel: DCSync detection
SecurityEvent
| where EventID == 4662
| where Properties has_any ("1131f6aa-9c07-11d1-f79f-00c04fc2dcd2",  // Replication Get Changes
                            "1131f6ad-9c07-11d1-f79f-00c04fc2dcd2",  // Replication Get Changes All
                            "89e95b76-444d-4c62-991a-0facbeda640c")   // Replication Get Changes in filtered set
| where Account !~ "MSOL_*"  // Exclude Azure AD Connect account
| where Account !~ "beltoneam\eghqphdc01$"  // Exclude legitimate DC replication
| where Account !~ "beltoneam\eghqphdc02$"  // Exclude legitimate DC replication
| project TimeGenerated, Account, TargetUserName, Properties
| sort by TimeGenerated desc
```

### Golden Ticket

**Event IDs:** 4769 (Kerberos Service Ticket)
**Priority:** P0 — Critical

```kql
// Microsoft Sentinel: Golden Ticket detection (abnormal TGT lifetime)
SecurityEvent
| where EventID == 4769
| where ServiceName == "krbtgt"
| where TicketEncryptionType == "0x17"  // RC4
| extend TicketLifetime = toint(tostring(split(EventData, "Ticket Encryption Type")[1]))
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, ClientAddress, TicketEncryptionType, Computer
| sort by TimeGenerated desc
```

### Pass-the-Hash

**Event IDs:** 4624 (Logon Type 3, NTLM)
**Priority:** P0 — Critical

```kql
// Microsoft Sentinel: Pass-the-Hash detection
SecurityEvent
| where EventID == 4624
| where LogonType == 3
| where AuthenticationPackageName == "NTLM"
| where KeyLength == 0  // Pass-the-Hash indicator
| where Account !~ "ANONYMOUS LOGON"
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, Computer, IpAddress, KeyLength
| sort by TimeGenerated desc
```

### Kerberoasting

**Event IDs:** 4769 (Kerberos Service Ticket with RC4)
**Priority:** P1 — High

```kql
// Microsoft Sentinel: Kerberoasting detection
SecurityEvent
| where EventID == 4769
| where TicketEncryptionType == "0x17"  // RC4 (weak)
| where ServiceName != "krbtgt"
| where ServiceName !endswith "$"  // Exclude machine accounts
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| extend TicketOptions = tostring(split(EventData, "Ticket Options")[1])
| project TimeGenerated, Account, ServiceName, TicketEncryptionType, ClientAddress, Computer
| sort by TimeGenerated desc
```

### AS-REP Roasting

**Event IDs:** 4768 (PreAuth Type 0)
**Priority:** P0 — Critical

```kql
// Microsoft Sentinel: AS-REP Roasting detection
SecurityEvent
| where EventID == 4768
| where tolower(ServiceName) == "krbtgt"
| where Pre_Authentication_Type == 0  // No pre-auth
| where Computer =~ "beltoneam.local" or Computer endswith ".beltoneam.local"
| project TimeGenerated, Account, ClientAddress, Computer
| sort by TimeGenerated desc
```

---

## Detection Priority Matrix

| Priority | Description | SLA | Reports |
|---|---|---|---|
| **P0** | Critical — Active exploit risk | 24 hours | Admin Password Never Expires, Password Not Required, No Kerberos Pre-Auth, SID History, DCSync, Golden Ticket, Pass-the-Hash |
| **P1** | High — Significant weakness | 7 days | Service Accounts Interactive Logon, Orphan Admins, Reversible Encryption, Locked Users, Kerberoasting |
| **P2** | Medium — Configuration issue | 30 days | Password Never Expires, Admin Inactive, Stale Computers 180d |
| **P3** | Low/Info — Best practice deviation | 90 days | Users Inactive, Disabled Users, Disabled Computers, Computers Inactive, Servers, Workstations, Clusters, Orphan Users |

---

## Recommended Alert Rules

### Microsoft Sentinel

| Rule Name | Event ID | Severity | Frequency |
|---|---|---|---|
| DCSync Attempt | 4662 | Critical | Real-time |
| Kerberoasting | 4769 (RC4) | High | Real-time |
| AS-REP Roasting | 4768 (PreAuth 0) | Critical | Real-time |
| Admin Account Lockout | 4740 | Critical | Real-time |
| Password Spray | 4625 (>10 failures) | High | 5-minute window |
| SID History Injection | 4765 | Critical | Real-time |
| Admin Group Change | 4728/4732/4756 | Critical | Real-time |
| Service Account Interactive Logon | 4624 (Type 2) | High | Real-time |
| Pass-the-Hash | 4624 (Type 3, NTLM, Key 0) | Critical | Real-time |
| Golden Ticket | 4769 (krbtgt, RC4) | Critical | Real-time |

### CrowdStrike Falcon

| Rule Name | Event Code | Severity | Category |
|---|---|---|---|
| DCSync | 4662 | Critical | Credential Access |
| Kerberoasting | 4769 | High | Credential Access |
| AS-REP Roasting | 4768 | Critical | Credential Access |
| Account Lockout | 4740 | Critical | Credential Access |
| Password Spray | 4625 | High | Credential Access |
| SID History Abuse | 4765 | Critical | Privilege Escalation |
| Admin Group Modification | 4728/4732/4756 | Critical | Privilege Escalation |
| Pass-the-Hash | 4624 | Critical | Lateral Movement |
| Golden Ticket | 4769 | Critical | Credential Access |
| Unusual Service Account Logon | 4624 | High | Anomaly |

---

## beltoneam.local-Specific Configuration

### Domain Controllers to Monitor

| DC | Hostname | IP | Role |
|---|---|---|---|
| Primary | `EGHQPHDC01.beltoneam.local` | *(configured)* | PDC Emulator, RID Master |
| Secondary | `EGHQPHDC02.beltoneam.local` | *(configured)* | Additional DC |

### Critical Accounts to Monitor

| Account | Purpose | Alert Priority |
|---|---|---|
| `beltoneam\mostafa.basha` | Domain Admin / Auditor | P0 |
| `beltoneam\Administrator` | Built-in Admin | P0 |
| `beltoneam\krbtgt` | Kerberos TGT | P0 |
| `beltoneam\MSOL_*` | Azure AD Connect | P1 |

### Recommended Log Retention

| Log Type | Minimum Retention | Recommended |
|---|---|---|
| DC Security Event Log | 90 days | 1 year |
| Entra ID Audit Logs | 30 days | 1 year |
| Defender for Endpoint | 30 days | 180 days |
| CrowdStrike Falcon | 30 days | 1 year |

---

## Cross-Reference Summary

| Identity Audit Report | SIEM Detection | Priority |
|---|---|---|
| [Report 1: Password Never Expires](IDENTITY_AUDIT_REFERENCE.md#report-1-password-never-expires) | [Detection 1](#detection-1-password-never-expires) | P2 |
| [Report 2: Service Accounts Interactive Logon](IDENTITY_AUDIT_REFERENCE.md#report-2-service-accounts-interactive-logon) | [Detection 2](#detection-2-service-accounts-interactive-logon) | P1 |
| [Report 3: Admin Password Never Expires](IDENTITY_AUDIT_REFERENCE.md#report-3-admin-password-never-expires) | [Detection 3](#detection-3-admin-password-never-expires) | P0 |
| [Report 4: Admin Inactive](IDENTITY_AUDIT_REFERENCE.md#report-4-admin-inactive) | [Detection 4](#detection-4-admin-inactive) | P2 |
| [Report 5: Users Inactive](IDENTITY_AUDIT_REFERENCE.md#report-5-users-inactive) | [Detection 5](#detection-5-users-inactive) | P3 |
| [Report 6: Orphan Users](IDENTITY_AUDIT_REFERENCE.md#report-6-orphan-users) | [Detection 6](#detection-6-orphan-users) | P3 |
| [Report 7: Orphan Admins](IDENTITY_AUDIT_REFERENCE.md#report-7-orphan-admins) | [Detection 7](#detection-7-orphan-admins) | P1 |
| [Report 8: Disabled Users](IDENTITY_AUDIT_REFERENCE.md#report-8-disabled-users) | [Detection 8](#detection-8-disabled-users) | P3 |
| [Report 9: Locked Users](IDENTITY_AUDIT_REFERENCE.md#report-9-locked-users) | [Detection 9](#detection-9-locked-users) | P1 |
| [Report 10: Password Not Required](IDENTITY_AUDIT_REFERENCE.md#report-10-password-not-required) | [Detection 10](#detection-10-password-not-required) | P0 |
| [Report 11: Reversible Encryption](IDENTITY_AUDIT_REFERENCE.md#report-11-reversible-encryption) | [Detection 11](#detection-11-reversible-encryption) | P1 |
| [Report 12: SID History](IDENTITY_AUDIT_REFERENCE.md#report-12-sid-history) | [Detection 12](#detection-12-sid-history) | P0 |
| [Report 13: No Kerberos Pre-Auth](IDENTITY_AUDIT_REFERENCE.md#report-13-no-kerberos-pre-auth) | [Detection 13](#detection-13-no-kerberos-pre-auth) | P0 |
| [Report 14: Computers Inactive](IDENTITY_AUDIT_REFERENCE.md#report-14-computers-inactive) | (Audit comparison) | P3 |
| [Report 15: Disabled Computers](IDENTITY_AUDIT_REFERENCE.md#report-15-disabled-computers) | (Audit comparison) | P3 |
| [Report 16: Stale Computers 180d](IDENTITY_AUDIT_REFERENCE.md#report-16-stale-computers-180d) | (Audit comparison) | P2 |
| [Report 17: Servers](IDENTITY_AUDIT_REFERENCE.md#report-17-servers) | (Inventory) | P3 |
| [Report 18: Workstations](IDENTITY_AUDIT_REFERENCE.md#report-18-workstations) | (Inventory) | P3 |
| [Report 19: No LAPS](IDENTITY_AUDIT_REFERENCE.md#report-19-no-laps) | (Audit comparison) | P1 |
| [Report 20: Clusters](IDENTITY_AUDIT_REFERENCE.md#report-20-clusters) | (Inventory) | P3 |
