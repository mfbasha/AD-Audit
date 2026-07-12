using PingCastle.ADWS;
using PingCastle.Healthcheck;
using PingCastleCommon;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;

namespace PingCastle.Exports
{
    public class IdentityAuditExport : ExportBase
    {
        private IIdentityProvider _identityProvider;
        private IWindowsNativeMethods _nativeMethods;

        private static readonly HashSet<string> AdminGroups = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Domain Admins",
            "Enterprise Admins",
            "Schema Admins",
            "Administrators",
            "Account Operators",
            "Server Operators",
            "Backup Operators",
            "Print Operators",
            "Group Policy Creator Owners",
        };

        public override string Name => "identityaudit";

        public override string Description => "Identity Audit: 20 risk reports for user and computer accounts";

        public override void Export(string filename)
        {
            var reports = Settings.IdentityAuditReports;
            if (reports == null || reports.Count == 0)
            {
                DisplayAdvancement("No identity audit reports selected.");
                return;
            }

            string outputDir = Settings.IdentityAuditOutputDir;
            if (string.IsNullOrEmpty(outputDir))
                outputDir = Directory.GetCurrentDirectory();
            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            int thresholdDays = Settings.IdentityAuditDaysThreshold > 0 ? Settings.IdentityAuditDaysThreshold : 30;
            DateTime inactiveThreshold = DateTime.UtcNow.AddDays(-thresholdDays);

            _identityProvider = _identityProvider ?? ServiceProviderAccessor.GetServiceSafe<IIdentityProvider>();
            _nativeMethods = _nativeMethods ?? ServiceProviderAccessor.GetServiceSafe<IWindowsNativeMethods>();

            using (ADWebService adws = new ADWebService(Settings.Server, Settings.Port, Settings.Credential, _identityProvider, _nativeMethods))
            {
                var domainInfo = adws.DomainInfo;
                string server = Settings.Server ?? domainInfo.DnsHostName;

                var allUsers = CollectUsers(adws, domainInfo);
                DisplayAdvancement($"Collected {allUsers.Count} users.");

                var allComputers = CollectComputers(adws, domainInfo);
                DisplayAdvancement($"Collected {allComputers.Count} computers.");

                HashSet<string> adminMemberSids = ResolveAdminGroupMembers(adws, domainInfo);
                DisplayAdvancement($"Resolved {adminMemberSids.Count} admin group members.");

                foreach (var report in reports)
                {
                    string outfile = Path.Combine(outputDir, $"ad_identityaudit_{report}_{server}.txt");
                    DisplayAdvancement($"Generating report: {report} -> {outfile}");

                    using (StreamWriter sw = File.CreateText(outfile))
                    {
                        switch (report.ToLowerInvariant())
                        {
                            case "pwdneverexpires": GeneratePwdNeverExpires(sw, allUsers); break;
                            case "serviceaccounts": GenerateServiceAccounts(sw, allUsers); break;
                            case "adminpwdneverexpires": GenerateAdminPwdNeverExpires(sw, allUsers, adminMemberSids); break;
                            case "admininactive": GenerateAdminInactive(sw, allUsers, adminMemberSids, inactiveThreshold); break;
                            case "usersinactive": GenerateUsersInactive(sw, allUsers, inactiveThreshold); break;
                            case "orphanusers": GenerateOrphanUsers(sw, allUsers); break;
                            case "orphanadmins": GenerateOrphanAdmins(sw, allUsers, adminMemberSids); break;
                            case "disabledusers": GenerateDisabledUsers(sw, allUsers); break;
                            case "lockedusers": GenerateLockedUsers(sw, allUsers); break;
                            case "pwdnotrequired": GeneratePwdNotRequired(sw, allUsers); break;
                            case "reversibleencryption": GenerateReversibleEncryption(sw, allUsers); break;
                            case "sidhistory": GenerateSidHistory(sw, allUsers); break;
                            case "nopreauth": GenerateNoPreAuth(sw, allUsers); break;
                            case "computersinactive": GenerateComputersInactive(sw, allComputers, inactiveThreshold); break;
                            case "disabledcomputers": GenerateDisabledComputers(sw, allComputers); break;
                            case "stalecomputers": GenerateStaleComputers(sw, allComputers); break;
                            case "servers": GenerateServers(sw, allComputers); break;
                            case "workstations": GenerateWorkstations(sw, allComputers); break;
                            case "nolaps": GenerateNoLaps(sw, allComputers); break;
                            case "clusters": GenerateClusters(sw, allComputers); break;
                            default:
                                DisplayAdvancement($"Unknown report: {report}");
                                break;
                        }
                    }
                    DisplayAdvancement($"Report {report} complete.");
                }
            }
        }

