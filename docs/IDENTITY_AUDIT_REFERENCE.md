# Identity Audit Reference — beltoneam.local

All 20 identity audit reports with detection logic, severity, mitigation, and SIEM cross-references.

---

## Severity Guide & SLA Timelines

| Severity | SLA | Description |
|---|---|---|
| **Critical** | 24 hours | Immediate exploit risk, active attack vector |
| **High** | 7 days | Significant security weakness, should be remediated urgently |
| **Medium** | 30 days | Configuration issue requiring attention |
| **Low** | 90 days | Best practice deviation, non-urgent |
| **Info** | Next cycle | Informational, no immediate risk |

---

## User Account Control (UAC) Flag Reference

| Flag Value | Hex | Name | Meaning |
|---|---|---|---|
| 65536 | `0x10000` | `DONT_EXPIRE_PASSWORD` | Password never expires |
| 128 | `0x0080` | `ENCRYPTED_TEXT_PWD_ALLOWED` | Reversible encryption enabled |
| 32 | `0x0020` | `PASSWD_NOTREQD` | Password not required |
| 262144 | `0x400000` | `DONT_REQUIRE_PREAUTH` | No Kerberos pre-authentication |
| 2 | `0x0002` | `ACCOUNTDISABLE` | Account disabled |
| 8388608 | `0x800000` | `LOCKOUT` | Account locked out |

---

## Well-Known Admin Groups (LDAP Detection)

PingCastle identifies admin accounts by membership in these 9 groups:

| Group | SID | Scope |
|---|---|---|
| Domain Admins | `S-1-5-21-...-512` | Domain |
| Enterprise Admins | `S-1-5-21-...-519` | Forest |
| Schema Admins | `S-1-5-21-...-518` | Forest |
| Administrators | `S-1-5-32-544` | Builtin |
| Account Operators | `S-1-5-32-548` | Builtin |
| Server Operators | `S-1-5-32-549` | Builtin |
| Backup Operators | `S-1-5-32-551` | Builtin |
| Print Operators | `S-1-5-32-550` | Builtin |
| Group Policy Creator Owners | `S-1-5-21-...-520` | Domain |

**LDAP Query for admin detection:**
```
(&(objectClass=user)(!(objectClass=computer))(|(memberOf:1.2.840.113556.1.4.1941:=CN=Domain Admins,CN=Users,DC=beltoneam,DC=local)(memberOf:1.2.840.113556.1.4.1941:=CN=Enterprise Admins,CN=Users,DC=beltoneam,DC=local)(memberOf:1.2.840.113556.1.4.1941:=CN=Schema Admins,CN=Users,DC=beltoneam,DC=local)(memberOf:1.2.840.113556.1.4.1941:=CN=Administrators,CN=Builtin,DC=beltoneam,DC=local)))
```

---

## Report 1: Password Never Expires

| Property | Value |
|---|---|
| **Severity** | Medium |
| **SLA** | 30 days |
| **UAC Flag** | `0x10000` (DONT_EXPIRE_PASSWORD) |
| **Rule ID** | HC-1120 |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

User accounts configured so their passwords never expire, bypassing the domain password policy maximum age.

### Detection Logic

```ldap
(&(objectClass=user)(userAccountControl:1.2.840.113556.1.4.803:=65536))
```

Checks `userAccountControl` bit 16 (decimal 65536, hex `0x10000`).

### Mitigation

```powershell
# List all accounts with password never expires
Get-ADUser -Filter {PasswordNeverExpires -eq $true} -Properties PasswordNeverExpires, PasswordLastSet | 
    Select-Object Name, SamAccountName, PasswordLastSet, Enabled

# Disable PasswordNeverExpires for a specific user
Set-ADUser -Identity "username" -PasswordNeverExpires $false

# Bulk disable (review before executing)
Get-ADUser -Filter {PasswordNeverExpires -eq $true -and Enabled -eq $true} | 
    Set-ADUser -PasswordNeverExpires $false
```

**Note:** Excludes accounts with `PasswordLastSet` older than the domain password policy max age (typically 90 days) — these may be service accounts requiring stable passwords.

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-1-password-never-expires) for event-based monitoring.

---

## Report 2: Service Accounts Interactive Logon

| Property | Value |
|---|---|
| **Severity** | High |
| **SLA** | 7 days |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

