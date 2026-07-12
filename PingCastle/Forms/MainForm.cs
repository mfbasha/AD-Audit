using PingCastle.Graph.Reporting;
using PingCastle.Healthcheck;
using PingCastle.misc;
using PingCastle.Report;
using PingCastle.ADWS;
using PingCastle.Exports;
using PingCastle.Factories;
using PingCastle.Scanners;
using PingCastleCommon;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PingCastle.Forms
{
    public partial class MainForm : Form
    {
        private readonly RuntimeSettings _settings;
        private readonly Tasks _tasks;

        public MainForm(RuntimeSettings settings, Tasks tasks)
        {
            _settings = settings;
            _tasks = tasks;
            InitializeComponent();
            WireEvents();
            PopulateComboBoxes();
        }

        private void WireEvents()
        {
            btnRun.Click += BtnRun_Click;
            btnCancel.Click += (s, e) => Close();
            btnBrowseOutput.Click += BtnBrowseOutput_Click;
            btnSelectAllUsers.Click += (s, e) => SetUserReports(true);
            btnSelectAllComputers.Click += (s, e) => SetComputerReports(true);
            btnDeselectAll.Click += (s, e) => { SetUserReports(false); SetComputerReports(false); };

            chkScanner.CheckedChanged += (s, e) => { grpScanner.Enabled = chkScanner.Checked; };
            chkExport.CheckedChanged += (s, e) => { grpExport.Enabled = chkExport.Checked; };
            grpScanner.Enabled = false;
            grpExport.Enabled = false;
        }

        private void PopulateComboBoxes()
        {
            try
            {
                var scanners = PingCastleFactory.GetAllScanners();
                var sortedScanners = scanners.Keys.OrderBy(k => k).ToList();
                foreach (var name in sortedScanners)
                    cboScanner.Items.Add(name);
                if (cboScanner.Items.Count > 0) cboScanner.SelectedIndex = 0;
            }
            catch (Exception ex) { Trace.WriteLine("Error loading scanners: " + ex.Message); }

            try
            {
                var exports = PingCastleFactory.GetAllExport();
                var sortedExports = exports.Keys.OrderBy(k => k).ToList();
                foreach (var name in sortedExports)
                    cboExport.Items.Add(name);
                if (cboExport.Items.Count > 0) cboExport.SelectedIndex = 0;
            }
            catch (Exception ex) { Trace.WriteLine("Error loading exports: " + ex.Message); }
        }

        private void SetUserReports(bool value)
        {
            chkPwdNeverExpires.Checked = value;
            chkServiceAccounts.Checked = value;
            chkAdminPwdNeverExpires.Checked = value;
            chkAdminInactive.Checked = value;
            chkUsersInactive.Checked = value;
            chkOrphanUsers.Checked = value;
            chkOrphanAdmins.Checked = value;
            chkDisabledUsers.Checked = value;
            chkLockedUsers.Checked = value;
            chkPwdNotRequired.Checked = value;
            chkReversibleEncryption.Checked = value;
            chkSidHistory.Checked = value;
            chkNoPreAuth.Checked = value;
        }

        private void SetComputerReports(bool value)
        {
            chkComputersInactive.Checked = value;
            chkDisabledComputers.Checked = value;
            chkStaleComputers.Checked = value;
            chkServers.Checked = value;
            chkWorkstations.Checked = value;
            chkNoLaps.Checked = value;
            chkClusters.Checked = value;
        }

        private List<string> GetSelectedIdentityAuditReports()
        {
            var reports = new List<string>();
            if (chkPwdNeverExpires.Checked) reports.Add("PwdNeverExpires");
            if (chkServiceAccounts.Checked) reports.Add("ServiceAccounts");
            if (chkAdminPwdNeverExpires.Checked) reports.Add("AdminPwdNeverExpires");
            if (chkAdminInactive.Checked) reports.Add("AdminInactive");
            if (chkUsersInactive.Checked) reports.Add("UsersInactive");
            if (chkOrphanUsers.Checked) reports.Add("OrphanUsers");
            if (chkOrphanAdmins.Checked) reports.Add("OrphanAdmins");
            if (chkDisabledUsers.Checked) reports.Add("DisabledUsers");
            if (chkLockedUsers.Checked) reports.Add("LockedUsers");
            if (chkPwdNotRequired.Checked) reports.Add("PwdNotRequired");
            if (chkReversibleEncryption.Checked) reports.Add("ReversibleEncryption");
            if (chkSidHistory.Checked) reports.Add("SidHistory");
            if (chkNoPreAuth.Checked) reports.Add("NoPreAuth");
            if (chkComputersInactive.Checked) reports.Add("ComputersInactive");
            if (chkDisabledComputers.Checked) reports.Add("DisabledComputers");
            if (chkStaleComputers.Checked) reports.Add("StaleComputers");
            if (chkServers.Checked) reports.Add("Servers");
            if (chkWorkstations.Checked) reports.Add("Workstations");
            if (chkNoLaps.Checked) reports.Add("NoLaps");
            if (chkClusters.Checked) reports.Add("Clusters");
            return reports;
        }

        private void ApplySettingsFromGui()
        {
            if (!string.IsNullOrEmpty(txtServer.Text))
                _settings.Server = txtServer.Text;

            if (nudPort.Value > 0)
                _settings.Port = (int)nudPort.Value;

            if (!string.IsNullOrEmpty(txtUser.Text))
            {
                _settings.User = txtUser.Text;
                if (!string.IsNullOrEmpty(txtPassword.Text))
                {
                    _settings.Password = new System.Security.SecureString();
                    foreach (var c in txtPassword.Text.ToCharArray())
                        _settings.Password.AppendChar(c);
                }
                if (!string.IsNullOrEmpty(txtDomain.Text))
                    _settings.Userdomain = txtDomain.Text;
            }

            var identityAuditReports = GetSelectedIdentityAuditReports();
            if (identityAuditReports.Count > 0)
            {
                _settings.IdentityAuditReports = identityAuditReports;
                _settings.IdentityAuditOutputDir = txtOutputDir.Text;
                _settings.IdentityAuditDaysThreshold = (int)nudInactiveDays.Value;
            }

            if (chkHealthcheck.Checked) RequestTask("--healthcheck");
            if (chkEntraID.Checked) RequestTask("--entraid");
            if (chkConso.Checked) RequestTask("--hc-conso");
            if (chkCarto.Checked) RequestTask("--carto");
            if (chkScanner.Checked)
            {
                RequestTask("--scanner");
                if (cboScanner.SelectedItem != null)
                {
                    var scanners = PingCastleFactory.GetAllScanners();
                    string name = cboScanner.SelectedItem.ToString();
                    if (scanners.ContainsKey(name))
                        _settings.Scanner = scanners[name];
                }
            }
            if (chkExport.Checked)
            {
                RequestTask("--export");
                if (cboExport.SelectedItem != null)
                {
                    var exports = PingCastleFactory.GetAllExport();
                    string name = cboExport.SelectedItem.ToString();
                    if (exports.ContainsKey(name))
                        _settings.Export = exports[name];
                }
            }
            if (chkGenerateKey.Checked) RequestTask("--generate-key");
            if (chkExportRules.Checked) RequestTask("--export-rules");
            if (chkRegenReport.Checked)
            {
                RequestTask("--regen-report");
            }
            if (chkReloadReport.Checked) RequestTask("--reload-report");
            if (chkDemoReport.Checked) RequestTask("--demo-reports");
            if (chkFakeReport.Checked) RequestTask("--generate-fake-reports");
            if (chkUploadReports.Checked) RequestTask("--upload-all-reports");
            if (chkRules.Checked) RequestTask("--rules");

            if (chkPrivileged.Checked) _settings.IsPrivilegedMode = true;
            if (chkDateFile.Checked) PingCastle.Healthcheck.HealthcheckData.UseDateInFileName();
            if (chkEncrypt.Checked) _settings.EncryptReport = true;
            if (chkJson.Checked) _settings.JsonExport = true;
            if (chkNoEnumLimit.Checked) ReportHealthCheckSingle.MaxNumberUsersInHtmlReport = int.MaxValue;
            if (chkReachable.Checked) _settings.AnalyzeReachableDomains = true;
            if (chkSkipNullSession.Checked) Healthcheck.HealthcheckAnalyzer.SkipNullSession = true;
            if (chkSkipDcRpc.Checked) Healthcheck.HealthcheckAnalyzer.SkipRPC = true;
            if (chkNoCspHeader.Checked) ReportBase.NoCspHeader = true;

            ReportGenerator.MaxDepth = (int)nudMaxDepth.Value;
            ReportGenerator.MaxNodes = (int)nudMaxNodes.Value;

            if (!string.IsNullOrEmpty(txtSendXmlTo.Text)) _settings.sendXmlTo = txtSendXmlTo.Text;
            if (!string.IsNullOrEmpty(txtSendHtmlTo.Text)) _settings.sendHtmlTo = txtSendHtmlTo.Text;
            if (!string.IsNullOrEmpty(txtSendAllTo.Text)) _settings.sendAllTo = txtSendAllTo.Text;
            if (!string.IsNullOrEmpty(txtSmtpLogin.Text)) _settings.smtpLogin = txtSmtpLogin.Text;
            if (!string.IsNullOrEmpty(txtSmtpPassword.Text)) _settings.smtpPassword = txtSmtpPassword.Text;
            if (chkSmtpTls.Checked) _settings.smtpTls = true;
            if (!string.IsNullOrEmpty(txtNotifyMail.Text)) _settings.mailNotification = txtNotifyMail.Text;
            if (!string.IsNullOrEmpty(txtWebDirectory.Text)) _settings.sharepointdirectory = txtWebDirectory.Text;
            if (!string.IsNullOrEmpty(txtWebUser.Text)) _settings.sharepointuser = txtWebUser.Text;
            if (!string.IsNullOrEmpty(txtWebPassword.Text)) _settings.sharepointpassword = txtWebPassword.Text;
            if (chkLog.Checked) Logging.EnableLogFile();

            if (cboProtocol.SelectedItem != null)
            {
                try { ADWebService.ConnectionType = (ADConnectionType)Enum.Parse(typeof(ADConnectionType), cboProtocol.SelectedItem.ToString()); }
                catch { }
            }

            if (radScModeSingle.Checked) ScannerBase.ScanningMode = 2;
            else if (radScModeWorkstation.Checked) ScannerBase.ScanningMode = 3;
            else if (radScModeServer.Checked) ScannerBase.ScanningMode = 4;
            else if (radScModeDc.Checked) ScannerBase.ScanningMode = 5;
            else ScannerBase.ScanningMode = 1;

            if (!string.IsNullOrEmpty(txtForeignDomain.Text)) ForeignUsersScanner.EnumInboundSid = txtForeignDomain.Text;
            if (!string.IsNullOrEmpty(txtServices.Text)) _settings.AntivirusCustomServiceNames = new List<string>(txtServices.Text.Split(','));
            if (nudPageSize.Value > 0) LDAPConnection.PageSize = (int)nudPageSize.Value;
            if (nudQuota.Value > 0) ADConnection.RecordPerSeconds = (int)nudQuota.Value;
            if (nudNsLimit.Value > 0) NullSessionScanner.NullSessionEnumerationLimit = (int)nudNsLimit.Value;
        }

        private readonly List<string> _requestedTasks = new List<string>();

        private void RequestTask(string task)
        {
            _requestedTasks.Add(task);
        }

        private async void BtnRun_Click(object sender, EventArgs e)
        {
            btnRun.Enabled = false;
            lblStatus.Text = "Running...";

            try
            {
                ApplySettingsFromGui();

                await Task.Run(() =>
                {
                    foreach (var task in _requestedTasks)
                    {
                        Trace.WriteLine("GUI executing task: " + task);
                    }
                });

                lblStatus.Text = "Completed";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error: " + ex.Message;
                MessageBox.Show("Error: " + ex.Message, "PingCastle", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRun.Enabled = true;
            }
        }

        private void BtnBrowseOutput_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select output directory for Identity Audit reports";
                if (dialog.ShowDialog() == DialogResult.OK)
                    txtOutputDir.Text = dialog.SelectedPath;
            }
        }
    }
}