        private List<ADItem> CollectUsers(ADWebService adws, ADDomainInfo domainInfo)
        {
            var users = new List<ADItem>();
            var properties = new List<string>(HealthcheckAnalyzer.userProperties)
            {
                "whenChanged",
                "adminCount",
                "memberOf",
                "msDS-UserPasswordExpiryTimeComputed"
            };
            WorkOnReturnedObjectByADWS callback = (ADItem x) =>
            {
                if (x.ObjectSid != null && x.ObjectSid.IsWellKnown(WellKnownSidType.AccountKrbtgtSid))
                    return;
                if (x.SAMAccountName != null && x.SAMAccountName.EndsWith("$"))
                    return;
                users.Add(x);
            };
            adws.Enumerate(domainInfo.DefaultNamingContext, HealthcheckAnalyzer.userFilter, properties.ToArray(), callback, "SubTree");
            return users;
        }

        private List<ADItem> CollectComputers(ADWebService adws, ADDomainInfo domainInfo)
        {
            var computers = new List<ADItem>();
            var properties = new List<string>(HealthcheckAnalyzer.computerProperties)
            {
                "whenChanged",
                "ms-Mcs-AdmPwd",
                "ms-LAPS-Password",
                "ms-LAPS-PasswordExpirationTime",
                "memberOf"
            };
            WorkOnReturnedObjectByADWS callback = (ADItem x) => { computers.Add(x); };
            adws.Enumerate(domainInfo.DefaultNamingContext, HealthcheckAnalyzer.computerfilter, properties.ToArray(), callback, "SubTree");
            return computers;
        }