Service accounts that have been granted interactive logon rights (Log on locally, Allow log on locally), enabling password capture via interactive sessions.

### Detection Logic

- Identifies accounts by naming patterns (`svc`, `service`, `sql`, `crm`, etc.)
- Checks user rights assignment: SeInteractiveLogonRight
- Flags if service account has interactive logon privilege

### Mitigation

```powershell
# Remove interactive logon right from service accounts
$serviceAccounts = Get-ADUser -Filter {SamAccountName -like "svc*" -or SamAccountName -like "service*"}
foreach ($account in $serviceAccounts) {
    # Remove from local Administrators group
    Remove-LocalGroupMember -Group "Administrators" -Member $account.SamAccountName -ErrorAction SilentlyContinue
}

# Check who has SeInteractiveLogonRight
secpol /export /cfg secpol.cfg
Select-String -Path secpol.cfg -Pattern "SeInteractiveLogonRight"
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-2-service-account-interactive-logon) for logon type monitoring.

---

## Report 3: Admin Password Never Expires

| Property | Value |
|---|---|
| **Severity** | Critical |
| **SLA** | 24 hours |
| **UAC Flag** | `0x10000` (DONT_EXPIRE_PASSWORD) |
| **Rule ID** | HC-1121 |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

Administrative accounts (members of Domain Admins, Enterprise Admins, etc.) with passwords set to never expire.

### Detection Logic

Combines admin group membership detection with `DONT_EXPIRE_PASSWORD` UAC flag check.

```powershell
# Find admin accounts with password never expires
$adminGroups = @("Domain Admins", "Enterprise Admins", "Schema Admins", "Administrators")
foreach ($group in $adminGroups) {
    Get-ADGroupMember -Identity $group -Recursive | 
        Get-ADUser -Properties PasswordNeverExpires, PasswordLastSet |
        Where-Object { $_.PasswordNeverExpires -eq $true } |
        Select-Object Name, SamAccountName, @{N='Group';E={$group}}, PasswordLastSet
}
```

### Mitigation

```powershell
# Force password reset for admin accounts with non-expiring passwords
$adminGroups = @("Domain Admins", "Enterprise Admins", "Schema Admins")
foreach ($group in $adminGroups) {
    Get-ADGroupMember -Identity $group -Recursive | 
        Get-ADUser -Properties PasswordNeverExpires |
        Where-Object { $_.PasswordNeverExpires -eq $true } |
        Set-ADUser -PasswordNeverExpires $false
}
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-3-admin-password-never-expires) for privileged account monitoring.

---

## Report 4: Admin Inactive

| Property | Value |
|---|---|
| **Severity** | High |
| **SLA** | 7 days |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

Administrative accounts that have not logged on for more than the inactivity threshold (default 30 days), representing potential stale privileged access.

### Detection Logic

- Identifies admin accounts via group membership (9 well-known groups)
- Checks `lastLogonTimestamp` attribute against threshold
- `lastLogonTimestamp` is replicated (unlike `lastLogon`) with ~14-day precision

```powershell
# Find inactive admin accounts
$threshold = (Get-Date).AddDays(-30)
$adminGroups = @("Domain Admins", "Enterprise Admins", "Schema Admins", "Administrators")
foreach ($group in $adminGroups) {
    Get-ADGroupMember -Identity $group -Recursive |
        Get-ADUser -Properties LastLogonTimestamp, LastLogonDate |
        Where-Object { $_.LastLogonDate -lt $threshold -or $_.LastLogonDate -eq $null } |
        Select-Object Name, SamAccountName, LastLogonDate, @{N='Group';E={$group}}
}
```

### Mitigation

```powershell
# Disable inactive admin accounts
$threshold = (Get-Date).AddDays(-30)
$inactiveAdmins = Get-ADGroupMember -Identity "Domain Admins" -Recursive |
    Get-ADUser -Properties LastLogonTimestamp |
    Where-Object { [DateTime]::FromFileTime($_.LastLogonTimestamp) -lt $threshold }

foreach ($admin in $inactiveAdmins) {
    Disable-ADAccount -Identity $admin.SamAccountName
    Write-Host "Disabled: $($admin.SamAccountName)"
}
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-4-admin-inactive) for last logon monitoring.

---

## Report 5: Users Inactive

| Property | Value |
|---|---|
| **Severity** | Low |
| **SLA** | 90 days |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

User accounts that have not logged on for more than the inactivity threshold (default 30 days).

### Detection Logic

```powershell
# Find inactive users
$threshold = (Get-Date).AddDays(-30)
Get-ADUser -Filter {Enabled -eq $true} -Properties LastLogonTimestamp, LastLogonDate |
    Where-Object { $_.LastLogonDate -lt $threshold } |
    Select-Object Name, SamAccountName, LastLogonDate, DistinguishedName
