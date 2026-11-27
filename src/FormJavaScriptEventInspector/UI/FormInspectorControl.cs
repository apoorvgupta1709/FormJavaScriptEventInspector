using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Xrm.Sdk;
using McTools.Xrm.Connection;
using XrmToolBox.Extensibility;
using XrmToolBox.Extensibility.Interfaces;
using FormJavaScriptEventInspector.Helpers;
using FormJavaScriptEventInspector.Models;
using FormJavaScriptEventInspector.Services;

namespace FormJavaScriptEventInspector.UI
{
    public partial class FormInspectorControl : PluginControlBase, IXrmToolBoxPluginControl
    {
        private FormInspectionEngine? _engine;
        private List<EntityMetadataItem> _entities = new List<EntityMetadataItem>();
        private List<FormItem> _forms = new List<FormItem>();
        private Dictionary<string, string> _attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private FormInspectionResult? _currentResult;

        private class HealthAlertItem
        {
            public string Category { get; set; } = string.Empty;
            public string Component { get; set; } = string.Empty;
            public string Issue { get; set; } = string.Empty;
            public string Recommendation { get; set; } = string.Empty;
        }

        public FormInspectorControl()
        {
            InitializeComponent();
            EnableDoubleBuffering(dgvEvents);
            EnableDoubleBuffering(dgvDependencies);
            EnableDoubleBuffering(dgvHealthAlerts);
        }

        private static void EnableDoubleBuffering(Control control)
        {
            try
            {
                typeof(Control).InvokeMember(
                    "DoubleBuffered",
                    BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                    null,
                    control,
                    new object[] { true });
            }
            catch
            {
                // Ignore if reflection fails
            }
        }

        public override void UpdateConnection(IOrganizationService newService, ConnectionDetail detail, string actionName = "", object? parameter = null)
        {
            base.UpdateConnection(newService, detail, actionName, parameter);
            if (newService != null)
            {
                _engine = new FormInspectionEngine(newService);
                lblStatus.Text = $"Connected to {detail?.ConnectionName ?? "Dataverse"}. Ready to load tables.";
                LoadEntities();
            }
        }

        private void FormInspectorControl_Load(object sender, EventArgs e)
        {
            SetupGridColumns();
            cbDepTypeFilter.SelectedIndex = 0;

            if (Service != null)
            {
                _engine = new FormInspectionEngine(Service);
                LoadEntities();
            }
            else
            {
                lblStatus.Text = "Please connect to Microsoft Dataverse to inspect form event handlers.";
            }
        }

