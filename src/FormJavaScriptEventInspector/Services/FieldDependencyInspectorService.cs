using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using FormJavaScriptEventInspector.Models;

namespace FormJavaScriptEventInspector.Services
{
    public class FieldDependencyInspectorService
    {
        private readonly IOrganizationService _service;

        public FieldDependencyInspectorService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public List<FieldDependencyItem> InspectFieldDependencies(
            string entityLogicalName,
            string? targetFieldLogicalName,
            List<FormEventItem> formEvents,
            Dictionary<string, WebResourceCodeItem> webResources,
            Dictionary<string, string> fieldDisplayNames)
        {
            var dependencies = new List<FieldDependencyItem>();

            // 1. Form JavaScript Events
            var matchedEvents = formEvents.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(targetFieldLogicalName))
            {
                matchedEvents = matchedEvents.Where(e => string.Equals(e.TargetName, targetFieldLogicalName, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                matchedEvents = matchedEvents.Where(e => e.Scope == "Field" || e.Scope == "Header Field");
            }

            foreach (var ev in matchedEvents)
            {
                string dispName = ev.TargetDisplayName;
                if (string.IsNullOrEmpty(dispName) && fieldDisplayNames.TryGetValue(ev.TargetName, out var dn))
                {
                    dispName = dn;
                }

                dependencies.Add(new FieldDependencyItem
                {
                    FieldLogicalName = ev.TargetName,
                    FieldDisplayName = dispName,
                    DependencyType = "Form Script Event",
                    ComponentName = $"{ev.LibraryName} ➔ {ev.FunctionName}()",
                    TriggerOrEvent = ev.EventType,
                    ExecutionStageOrMode = "Client-Side Form",
                    Details = $"PassContext: {ev.PassExecutionContext} | Status: {ev.HealthStatus}"
                });
            }

            // 2. Form JavaScript Code Mentions (if specific field is selected)
            if (!string.IsNullOrWhiteSpace(targetFieldLogicalName))
            {
                foreach (var wr in webResources.Values)
                {
                    if (string.IsNullOrEmpty(wr.ContentJavaScript)) continue;

                    string needle = $"\"{targetFieldLogicalName}\"";
                    string needle2 = $"'{targetFieldLogicalName}'";
                    int idx = wr.ContentJavaScript.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
                    if (idx < 0) idx = wr.ContentJavaScript.IndexOf(needle2, StringComparison.OrdinalIgnoreCase);

                    if (idx >= 0)
                    {
                        // Extract context snippet
                        int start = Math.Max(0, idx - 40);
                        int len = Math.Min(wr.ContentJavaScript.Length - start, 120);
                        string snippet = wr.ContentJavaScript.Substring(start, len).Replace("\r", " ").Replace("\n", " ").Trim();

                        string dispName = fieldDisplayNames.TryGetValue(targetFieldLogicalName!, out var dn) ? dn : targetFieldLogicalName!;

                        dependencies.Add(new FieldDependencyItem
                        {
                            FieldLogicalName = targetFieldLogicalName!,
                            FieldDisplayName = dispName,
                            DependencyType = "JS Code Reference",
                            ComponentName = wr.Name,
                            TriggerOrEvent = "Code Reference",
                            ExecutionStageOrMode = "Client-Side Script",
                            Details = $"Snippet: ...{snippet}..."
                        });
                    }
                }
            }

            // 3. Business Rules (category = 2)
            try
            {
                var qeBr = new QueryExpression("workflow")
                {
                    ColumnSet = new ColumnSet("workflowid", "name", "clientdata", "xaml", "statecode", "statuscode"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qeBr.Criteria.AddCondition("primaryentity", ConditionOperator.Equal, entityLogicalName);
                qeBr.Criteria.AddCondition("category", ConditionOperator.Equal, 2); // Business Rule
                qeBr.Criteria.AddCondition("statecode", ConditionOperator.Equal, 1); // Activated

                var brResp = _service.RetrieveMultiple(qeBr);
                foreach (var rule in brResp.Entities)
                {
                    string name = rule.GetAttributeValue<string>("name") ?? "Business Rule";
                    string clientData = rule.GetAttributeValue<string>("clientdata") ?? string.Empty;
                    string xaml = rule.GetAttributeValue<string>("xaml") ?? string.Empty;
                    string combined = clientData + " " + xaml;

                    if (string.IsNullOrWhiteSpace(targetFieldLogicalName))
                    {
                        // Check all known fields
                        foreach (var kvp in fieldDisplayNames)
                        {
                            if (combined.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                dependencies.Add(new FieldDependencyItem
                                {
                                    FieldLogicalName = kvp.Key,
                                    FieldDisplayName = kvp.Value,
                                    DependencyType = "Business Rule",
                                    ComponentName = name,
                                    TriggerOrEvent = "Client-Side Evaluation",
                                    ExecutionStageOrMode = "Client-Side Form",
                                    Details = "Referenced in Business Rule condition or action logic."
                                });
                            }
                        }
                    }
                    else
                    {
                        if (combined.IndexOf(targetFieldLogicalName, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string dispName = fieldDisplayNames.TryGetValue(targetFieldLogicalName!, out var dn) ? dn : targetFieldLogicalName!;
                            dependencies.Add(new FieldDependencyItem
                            {
                                FieldLogicalName = targetFieldLogicalName!,
                                FieldDisplayName = dispName,
                                DependencyType = "Business Rule",
                                ComponentName = name,
                                TriggerOrEvent = "Client-Side Evaluation",
                                ExecutionStageOrMode = "Client-Side Form",
                                Details = "Referenced in Business Rule condition or action logic."
                            });
                        }
                    }
                }
            }
            catch
            {
                // ignore permission/read errors on workflow
            }

            // 4. Plugin Steps (sdkmessageprocessingstep)
            try
            {
                var qePlugins = new QueryExpression("sdkmessageprocessingstep")
                {
                    ColumnSet = new ColumnSet("sdkmessageprocessingstepid", "name", "stage", "mode", "filteringattributes", "statecode"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qePlugins.Criteria.AddCondition("statecode", ConditionOperator.Equal, 0); // Enabled
                qePlugins.Criteria.AddCondition("filteringattributes", ConditionOperator.NotNull);

                // Join sdkmessagefilter to match entity
                var filterLink = qePlugins.AddLink("sdkmessagefilter", "sdkmessagefilterid", "sdkmessagefilterid");
                filterLink.EntityAlias = "filter";
                filterLink.LinkCriteria.AddCondition("primaryobjecttypecode", ConditionOperator.Equal, entityLogicalName);

                var pluginResp = _service.RetrieveMultiple(qePlugins);
                foreach (var step in pluginResp.Entities)
                {
                    string stepName = step.GetAttributeValue<string>("name") ?? "Plugin Step";
                    string filterAttrs = step.GetAttributeValue<string>("filteringattributes") ?? string.Empty;
                    int stageVal = step.GetAttributeValue<OptionSetValue>("stage")?.Value ?? 40;
                    int modeVal = step.GetAttributeValue<OptionSetValue>("mode")?.Value ?? 0;

                    string stageName = stageVal switch
                    {
                        10 => "Pre-Validation (10)",
                        20 => "Pre-Operation (20)",
                        40 => "Post-Operation (40)",
                        _ => $"Stage {stageVal}"
                    };
                    string modeName = modeVal == 0 ? "Synchronous" : "Asynchronous";

                    var attrList = filterAttrs.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                              .Select(a => a.Trim())
                                              .ToList();

                    if (!string.IsNullOrWhiteSpace(targetFieldLogicalName))
                    {
                        if (attrList.Contains(targetFieldLogicalName, StringComparer.OrdinalIgnoreCase))
                        {
                            string dispName = fieldDisplayNames.TryGetValue(targetFieldLogicalName!, out var dn) ? dn : targetFieldLogicalName!;
                            dependencies.Add(new FieldDependencyItem
                            {
                                FieldLogicalName = targetFieldLogicalName!,
                                FieldDisplayName = dispName,
                                DependencyType = "Plugin Step",
                                ComponentName = stepName,
                                TriggerOrEvent = "Update (Filtered)",
                                ExecutionStageOrMode = $"{modeName} {stageName}",
                                Details = $"Triggered on update of '{targetFieldLogicalName}'."
                            });
                        }
                    }
                    else
                    {
                        foreach (var attr in attrList)
                        {
                            string dispName = fieldDisplayNames.TryGetValue(attr, out var dn) ? dn : attr;
                            dependencies.Add(new FieldDependencyItem
                            {
                                FieldLogicalName = attr,
                                FieldDisplayName = dispName,
                                DependencyType = "Plugin Step",
                                ComponentName = stepName,
                                TriggerOrEvent = "Update (Filtered)",
                                ExecutionStageOrMode = $"{modeName} {stageName}",
                                Details = $"Triggered on update of '{attr}'."
                            });
                        }
                    }
                }
            }
            catch
            {
                // ignore plugin read errors
            }

            // 5. Classic Workflows (category = 0)
            try
            {
                var qeWf = new QueryExpression("workflow")
                {
                    ColumnSet = new ColumnSet("workflowid", "name", "mode", "triggeronupdateattributelist"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qeWf.Criteria.AddCondition("primaryentity", ConditionOperator.Equal, entityLogicalName);
                qeWf.Criteria.AddCondition("category", ConditionOperator.Equal, 0); // Workflow
                qeWf.Criteria.AddCondition("statecode", ConditionOperator.Equal, 1); // Activated
                qeWf.Criteria.AddCondition("triggeronupdateattributelist", ConditionOperator.NotNull);

                var wfResp = _service.RetrieveMultiple(qeWf);
                foreach (var wf in wfResp.Entities)
                {
                    string wfName = wf.GetAttributeValue<string>("name") ?? "Workflow";
                    int modeVal = wf.GetAttributeValue<OptionSetValue>("mode")?.Value ?? 0;
                    string modeStr = modeVal == 0 ? "Background (Async)" : "Real-time (Sync)";
                    string updateList = wf.GetAttributeValue<string>("triggeronupdateattributelist") ?? string.Empty;

                    var attrList = updateList.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                                             .Select(a => a.Trim())
                                             .ToList();

                    if (!string.IsNullOrWhiteSpace(targetFieldLogicalName))
                    {
                        if (attrList.Contains(targetFieldLogicalName, StringComparer.OrdinalIgnoreCase))
                        {
                            string dispName = fieldDisplayNames.TryGetValue(targetFieldLogicalName!, out var dn) ? dn : targetFieldLogicalName!;
                            dependencies.Add(new FieldDependencyItem
                            {
                                FieldLogicalName = targetFieldLogicalName!,
                                FieldDisplayName = dispName,
                                DependencyType = "Workflow",
                                ComponentName = wfName,
                                TriggerOrEvent = "Update Trigger",
                                ExecutionStageOrMode = modeStr,
                                Details = $"Workflow triggers when '{targetFieldLogicalName}' changes."
                            });
                        }
                    }
                    else
                    {
                        foreach (var attr in attrList)
                        {
                            string dispName = fieldDisplayNames.TryGetValue(attr, out var dn) ? dn : attr;
                            dependencies.Add(new FieldDependencyItem
                            {
                                FieldLogicalName = attr,
                                FieldDisplayName = dispName,
                                DependencyType = "Workflow",
                                ComponentName = wfName,
                                TriggerOrEvent = "Update Trigger",
                                ExecutionStageOrMode = modeStr,
                                Details = $"Workflow triggers when '{attr}' changes."
                            });
                        }
                    }
                }
            }
            catch
            {
                // ignore workflow read errors
            }

            return dependencies;
        }
    }
}