```

### Mitigation

```powershell
# Export inactive users for review
$threshold = (Get-Date).AddDays(-30)
Get-ADUser -Filter {Enabled -eq $true} -Properties LastLogonTimestamp, LastLogonDate |
    Where-Object { $_.LastLogonDate -lt $threshold } |
    Export-Csv -Path "C:\Reports\InactiveUsers_$(Get-Date -Format yyyyMMdd).csv" -NoTypeInformation

# After review, disable inactive accounts
# Disable-ADAccount -Identity "username"
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-5-users-inactive) for account inactivity monitoring.

---

## Report 6: Orphan Users

| Property | Value |
|---|---|
| **Severity** | Medium |
| **SLA** | 30 days |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

On-premises AD user accounts that have no corresponding Microsoft Entra ID (Azure AD) account, indicating potential identity synchronization issues or stale accounts.

### Detection Logic

- Exports all on-premises users via LDAP
- Compares with Entra ID user list via Microsoft Graph API
- Matches by `userPrincipalName` or `mail` attribute
- Accounts found only on-premises are flagged as orphans

### Mitigation

```powershell
# Connect to Microsoft Graph
Connect-MgGraph -Scopes "User.Read.All"

# Get all Entra ID users
$azureUsers = Get-MgUser -All | Select-Object UserPrincipalName

# Get all on-prem users (synced accounts)
$onPremUsers = Get-ADUser -Filter {Enabled -eq $true} -Properties UserPrincipalName

# Find orphans (on-prem only, not in Entra ID)
$orphans = $onPremUsers | Where-Object { $_.UserPrincipalName -notin $azureUsers.UserPrincipalName }
$orphans | Select-Object Name, SamAccountName, UserPrincipalName
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-6-orphan-users) for identity synchronization monitoring.

---

## Report 7: Orphan Admins

| Property | Value |
|---|---|
| **Severity** | High |
| **SLA** | 7 days |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

Administrative accounts on-premises that have no corresponding cloud (Entra ID) account, potentially allowing undetected privileged access outside cloud identity governance.

### Detection Logic

- Identifies admin accounts via 9 well-known group memberships
- Cross-references with Entra ID user list
- Flags admin accounts without cloud identity match

### Mitigation

```powershell
# Find orphan admins
$adminGroups = @("Domain Admins", "Enterprise Admins", "Schema Admins", "Administrators")
$azureUsers = (Get-MgUser -All).UserPrincipalName

foreach ($group in $adminGroups) {
    Get-ADGroupMember -Identity $group -Recursive |
        Get-ADUser -Properties UserPrincipalName |
        Where-Object { $_.UserPrincipalName -notin $azureUsers } |
        Select-Object Name, SamAccountName, @{N='Group';E={$group}}
}
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-7-orphan-admins) for privileged account monitoring.

---

## Report 8: Disabled Users

| Property | Value |
|---|---|
| **Severity** | Info |
| **SLA** | Next cycle |
| **UAC Flag** | `0x0002` (ACCOUNTDISABLE) |
| **Rule ID** | HC-1101 |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

Disabled user accounts in Active Directory. While disabled accounts are not an immediate threat, their presence may indicate incomplete offboarding or potential for re-enablement.

### Detection Logic

```ldap
(&(objectClass=user)(userAccountControl:1.2.840.113556.1.4.803:=2))
```

### Mitigation

