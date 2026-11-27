using System;
using System.Collections.Generic;

namespace FormJavaScriptEventInspector.Models
{
    public class FormItem
    {
        public Guid FormId { get; set; }
        public string FormName { get; set; } = string.Empty;
        public string FormType { get; set; } = string.Empty; // Main, Quick Create, etc.
        public string EntityLogicalName { get; set; } = string.Empty;
        public string FormXml { get; set; } = string.Empty;

        public override string ToString() => $"{FormName} ({FormType})";
    }

    public class FormEventItem
    {
        public string Scope { get; set; } = "Form"; // Form, Tab, Field
        public string TargetName { get; set; } = string.Empty; // "Form", "general", "telephone1"
        public string TargetDisplayName { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty; // OnLoad, OnSave, OnChange, TabStateChange
        public string LibraryName { get; set; } = string.Empty; // new_account.js
        public string FunctionName { get; set; } = string.Empty; // onAccountLoad
        public bool PassExecutionContext { get; set; }
        public bool IsEnabled { get; set; } = true;
        public string Parameters { get; set; } = string.Empty;
        public string HealthStatus { get; set; } = "Healthy"; // Healthy, Missing Web Resource, Missing Function, Missing Context
        public string HealthDetails { get; set; } = string.Empty;
    }
}