        private void SetupGridColumns()
        {
            // 1. dgvEvents Columns
            dgvEvents.AutoGenerateColumns = false;
            dgvEvents.Columns.Clear();
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Scope", HeaderText = "Scope", Width = 90 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TargetName", HeaderText = "Target Schema", Width = 130 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TargetDisplayName", HeaderText = "Display Name", Width = 150 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EventType", HeaderText = "Event Type", Width = 110 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LibraryName", HeaderText = "Web Resource (.js)", Width = 180 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FunctionName", HeaderText = "Function Name", Width = 160 });
            dgvEvents.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "PassExecutionContext", HeaderText = "Pass Context", Width = 90 });
            dgvEvents.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "IsEnabled", HeaderText = "Enabled", Width = 80 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HealthStatus", HeaderText = "Health Status", Width = 160 });
            dgvEvents.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HealthDetails", HeaderText = "Diagnostics & Advice", Width = 280 });
            dgvEvents.CellFormatting += dgvEvents_CellFormatting;

            // 2. dgvDependencies Columns
            dgvDependencies.AutoGenerateColumns = false;
            dgvDependencies.Columns.Clear();
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FieldLogicalName", HeaderText = "Field Schema", Width = 140 });
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FieldDisplayName", HeaderText = "Field Display Name", Width = 160 });
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DependencyType", HeaderText = "Component Type", Width = 140 });
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ComponentName", HeaderText = "Component Name / Rule", Width = 220 });
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TriggerOrEvent", HeaderText = "Trigger / Event", Width = 120 });
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ExecutionStageOrMode", HeaderText = "Execution Stage / Mode", Width = 140 });
            dgvDependencies.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Details", HeaderText = "Impact & Logic Details", Width = 300 });
            dgvDependencies.CellFormatting += dgvDependencies_CellFormatting;

            // 3. dgvHealthAlerts Columns
            dgvHealthAlerts.AutoGenerateColumns = false;
            dgvHealthAlerts.Columns.Clear();
            dgvHealthAlerts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Severity / Category", Width = 150 });
            dgvHealthAlerts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Component", HeaderText = "Trigger / Web Resource", Width = 220 });
            dgvHealthAlerts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Issue", HeaderText = "Detected Risk / Defect", Width = 320 });
            dgvHealthAlerts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Recommendation", HeaderText = "Prescribed Fix", Width = 350 });
            dgvHealthAlerts.CellFormatting += dgvHealthAlerts_CellFormatting;
        }

        private void LoadEntities()
        {
            if (Service == null)
            {
                ExecuteMethod(LoadEntities);
                return;
            }

            if (_engine == null) _engine = new FormInspectionEngine(Service);

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Marquee;
            lblStatus.Text = "Retrieving all Dataverse entities...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = "Loading Dataverse entity metadata...",
                Work = (worker, args) =>
                {
                    args.Result = _engine.RetrieveAllEntities((pct, msg) =>
                    {
                        worker.ReportProgress(pct, msg);
                    });
                },
                ProgressChanged = (args) =>
                {
                    lblStatus.Text = args.UserState?.ToString() ?? "Loading entities...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Failed to load entities: {args.Error.Message}", "Metadata Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Error loading entities.";
                        return;
                    }

                    _entities = (List<EntityMetadataItem>)args.Result;
                    cbTables.Items.Clear();
                    cbTables.Items.AddRange(_entities.ToArray());

                    if (_entities.Count > 0)
                    {
                        // Look for account as default, or select index 0
                        int defaultIdx = _entities.FindIndex(e => e.LogicalName.Equals("account", StringComparison.OrdinalIgnoreCase));
                        cbTables.SelectedIndex = defaultIdx >= 0 ? defaultIdx : 0;
                    }

                    lblStatus.Text = $"Loaded {_entities.Count} tables. Ready to inspect.";
                }
            });
        }

        private void cbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbTables.SelectedItem is not EntityMetadataItem selectedTable || _engine == null)
            {
                return;
            }

            cbForms.Items.Clear();
            cbFields.Items.Clear();
            lblStatus.Text = $"Loading forms and columns for {selectedTable.DisplayName}...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Retrieving forms and columns for {selectedTable.DisplayName}...",
                Work = (worker, args) =>
                {
                    var forms = _engine.RetrieveFormsForEntity(selectedTable.LogicalName);
                    var attrs = _engine.RetrieveAttributesForEntity(selectedTable.LogicalName);
                    args.Result = Tuple.Create(forms, attrs);
                },
                PostWorkCallBack = (args) =>
                {
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Error retrieving forms: {args.Error.Message}", "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var tuple = (Tuple<List<FormItem>, Dictionary<string, string>>)args.Result;
                    _forms = tuple.Item1;
                    _attributes = tuple.Item2;

                    cbForms.Items.Clear();
                    cbForms.Items.AddRange(_forms.ToArray());
                    if (_forms.Count > 0)
                    {
                        cbForms.SelectedIndex = 0;
                    }

                    cbFields.Items.Clear();
                    cbFields.Items.Add("★ All Form Fields");
                    foreach (var kvp in _attributes.OrderBy(a => a.Value))
                    {
                        cbFields.Items.Add($"{kvp.Value} ({kvp.Key})");
                    }
                    cbFields.SelectedIndex = 0;

                    lblStatus.Text = $"Loaded {_forms.Count} forms and {_attributes.Count} columns for {selectedTable.DisplayName}.";
                }
            });
        }

        private void cbForms_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ready for inspection
        }

        private void cbFields_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentResult != null)
            {
                FilterDependencyGrid();
            }
        }

        private void btnReloadMetadata_Click(object sender, EventArgs e)
        {
            LoadEntities();
        }

        private void tsbInspect_Click(object sender, EventArgs e)
        {
            if (Service == null)
            {
                ExecuteMethod(StartInspection);
                return;
            }

            StartInspection();
        }

        private void StartInspection()
        {
            if (Service == null) return;

            if (cbTables.SelectedItem is not EntityMetadataItem selectedTable)
            {
                MessageBox.Show("Please select a target table.", "Table Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbForms.SelectedItem is not FormItem selectedForm)
            {
                MessageBox.Show("Please select a form to inspect.", "Form Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? targetField = null;
            if (cbFields.SelectedIndex > 0 && cbFields.SelectedItem != null)
            {
                string raw = cbFields.SelectedItem.ToString() ?? string.Empty;
                int start = raw.LastIndexOf('(');
                int end = raw.LastIndexOf(')');
                if (start >= 0 && end > start)
                {
                    targetField = raw.Substring(start + 1, end - start - 1);
                }
            }

            if (_engine == null) _engine = new FormInspectionEngine(Service);

            progressBar.Visible = true;
            progressBar.Style = ProgressBarStyle.Blocks;
            progressBar.Value = 10;
            lblStatus.Text = $"Auditing form '{selectedForm.FormName}' and 360° dependencies...";

            WorkAsync(new WorkAsyncInfo
            {
                Message = $"Inspecting form {selectedForm.FormName}...",
                Work = (worker, args) =>
                {
                    args.Result = _engine.RunInspection(
                        entityLogicalName: selectedTable.LogicalName,
                        entityDisplayName: selectedTable.DisplayName,
                        selectedForm: selectedForm,
                        targetFieldFilter: targetField,
                        fieldDisplayNames: _attributes,
                        progress: (pct, msg) => worker.ReportProgress(pct, msg));
                },
                ProgressChanged = (args) =>
                {
                    progressBar.Value = Math.Min(100, Math.Max(0, args.ProgressPercentage));
                    lblStatus.Text = args.UserState?.ToString() ?? "Inspecting form...";
                },
                PostWorkCallBack = (args) =>
                {
                    progressBar.Visible = false;
                    if (args.Error != null)
                    {
                        MessageBox.Show($"Inspection failed: {args.Error.Message}", "Audit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Inspection failed.";
                        return;
                    }

                    _currentResult = (FormInspectionResult)args.Result;
                    RenderInspectionResults(_currentResult);
                }
            });
        }

        private void RenderInspectionResults(FormInspectionResult result)
        {
            // Update KPI cards
            lblCardEventsVal.Text = result.TotalEvents.ToString("N0");
            lblCardLibrariesVal.Text = result.TotalLibraries.ToString("N0");
            lblCardGhostVal.Text = result.GhostOrMissingAlerts.ToString("N0");
            lblCardDeprecatedVal.Text = result.DeprecatedApiAlerts.ToString("N0");

            // Bind Flat Event Matrix
            FilterEventGrid();

            // Bind 360° Field Dependencies
            FilterDependencyGrid();

            // Bind Health Alerts
            PopulateHealthAlerts(result);

            // Populate Web Resource Source Peek ListBox
            lbWebResources.Items.Clear();
            foreach (var wr in result.WebResources.OrderBy(w => w.Name))
            {
                lbWebResources.Items.Add(wr.Name);
            }
            lblWrList.Text = $"Form Libraries Linked ({result.WebResources.Count}):";

            if (lbWebResources.Items.Count > 0)
            {
                lbWebResources.SelectedIndex = 0;
            }
            else
            {
                txtJsCode.Text = "// No JavaScript web resources linked in this form.";
                lblCodeTitle.Text = "JavaScript Source Code (None Linked)";
            }

            lblStatus.Text = $"Inspection completed: {result.TotalEvents} event handlers, {result.FieldDependencies.Count} field dependencies analyzed.";
        }

        private void FilterEventGrid()
        {
            if (_currentResult == null) return;

            string query = txtSearchEvents.Text.Trim();
            bool alertsOnly = tsbAlertsOnly.Checked;

            var filtered = _currentResult.Events.Where(ev =>
            {
                if (alertsOnly && ev.HealthStatus.StartsWith("✓")) return false;

                if (string.IsNullOrEmpty(query)) return true;

                return ev.Scope.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.TargetName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.TargetDisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.EventType.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.LibraryName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.FunctionName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.HealthStatus.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       ev.HealthDetails.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }).ToList();

            dgvEvents.DataSource = filtered;
        }

        private void FilterDependencyGrid()
        {
            if (_currentResult == null) return;

            string query = txtSearchDeps.Text.Trim();
            string selectedType = cbDepTypeFilter.SelectedItem?.ToString() ?? "All Dependency Types";

            string? selectedField = null;
            if (cbFields.SelectedIndex > 0 && cbFields.SelectedItem != null)
            {
                string raw = cbFields.SelectedItem.ToString() ?? string.Empty;
                int start = raw.LastIndexOf('(');
                int end = raw.LastIndexOf(')');
                if (start >= 0 && end > start)
                {
                    selectedField = raw.Substring(start + 1, end - start - 1);
                }
            }

            var filtered = _currentResult.FieldDependencies.Where(dep =>
            {
                if (!string.IsNullOrEmpty(selectedField) && 
                    !dep.FieldLogicalName.Equals(selectedField, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (selectedType != "All Dependency Types" && !dep.DependencyType.Equals(selectedType, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                if (string.IsNullOrEmpty(query)) return true;

                return dep.FieldLogicalName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       dep.FieldDisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       dep.ComponentName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       dep.TriggerOrEvent.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       dep.ExecutionStageOrMode.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                       dep.Details.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            }).ToList();

            dgvDependencies.DataSource = filtered;
        }

        private void PopulateHealthAlerts(FormInspectionResult result)
        {
            var alerts = new List<HealthAlertItem>();

            // 1. Ghost / Missing Event Handlers
            foreach (var ev in result.Events.Where(e => !e.HealthStatus.StartsWith("✓")))
            {
                string cat = ev.HealthStatus.StartsWith("❌") ? "Critical Error" : "Warning";
                alerts.Add(new HealthAlertItem
                {
                    Category = $"{cat}: {ev.HealthStatus}",
                    Component = $"{ev.Scope} - {ev.TargetName} ({ev.EventType})",
                    Issue = $"Library: '{ev.LibraryName}', Function: '{ev.FunctionName}' -> {ev.HealthDetails}",
                    Recommendation = ev.HealthStatus.Contains("Web Resource")
                        ? "Ensure the JavaScript web resource is published in the active solution and linked to the form library list."
                        : ev.HealthStatus.Contains("Function")
                            ? "Verify the function declaration in the script file or rename the handler in Form Properties."
                            : "Check 'Pass execution context as first parameter' in Event Handler properties to support formContext."
                });
            }

            // 2. Deprecated Xrm.Page calls across web resources
            foreach (var wr in result.WebResources.Where(w => w.DeprecatedCalls.Count > 0))
            {
                alerts.Add(new HealthAlertItem
                {
                    Category = "Deprecation Warning",
                    Component = $"Web Resource: {wr.Name}",
                    Issue = $"{wr.DeprecatedCalls.Count} occurrence(s) of deprecated Xrm.Page APIs: {string.Join(", ", wr.DeprecatedCalls.Take(3))}{(wr.DeprecatedCalls.Count > 3 ? "..." : "")}",
                    Recommendation = "Migrate from Xrm.Page to executionContext.getFormContext() to guarantee Unified Interface and modern client compatibility."
                });
            }

            dgvHealthAlerts.DataSource = alerts;
        }

        private void lbWebResources_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_currentResult == null || lbWebResources.SelectedItem == null) return;

            string selectedName = lbWebResources.SelectedItem.ToString() ?? string.Empty;
            var wr = _currentResult.WebResources.FirstOrDefault(w => w.Name.Equals(selectedName, StringComparison.OrdinalIgnoreCase));

            if (wr != null)
            {
                txtJsCode.Text = wr.ContentJavaScript;
                lblCodeTitle.Text = $"JavaScript Source Code: {wr.Name} ({wr.LineCount:N0} lines, {wr.DiscoveredFunctions.Count} discovered functions, {wr.DeprecatedCalls.Count} Xrm.Page calls)";
            }
        }

        private void txtSearchEvents_TextChanged(object sender, EventArgs e)
        {
            FilterEventGrid();
        }

        private void tsbAlertsOnly_Click(object sender, EventArgs e)
        {
            FilterEventGrid();
        }

        private void txtSearchDeps_TextChanged(object sender, EventArgs e)
        {
            FilterDependencyGrid();
        }

        private void cbDepTypeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterDependencyGrid();
        }

        private void dgvEvents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var dgv = (DataGridView)sender;
            string colName = dgv.Columns[e.ColumnIndex].DataPropertyName;

            if (colName == "HealthStatus" && e.Value != null)
            {
                string val = e.Value.ToString() ?? "";
                if (val.StartsWith("❌"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                }
                else if (val.StartsWith("⚠️"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 252, 232);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                }
                else if (val.StartsWith("✓"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(240, 253, 244);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                }
            }
        }

        private void dgvDependencies_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var dgv = (DataGridView)sender;
            string colName = dgv.Columns[e.ColumnIndex].DataPropertyName;

            if (colName == "DependencyType" && e.Value != null)
            {
                string val = e.Value.ToString() ?? "";
                switch (val)
                {
                    case "Business Rule":
                        e.CellStyle.ForeColor = Color.FromArgb(109, 40, 217);
                        e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                        break;
                    case "Plugin Step":
                        e.CellStyle.ForeColor = Color.FromArgb(29, 78, 216);
                        e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                        break;
                    case "Form Script Event":
                        e.CellStyle.ForeColor = Color.FromArgb(15, 118, 110);
                        e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                        break;
                    case "Workflow":
                        e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                        e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                        break;
                }
            }
        }

        private void dgvHealthAlerts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var dgv = (DataGridView)sender;
            string colName = dgv.Columns[e.ColumnIndex].DataPropertyName;

            if (colName == "Category" && e.Value != null)
            {
                string val = e.Value.ToString() ?? "";
                if (val.Contains("Critical Error"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 242, 242);
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                }
                else if (val.Contains("Warning"))
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 252, 232);
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                }
            }
        }

        private void tsmiExportHtml_Click(object sender, EventArgs e)
        {
            if (_currentResult == null)
            {
                MessageBox.Show("Please inspect a form before exporting.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "HTML Executive Report (*.html)|*.html",
                FileName = $"FormInspection_{_currentResult.EntityLogicalName}_{DateTime.Now:yyyyMMdd_HHmmss}.html"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CsvExporter.ExportExecutiveHtmlReport(_currentResult, sfd.FileName);
                    MessageBox.Show($"Executive HTML Audit Report generated successfully:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export HTML report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tsmiExportEventsCsv_Click(object sender, EventArgs e)
        {
            if (_currentResult == null)
            {
                MessageBox.Show("Please inspect a form before exporting.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"FlatEventMatrix_{_currentResult.EntityLogicalName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CsvExporter.ExportEventsToCsv(_currentResult, sfd.FileName);
                    MessageBox.Show($"Flat Event Matrix exported successfully:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export CSV: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tsmiExportDepsCsv_Click(object sender, EventArgs e)
        {
            if (_currentResult == null)
            {
                MessageBox.Show("Please inspect a form before exporting.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"FieldDependencies_{_currentResult.EntityLogicalName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    CsvExporter.ExportDependenciesToCsv(_currentResult, sfd.FileName);
                    MessageBox.Show($"360° Field Dependencies exported successfully:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export CSV: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void tsbClose_Click(object sender, EventArgs e)
        {
            CloseTool();
        }

        private void tsbLinkedIn_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenLinkedInPage();
        }

        private void tsbSponsor_Click(object sender, EventArgs e)
        {
            SponsorHelper.OpenSponsorPage();
        }
    }
}