```powershell
# List disabled users
Get-ADUser -Filter {Enabled -eq $false} | 
    Select-Object Name, SamAccountName, DistinguishedName, LastLogonDate

# Clean up disabled accounts older than 90 days
$threshold = (Get-Date).AddDays(-90)
Get-ADUser -Filter {Enabled -eq $false} -Properties WhenChanged |
    Where-Object { $_.WhenChanged -lt $threshold } |
    Remove-ADUser -Confirm:$false
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-8-disabled-users) for account status monitoring.

---

## Report 9: Locked Users

| Property | Value |
|---|---|
| **Severity** | Medium |
| **SLA** | 30 days |
| **UAC Flag** | `0x800000` (LOCKOUT) |
| **MITRE ATT&CK** | T1110.003 - Brute Force: Password Spraying |

### What It Detects

User accounts currently in a locked-out state, potentially indicating brute force or password spraying attacks.

### Detection Logic

```powershell
# Find locked accounts
Search-ADAccount -LockedOut | 
    Select-Object Name, SamAccountName, LastLogonDate, DistinguishedName
```

### Mitigation

```powershell
# Unlock all locked accounts (after investigation)
Search-ADAccount -LockedOut | Unlock-ADAccount

# Monitor for password spray: accounts locked out > N times in time window
Get-WinEvent -FilterHashtable @{LogName='Security'; Id=4740} -MaxEvents 100 |
    Select-Object TimeCreated, @{N='Account';E={$_.Properties[0].Value}}, @{N='DC';E={$_.Properties[1].Value}}
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-9-locked-users) for lockout event monitoring.

---

## Report 10: Password Not Required

| Property | Value |
|---|---|
| **Severity** | Critical |
| **SLA** | 24 hours |
| **UAC Flag** | `0x0020` (PASSWD_NOTREQD) |
| **Rule ID** | HC-1119 |
| **MITRE ATT&CK** | T1078.002 - Valid Accounts: Domain Accounts |

### What It Detects

User accounts configured with `Password Not Required` flag, allowing account creation/authentication without any password.

### Detection Logic

```ldap
(&(objectClass=user)(userAccountControl:1.2.840.113556.1.4.803:=32))
```

### Mitigation

```powershell
# Find accounts with PasswordNotRequired
Get-ADUser -Filter {PasswordNotRequired -eq $true} -Properties PasswordNotRequired, PasswordLastSet |
    Select-Object Name, SamAccountName, Enabled, PasswordLastSet

# Fix: Set password and remove flag
$user = Get-ADUser -Identity "username"
$newPassword = ConvertTo-SecureString "TempP@ssw0rd!" -AsPlainText -Force
Set-ADAccountPassword -Identity $user -NewPassword $newPassword -Reset
Set-ADUser -Identity $user -PasswordNotRequired $false
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-10-password-not-required) for account configuration monitoring.

---

## Report 11: Reversible Encryption

| Property | Value |
|---|---|
| **Severity** | High |
| **SLA** | 7 days |
| **UAC Flag** | `0x0080` (ENCRYPTED_TEXT_PWD_ALLOWED) |
| **Rule ID** | HC-1118 |
| **MITRE ATT&CK** | T1552.001 - Unsecured Credentials: Credentials In Files |

### What It Detects

User accounts with reversible password encryption enabled, storing passwords in a format that can be decrypted back to plaintext.

### Detection Logic

```ldap
(&(objectClass=user)(userAccountControl:1.2.840.113556.1.4.803:=128))
```

### Mitigation

```powershell
# Find accounts with reversible encryption
Get-ADUser -Filter {PasswordNeverExpires -eq $false} -Properties PasswordData |
    Where-Object { $_.PasswordData -ne $null }

# Disable reversible encryption
Set-ADUser -Identity "username" -AllowReversiblePasswordEncryption $false

# Force password change to clear reversible encryption
Set-ADAccountPassword -Identity "username" -NewPassword (ConvertTo-SecureString "NewP@ssw0rd!" -AsPlainText -Force) -Reset
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-11-reversible-encryption) for credential storage monitoring.

---

## Report 12: SID History

| Property | Value |
|---|---|
| **Severity** | High |
| **SLA** | 7 days |
| **MITRE ATT&CK** | T1134.005 - Access Token Manipulation: SID-History Injection |

### What It Detects

User accounts with SID History entries, which can be abused for privilege escalation by injecting high-privilege SIDs into the token.

### Detection Logic

Checks the `sIDHistory` multi-valued attribute on user objects. SID History is legitimate for domain migrations but dangerous if misused.

```powershell
# Find accounts with SID History
Get-ADUser -Filter * -Properties sidHistory |
    Where-Object { $_.sidHistory -ne $null } |
    Select-Object Name, SamAccountName, @{N='SIDHistory';E={$_.sidHistory.Value -join ', '}}
```

