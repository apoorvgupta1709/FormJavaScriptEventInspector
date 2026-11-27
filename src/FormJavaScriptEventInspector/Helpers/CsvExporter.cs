using System;
using System.IO;
using System.Text;
using FormJavaScriptEventInspector.Models;

namespace FormJavaScriptEventInspector.Helpers
{
    public static class CsvExporter
    {
        public static void ExportEventsToCsv(FormInspectionResult result, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Scope,Target Name,Display Name,Event Type,Library Name,Function Name,Pass Execution Context,Enabled,Parameters,Health Status,Health Details");

            foreach (var ev in result.Events)
            {
                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\",\"{7}\",\"{8}\",\"{9}\",\"{10}\"",
                    EscapeCsv(ev.Scope),
                    EscapeCsv(ev.TargetName),
                    EscapeCsv(ev.TargetDisplayName),
                    EscapeCsv(ev.EventType),
                    EscapeCsv(ev.LibraryName),
                    EscapeCsv(ev.FunctionName),
                    ev.PassExecutionContext ? "YES" : "NO",
                    ev.IsEnabled ? "YES" : "NO",
                    EscapeCsv(ev.Parameters),
                    EscapeCsv(ev.HealthStatus),
                    EscapeCsv(ev.HealthDetails)));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportDependenciesToCsv(FormInspectionResult result, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Field Logical Name,Field Display Name,Dependency Type,Component Name,Trigger / Event,Execution Stage / Mode,Details");

            foreach (var dep in result.FieldDependencies)
            {
                sb.AppendLine(string.Format("\"{0}\",\"{1}\",\"{2}\",\"{3}\",\"{4}\",\"{5}\",\"{6}\"",
                    EscapeCsv(dep.FieldLogicalName),
                    EscapeCsv(dep.FieldDisplayName),
                    EscapeCsv(dep.DependencyType),
                    EscapeCsv(dep.ComponentName),
                    EscapeCsv(dep.TriggerOrEvent),
                    EscapeCsv(dep.ExecutionStageOrMode),
                    EscapeCsv(dep.Details)));
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public static void ExportExecutiveHtmlReport(FormInspectionResult result, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='en'>");
            sb.AppendLine("<head>");
            sb.AppendLine("<meta charset='utf-8'/>");
            sb.AppendLine($"<title>Form JavaScript & Event Audit - {result.EntityDisplayName} ({result.FormName})</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Helvetica, Arial, sans-serif; background-color: #f8fafc; color: #0f172a; margin: 0; padding: 24px; }");
            sb.AppendLine(".container { max-width: 1200px; margin: 0 auto; background: #ffffff; border-radius: 8px; border: 1px solid #e2e8f0; padding: 24px; box-shadow: 0 1px 3px rgba(0,0,0,0.05); }");
            sb.AppendLine(".header { border-bottom: 2px solid #e2e8f0; padding-bottom: 16px; margin-bottom: 24px; display: flex; justify-content: space-between; align-items: center; }");
            sb.AppendLine(".title { font-size: 22px; font-weight: bold; color: #0f172a; margin: 0; }");
            sb.AppendLine(".meta { color: #64748b; font-size: 13px; margin-top: 4px; }");
            sb.AppendLine(".kpi-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 16px; margin-bottom: 28px; }");
            sb.AppendLine(".kpi-card { background: #f8fafc; border: 1px solid #e2e8f0; border-radius: 6px; padding: 14px; }");
            sb.AppendLine(".kpi-val { font-size: 26px; font-weight: bold; margin-top: 4px; }");
            sb.AppendLine(".kpi-title { font-size: 11px; font-weight: bold; text-transform: uppercase; letter-spacing: 0.5px; color: #64748b; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 14px; font-size: 13px; }");
            sb.AppendLine("th { background-color: #f1f5f9; color: #1e293b; text-align: left; padding: 10px 12px; border-bottom: 2px solid #cbd5e1; font-weight: 600; }");
            sb.AppendLine("td { padding: 9px 12px; border-bottom: 1px solid #e2e8f0; }");
            sb.AppendLine("tr:nth-child(even) { background-color: #f8fafc; }");
            sb.AppendLine(".badge { padding: 3px 8px; border-radius: 4px; font-size: 11px; font-weight: bold; display: inline-block; }");
            sb.AppendLine(".badge-green { background-color: #dcfce7; color: #15803d; }");
            sb.AppendLine(".badge-red { background-color: #fee2e2; color: #b91c1c; }");
            sb.AppendLine(".badge-amber { background-color: #fef3c7; color: #b45309; }");
            sb.AppendLine(".badge-blue { background-color: #e0f2fe; color: #0369a1; }");
            sb.AppendLine(".section-title { font-size: 17px; font-weight: bold; color: #1e293b; margin-top: 28px; margin-bottom: 8px; border-left: 4px solid #3b82f6; padding-left: 10px; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("<div class='container'>");

            sb.AppendLine("<div class='header'>");
            sb.AppendLine("<div>");
            sb.AppendLine($"<div class='title'>Form JavaScript & Event Handler Audit</div>");
            sb.AppendLine($"<div class='meta'>Table: <strong>{result.EntityDisplayName} ({result.EntityLogicalName})</strong> &bull; Form: <strong>{result.FormName}</strong> &bull; Audit Date: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</div>");
            sb.AppendLine("</div>");
            sb.AppendLine("<div><span class='badge badge-blue'>Verified with Form Inspector</span></div>");
            sb.AppendLine("</div>");

            // KPI Grid
            sb.AppendLine("<div class='kpi-grid'>");
            sb.AppendLine($"<div class='kpi-card'><div class='kpi-title'>Total Form Events</div><div class='kpi-val' style='color:#2563eb;'>{result.TotalEvents}</div></div>");
            sb.AppendLine($"<div class='kpi-card'><div class='kpi-title'>JS Libraries Linked</div><div class='kpi-val' style='color:#7c3aed;'>{result.TotalLibraries}</div></div>");
            sb.AppendLine($"<div class='kpi-card'><div class='kpi-title'>Ghost / Missing Functions</div><div class='kpi-val' style='color:#dc2626;'>{result.GhostOrMissingAlerts}</div></div>");
            sb.AppendLine($"<div class='kpi-card'><div class='kpi-title'>Deprecated Xrm.Page Calls</div><div class='kpi-val' style='color:#d97706;'>{result.DeprecatedApiAlerts}</div></div>");
            sb.AppendLine("</div>");

            // Events Table
            sb.AppendLine("<div class='section-title'>Flat Event Handler Matrix</div>");
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr><th>Scope</th><th>Target</th><th>Event</th><th>JS Library</th><th>Function Name</th><th>Pass Context</th><th>Health Status</th></tr></thead>");
            sb.AppendLine("<tbody>");
            foreach (var ev in result.Events)
            {
                string badgeClass = ev.HealthStatus.StartsWith("✓") ? "badge-green" : (ev.HealthStatus.StartsWith("❌") ? "badge-red" : "badge-amber");
                sb.AppendLine($"<tr><td>{ev.Scope}</td><td><strong>{ev.TargetDisplayName}</strong><br/><small style='color:#64748b;'>{ev.TargetName}</small></td><td><span class='badge badge-blue'>{ev.EventType}</span></td><td>{ev.LibraryName}</td><td><code>{ev.FunctionName}()</code></td><td>{(ev.PassExecutionContext ? "✓ True" : "<span style='color:#dc2626;'>✗ False</span>")}</td><td><span class='badge {badgeClass}'>{ev.HealthStatus}</span></td></tr>");
            }
            sb.AppendLine("</tbody></table>");

            // Dependencies Table
            sb.AppendLine("<div class='section-title'>360° Field Dependency Breakdown</div>");
            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr><th>Field</th><th>Type</th><th>Component Name</th><th>Trigger / Event</th><th>Execution Stage</th><th>Details</th></tr></thead>");
            sb.AppendLine("<tbody>");
            foreach (var dep in result.FieldDependencies)
            {
                sb.AppendLine($"<tr><td><strong>{dep.FieldDisplayName}</strong><br/><small style='color:#64748b;'>{dep.FieldLogicalName}</small></td><td><span class='badge badge-blue'>{dep.DependencyType}</span></td><td>{dep.ComponentName}</td><td>{dep.TriggerOrEvent}</td><td>{dep.ExecutionStageOrMode}</td><td>{dep.Details}</td></tr>");
            }
            sb.AppendLine("</tbody></table>");

            sb.AppendLine("</div>");
            sb.AppendLine("</body></html>");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        private static string EscapeCsv(string val)
        {
            if (string.IsNullOrEmpty(val)) return string.Empty;
            return val.Replace("\"", "\"\"");
        }
    }
}
