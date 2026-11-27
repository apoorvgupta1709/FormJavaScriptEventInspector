using System;

namespace FormJavaScriptEventInspector.Models
{
    public class FieldDependencyItem
    {
        public string FieldLogicalName { get; set; } = string.Empty;
        public string FieldDisplayName { get; set; } = string.Empty;
        public string DependencyType { get; set; } = string.Empty; // Form JS Event, Business Rule, Plugin Step, Workflow
        public string ComponentName { get; set; } = string.Empty;
        public string TriggerOrEvent { get; set; } = string.Empty; // OnChange, Create/Update, Action/Condition
        public string ExecutionStageOrMode { get; set; } = string.Empty; // Client-Side, Sync Pre-Op, Sync Post-Op, Async
        public string Details { get; set; } = string.Empty;
    }
}
