using System.Drawing;
using System.Windows.Forms;

namespace PingCastle.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new TabControl();
            this.tabConnection = new TabPage();
            this.tabAuthentication = new TabPage();
            this.tabTask = new TabPage();
            this.tabHealthcheck = new TabPage();
            this.tabOutput = new TabPage();
            this.tabAdvanced = new TabPage();
            this.tabIdentityAudit = new TabPage();

            this.lblServer = new Label();
            this.txtServer = new TextBox();
            this.lblPort = new Label();
            this.nudPort = new NumericUpDown();

            this.lblUser = new Label();
            this.txtUser = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.lblDomain = new Label();
            this.txtDomain = new TextBox();

            this.grpTaskSelection = new GroupBox();
            this.chkHealthcheck = new CheckBox();
            this.chkEntraID = new CheckBox();
            this.chkConso = new CheckBox();
            this.chkCarto = new CheckBox();
            this.chkScanner = new CheckBox();
            this.chkExport = new CheckBox();
            this.chkGenerateKey = new CheckBox();
            this.chkExportRules = new CheckBox();
            this.chkRegenReport = new CheckBox();
            this.chkReloadReport = new CheckBox();
            this.chkDemoReport = new CheckBox();
            this.chkFakeReport = new CheckBox();
            this.chkUploadReports = new CheckBox();
            this.chkRules = new CheckBox();
            this.grpScanner = new GroupBox();
            this.lblScannerName = new Label();
            this.cboScanner = new ComboBox();
            this.grpExport = new GroupBox();
            this.lblExportName = new Label();
            this.cboExport = new ComboBox();

            this.chkPrivileged = new CheckBox();
            this.chkDateFile = new CheckBox();
            this.chkEncrypt = new CheckBox();
            this.chkJson = new CheckBox();
            this.chkNoEnumLimit = new CheckBox();
            this.chkReachable = new CheckBox();
            this.chkSkipNullSession = new CheckBox();
            this.chkSkipDcRpc = new CheckBox();
            this.chkNoCspHeader = new CheckBox();
            this.lblMaxDepth = new Label();
            this.nudMaxDepth = new NumericUpDown();
            this.lblMaxNodes = new Label();
            this.nudMaxNodes = new NumericUpDown();

            this.lblSendXmlTo = new Label();
            this.txtSendXmlTo = new TextBox();
            this.lblSendHtmlTo = new Label();
            this.txtSendHtmlTo = new TextBox();
            this.lblSendAllTo = new Label();
            this.txtSendAllTo = new TextBox();
            this.lblSmtpLogin = new Label();
            this.txtSmtpLogin = new TextBox();
            this.lblSmtpPassword = new Label();
            this.txtSmtpPassword = new TextBox();
            this.chkSmtpTls = new CheckBox();
            this.lblNotifyMail = new Label();
            this.txtNotifyMail = new TextBox();
            this.lblWebDirectory = new Label();
            this.txtWebDirectory = new TextBox();
            this.lblWebUser = new Label();
            this.txtWebUser = new TextBox();
            this.lblWebPassword = new Label();
            this.txtWebPassword = new TextBox();
            this.chkLog = new CheckBox();
            this.chkLogConsole = new CheckBox();

            this.lblProtocol = new Label();
            this.cboProtocol = new ComboBox();
            this.grpScMode = new GroupBox();
            this.radScModeAll = new RadioButton();
            this.radScModeSingle = new RadioButton();
            this.radScModeWorkstation = new RadioButton();
            this.radScModeServer = new RadioButton();
            this.radScModeDc = new RadioButton();
            this.lblForeignDomain = new Label();
            this.txtForeignDomain = new TextBox();
            this.lblServices = new Label();
            this.txtServices = new TextBox();
            this.lblPageSize = new Label();
            this.nudPageSize = new NumericUpDown();
            this.lblQuota = new Label();
            this.nudQuota = new NumericUpDown();
            this.lblNsLimit = new Label();
            this.nudNsLimit = new NumericUpDown();

            this.grpUserReports = new GroupBox();
            this.chkPwdNeverExpires = new CheckBox();
            this.chkServiceAccounts = new CheckBox();
            this.chkAdminPwdNeverExpires = new CheckBox();
            this.chkAdminInactive = new CheckBox();
            this.chkUsersInactive = new CheckBox();
            this.chkOrphanUsers = new CheckBox();
            this.chkOrphanAdmins = new CheckBox();
            this.chkDisabledUsers = new CheckBox();
            this.chkLockedUsers = new CheckBox();
            this.chkPwdNotRequired = new CheckBox();
            this.chkReversibleEncryption = new CheckBox();
            this.chkSidHistory = new CheckBox();
            this.chkNoPreAuth = new CheckBox();
            this.grpComputerReports = new GroupBox();
            this.chkComputersInactive = new CheckBox();
            this.chkDisabledComputers = new CheckBox();
            this.chkStaleComputers = new CheckBox();
            this.chkServers = new CheckBox();
            this.chkWorkstations = new CheckBox();
            this.chkNoLaps = new CheckBox();
            this.chkClusters = new CheckBox();
            this.grpQuickSelect = new GroupBox();
            this.btnSelectAllUsers = new Button();
            this.btnSelectAllComputers = new Button();
            this.btnDeselectAll = new Button();
            this.grpOutputOptions = new GroupBox();
            this.lblOutputDir = new Label();
            this.txtOutputDir = new TextBox();
            this.btnBrowseOutput = new Button();
            this.lblInactiveDays = new Label();
            this.nudInactiveDays = new NumericUpDown();

            this.statusStrip = new StatusStrip();
            this.lblStatus = new ToolStripStatusLabel();
            this.pnlBottom = new Panel();
            this.btnRun = new Button();
            this.btnCancel = new Button();
            this.lblSettingsSummary = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxDepth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxNodes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPageSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuota)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNsLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInactiveDays)).BeginInit();
            this.grpTaskSelection.SuspendLayout();
            this.grpScanner.SuspendLayout();
            this.grpExport.SuspendLayout();
            this.grpScMode.SuspendLayout();
            this.grpUserReports.SuspendLayout();
            this.grpComputerReports.SuspendLayout();
            this.grpQuickSelect.SuspendLayout();
            this.grpOutputOptions.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();

            // tabControl
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.TabPages.AddRange(new TabPage[] {
                this.tabConnection, this.tabAuthentication, this.tabTask,
                this.tabHealthcheck, this.tabOutput, this.tabAdvanced, this.tabIdentityAudit });

            // === TAB: Connection ===
            this.tabConnection.Text = "Connection";
            this.tabConnection.Padding = new Padding(10);
            this.lblServer.Text = "Server:";
            this.lblServer.Location = new Point(15, 20);
            this.lblServer.AutoSize = true;
            this.txtServer.Location = new Point(120, 17);
            this.txtServer.Width = 350;
            this.txtServer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblPort.Text = "Port:";
            this.lblPort.Location = new Point(15, 55);
            this.lblPort.AutoSize = true;
            this.nudPort.Location = new Point(120, 52);
            this.nudPort.Width = 100;
            this.nudPort.Minimum = 0;
            this.nudPort.Maximum = 65535;
            this.nudPort.Value = 0;
            this.tabConnection.Controls.AddRange(new Control[] { this.lblServer, this.txtServer, this.lblPort, this.nudPort });

            // === TAB: Authentication ===
            this.tabAuthentication.Text = "Authentication";
            this.tabAuthentication.Padding = new Padding(10);
            this.lblUser.Text = "User:";
            this.lblUser.Location = new Point(15, 20);
            this.lblUser.AutoSize = true;
            this.txtUser.Location = new Point(120, 17);
            this.txtUser.Width = 350;
            this.txtUser.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblPassword.Text = "Password:";
            this.lblPassword.Location = new Point(15, 55);
            this.lblPassword.AutoSize = true;
            this.txtPassword.Location = new Point(120, 52);
            this.txtPassword.Width = 350;
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.lblDomain.Text = "Domain:";
            this.lblDomain.Location = new Point(15, 90);
            this.lblDomain.AutoSize = true;
            this.txtDomain.Location = new Point(120, 87);
            this.txtDomain.Width = 350;
            this.txtDomain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.tabAuthentication.Controls.AddRange(new Control[] { this.lblUser, this.txtUser, this.lblPassword, this.txtPassword, this.lblDomain, this.txtDomain });

            // === TAB: Task ===
            this.tabTask.Text = "Task";
            this.tabTask.Padding = new Padding(10);
            this.grpTaskSelection.Text = "Task Selection";
            this.grpTaskSelection.Location = new Point(10, 10);
            this.grpTaskSelection.Width = 400;
            this.grpTaskSelection.Height = 370;
            this.grpTaskSelection.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            int y = 22;
            int dy = 24;
            this.chkHealthcheck.Text = "--healthcheck: Score domain risk";
            this.chkHealthcheck.Location = new Point(10, y); this.chkHealthcheck.AutoSize = true;
            y += dy;
            this.chkEntraID.Text = "--entraid: Score Entra ID risk";
            this.chkEntraID.Location = new Point(10, y); this.chkEntraID.AutoSize = true;
            y += dy;
            this.chkConso.Text = "--hc-conso: Consolidate reports";
            this.chkConso.Location = new Point(10, y); this.chkConso.AutoSize = true;
            y += dy;
            this.chkCarto.Text = "--carto: Map interconnected domains";
            this.chkCarto.Location = new Point(10, y); this.chkCarto.AutoSize = true;
            y += dy;
            this.chkScanner.Text = "--scanner: Scan workstations";
            this.chkScanner.Location = new Point(10, y); this.chkScanner.AutoSize = true;
            y += dy;
            this.chkExport.Text = "--export: Export users/computers";
            this.chkExport.Location = new Point(10, y); this.chkExport.AutoSize = true;
            y += dy;
            this.chkGenerateKey.Text = "--generate-key: Generate RSA key";
            this.chkGenerateKey.Location = new Point(10, y); this.chkGenerateKey.AutoSize = true;
            y += dy;
            this.chkExportRules.Text = "--export-rules: Export rules XML";
            this.chkExportRules.Location = new Point(10, y); this.chkExportRules.AutoSize = true;
            y += dy;
            this.chkRegenReport.Text = "--regen-report: Regenerate HTML";
            this.chkRegenReport.Location = new Point(10, y); this.chkRegenReport.AutoSize = true;
            y += dy;
            this.chkReloadReport.Text = "--reload-report: Reload XML report";
            this.chkReloadReport.Location = new Point(10, y); this.chkReloadReport.AutoSize = true;
            y += dy;
            this.chkDemoReport.Text = "--demo-reports: Generate demo reports";
            this.chkDemoReport.Location = new Point(10, y); this.chkDemoReport.AutoSize = true;
            y += dy;
            this.chkFakeReport.Text = "--generate-fake-reports: Fake reports";
            this.chkFakeReport.Location = new Point(10, y); this.chkFakeReport.AutoSize = true;
            y += dy;
            this.chkUploadReports.Text = "--upload-all-reports: Upload reports";
            this.chkUploadReports.Location = new Point(10, y); this.chkUploadReports.AutoSize = true;
            y += dy;
            this.chkRules.Text = "--rules: Generate rules HTML";
            this.chkRules.Location = new Point(10, y); this.chkRules.AutoSize = true;
            this.grpTaskSelection.Controls.AddRange(new Control[] {
                this.chkHealthcheck, this.chkEntraID, this.chkConso, this.chkCarto,
                this.chkScanner, this.chkExport, this.chkGenerateKey, this.chkExportRules,
                this.chkRegenReport, this.chkReloadReport, this.chkDemoReport, this.chkFakeReport,
                this.chkUploadReports, this.chkRules });

            this.grpScanner.Text = "Scanner";
            this.grpScanner.Location = new Point(420, 10);
            this.grpScanner.Width = 300;
            this.grpScanner.Height = 80;
            this.grpScanner.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblScannerName.Text = "Scanner Name:";
            this.lblScannerName.Location = new Point(10, 22);
            this.lblScannerName.AutoSize = true;
            this.cboScanner.Location = new Point(100, 19);
            this.cboScanner.Width = 180;
            this.cboScanner.DropDownStyle = ComboBoxStyle.DropDownList;
            this.grpScanner.Controls.AddRange(new Control[] { this.lblScannerName, this.cboScanner });

            this.grpExport.Text = "Export";
            this.grpExport.Location = new Point(420, 100);
            this.grpExport.Width = 300;
            this.grpExport.Height = 80;
            this.grpExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblExportName.Text = "Export Name:";
            this.lblExportName.Location = new Point(10, 22);
            this.lblExportName.AutoSize = true;
            this.cboExport.Location = new Point(100, 19);
            this.cboExport.Width = 180;
            this.cboExport.DropDownStyle = ComboBoxStyle.DropDownList;
            this.grpExport.Controls.AddRange(new Control[] { this.lblExportName, this.cboExport });

            this.tabTask.Controls.AddRange(new Control[] { this.grpTaskSelection, this.grpScanner, this.grpExport });

            // === TAB: Healthcheck Options ===
            this.tabHealthcheck.Text = "Healthcheck Options";
            this.tabHealthcheck.Padding = new Padding(10);
            y = 10;
            this.chkPrivileged.Text = "--privileged: Include privileged checks";
            this.chkPrivileged.Location = new Point(10, y); this.chkPrivileged.AutoSize = true;
            y += dy;
            this.chkDateFile.Text = "--datefile: Insert date in filename";
            this.chkDateFile.Location = new Point(10, y); this.chkDateFile.AutoSize = true;
            y += dy;
            this.chkEncrypt.Text = "--encrypt: Encrypt XML report";
            this.chkEncrypt.Location = new Point(10, y); this.chkEncrypt.AutoSize = true;
            y += dy;
            this.chkJson.Text = "--json: Generate JSON report";
            this.chkJson.Location = new Point(10, y); this.chkJson.AutoSize = true;
            y += dy;
            this.chkNoEnumLimit.Text = "--no-enum-limit: Remove 100 items limit";
            this.chkNoEnumLimit.Location = new Point(10, y); this.chkNoEnumLimit.AutoSize = true;
            y += dy;
            this.chkReachable.Text = "--reachable: Add reachable domains";
            this.chkReachable.Location = new Point(10, y); this.chkReachable.AutoSize = true;
            y += dy;
            this.chkSkipNullSession.Text = "--skip-null-session: Skip null session test";
            this.chkSkipNullSession.Location = new Point(10, y); this.chkSkipNullSession.AutoSize = true;
            y += dy;
            this.chkSkipDcRpc.Text = "--skip-dc-rpc: Skip DC RPC test";
            this.chkSkipDcRpc.Location = new Point(10, y); this.chkSkipDcRpc.AutoSize = true;
            y += dy;
            this.chkNoCspHeader.Text = "--no-csp-header: Disable CSP header";
            this.chkNoCspHeader.Location = new Point(10, y); this.chkNoCspHeader.AutoSize = true;
            y += dy + 10;
            this.lblMaxDepth.Text = "Max Depth:";
            this.lblMaxDepth.Location = new Point(10, y);
            this.lblMaxDepth.AutoSize = true;
            this.nudMaxDepth.Location = new Point(120, y - 3);
            this.nudMaxDepth.Width = 80;
            this.nudMaxDepth.Minimum = 1;
            this.nudMaxDepth.Maximum = 100;
            this.nudMaxDepth.Value = 30;
            y += dy;
            this.lblMaxNodes.Text = "Max Nodes:";
            this.lblMaxNodes.Location = new Point(10, y);
            this.lblMaxNodes.AutoSize = true;
            this.nudMaxNodes.Location = new Point(120, y - 3);
            this.nudMaxNodes.Width = 80;
            this.nudMaxNodes.Minimum = 1;
            this.nudMaxNodes.Maximum = 100000;
            this.nudMaxNodes.Value = 1000;
            this.tabHealthcheck.Controls.AddRange(new Control[] {
                this.chkPrivileged, this.chkDateFile, this.chkEncrypt, this.chkJson,
                this.chkNoEnumLimit, this.chkReachable, this.chkSkipNullSession, this.chkSkipDcRpc,
                this.chkNoCspHeader, this.lblMaxDepth, this.nudMaxDepth, this.lblMaxNodes, this.nudMaxNodes });

            // === TAB: Output ===
            this.tabOutput.Text = "Output";
            this.tabOutput.Padding = new Padding(10);
            y = 10;
            this.lblSendXmlTo.Text = "Send XML To:";
            this.lblSendXmlTo.Location = new Point(10, y + 3); this.lblSendXmlTo.AutoSize = true;
            this.txtSendXmlTo.Location = new Point(130, y); this.txtSendXmlTo.Width = 350;
            this.txtSendXmlTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblSendHtmlTo.Text = "Send HTML To:";
            this.lblSendHtmlTo.Location = new Point(10, y + 3); this.lblSendHtmlTo.AutoSize = true;
            this.txtSendHtmlTo.Location = new Point(130, y); this.txtSendHtmlTo.Width = 350;
            this.txtSendHtmlTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblSendAllTo.Text = "Send All To:";
            this.lblSendAllTo.Location = new Point(10, y + 3); this.lblSendAllTo.AutoSize = true;
            this.txtSendAllTo.Location = new Point(130, y); this.txtSendAllTo.Width = 350;
            this.txtSendAllTo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblSmtpLogin.Text = "SMTP Login:";
            this.lblSmtpLogin.Location = new Point(10, y + 3); this.lblSmtpLogin.AutoSize = true;
            this.txtSmtpLogin.Location = new Point(130, y); this.txtSmtpLogin.Width = 350;
            this.txtSmtpLogin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblSmtpPassword.Text = "SMTP Password:";
            this.lblSmtpPassword.Location = new Point(10, y + 3); this.lblSmtpPassword.AutoSize = true;
            this.txtSmtpPassword.Location = new Point(130, y); this.txtSmtpPassword.Width = 350;
            this.txtSmtpPassword.PasswordChar = '*';
            this.txtSmtpPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.chkSmtpTls.Text = "--smtptls: Enable TLS/SSL";
            this.chkSmtpTls.Location = new Point(130, y); this.chkSmtpTls.AutoSize = true;
            y += dy;
            this.lblNotifyMail.Text = "Notify Mail:";
            this.lblNotifyMail.Location = new Point(10, y + 3); this.lblNotifyMail.AutoSize = true;
            this.txtNotifyMail.Location = new Point(130, y); this.txtNotifyMail.Width = 350;
            this.txtNotifyMail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblWebDirectory.Text = "Web Directory:";
            this.lblWebDirectory.Location = new Point(10, y + 3); this.lblWebDirectory.AutoSize = true;
            this.txtWebDirectory.Location = new Point(130, y); this.txtWebDirectory.Width = 350;
            this.txtWebDirectory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblWebUser.Text = "Web User:";
            this.lblWebUser.Location = new Point(10, y + 3); this.lblWebUser.AutoSize = true;
            this.txtWebUser.Location = new Point(130, y); this.txtWebUser.Width = 350;
            this.txtWebUser.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy;
            this.lblWebPassword.Text = "Web Password:";
            this.lblWebPassword.Location = new Point(10, y + 3); this.lblWebPassword.AutoSize = true;
            this.txtWebPassword.Location = new Point(130, y); this.txtWebPassword.Width = 350;
            this.txtWebPassword.PasswordChar = '*';
            this.txtWebPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            y += dy + 5;
            this.chkLog.Text = "--log: Enable logging";
            this.chkLog.Location = new Point(10, y); this.chkLog.AutoSize = true;
            y += dy;
            this.chkLogConsole.Text = "--log-console: Add log to console";
            this.chkLogConsole.Location = new Point(10, y); this.chkLogConsole.AutoSize = true;
            this.tabOutput.Controls.AddRange(new Control[] {
                this.lblSendXmlTo, this.txtSendXmlTo, this.lblSendHtmlTo, this.txtSendHtmlTo,
                this.lblSendAllTo, this.txtSendAllTo, this.lblSmtpLogin, this.txtSmtpLogin,
                this.lblSmtpPassword, this.txtSmtpPassword, this.chkSmtpTls, this.lblNotifyMail,
                this.txtNotifyMail, this.lblWebDirectory, this.txtWebDirectory, this.lblWebUser,
                this.txtWebUser, this.lblWebPassword, this.txtWebPassword, this.chkLog, this.chkLogConsole });

            // === TAB: Advanced ===
            this.tabAdvanced.Text = "Advanced";
            this.tabAdvanced.Padding = new Padding(10);
            this.lblProtocol.Text = "Protocol:";
            this.lblProtocol.Location = new Point(10, 15);
            this.lblProtocol.AutoSize = true;
            this.cboProtocol.Location = new Point(100, 12);
            this.cboProtocol.Width = 200;
            this.cboProtocol.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboProtocol.Items.AddRange(new object[] { "ADWSThenLDAP", "ADWSOnly", "LDAPOnly", "LDAPThenADWS" });
            this.cboProtocol.SelectedIndex = 0;

            this.grpScMode.Text = "Scanner Mode";
            this.grpScMode.Location = new Point(10, 50);
            this.grpScMode.Width = 250;
            this.grpScMode.Height = 150;
            this.radScModeAll.Text = "--scmode-all: All computers";
            this.radScModeAll.Location = new Point(10, 20); this.radScModeAll.AutoSize = true; this.radScModeAll.Checked = true;
            this.radScModeSingle.Text = "--scmode-single: Single computer";
            this.radScModeSingle.Location = new Point(10, 42); this.radScModeSingle.AutoSize = true;
            this.radScModeWorkstation.Text = "--scmode-workstation: Workstations";
            this.radScModeWorkstation.Location = new Point(10, 64); this.radScModeWorkstation.AutoSize = true;
            this.radScModeServer.Text = "--scmode-server: Servers";
            this.radScModeServer.Location = new Point(10, 86); this.radScModeServer.AutoSize = true;
            this.radScModeDc.Text = "--scmode-dc: Domain controllers";
            this.radScModeDc.Location = new Point(10, 108); this.radScModeDc.AutoSize = true;
            this.grpScMode.Controls.AddRange(new Control[] { this.radScModeAll, this.radScModeSingle, this.radScModeWorkstation, this.radScModeServer, this.radScModeDc });

            y = 50;
            this.lblForeignDomain.Text = "Foreign Domain:";
            this.lblForeignDomain.Location = new Point(280, y + 3); this.lblForeignDomain.AutoSize = true;
            this.txtForeignDomain.Location = new Point(400, y); this.txtForeignDomain.Width = 250;
            y += dy;
            this.lblServices.Text = "Services:";
            this.lblServices.Location = new Point(280, y + 3); this.lblServices.AutoSize = true;
            this.txtServices.Location = new Point(400, y); this.txtServices.Width = 250;
            y += dy;
            this.lblPageSize.Text = "Page Size:";
            this.lblPageSize.Location = new Point(280, y + 3); this.lblPageSize.AutoSize = true;
            this.nudPageSize.Location = new Point(400, y); this.nudPageSize.Width = 100;
            this.nudPageSize.Minimum = 1; this.nudPageSize.Maximum = 10000; this.nudPageSize.Value = 500;
            y += dy;
            this.lblQuota.Text = "Quota:";
            this.lblQuota.Location = new Point(280, y + 3); this.lblQuota.AutoSize = true;
            this.nudQuota.Location = new Point(400, y); this.nudQuota.Width = 100;
            this.nudQuota.Minimum = 0; this.nudQuota.Maximum = 100000; this.nudQuota.Value = 0;
            y += dy;
            this.lblNsLimit.Text = "NS Limit:";
            this.lblNsLimit.Location = new Point(280, y + 3); this.lblNsLimit.AutoSize = true;
            this.nudNsLimit.Location = new Point(400, y); this.nudNsLimit.Width = 100;
            this.nudNsLimit.Minimum = 0; this.nudNsLimit.Maximum = 100000; this.nudNsLimit.Value = 0;

            this.tabAdvanced.Controls.AddRange(new Control[] {
                this.lblProtocol, this.cboProtocol, this.grpScMode,
                this.lblForeignDomain, this.txtForeignDomain, this.lblServices, this.txtServices,
                this.lblPageSize, this.nudPageSize, this.lblQuota, this.nudQuota,
                this.lblNsLimit, this.nudNsLimit });

            // === TAB: Identity Audit ===
            this.tabIdentityAudit.Text = "Identity Audit";
            this.tabIdentityAudit.Padding = new Padding(10);

            this.grpUserReports.Text = "User Reports (13)";
            this.grpUserReports.Location = new Point(10, 5);
            this.grpUserReports.Width = 370;
            this.grpUserReports.Height = 340;
            this.grpUserReports.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            y = 20;
            this.chkPwdNeverExpires.Text = "Password Never Expires [Critical]";
            this.chkPwdNeverExpires.Location = new Point(10, y); this.chkPwdNeverExpires.AutoSize = true;
            y += 22;
            this.chkServiceAccounts.Text = "Service Accounts Interactive Logon [Critical]";
            this.chkServiceAccounts.Location = new Point(10, y); this.chkServiceAccounts.AutoSize = true;
            y += 22;
            this.chkAdminPwdNeverExpires.Text = "Admin Password Never Expires [Critical]";
            this.chkAdminPwdNeverExpires.Location = new Point(10, y); this.chkAdminPwdNeverExpires.AutoSize = true;
            y += 22;
            this.chkAdminInactive.Text = "Admin Inactive >30d [High]";
            this.chkAdminInactive.Location = new Point(10, y); this.chkAdminInactive.AutoSize = true;
            y += 22;
            this.chkUsersInactive.Text = "Users Inactive >30d [Medium]";
            this.chkUsersInactive.Location = new Point(10, y); this.chkUsersInactive.AutoSize = true;
            y += 22;
            this.chkOrphanUsers.Text = "Orphan Users (disabled in groups) [High]";
            this.chkOrphanUsers.Location = new Point(10, y); this.chkOrphanUsers.AutoSize = true;
            y += 22;
            this.chkOrphanAdmins.Text = "Orphan Admins (disabled in admin groups) [Critical]";
            this.chkOrphanAdmins.Location = new Point(10, y); this.chkOrphanAdmins.AutoSize = true;
            y += 22;
            this.chkDisabledUsers.Text = "Disabled Users [Info]";
            this.chkDisabledUsers.Location = new Point(10, y); this.chkDisabledUsers.AutoSize = true;
            y += 22;
            this.chkLockedUsers.Text = "Locked Users [Medium]";
            this.chkLockedUsers.Location = new Point(10, y); this.chkLockedUsers.AutoSize = true;
            y += 22;
            this.chkPwdNotRequired.Text = "Password Not Required [High]";
            this.chkPwdNotRequired.Location = new Point(10, y); this.chkPwdNotRequired.AutoSize = true;
            y += 22;
            this.chkReversibleEncryption.Text = "Reversible Encryption [High]";
            this.chkReversibleEncryption.Location = new Point(10, y); this.chkReversibleEncryption.AutoSize = true;
            y += 22;
            this.chkSidHistory.Text = "SID History [High]";
            this.chkSidHistory.Location = new Point(10, y); this.chkSidHistory.AutoSize = true;
            y += 22;
            this.chkNoPreAuth.Text = "No Kerberos Pre-Auth [Medium]";
            this.chkNoPreAuth.Location = new Point(10, y); this.chkNoPreAuth.AutoSize = true;
            this.grpUserReports.Controls.AddRange(new Control[] {
                this.chkPwdNeverExpires, this.chkServiceAccounts, this.chkAdminPwdNeverExpires,
                this.chkAdminInactive, this.chkUsersInactive, this.chkOrphanUsers, this.chkOrphanAdmins,
                this.chkDisabledUsers, this.chkLockedUsers, this.chkPwdNotRequired,
                this.chkReversibleEncryption, this.chkSidHistory, this.chkNoPreAuth });

            this.grpComputerReports.Text = "Computer Reports (7)";
            this.grpComputerReports.Location = new Point(10, 350);
            this.grpComputerReports.Width = 370;
            this.grpComputerReports.Height = 180;
            this.grpComputerReports.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            y = 20;
            this.chkComputersInactive.Text = "Computers Inactive >30d [Medium]";
            this.chkComputersInactive.Location = new Point(10, y); this.chkComputersInactive.AutoSize = true;
            y += 22;
            this.chkDisabledComputers.Text = "Disabled Computers [Info]";
            this.chkDisabledComputers.Location = new Point(10, y); this.chkDisabledComputers.AutoSize = true;
            y += 22;
            this.chkStaleComputers.Text = "Stale Computers >180d [Medium]";
            this.chkStaleComputers.Location = new Point(10, y); this.chkStaleComputers.AutoSize = true;
            y += 22;
            this.chkServers.Text = "Servers [Info]";
            this.chkServers.Location = new Point(10, y); this.chkServers.AutoSize = true;
            y += 22;
            this.chkWorkstations.Text = "Workstations [Info]";
            this.chkWorkstations.Location = new Point(10, y); this.chkWorkstations.AutoSize = true;
            y += 22;
            this.chkNoLaps.Text = "No LAPS [High]";
            this.chkNoLaps.Location = new Point(10, y); this.chkNoLaps.AutoSize = true;
            y += 22;
            this.chkClusters.Text = "Clusters [Info]";
            this.chkClusters.Location = new Point(10, y); this.chkClusters.AutoSize = true;
            this.grpComputerReports.Controls.AddRange(new Control[] {
                this.chkComputersInactive, this.chkDisabledComputers, this.chkStaleComputers,
                this.chkServers, this.chkWorkstations, this.chkNoLaps, this.chkClusters });

            this.grpQuickSelect.Text = "Quick Select";
            this.grpQuickSelect.Location = new Point(390, 5);
            this.grpQuickSelect.Width = 280;
            this.grpQuickSelect.Height = 110;
            this.btnSelectAllUsers.Text = "Select All Users";
            this.btnSelectAllUsers.Location = new Point(10, 20);
            this.btnSelectAllUsers.Width = 120;
            this.btnSelectAllComputers.Text = "Select All Computers";
            this.btnSelectAllComputers.Location = new Point(140, 20);
            this.btnSelectAllComputers.Width = 130;
            this.btnDeselectAll.Text = "Deselect All";
            this.btnDeselectAll.Location = new Point(10, 55);
            this.btnDeselectAll.Width = 120;
            this.grpQuickSelect.Controls.AddRange(new Control[] { this.btnSelectAllUsers, this.btnSelectAllComputers, this.btnDeselectAll });

            this.grpOutputOptions.Text = "Output Options";
            this.grpOutputOptions.Location = new Point(390, 125);
            this.grpOutputOptions.Width = 280;
            this.grpOutputOptions.Height = 100;
            this.lblOutputDir.Text = "Output Dir:";
            this.lblOutputDir.Location = new Point(10, 22); this.lblOutputDir.AutoSize = true;
            this.txtOutputDir.Location = new Point(80, 19); this.txtOutputDir.Width = 130;
            this.btnBrowseOutput.Text = "...";
            this.btnBrowseOutput.Location = new Point(220, 18); this.btnBrowseOutput.Width = 40;
            this.lblInactiveDays.Text = "Inactive Days:";
            this.lblInactiveDays.Location = new Point(10, 55); this.lblInactiveDays.AutoSize = true;
            this.nudInactiveDays.Location = new Point(100, 52); this.nudInactiveDays.Width = 80;
            this.nudInactiveDays.Minimum = 1; this.nudInactiveDays.Maximum = 3650; this.nudInactiveDays.Value = 30;
            this.grpOutputOptions.Controls.AddRange(new Control[] {
                this.lblOutputDir, this.txtOutputDir, this.btnBrowseOutput,
                this.lblInactiveDays, this.nudInactiveDays });

            this.tabIdentityAudit.Controls.AddRange(new Control[] {
                this.grpUserReports, this.grpComputerReports, this.grpQuickSelect, this.grpOutputOptions });

            // === Bottom panel ===
            this.pnlBottom.Dock = DockStyle.Bottom;
            this.pnlBottom.Height = 60;
            this.btnRun.Text = "Run";
            this.btnRun.Location = new Point(10, 10);
            this.btnRun.Width = 120;
            this.btnRun.Height = 40;
            this.btnRun.BackColor = Color.Green;
            this.btnRun.ForeColor = Color.White;
            this.btnRun.FlatStyle = FlatStyle.Flat;
            this.btnRun.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new Point(140, 10);
            this.btnCancel.Width = 120;
            this.btnCancel.Height = 40;
            this.lblSettingsSummary.Location = new Point(280, 15);
            this.lblSettingsSummary.AutoSize = true;
            this.lblSettingsSummary.Text = "Configure settings and click Run";
            this.pnlBottom.Controls.AddRange(new Control[] { this.btnRun, this.btnCancel, this.lblSettingsSummary });

            // === StatusStrip ===
            this.statusStrip.Items.AddRange(new ToolStripItem[] { this.lblStatus });
            this.lblStatus.Text = "Ready";

            // === MainForm ===
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1050, 700);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlBottom);
            this.Controls.Add(this.statusStrip);
            this.Text = "PingCastle - AD Security Assessment";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(800, 600);

            ((System.ComponentModel.ISupportInitialize)(this.nudPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxDepth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxNodes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPageSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNsLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudInactiveDays)).EndInit();
            this.grpTaskSelection.ResumeLayout(false);
            this.grpTaskSelection.PerformLayout();
            this.grpScanner.ResumeLayout(false);
            this.grpScanner.PerformLayout();
            this.grpExport.ResumeLayout(false);
            this.grpExport.PerformLayout();
            this.grpScMode.ResumeLayout(false);
            this.grpScMode.PerformLayout();
            this.grpUserReports.ResumeLayout(false);
            this.grpUserReports.PerformLayout();
            this.grpComputerReports.ResumeLayout(false);
            this.grpComputerReports.PerformLayout();
            this.grpQuickSelect.ResumeLayout(false);
            this.grpOutputOptions.ResumeLayout(false);
            this.grpOutputOptions.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private TabControl tabControl;
        private TabPage tabConnection;
        private TabPage tabAuthentication;
        private TabPage tabTask;
        private TabPage tabHealthcheck;
        private TabPage tabOutput;
        private TabPage tabAdvanced;
        private TabPage tabIdentityAudit;

        private Label lblServer;
        private TextBox txtServer;
        private Label lblPort;
        private NumericUpDown nudPort;

        private Label lblUser;
        private TextBox txtUser;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblDomain;
        private TextBox txtDomain;

        private GroupBox grpTaskSelection;
        private CheckBox chkHealthcheck;
        private CheckBox chkEntraID;
        private CheckBox chkConso;
        private CheckBox chkCarto;
        private CheckBox chkScanner;
        private CheckBox chkExport;
        private CheckBox chkGenerateKey;
        private CheckBox chkExportRules;
        private CheckBox chkRegenReport;
        private CheckBox chkReloadReport;
        private CheckBox chkDemoReport;
        private CheckBox chkFakeReport;
        private CheckBox chkUploadReports;
        private CheckBox chkRules;
        private GroupBox grpScanner;
        private Label lblScannerName;
        private ComboBox cboScanner;
        private GroupBox grpExport;
        private Label lblExportName;
        private ComboBox cboExport;

        private CheckBox chkPrivileged;
        private CheckBox chkDateFile;
        private CheckBox chkEncrypt;
        private CheckBox chkJson;
        private CheckBox chkNoEnumLimit;
        private CheckBox chkReachable;
        private CheckBox chkSkipNullSession;
        private CheckBox chkSkipDcRpc;
        private CheckBox chkNoCspHeader;
        private Label lblMaxDepth;
        private NumericUpDown nudMaxDepth;
        private Label lblMaxNodes;
        private NumericUpDown nudMaxNodes;

        private Label lblSendXmlTo;
        private TextBox txtSendXmlTo;
        private Label lblSendHtmlTo;
        private TextBox txtSendHtmlTo;
        private Label lblSendAllTo;
        private TextBox txtSendAllTo;
        private Label lblSmtpLogin;
        private TextBox txtSmtpLogin;
        private Label lblSmtpPassword;
        private TextBox txtSmtpPassword;
        private CheckBox chkSmtpTls;
        private Label lblNotifyMail;
        private TextBox txtNotifyMail;
        private Label lblWebDirectory;
        private TextBox txtWebDirectory;
        private Label lblWebUser;
        private TextBox txtWebUser;
        private Label lblWebPassword;
        private TextBox txtWebPassword;
        private CheckBox chkLog;
        private CheckBox chkLogConsole;

        private Label lblProtocol;
        private ComboBox cboProtocol;
        private GroupBox grpScMode;
        private RadioButton radScModeAll;
        private RadioButton radScModeSingle;
        private RadioButton radScModeWorkstation;
        private RadioButton radScModeServer;
        private RadioButton radScModeDc;
        private Label lblForeignDomain;
        private TextBox txtForeignDomain;
        private Label lblServices;
        private TextBox txtServices;
        private Label lblPageSize;
        private NumericUpDown nudPageSize;
        private Label lblQuota;
        private NumericUpDown nudQuota;
        private Label lblNsLimit;
        private NumericUpDown nudNsLimit;

        private GroupBox grpUserReports;
        private CheckBox chkPwdNeverExpires;
        private CheckBox chkServiceAccounts;
        private CheckBox chkAdminPwdNeverExpires;
        private CheckBox chkAdminInactive;
        private CheckBox chkUsersInactive;
        private CheckBox chkOrphanUsers;
        private CheckBox chkOrphanAdmins;
        private CheckBox chkDisabledUsers;
        private CheckBox chkLockedUsers;
        private CheckBox chkPwdNotRequired;
        private CheckBox chkReversibleEncryption;
        private CheckBox chkSidHistory;
        private CheckBox chkNoPreAuth;
        private GroupBox grpComputerReports;
        private CheckBox chkComputersInactive;
        private CheckBox chkDisabledComputers;
        private CheckBox chkStaleComputers;
        private CheckBox chkServers;
        private CheckBox chkWorkstations;
        private CheckBox chkNoLaps;
        private CheckBox chkClusters;
        private GroupBox grpQuickSelect;
        private Button btnSelectAllUsers;
        private Button btnSelectAllComputers;
        private Button btnDeselectAll;
        private GroupBox grpOutputOptions;
        private Label lblOutputDir;
        private TextBox txtOutputDir;
        private Button btnBrowseOutput;
        private Label lblInactiveDays;
        private NumericUpDown nudInactiveDays;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private Panel pnlBottom;
        private Button btnRun;
        private Button btnCancel;
        private Label lblSettingsSummary;
    }
}
