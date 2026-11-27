namespace FormJavaScriptEventInspector.UI
{
    partial class FormInspectorControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.toolStripMain = new System.Windows.Forms.ToolStrip();
            this.tsbInspect = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsddbExport = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsmiExportHtml = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiExportEventsCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiExportDepsCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAlertsOnly = new System.Windows.Forms.ToolStripButton();
            this.tsbClose = new System.Windows.Forms.ToolStripButton();
            this.tsbLinkedIn = new System.Windows.Forms.ToolStripButton();
            this.tsbSponsor = new System.Windows.Forms.ToolStripButton();
            this.pnlSelection = new System.Windows.Forms.Panel();
            this.lblTable = new System.Windows.Forms.Label();
            this.cbTables = new System.Windows.Forms.ComboBox();
            this.lblForm = new System.Windows.Forms.Label();
            this.cbForms = new System.Windows.Forms.ComboBox();
            this.lblField = new System.Windows.Forms.Label();
            this.cbFields = new System.Windows.Forms.ComboBox();
            this.btnReloadMetadata = new System.Windows.Forms.Button();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.pnlCardEvents = new System.Windows.Forms.Panel();
            this.lblCardEventsVal = new System.Windows.Forms.Label();
            this.lblCardEventsTitle = new System.Windows.Forms.Label();
            this.pnlCardLibraries = new System.Windows.Forms.Panel();
            this.lblCardLibrariesVal = new System.Windows.Forms.Label();
            this.lblCardLibrariesTitle = new System.Windows.Forms.Label();
            this.pnlCardGhost = new System.Windows.Forms.Panel();
            this.lblCardGhostVal = new System.Windows.Forms.Label();
            this.lblCardGhostTitle = new System.Windows.Forms.Label();
            this.pnlCardDeprecated = new System.Windows.Forms.Panel();
            this.lblCardDeprecatedVal = new System.Windows.Forms.Label();
            this.lblCardDeprecatedTitle = new System.Windows.Forms.Label();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabEvents = new System.Windows.Forms.TabPage();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.pnlEventsFilter = new System.Windows.Forms.Panel();
            this.txtSearchEvents = new System.Windows.Forms.TextBox();
            this.lblSearchEvents = new System.Windows.Forms.Label();
            this.tabDependencies = new System.Windows.Forms.TabPage();
            this.dgvDependencies = new System.Windows.Forms.DataGridView();
            this.pnlDepsFilter = new System.Windows.Forms.Panel();
            this.cbDepTypeFilter = new System.Windows.Forms.ComboBox();
            this.lblDepType = new System.Windows.Forms.Label();
            this.txtSearchDeps = new System.Windows.Forms.TextBox();
            this.lblSearchDeps = new System.Windows.Forms.Label();
            this.tabHealth = new System.Windows.Forms.TabPage();
            this.dgvHealthAlerts = new System.Windows.Forms.DataGridView();
            this.tabWebResources = new System.Windows.Forms.TabPage();
            this.splitContainerJs = new System.Windows.Forms.SplitContainer();
            this.lbWebResources = new System.Windows.Forms.ListBox();
            this.pnlWrListHeader = new System.Windows.Forms.Panel();
            this.lblWrList = new System.Windows.Forms.Label();
            this.txtJsCode = new System.Windows.Forms.TextBox();
            this.pnlCodeHeader = new System.Windows.Forms.Panel();
            this.lblCodeTitle = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.toolStripMain.SuspendLayout();
            this.pnlSelection.SuspendLayout();
            this.pnlCards.SuspendLayout();
            this.pnlCardEvents.SuspendLayout();
            this.pnlCardLibraries.SuspendLayout();
            this.pnlCardGhost.SuspendLayout();
            this.pnlCardDeprecated.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.pnlEventsFilter.SuspendLayout();
            this.tabDependencies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependencies)).BeginInit();
            this.pnlDepsFilter.SuspendLayout();
            this.tabHealth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHealthAlerts)).BeginInit();
            this.tabWebResources.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerJs)).BeginInit();
            this.splitContainerJs.Panel1.SuspendLayout();
            this.splitContainerJs.Panel2.SuspendLayout();
            this.splitContainerJs.SuspendLayout();
            this.pnlWrListHeader.SuspendLayout();
            this.pnlCodeHeader.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStripMain
            // 
            this.toolStripMain.BackColor = System.Drawing.Color.White;
            this.toolStripMain.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbInspect,
            this.toolStripSeparator1,
            this.tsddbExport,
            this.toolStripSeparator2,
            this.tsbAlertsOnly,
            this.tsbClose,
            this.tsbLinkedIn,
            this.tsbSponsor});
            this.toolStripMain.Location = new System.Drawing.Point(0, 0);
            this.toolStripMain.Name = "toolStripMain";
            this.toolStripMain.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.toolStripMain.Size = new System.Drawing.Size(1200, 41);
            this.toolStripMain.TabIndex = 0;
            // 
            // tsbInspect
            // 
            this.tsbInspect.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbInspect.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.tsbInspect.Name = "tsbInspect";
            this.tsbInspect.Size = new System.Drawing.Size(240, 28);
            this.tsbInspect.Text = "⚡ Inspect Form & Dependencies";
            this.tsbInspect.Click += new System.EventHandler(this.tsbInspect_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 31);
            // 
            // tsddbExport
            // 
            this.tsddbExport.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiExportHtml,
            this.tsmiExportEventsCsv,
            this.tsmiExportDepsCsv});
            this.tsddbExport.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tsddbExport.Name = "tsddbExport";
            this.tsddbExport.Size = new System.Drawing.Size(165, 28);
            this.tsddbExport.Text = "📥 Export Audit Report";
            // 
            // tsmiExportHtml
            // 
            this.tsmiExportHtml.Name = "tsmiExportHtml";
            this.tsmiExportHtml.Size = new System.Drawing.Size(280, 26);
            this.tsmiExportHtml.Text = "🌐 Executive HTML Audit Report";
            this.tsmiExportHtml.Click += new System.EventHandler(this.tsmiExportHtml_Click);
            // 
            // tsmiExportEventsCsv
            // 
            this.tsmiExportEventsCsv.Name = "tsmiExportEventsCsv";
            this.tsmiExportEventsCsv.Size = new System.Drawing.Size(280, 26);
            this.tsmiExportEventsCsv.Text = "📊 Export Flat Event Matrix (CSV)";
            this.tsmiExportEventsCsv.Click += new System.EventHandler(this.tsmiExportEventsCsv_Click);
            // 
            // tsmiExportDepsCsv
            // 
            this.tsmiExportDepsCsv.Name = "tsmiExportDepsCsv";
            this.tsmiExportDepsCsv.Size = new System.Drawing.Size(280, 26);
            this.tsmiExportDepsCsv.Text = "📁 Export 360° Dependencies (CSV)";
            this.tsmiExportDepsCsv.Click += new System.EventHandler(this.tsmiExportDepsCsv_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 31);
            // 
            // tsbAlertsOnly
            // 
            this.tsbAlertsOnly.CheckOnClick = true;
            this.tsbAlertsOnly.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.tsbAlertsOnly.Name = "tsbAlertsOnly";
            this.tsbAlertsOnly.Size = new System.Drawing.Size(130, 28);
            this.tsbAlertsOnly.Text = "⚠️ Filter Alerts Only";
            this.tsbAlertsOnly.Click += new System.EventHandler(this.tsbAlertsOnly_Click);
            // 
            // tsbClose
            // 
            this.tsbClose.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.tsbClose.Name = "tsbClose";
            this.tsbClose.Size = new System.Drawing.Size(59, 28);
            this.tsbClose.Text = "✕ Close";
            this.tsbClose.Click += new System.EventHandler(this.tsbClose_Click);
            // 
            // tsbLinkedIn
            // 
            this.tsbLinkedIn.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbLinkedIn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbLinkedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(102)))), ((int)(((byte)(194)))));
            this.tsbLinkedIn.Name = "tsbLinkedIn";
            this.tsbLinkedIn.Size = new System.Drawing.Size(100, 28);
            this.tsbLinkedIn.Text = "🔗 LinkedIn";
            this.tsbLinkedIn.ToolTipText = "Connect with Apoorv Gupta on LinkedIn (https://www.linkedin.com/in/apoorv-gupta-298825185/)";
            this.tsbLinkedIn.Click += new System.EventHandler(this.tsbLinkedIn_Click);
            // 
            // tsbSponsor
            // 
            this.tsbSponsor.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.tsbSponsor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.tsbSponsor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(39)))), ((int)(((byte)(119)))));
            this.tsbSponsor.Name = "tsbSponsor";
            this.tsbSponsor.Size = new System.Drawing.Size(155, 28);
            this.tsbSponsor.Text = "❤ Sponsor / Pro";
            this.tsbSponsor.ToolTipText = "Support developer on GitHub Sponsors & unlock Pro capabilities";
            this.tsbSponsor.Click += new System.EventHandler(this.tsbSponsor_Click);
            // 
            // pnlSelection
            // 
            this.pnlSelection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSelection.Controls.Add(this.btnReloadMetadata);
            this.pnlSelection.Controls.Add(this.cbFields);
            this.pnlSelection.Controls.Add(this.lblField);
            this.pnlSelection.Controls.Add(this.cbForms);
            this.pnlSelection.Controls.Add(this.lblForm);
            this.pnlSelection.Controls.Add(this.cbTables);
            this.pnlSelection.Controls.Add(this.lblTable);
            this.pnlSelection.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSelection.Location = new System.Drawing.Point(0, 41);
            this.pnlSelection.Name = "pnlSelection";
            this.pnlSelection.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlSelection.Size = new System.Drawing.Size(1200, 48);
            this.pnlSelection.TabIndex = 1;
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTable.Location = new System.Drawing.Point(10, 12);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(95, 20);
            this.lblTable.TabIndex = 0;
            this.lblTable.Text = "Target Table:";
            // 
            // cbTables
            // 
            this.cbTables.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbTables.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbTables.FormattingEnabled = true;
            this.cbTables.Location = new System.Drawing.Point(110, 9);
            this.cbTables.Name = "cbTables";
            this.cbTables.Size = new System.Drawing.Size(240, 28);
            this.cbTables.TabIndex = 1;
            this.cbTables.SelectedIndexChanged += new System.EventHandler(this.cbTables_SelectedIndexChanged);
            // 
            // lblForm
            // 
            this.lblForm.AutoSize = true;
            this.lblForm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblForm.Location = new System.Drawing.Point(365, 12);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(95, 20);
            this.lblForm.TabIndex = 2;
            this.lblForm.Text = "Select Form:";
            // 
            // cbForms
            // 
            this.cbForms.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbForms.FormattingEnabled = true;
            this.cbForms.Location = new System.Drawing.Point(465, 9);
            this.cbForms.Name = "cbForms";
            this.cbForms.Size = new System.Drawing.Size(240, 28);
            this.cbForms.TabIndex = 3;
            this.cbForms.SelectedIndexChanged += new System.EventHandler(this.cbForms_SelectedIndexChanged);
            // 
            // lblField
            // 
            this.lblField.AutoSize = true;
            this.lblField.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblField.Location = new System.Drawing.Point(720, 12);
            this.lblField.Name = "lblField";
            this.lblField.Size = new System.Drawing.Size(87, 20);
            this.lblField.TabIndex = 4;
            this.lblField.Text = "Field Filter:";
            // 
            // cbFields
            // 
            this.cbFields.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbFields.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbFields.FormattingEnabled = true;
            this.cbFields.Location = new System.Drawing.Point(812, 9);
            this.cbFields.Name = "cbFields";
            this.cbFields.Size = new System.Drawing.Size(240, 28);
            this.cbFields.TabIndex = 5;
            this.cbFields.SelectedIndexChanged += new System.EventHandler(this.cbFields_SelectedIndexChanged);
            // 
            // btnReloadMetadata
            // 
            this.btnReloadMetadata.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReloadMetadata.BackColor = System.Drawing.Color.White;
            this.btnReloadMetadata.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReloadMetadata.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnReloadMetadata.Location = new System.Drawing.Point(1070, 8);
            this.btnReloadMetadata.Name = "btnReloadMetadata";
            this.btnReloadMetadata.Size = new System.Drawing.Size(115, 30);
            this.btnReloadMetadata.TabIndex = 6;
            this.btnReloadMetadata.Text = "🔄 Reload Tables";
            this.btnReloadMetadata.UseVisualStyleBackColor = false;
            this.btnReloadMetadata.Click += new System.EventHandler(this.btnReloadMetadata_Click);
            // 
            // pnlCards
            // 
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlCards.Controls.Add(this.pnlCardEvents);
            this.pnlCards.Controls.Add(this.pnlCardLibraries);
            this.pnlCards.Controls.Add(this.pnlCardGhost);
            this.pnlCards.Controls.Add(this.pnlCardDeprecated);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCards.Location = new System.Drawing.Point(0, 89);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCards.Size = new System.Drawing.Size(1200, 95);
            this.pnlCards.TabIndex = 2;
            // 
            // pnlCardEvents
            // 
            this.pnlCardEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.pnlCardEvents.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardEvents.Controls.Add(this.lblCardEventsVal);
            this.pnlCardEvents.Controls.Add(this.lblCardEventsTitle);
            this.pnlCardEvents.Location = new System.Drawing.Point(12, 12);
            this.pnlCardEvents.Name = "pnlCardEvents";
            this.pnlCardEvents.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardEvents.Size = new System.Drawing.Size(260, 70);
            this.pnlCardEvents.TabIndex = 0;
            // 
            // lblCardEventsVal
            // 
            this.lblCardEventsVal.AutoSize = true;
            this.lblCardEventsVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardEventsVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.lblCardEventsVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardEventsVal.Name = "lblCardEventsVal";
            this.lblCardEventsVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardEventsVal.TabIndex = 1;
            this.lblCardEventsVal.Text = "0";
            // 
            // lblCardEventsTitle
            // 
            this.lblCardEventsTitle.AutoSize = true;
            this.lblCardEventsTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardEventsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.lblCardEventsTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardEventsTitle.Name = "lblCardEventsTitle";
            this.lblCardEventsTitle.Size = new System.Drawing.Size(163, 19);
            this.lblCardEventsTitle.TabIndex = 0;
            this.lblCardEventsTitle.Text = "TOTAL EVENT HANDLERS";
            // 
            // pnlCardLibraries
            // 
            this.pnlCardLibraries.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.pnlCardLibraries.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardLibraries.Controls.Add(this.lblCardLibrariesVal);
            this.pnlCardLibraries.Controls.Add(this.lblCardLibrariesTitle);
            this.pnlCardLibraries.Location = new System.Drawing.Point(286, 12);
            this.pnlCardLibraries.Name = "pnlCardLibraries";
            this.pnlCardLibraries.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardLibraries.Size = new System.Drawing.Size(260, 70);
            this.pnlCardLibraries.TabIndex = 1;
            // 
            // lblCardLibrariesVal
            // 
            this.lblCardLibrariesVal.AutoSize = true;
            this.lblCardLibrariesVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardLibrariesVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(40)))), ((int)(((byte)(217)))));
            this.lblCardLibrariesVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardLibrariesVal.Name = "lblCardLibrariesVal";
            this.lblCardLibrariesVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardLibrariesVal.TabIndex = 1;
            this.lblCardLibrariesVal.Text = "0";
            // 
            // lblCardLibrariesTitle
            // 
            this.lblCardLibrariesTitle.AutoSize = true;
            this.lblCardLibrariesTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardLibrariesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(91)))), ((int)(((byte)(33)))), ((int)(((byte)(182)))));
            this.lblCardLibrariesTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardLibrariesTitle.Name = "lblCardLibrariesTitle";
            this.lblCardLibrariesTitle.Size = new System.Drawing.Size(146, 19);
            this.lblCardLibrariesTitle.TabIndex = 0;
            this.lblCardLibrariesTitle.Text = "JS LIBRARIES LINKED";
            // 
            // pnlCardGhost
            // 
            this.pnlCardGhost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.pnlCardGhost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardGhost.Controls.Add(this.lblCardGhostVal);
            this.pnlCardGhost.Controls.Add(this.lblCardGhostTitle);
            this.pnlCardGhost.Location = new System.Drawing.Point(560, 12);
            this.pnlCardGhost.Name = "pnlCardGhost";
            this.pnlCardGhost.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardGhost.Size = new System.Drawing.Size(260, 70);
            this.pnlCardGhost.TabIndex = 2;
            // 
            // lblCardGhostVal
            // 
            this.lblCardGhostVal.AutoSize = true;
            this.lblCardGhostVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardGhostVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.lblCardGhostVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardGhostVal.Name = "lblCardGhostVal";
            this.lblCardGhostVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardGhostVal.TabIndex = 1;
            this.lblCardGhostVal.Text = "0";
            // 
            // lblCardGhostTitle
            // 
            this.lblCardGhostTitle.AutoSize = true;
            this.lblCardGhostTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardGhostTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(27)))), ((int)(((byte)(27)))));
            this.lblCardGhostTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardGhostTitle.Name = "lblCardGhostTitle";
            this.lblCardGhostTitle.Size = new System.Drawing.Size(189, 19);
            this.lblCardGhostTitle.TabIndex = 0;
            this.lblCardGhostTitle.Text = "GHOST / MISSING HANDLERS";
            // 
            // pnlCardDeprecated
            // 
            this.pnlCardDeprecated.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(252)))), ((int)(((byte)(232)))));
            this.pnlCardDeprecated.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCardDeprecated.Controls.Add(this.lblCardDeprecatedVal);
            this.pnlCardDeprecated.Controls.Add(this.lblCardDeprecatedTitle);
            this.pnlCardDeprecated.Location = new System.Drawing.Point(834, 12);
            this.pnlCardDeprecated.Name = "pnlCardDeprecated";
            this.pnlCardDeprecated.Padding = new System.Windows.Forms.Padding(10);
            this.pnlCardDeprecated.Size = new System.Drawing.Size(260, 70);
            this.pnlCardDeprecated.TabIndex = 3;
            // 
            // lblCardDeprecatedVal
            // 
            this.lblCardDeprecatedVal.AutoSize = true;
            this.lblCardDeprecatedVal.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardDeprecatedVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this.lblCardDeprecatedVal.Location = new System.Drawing.Point(8, 28);
            this.lblCardDeprecatedVal.Name = "lblCardDeprecatedVal";
            this.lblCardDeprecatedVal.Size = new System.Drawing.Size(32, 37);
            this.lblCardDeprecatedVal.TabIndex = 1;
            this.lblCardDeprecatedVal.Text = "0";
            // 
            // lblCardDeprecatedTitle
            // 
            this.lblCardDeprecatedTitle.AutoSize = true;
            this.lblCardDeprecatedTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblCardDeprecatedTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.lblCardDeprecatedTitle.Location = new System.Drawing.Point(8, 8);
            this.lblCardDeprecatedTitle.Name = "lblCardDeprecatedTitle";
            this.lblCardDeprecatedTitle.Size = new System.Drawing.Size(183, 19);
            this.lblCardDeprecatedTitle.TabIndex = 0;
            this.lblCardDeprecatedTitle.Text = "DEPRECATED Xrm.Page CALLS";
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabEvents);
            this.tabControlMain.Controls.Add(this.tabDependencies);
            this.tabControlMain.Controls.Add(this.tabHealth);
            this.tabControlMain.Controls.Add(this.tabWebResources);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlMain.Location = new System.Drawing.Point(0, 184);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1200, 482);
            this.tabControlMain.TabIndex = 3;
            // 
            // tabEvents
            // 
            this.tabEvents.Controls.Add(this.dgvEvents);
            this.tabEvents.Controls.Add(this.pnlEventsFilter);
            this.tabEvents.Location = new System.Drawing.Point(4, 29);
            this.tabEvents.Name = "tabEvents";
            this.tabEvents.Padding = new System.Windows.Forms.Padding(3);
            this.tabEvents.Size = new System.Drawing.Size(1192, 449);
            this.tabEvents.Text = "📋 Flat Event Matrix";
            this.tabEvents.UseVisualStyleBackColor = true;
            // 
            // dgvEvents
            // 
            this.dgvEvents.AllowUserToAddRows = false;
            this.dgvEvents.AllowUserToDeleteRows = false;
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEvents.BackgroundColor = System.Drawing.Color.White;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvEvents.Location = new System.Drawing.Point(3, 45);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.ReadOnly = true;
            this.dgvEvents.RowHeadersVisible = false;
            this.dgvEvents.RowHeadersWidth = 51;
            this.dgvEvents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEvents.Size = new System.Drawing.Size(1186, 401);
            this.dgvEvents.TabIndex = 1;
            // 
            // pnlEventsFilter
            // 
            this.pnlEventsFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlEventsFilter.Controls.Add(this.txtSearchEvents);
            this.pnlEventsFilter.Controls.Add(this.lblSearchEvents);
            this.pnlEventsFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEventsFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlEventsFilter.Name = "pnlEventsFilter";
            this.pnlEventsFilter.Size = new System.Drawing.Size(1186, 42);
            this.pnlEventsFilter.TabIndex = 0;
            // 
            // txtSearchEvents
            // 
            this.txtSearchEvents.Location = new System.Drawing.Point(120, 8);
            this.txtSearchEvents.Name = "txtSearchEvents";
            this.txtSearchEvents.Size = new System.Drawing.Size(300, 27);
            this.txtSearchEvents.TabIndex = 1;
            this.txtSearchEvents.TextChanged += new System.EventHandler(this.txtSearchEvents_TextChanged);
            // 
            // lblSearchEvents
            // 
            this.lblSearchEvents.AutoSize = true;
            this.lblSearchEvents.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchEvents.Location = new System.Drawing.Point(10, 11);
            this.lblSearchEvents.Name = "lblSearchEvents";
            this.lblSearchEvents.Size = new System.Drawing.Size(100, 20);
            this.lblSearchEvents.TabIndex = 0;
            this.lblSearchEvents.Text = "Filter Handlers:";
            // 
            // tabDependencies
            // 
            this.tabDependencies.Controls.Add(this.dgvDependencies);
            this.tabDependencies.Controls.Add(this.pnlDepsFilter);
            this.tabDependencies.Location = new System.Drawing.Point(4, 29);
            this.tabDependencies.Name = "tabDependencies";
            this.tabDependencies.Padding = new System.Windows.Forms.Padding(3);
            this.tabDependencies.Size = new System.Drawing.Size(1192, 449);
            this.tabDependencies.Text = "🌐 360° Field Dependency Matrix";
            this.tabDependencies.UseVisualStyleBackColor = true;
            // 
            // dgvDependencies
            // 
            this.dgvDependencies.AllowUserToAddRows = false;
            this.dgvDependencies.AllowUserToDeleteRows = false;
            this.dgvDependencies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDependencies.BackgroundColor = System.Drawing.Color.White;
            this.dgvDependencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDependencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDependencies.Location = new System.Drawing.Point(3, 45);
            this.dgvDependencies.Name = "dgvDependencies";
            this.dgvDependencies.ReadOnly = true;
            this.dgvDependencies.RowHeadersVisible = false;
            this.dgvDependencies.RowHeadersWidth = 51;
            this.dgvDependencies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDependencies.Size = new System.Drawing.Size(1186, 401);
            this.dgvDependencies.TabIndex = 1;
            // 
            // pnlDepsFilter
            // 
            this.pnlDepsFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.pnlDepsFilter.Controls.Add(this.cbDepTypeFilter);
            this.pnlDepsFilter.Controls.Add(this.lblDepType);
            this.pnlDepsFilter.Controls.Add(this.txtSearchDeps);
            this.pnlDepsFilter.Controls.Add(this.lblSearchDeps);
            this.pnlDepsFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDepsFilter.Location = new System.Drawing.Point(3, 3);
            this.pnlDepsFilter.Name = "pnlDepsFilter";
            this.pnlDepsFilter.Size = new System.Drawing.Size(1186, 42);
            this.pnlDepsFilter.TabIndex = 0;
            // 
            // cbDepTypeFilter
            // 
            this.cbDepTypeFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDepTypeFilter.FormattingEnabled = true;
            this.cbDepTypeFilter.Items.AddRange(new object[] {
            "All Dependency Types",
            "Form Script Event",
            "JS Code Reference",
            "Business Rule",
            "Plugin Step",
            "Workflow"});
            this.cbDepTypeFilter.Location = new System.Drawing.Point(580, 8);
            this.cbDepTypeFilter.Name = "cbDepTypeFilter";
            this.cbDepTypeFilter.Size = new System.Drawing.Size(200, 28);
            this.cbDepTypeFilter.TabIndex = 3;
            this.cbDepTypeFilter.SelectedIndexChanged += new System.EventHandler(this.cbDepTypeFilter_SelectedIndexChanged);
            // 
            // lblDepType
            // 
            this.lblDepType.AutoSize = true;
            this.lblDepType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblDepType.Location = new System.Drawing.Point(460, 11);
            this.lblDepType.Name = "lblDepType";
            this.lblDepType.Size = new System.Drawing.Size(114, 20);
            this.lblDepType.TabIndex = 2;
            this.lblDepType.Text = "Filter Component:";
            // 
            // txtSearchDeps
            // 
            this.txtSearchDeps.Location = new System.Drawing.Point(120, 8);
            this.txtSearchDeps.Name = "txtSearchDeps";
            this.txtSearchDeps.Size = new System.Drawing.Size(300, 27);
            this.txtSearchDeps.TabIndex = 1;
            this.txtSearchDeps.TextChanged += new System.EventHandler(this.txtSearchDeps_TextChanged);
            // 
            // lblSearchDeps
            // 
            this.lblSearchDeps.AutoSize = true;
            this.lblSearchDeps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSearchDeps.Location = new System.Drawing.Point(10, 11);
            this.lblSearchDeps.Name = "lblSearchDeps";
            this.lblSearchDeps.Size = new System.Drawing.Size(97, 20);
            this.lblSearchDeps.TabIndex = 0;
            this.lblSearchDeps.Text = "Search Details:";
            // 
            // tabHealth
            // 
            this.tabHealth.Controls.Add(this.dgvHealthAlerts);
            this.tabHealth.Location = new System.Drawing.Point(4, 29);
            this.tabHealth.Name = "tabHealth";
            this.tabHealth.Padding = new System.Windows.Forms.Padding(3);
            this.tabHealth.Size = new System.Drawing.Size(1192, 449);
            this.tabHealth.Text = "🛡 Dead Code & Health Advisor";
            this.tabHealth.UseVisualStyleBackColor = true;
            // 
            // dgvHealthAlerts
            // 
            this.dgvHealthAlerts.AllowUserToAddRows = false;
            this.dgvHealthAlerts.AllowUserToDeleteRows = false;
            this.dgvHealthAlerts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHealthAlerts.BackgroundColor = System.Drawing.Color.White;
            this.dgvHealthAlerts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHealthAlerts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHealthAlerts.Location = new System.Drawing.Point(3, 3);
            this.dgvHealthAlerts.Name = "dgvHealthAlerts";
            this.dgvHealthAlerts.ReadOnly = true;
            this.dgvHealthAlerts.RowHeadersVisible = false;
            this.dgvHealthAlerts.RowHeadersWidth = 51;
            this.dgvHealthAlerts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHealthAlerts.Size = new System.Drawing.Size(1186, 443);
            this.dgvHealthAlerts.TabIndex = 0;
            // 
            // tabWebResources
            // 
            this.tabWebResources.Controls.Add(this.splitContainerJs);
            this.tabWebResources.Location = new System.Drawing.Point(4, 29);
            this.tabWebResources.Name = "tabWebResources";
            this.tabWebResources.Padding = new System.Windows.Forms.Padding(3);
            this.tabWebResources.Size = new System.Drawing.Size(1192, 449);
            this.tabWebResources.Text = "📜 Web Resource Source Peek";
            this.tabWebResources.UseVisualStyleBackColor = true;
            // 
            // splitContainerJs
            // 
            this.splitContainerJs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerJs.Location = new System.Drawing.Point(3, 3);
            this.splitContainerJs.Name = "splitContainerJs";
            // 
            // splitContainerJs.Panel1
            // 
            this.splitContainerJs.Panel1.Controls.Add(this.lbWebResources);
            this.splitContainerJs.Panel1.Controls.Add(this.pnlWrListHeader);
            // 
            // splitContainerJs.Panel2
            // 
            this.splitContainerJs.Panel2.Controls.Add(this.txtJsCode);
            this.splitContainerJs.Panel2.Controls.Add(this.pnlCodeHeader);
            this.splitContainerJs.Size = new System.Drawing.Size(1186, 443);
            this.splitContainerJs.SplitterDistance = 320;
            this.splitContainerJs.TabIndex = 0;
            // 
            // lbWebResources
            // 
            this.lbWebResources.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbWebResources.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lbWebResources.FormattingEnabled = true;
            this.lbWebResources.ItemHeight = 19;
            this.lbWebResources.Location = new System.Drawing.Point(0, 36);
            this.lbWebResources.Name = "lbWebResources";
            this.lbWebResources.Size = new System.Drawing.Size(320, 407);
            this.lbWebResources.TabIndex = 1;
            this.lbWebResources.SelectedIndexChanged += new System.EventHandler(this.lbWebResources_SelectedIndexChanged);
            // 
            // pnlWrListHeader
            // 
            this.pnlWrListHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlWrListHeader.Controls.Add(this.lblWrList);
            this.pnlWrListHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlWrListHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlWrListHeader.Name = "pnlWrListHeader";
            this.pnlWrListHeader.Size = new System.Drawing.Size(320, 36);
            this.pnlWrListHeader.TabIndex = 0;
            // 
            // lblWrList
            // 
            this.lblWrList.AutoSize = true;
            this.lblWrList.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWrList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblWrList.Location = new System.Drawing.Point(8, 8);
            this.lblWrList.Name = "lblWrList";
            this.lblWrList.Size = new System.Drawing.Size(180, 20);
            this.lblWrList.TabIndex = 0;
            this.lblWrList.Text = "Form Libraries Linked (0):";
            // 
            // txtJsCode
            // 
            this.txtJsCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.txtJsCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtJsCode.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtJsCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.txtJsCode.Location = new System.Drawing.Point(0, 36);
            this.txtJsCode.Multiline = true;
            this.txtJsCode.Name = "txtJsCode";
            this.txtJsCode.ReadOnly = true;
            this.txtJsCode.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtJsCode.Size = new System.Drawing.Size(862, 407);
            this.txtJsCode.TabIndex = 1;
            this.txtJsCode.WordWrap = false;
            // 
            // pnlCodeHeader
            // 
            this.pnlCodeHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlCodeHeader.Controls.Add(this.lblCodeTitle);
            this.pnlCodeHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCodeHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlCodeHeader.Name = "pnlCodeHeader";
            this.pnlCodeHeader.Size = new System.Drawing.Size(862, 36);
            this.pnlCodeHeader.TabIndex = 0;
            // 
            // lblCodeTitle
            // 
            this.lblCodeTitle.AutoSize = true;
            this.lblCodeTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCodeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblCodeTitle.Location = new System.Drawing.Point(10, 8);
            this.lblCodeTitle.Name = "lblCodeTitle";
            this.lblCodeTitle.Size = new System.Drawing.Size(250, 20);
            this.lblCodeTitle.TabIndex = 0;
            this.lblCodeTitle.Text = "JavaScript Source Code (Read-Only):";
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.progressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 666);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Padding = new System.Windows.Forms.Padding(1, 0, 14, 0);
            this.statusStrip1.Size = new System.Drawing.Size(1200, 26);
            this.statusStrip1.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(985, 20);
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Ready. Connect to Dataverse to inspect form event handlers and 360° field dependencies.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressBar
            // 
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(200, 18);
            this.progressBar.Visible = false;
            // 
            // FormInspectorControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlSelection);
            this.Controls.Add(this.toolStripMain);
            this.Controls.Add(this.statusStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FormInspectorControl";
            this.Size = new System.Drawing.Size(1200, 692);
            this.Load += new System.EventHandler(this.FormInspectorControl_Load);
            this.toolStripMain.ResumeLayout(false);
            this.toolStripMain.PerformLayout();
            this.pnlSelection.ResumeLayout(false);
            this.pnlSelection.PerformLayout();
            this.pnlCards.ResumeLayout(false);
            this.pnlCardEvents.ResumeLayout(false);
            this.pnlCardEvents.PerformLayout();
            this.pnlCardLibraries.ResumeLayout(false);
            this.pnlCardLibraries.PerformLayout();
            this.pnlCardGhost.ResumeLayout(false);
            this.pnlCardGhost.PerformLayout();
            this.pnlCardDeprecated.ResumeLayout(false);
            this.pnlCardDeprecated.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabEvents.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.pnlEventsFilter.ResumeLayout(false);
            this.pnlEventsFilter.PerformLayout();
            this.tabDependencies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDependencies)).EndInit();
            this.pnlDepsFilter.ResumeLayout(false);
            this.pnlDepsFilter.PerformLayout();
            this.tabHealth.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHealthAlerts)).EndInit();
            this.tabWebResources.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerJs)).EndInit();
            this.splitContainerJs.Panel1.ResumeLayout(false);
            this.splitContainerJs.Panel1.PerformLayout();
            this.splitContainerJs.Panel2.ResumeLayout(false);
            this.splitContainerJs.Panel2.PerformLayout();
            this.splitContainerJs.ResumeLayout(false);
            this.pnlWrListHeader.ResumeLayout(false);
            this.pnlWrListHeader.PerformLayout();
            this.pnlCodeHeader.ResumeLayout(false);
            this.pnlCodeHeader.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStripMain;
        private System.Windows.Forms.ToolStripButton tsbInspect;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripDropDownButton tsddbExport;
        private System.Windows.Forms.ToolStripMenuItem tsmiExportHtml;
        private System.Windows.Forms.ToolStripMenuItem tsmiExportEventsCsv;
        private System.Windows.Forms.ToolStripMenuItem tsmiExportDepsCsv;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton tsbAlertsOnly;
        private System.Windows.Forms.ToolStripButton tsbClose;
        private System.Windows.Forms.ToolStripButton tsbLinkedIn;
        private System.Windows.Forms.ToolStripButton tsbSponsor;
        private System.Windows.Forms.Panel pnlSelection;
        private System.Windows.Forms.Label lblTable;
        private System.Windows.Forms.ComboBox cbTables;
        private System.Windows.Forms.Label lblForm;
        private System.Windows.Forms.ComboBox cbForms;
        private System.Windows.Forms.Label lblField;
        private System.Windows.Forms.ComboBox cbFields;
        private System.Windows.Forms.Button btnReloadMetadata;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel pnlCardEvents;
        private System.Windows.Forms.Label lblCardEventsVal;
        private System.Windows.Forms.Label lblCardEventsTitle;
        private System.Windows.Forms.Panel pnlCardLibraries;
        private System.Windows.Forms.Label lblCardLibrariesVal;
        private System.Windows.Forms.Label lblCardLibrariesTitle;
        private System.Windows.Forms.Panel pnlCardGhost;
        private System.Windows.Forms.Label lblCardGhostVal;
        private System.Windows.Forms.Label lblCardGhostTitle;
        private System.Windows.Forms.Panel pnlCardDeprecated;
        private System.Windows.Forms.Label lblCardDeprecatedVal;
        private System.Windows.Forms.Label lblCardDeprecatedTitle;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabEvents;
        private System.Windows.Forms.Panel pnlEventsFilter;
        private System.Windows.Forms.TextBox txtSearchEvents;
        private System.Windows.Forms.Label lblSearchEvents;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.TabPage tabDependencies;
        private System.Windows.Forms.Panel pnlDepsFilter;
        private System.Windows.Forms.TextBox txtSearchDeps;
        private System.Windows.Forms.Label lblSearchDeps;
        private System.Windows.Forms.ComboBox cbDepTypeFilter;
        private System.Windows.Forms.Label lblDepType;
        private System.Windows.Forms.DataGridView dgvDependencies;
        private System.Windows.Forms.TabPage tabHealth;
        private System.Windows.Forms.DataGridView dgvHealthAlerts;
        private System.Windows.Forms.TabPage tabWebResources;
        private System.Windows.Forms.SplitContainer splitContainerJs;
        private System.Windows.Forms.ListBox lbWebResources;
        private System.Windows.Forms.Panel pnlWrListHeader;
        private System.Windows.Forms.Label lblWrList;
        private System.Windows.Forms.TextBox txtJsCode;
        private System.Windows.Forms.Panel pnlCodeHeader;
        private System.Windows.Forms.Label lblCodeTitle;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
    }
}