### Mitigation

```powershell
# Remove dangerous SID History entries (e.g., from admin accounts)
$user = Get-ADUser -Identity "username" -Properties sidHistory
$dangerousSIDs = @("S-1-5-21-...-512", "S-1-5-21-...-519")  # Domain Admins, Enterprise Admins

foreach ($sid in $dangerousSIDs) {
    Remove-ADPrincipalGroupMembership -Identity $user -MemberOf $sid -Confirm:$false
}

# Clear all SID History
Set-ADUser -Identity "username" -Clear sidHistory
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-12-sid-history) for SID History injection detection.

---

## Report 13: No Kerberos Pre-Authentication

| Property | Value |
|---|---|
| **Severity** | Critical |
| **SLA** | 24 hours |
| **UAC Flag** | `0x400000` (DONT_REQUIRE_PREAUTH) |
| **Rule ID** | HC-1122 |
| **MITRE ATT&CK** | T1558.004 - Steal or Forge Kerberos Tickets: AS-REP Roasting |

### What It Detects

Accounts with Kerberos pre-authentication disabled, vulnerable to AS-REP Roasting attacks where attackers can offline-crack Kerberos AS-REP responses.

### Detection Logic

```ldap
(&(objectClass=user)(userAccountControl:1.2.840.113556.1.4.803:=4194304))
```

### Mitigation

```powershell
# Find accounts without Kerberos pre-auth
Get-ADUser -Filter {DoesNotRequirePreAuth -eq $true} -Properties DoesNotRequirePreAuth |
    Select-Object Name, SamAccountName, Enabled, DistinguishedName

# Enable pre-authentication
Set-ADUser -Identity "username" -DoesNotRequirePreAuth $false
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-13-no-kerberos-pre-auth) for AS-REP Roasting detection.

---

## Report 14: Computers Inactive

| Property | Value |
|---|---|
| **Severity** | Low |
| **SLA** | 90 days |
| **MITRE ATT&CK** | T1078.001 - Valid Accounts: Default Accounts |

### What It Detects

Computer accounts that have not logged on for more than the inactivity threshold (default 30 days), potentially indicating decommissioned systems still present in AD.

### Detection Logic

```powershell
# Find inactive computer accounts
$threshold = (Get-Date).AddDays(-30)
Get-ADComputer -Filter {Enabled -eq $true} -Properties LastLogonTimestamp, LastLogonDate |
    Where-Object { $_.LastLogonDate -lt $threshold } |
    Select-Object Name, SamAccountName, LastLogonDate, OperatingSystem
```

### Mitigation

```powershell
# Export inactive computers for review
$threshold = (Get-Date).AddDays(-30)
Get-ADComputer -Filter {Enabled -eq $true} -Properties LastLogonTimestamp, LastLogonDate, OperatingSystem |
    Where-Object { $_.LastLogonDate -lt $threshold } |
    Export-Csv -Path "C:\Reports\InactiveComputers_$(Get-Date -Format yyyyMMdd).csv" -NoTypeInformation
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-14-computers-inactive) for computer account monitoring.

---

## Report 15: Disabled Computers

| Property | Value |
|---|---|
| **Severity** | Info |
| **SLA** | Next cycle |
| **UAC Flag** | `0x0002` (ACCOUNTDISABLE) |

### What It Detects

Disabled computer accounts in Active Directory.

### Detection Logic

```powershell
Get-ADComputer -Filter {Enabled -eq $false} |
    Select-Object Name, SamAccountName, DistinguishedName, LastLogonDate
```

### Mitigation

```powershell
# Clean up disabled computer accounts
Get-ADComputer -Filter {Enabled -eq $false} -Properties WhenChanged |
    Where-Object { $_.WhenChanged -lt (Get-Date).AddDays(-90) } |
    Remove-ADComputer -Confirm:$false
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-15-disabled-computers) for computer status monitoring.

---

## Report 16: Stale Computers 180d

| Property | Value |
|---|---|
| **Severity** | Medium |
| **SLA** | 30 days |
| **MITRE ATT&CK** | T1078.001 - Valid Accounts: Default Accounts |

### What It Detects

Computer accounts that have not logged on to the domain for 180+ days, likely representing decommissioned or abandoned systems.

### Detection Logic