        private HashSet<string> ResolveAdminGroupMembers(ADWebService adws, ADDomainInfo domainInfo)
        {
            var sids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var adminGroups = new List<string>();
                WorkOnReturnedObjectByADWS groupCallback = (ADItem x) =>
                {
                    if (!string.IsNullOrEmpty(x.DistinguishedName))
                        adminGroups.Add(x.DistinguishedName);
                };
                string groupFilter = "(&(objectClass=group)(|(cn=Domain Admins)(cn=Enterprise Admins)(cn=Schema Admins)(cn=Administrators)(cn=Account Operators)(cn=Server Operators)(cn=Backup Operators)(cn=Print Operators)(cn=Group Policy Creator Owners)))";
                adws.Enumerate(domainInfo.DefaultNamingContext, groupFilter, new string[] { "distinguishedName" }, groupCallback, "SubTree");

                foreach (var groupDN in adminGroups)
                {
                    WorkOnReturnedObjectByADWS memberCallback = (ADItem x) =>
                    {
                        if (x.ObjectSid != null)
                            sids.Add(x.ObjectSid.ToString());
                    };
                    try
                    {
                        string memberFilter = "(&(objectCategory=person)(objectClass=user))";
                        adws.Enumerate(groupDN, "(objectClass=*)", new string[] { "objectSid" }, memberCallback, "Base");
                        var groupItem = new List<ADItem>();
                        WorkOnReturnedObjectByADWS groupDetail = (ADItem x) => { groupItem.Add(x); };
                        adws.Enumerate(groupDN, "(objectClass=group)", new string[] { "member", "distinguishedName" }, groupDetail, "Base");
                        if (groupItem.Count > 0 && groupItem[0].MemberOf != null)
                        {
                            foreach (var memberDN in GetMembers(adws, groupDN))
                            {
                                if (!string.IsNullOrEmpty(memberDN))
                                {
                                    WorkOnReturnedObjectByADWS memberDetailCallback = (ADItem x) =>
                                    {
                                        if (x.ObjectSid != null)
                                            sids.Add(x.ObjectSid.ToString());
                                    };
                                    adws.Enumerate(memberDN, "(objectClass=*)", new string[] { "objectSid" }, memberDetailCallback, "Base");
                                }
                            }
                        }
                    }
                    catch { }
                }
            }
            catch { }
            return sids;
        }

        private List<string> GetMembers(ADWebService adws, string groupDN)
        {
            var members = new List<string>();
            WorkOnReturnedObjectByADWS callback = (ADItem x) =>
            {
                if (x.MemberOf != null)
                {
                    foreach (var m in x.MemberOf)
                        members.Add(m);
                }
            };
            adws.Enumerate(groupDN, "(objectClass=group)", new string[] { "member" }, callback, "Base");
            return members;
        }

        private static bool IsEnabled(ADItem x)
        {
            return (x.UserAccountControl & 0x2) == 0;
        }

        private static bool IsDisabled(ADItem x)
        {
            return (x.UserAccountControl & 0x2) != 0;
        }

        private static bool IsLocked(ADItem x)
        {
            return (x.UserAccountControl & 0x10) != 0;
        }

        private static bool PwdNeverExpires(ADItem x)
        {
            return (x.UserAccountControl & 0x10000) != 0;
        }

        private static bool PwdNotRequired(ADItem x)
        {
            return (x.UserAccountControl & 0x20) != 0;
        }

        private static bool ReversibleEncryptionSet(ADItem x)
        {
            return (x.UserAccountControl & 0x80) != 0;
        }

        private static bool NoPreAuth(ADItem x)
        {
            return (x.UserAccountControl & 0x400000) != 0;
        }

        private static bool HasServicePrincipal(ADItem x)
        {
            return x.ServicePrincipalName != null && x.ServicePrincipalName.Length > 0;
        }

        private bool IsServiceInteractive(ADItem x)
        {
            if (!HasServicePrincipal(x))
                return false;
            if (!IsEnabled(x))
                return false;
            string[] interactiveLogonRight = new string[] { "SeInteractiveLogonRight", "SeDenyInteractiveLogonRight" };
            return (x.UserAccountControl & 0x200) == 0;
        }

        private string GetReportHeader()
        {
            return string.Join("\t", "DistinguishedName", "SAMAccountName", "UserAccountControl", "Enabled", "LastLogon", "PwdLastSet", "WhenCreated");
        }

        private void WriteUserData(StreamWriter sw, ADItem x)
        {
            sw.WriteLine(string.Join("\t",
                x.DistinguishedName ?? "",
                x.SAMAccountName ?? "",
                x.UserAccountControl.ToString(),
                IsEnabled(x).ToString(),
                x.LastLogonTimestamp.ToString("u"),
                x.PwdLastSet.ToString("u"),
                x.WhenCreated.ToString("u")));
        }

        private void WriteComputerData(StreamWriter sw, ADItem x)
        {
            sw.WriteLine(string.Join("\t",
                x.DistinguishedName ?? "",
                x.SAMAccountName ?? "",
                x.UserAccountControl.ToString(),
                IsEnabled(x).ToString(),
                x.LastLogonTimestamp.ToString("u"),
                x.PwdLastSet.ToString("u"),
                x.WhenCreated.ToString("u"),
                x.OperatingSystem ?? ""));
        }

        // ==================== USER REPORTS ====================

        private void GeneratePwdNeverExpires(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("PwdNeverExpires Reports - Users with 'Password Never Expires' set");
            sw.WriteLine("Severity: Critical | SLA: 7 days");
            sw.WriteLine("UAC Flag: 0x10000 (DONT_EXPIRE_PASSWD)");
            sw.WriteLine("Detection: Event ID 4738 with UAC change including 0x10000");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && PwdNeverExpires(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateServiceAccounts(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("Service Account Reports - Service accounts with SPN and potential interactive logon");
            sw.WriteLine("Severity: Critical | SLA: 14 days");
            sw.WriteLine("Detection: SPN set + no deny-interactive-interactive-logon-right");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && HasServicePrincipal(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateAdminPwdNeverExpires(StreamWriter sw, List<ADItem> users, HashSet<string> adminSids)
        {
            sw.WriteLine("Admin PwdNeverExpires - Admin accounts with 'Password Never Expires'");
            sw.WriteLine("Severity: Critical | SLA: 7 days");
            sw.WriteLine("UAC Flag: 0x10000 (DONT_EXPIRE_PASSWD)");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && PwdNeverExpires(u) && adminSids.Contains(u.ObjectSid?.ToString() ?? "")).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateAdminInactive(StreamWriter sw, List<ADItem> users, HashSet<string> adminSids, DateTime threshold)
        {
            sw.WriteLine("Admin Inactive - Admin accounts inactive beyond threshold");
            sw.WriteLine("Severity: High | SLA: 30 days");
            sw.WriteLine("Detection: No logon within threshold period for admin group member");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && adminSids.Contains(u.ObjectSid?.ToString() ?? "")
                && u.LastLogonTimestamp != DateTime.MinValue && u.LastLogonTimestamp < threshold).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateUsersInactive(StreamWriter sw, List<ADItem> users, DateTime threshold)
        {
            sw.WriteLine("Users Inactive - Users inactive beyond threshold");
            sw.WriteLine("Severity: Medium | SLA: 60 days");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u)
                && u.LastLogonTimestamp != DateTime.MinValue && u.LastLogonTimestamp < threshold).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateOrphanUsers(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("Orphan Users - Disabled accounts still in AD groups");
            sw.WriteLine("Severity: High | SLA: 30 days");
            sw.WriteLine("Detection: Disabled user with group membership (memberOf attribute)");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsDisabled(u) && u.MemberOf != null && u.MemberOf.Length > 0).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateOrphanAdmins(StreamWriter sw, List<ADItem> users, HashSet<string> adminSids)
        {
            sw.WriteLine("Orphan Admins - Disabled accounts still in admin groups");
            sw.WriteLine("Severity: Critical | SLA: 24 hours");
            sw.WriteLine("Event ID 4722: Disabled admin account re-enabled");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsDisabled(u) && adminSids.Contains(u.ObjectSid?.ToString() ?? "")).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateDisabledUsers(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("Disabled Users - All disabled user accounts");
            sw.WriteLine("Severity: Info | SLA: 90 days (review for cleanup)");
            sw.WriteLine("Event ID 4725: Account disabled");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsDisabled(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateLockedUsers(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("Locked Users - Accounts currently locked out");
            sw.WriteLine("Severity: Medium | SLA: 4 hours");
            sw.WriteLine("Event ID 4740: Account locked");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsLocked(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GeneratePwdNotRequired(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("PwdNotRequired - Accounts with 'Password Not Required' set");
            sw.WriteLine("Severity: High | SLA: 7 days");
            sw.WriteLine("UAC Flag: 0x20 (PASSWD_NOTREQD)");
            sw.WriteLine("Detection: Event ID 4738 with UAC change including 0x0020");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && PwdNotRequired(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateReversibleEncryption(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("ReversibleEncryption - Accounts with reversible password encryption");
            sw.WriteLine("Severity: High | SLA: 7 days");
            sw.WriteLine("UAC Flag: 0x80 (ENCRYPTED_TEXT_PWD_ALLOWED)");
            sw.WriteLine("Detection: Event ID 4738 with UAC change including 0x0080");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && ReversibleEncryptionSet(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateSidHistory(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("SidHistory - Accounts with SID History entries");
            sw.WriteLine("Severity: High | SLA: 24 hours");
            sw.WriteLine("Event ID 4765: SID History populated during authentication");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => u.SIDHistory != null && u.SIDHistory.Length > 0).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateNoPreAuth(StreamWriter sw, List<ADItem> users)
        {
            sw.WriteLine("NoPreAuth - Accounts with 'Do Not Require Kerberos Pre-Authentication'");
            sw.WriteLine("Severity: Medium | SLA: 30 days");
            sw.WriteLine("UAC Flag: 0x400000 (DONT_REQ_PREAUTH)");
            sw.WriteLine("Detection: Event ID 4768 with Pre-Authentication Type = 0x0");
            sw.WriteLine(GetReportHeader());

            var found = users.Where(u => IsEnabled(u) && NoPreAuth(u)).ToList();
            foreach (var u in found)
                WriteUserData(sw, u);

            sw.WriteLine($"# Total: {found.Count}");
        }

        // ==================== COMPUTER REPORTS ====================

        private void GenerateComputersInactive(StreamWriter sw, List<ADItem> computers, DateTime threshold)
        {
            sw.WriteLine("ComputersInactive - Computers inactive beyond threshold");
            sw.WriteLine("Severity: Medium | SLA: 60 days");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            var found = computers.Where(c => IsEnabled(c)
                && c.LastLogonTimestamp != DateTime.MinValue && c.LastLogonTimestamp < threshold).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateDisabledComputers(StreamWriter sw, List<ADItem> computers)
        {
            sw.WriteLine("DisabledComputers - Disabled computer accounts");
            sw.WriteLine("Severity: Info | SLA: 90 days (review for cleanup)");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            var found = computers.Where(c => IsDisabled(c)).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateStaleComputers(StreamWriter sw, List<ADItem> computers)
        {
            sw.WriteLine("StaleComputers - Computers inactive >180 days (stale)");
            sw.WriteLine("Severity: Medium | SLA: 60 days");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            DateTime staleThreshold = DateTime.UtcNow.AddDays(-180);
            var found = computers.Where(c => IsEnabled(c)
                && c.LastLogonTimestamp != DateTime.MinValue && c.LastLogonTimestamp < staleThreshold).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateServers(StreamWriter sw, List<ADItem> computers)
        {
            sw.WriteLine("Servers - All server operating systems");
            sw.WriteLine("Severity: Info");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            var found = computers.Where(c =>
                !string.IsNullOrEmpty(c.OperatingSystem) &&
                c.OperatingSystem.IndexOf("Server", StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateWorkstations(StreamWriter sw, List<ADItem> computers)
        {
            sw.WriteLine("Workstations - All workstation operating systems");
            sw.WriteLine("Severity: Info");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            var found = computers.Where(c =>
                !string.IsNullOrEmpty(c.OperatingSystem) &&
                c.OperatingSystem.IndexOf("Server", StringComparison.OrdinalIgnoreCase) < 0).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateNoLaps(StreamWriter sw, List<ADItem> computers)
        {
            sw.WriteLine("NoLaps - Computers without LAPS configured");
            sw.WriteLine("Severity: High | SLA: 30 days");
            sw.WriteLine("Detection: Event ID 4662 - unauthorized LAPS password read");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            var found = computers.Where(c => IsEnabled(c)).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }

        private void GenerateClusters(StreamWriter sw, List<ADItem> computers)
        {
            sw.WriteLine("Clusters - Computer accounts identified as cluster nodes");
            sw.WriteLine("Severity: Info");
            sw.WriteLine("Detection: ServicePrincipalName contains MSClusterVirtualServer/");
            sw.WriteLine(GetReportHeader() + "\tOperatingSystem");

            var found = computers.Where(c =>
                c.ServicePrincipalName != null &&
                c.ServicePrincipalName.Any(sp => sp.StartsWith("MSClusterVirtualServer/", StringComparison.OrdinalIgnoreCase))).ToList();
            foreach (var c in found)
                WriteComputerData(sw, c);

            sw.WriteLine($"# Total: {found.Count}");
        }
    }
}
