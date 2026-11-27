using System;
using System.Collections.Generic;

namespace FormJavaScriptEventInspector.Models
{
    public class WebResourceCodeItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string ContentJavaScript { get; set; } = string.Empty;
        public int LineCount { get; set; }
        public List<string> DiscoveredFunctions { get; set; } = new List<string>();
        public List<string> DeprecatedCalls { get; set; } = new List<string>();
        public bool ExistsInOrg { get; set; } = true;
    }

    public class FormInspectionResult
    {
        public string EntityLogicalName { get; set; } = string.Empty;
        public string EntityDisplayName { get; set; } = string.Empty;
        public string FormName { get; set; } = string.Empty;
        public Guid FormId { get; set; }

        public List<FormEventItem> Events { get; set; } = new List<FormEventItem>();
        public List<FieldDependencyItem> FieldDependencies { get; set; } = new List<FieldDependencyItem>();
        public List<WebResourceCodeItem> WebResources { get; set; } = new List<WebResourceCodeItem>();

        public int TotalEvents => Events.Count;
        public int TotalLibraries => WebResources.Count;
        public int GhostOrMissingAlerts { get; set; }
        public int DeprecatedApiAlerts { get; set; }
    }
}