```powershell
# Find stale computers (180+ days)
$threshold = (Get-Date).AddDays(-180)
Get-ADComputer -Filter {Enabled -eq $true} -Properties LastLogonTimestamp, LastLogonDate |
    Where-Object { $_.LastLogonDate -lt $threshold } |
    Select-Object Name, SamAccountName, LastLogonDate, OperatingSystem
```

### Mitigation

```powershell
# Disable stale computers before deletion
$threshold = (Get-Date).AddDays(-180)
Get-ADComputer -Filter {Enabled -eq $true} -Properties LastLogonTimestamp |
    Where-Object { [DateTime]::FromFileTime($_.LastLogonTimestamp) -lt $threshold } |
    Disable-ADComputer
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-16-stale-computers-180d) for stale system detection.

---

## Report 17: Servers

| Property | Value |
|---|---|
| **Severity** | Info |
| **SLA** | Next cycle |

### What It Detects

Inventory of server-class computer accounts, identified by operating system string containing "Server".

### Detection Logic

```powershell
Get-ADComputer -Filter {OperatingSystem -like "*Server*"} -Properties OperatingSystem, OperatingSystemVersion, LastLogonDate |
    Select-Object Name, OperatingSystem, OperatingSystemVersion, LastLogonDate
```

### Mitigation

No remediation required — informational report for asset inventory.

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-17-servers) for server inventory.

---

## Report 18: Workstations

| Property | Value |
|---|---|
| **Severity** | Info |
| **SLA** | Next cycle |

### What It Detects

Inventory of workstation-class computer accounts (not servers).

### Detection Logic

```powershell
Get-ADComputer -Filter {OperatingSystem -notlike "*Server*"} -Properties OperatingSystem, OperatingSystemVersion, LastLogonDate |
    Select-Object Name, OperatingSystem, OperatingSystemVersion, LastLogonDate
```

### Mitigation

No remediation required — informational report for asset inventory.

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-18-workstations) for workstation inventory.

---

## Report 19: No LAPS

| Property | Value |
|---|---|
| **Severity** | High |
| **SLA** | 7 days |
| **MITRE ATT&CK** | T1078.001 - Valid Accounts: Default Accounts |

### What It Detects

Computer accounts without Local Administrator Password Solution (LAPS) configured, meaning all machines may share the same local admin password.

### Detection Logic

Checks for the `ms-Mcs-AdmPwd` (legacy LAPS) or `ms-LAPS-Password` (Windows LAPS) attribute. Computers missing both are flagged.

```powershell
# Find computers without LAPS
Get-ADComputer -Filter * -Properties ms-Mcs-AdmPwd, ms-LAPS-Password, OperatingSystem |
    Where-Object { [string]::IsNullOrEmpty($_.'ms-Mcs-AdmPwd') -and [string]::IsNullOrEmpty($_.'ms-LAPS-Password') } |
    Select-Object Name, OperatingSystem
```

### Mitigation

```powershell
# Enable Windows LAPS via Group Policy
# Or deploy via PowerShell:
Invoke-LapsPolicyProcessing

# Check LAPS status
Get-ADComputer -Filter * -Properties ms-LAPS-Password, ms-LAPS-PasswordExpirationTime |
    Select-Object Name, @{N='LAPSPassword';E={$_.'ms-LAPS-Password'}}, @{N='Expiration';E={[DateTime]::FromFileTime($_.'ms-LAPS-PasswordExpirationTime')}}
```

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-19-no-laps) for LAPS compliance monitoring.

---

## Report 20: Clusters

| Property | Value |
|---|---|
| **Severity** | Info |
| **SLA** | Next cycle |

### What It Detects

Failover cluster virtual computer accounts, identified by `MSClusterVirtualServer` Service Principal Name prefix.

### Detection Logic

```powershell
# Find cluster computers
Get-ADComputer -Filter * -Properties ServicePrincipalName |
    Where-Object { $_.ServicePrincipalName -match "MSClusterVirtualServer/" } |
    Select-Object Name, SamAccountName, DistinguishedName
```

### Mitigation

No remediation required — informational report for infrastructure inventory. Ensure cluster nodes are patched and LAPS is deployed.

### SIEM Cross-Reference

→ See [SIEM_DETECTION_RULES.md](SIEM_DETECTION_RULES.md#detection-20-clusters) for cluster monitoring.
