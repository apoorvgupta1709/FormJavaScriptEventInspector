using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Metadata;
using Microsoft.Xrm.Sdk.Query;
using FormJavaScriptEventInspector.Models;

namespace FormJavaScriptEventInspector.Services
{
    public class EntityMetadataItem
    {
        public string LogicalName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool IsCustom { get; set; }

        public override string ToString() => $"{DisplayName} ({LogicalName})";
    }

    public class FormInspectionEngine
    {
        private readonly IOrganizationService _service;
        private readonly FormXmlParserService _formXmlParser;
        private readonly WebResourceAnalysisService _webResourceService;
        private readonly FieldDependencyInspectorService _dependencyService;

        public FormInspectionEngine(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _formXmlParser = new FormXmlParserService();
            _webResourceService = new WebResourceAnalysisService(service);
            _dependencyService = new FieldDependencyInspectorService(service);
        }

        public List<EntityMetadataItem> RetrieveAllEntities(Action<int, string>? progress = null)
        {
            progress?.Invoke(20, "Loading Dataverse tables...");

            var req = new RetrieveAllEntitiesRequest
            {
                EntityFilters = EntityFilters.Entity,
                RetrieveAsIfPublished = true
            };

            var resp = (RetrieveAllEntitiesResponse)_service.Execute(req);
            var results = new List<EntityMetadataItem>();

            if (resp.EntityMetadata != null)
            {
                foreach (var em in resp.EntityMetadata)
                {
                    if (em.IsPrivate == true) continue;

                    string dispName = em.DisplayName?.UserLocalizedLabel?.Label 
                                      ?? em.SchemaName 
                                      ?? em.LogicalName;

                    results.Add(new EntityMetadataItem
                    {
                        LogicalName = em.LogicalName,
                        DisplayName = dispName,
                        IsCustom = em.IsCustomEntity ?? false
                    });
                }
            }

            return results.OrderBy(e => e.DisplayName).ToList();
        }

        public List<FormItem> RetrieveFormsForEntity(string entityLogicalName)
        {
            var results = new List<FormItem>();

            var qe = new QueryExpression("systemform")
            {
                ColumnSet = new ColumnSet("formid", "name", "type", "formxml", "objecttypecode"),
                Criteria = new FilterExpression(LogicalOperator.And)
            };
            qe.Criteria.AddCondition("objecttypecode", ConditionOperator.Equal, entityLogicalName);
            // type 2 = Main, type 7 = Quick Create, type 6 = Quick View, type 8 = Dialog
            qe.Criteria.AddCondition("type", ConditionOperator.In, 2, 7, 6, 8, 12);
            qe.Orders.Add(new OrderExpression("name", OrderType.Ascending));

            var resp = _service.RetrieveMultiple(qe);
            foreach (var entity in resp.Entities)
            {
                int typeVal = entity.GetAttributeValue<OptionSetValue>("type")?.Value ?? 2;
                string typeDesc = typeVal switch
                {
                    2 => "Main",
                    7 => "Quick Create",
                    6 => "Quick View",
                    8 => "Dialog",
                    12 => "Card",
                    _ => $"Type {typeVal}"
                };

                results.Add(new FormItem
                {
                    FormId = entity.Id,
                    FormName = entity.GetAttributeValue<string>("name") ?? "Untitled Form",
                    FormType = typeDesc,
                    EntityLogicalName = entityLogicalName,
                    FormXml = entity.GetAttributeValue<string>("formxml") ?? string.Empty
                });
            }

            return results;
        }

        public Dictionary<string, string> RetrieveAttributesForEntity(string entityLogicalName)
        {
            var attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var req = new RetrieveEntityRequest
            {
                LogicalName = entityLogicalName,
                EntityFilters = EntityFilters.Attributes,
                RetrieveAsIfPublished = true
            };

            var resp = (RetrieveEntityResponse)_service.Execute(req);
            if (resp.EntityMetadata?.Attributes != null)
            {
                foreach (var attr in resp.EntityMetadata.Attributes)
                {
                    string disp = attr.DisplayName?.UserLocalizedLabel?.Label 
                                  ?? attr.SchemaName 
                                  ?? attr.LogicalName;
                    attributes[attr.LogicalName] = disp;
                }
            }

            return attributes;
        }

        public FormInspectionResult RunInspection(
            string entityLogicalName,
            string entityDisplayName,
            FormItem selectedForm,
            string? targetFieldFilter,
            Dictionary<string, string> fieldDisplayNames,
            Action<int, string>? progress = null)
        {
            var result = new FormInspectionResult
            {
                EntityLogicalName = entityLogicalName,
                EntityDisplayName = entityDisplayName,
                FormName = selectedForm.FormName,
                FormId = selectedForm.FormId
            };

            // 1. Parse Form XML for Event Handlers
            progress?.Invoke(20, "Parsing FormXML for OnLoad, OnSave, OnChange, and Tab events...");
            var events = _formXmlParser.ParseFormEvents(selectedForm.FormXml, fieldDisplayNames);
            var libraries = _formXmlParser.ParseFormLibraries(selectedForm.FormXml);

            // Also add any libraries directly referenced in events
            foreach (var ev in events)
            {
                if (!string.IsNullOrWhiteSpace(ev.LibraryName) && !libraries.Contains(ev.LibraryName))
                {
                    libraries.Add(ev.LibraryName);
                }
            }

            // 2. Fetch and Analyze Web Resource JavaScript payloads
            progress?.Invoke(45, $"Auditing {libraries.Count} JavaScript Web Resources...");
            var webResources = _webResourceService.FetchAndAnalyzeWebResources(libraries);
            result.WebResources = webResources.Values.ToList();

            // 3. Cross-reference Event Handlers against Discovered Functions
            progress?.Invoke(65, "Validating function existence and execution context...");
            _webResourceService.EvaluateEventHealth(events, webResources);
            result.Events = events;

            // 4. Inspect 360° Field Dependencies across Form, Scripts, Business Rules, Plugins, Workflows
            progress?.Invoke(80, "Auditing 360° Field Dependencies (Business Rules, Plugins, Workflows)...");
            var dependencies = _dependencyService.InspectFieldDependencies(
                entityLogicalName: entityLogicalName,
                targetFieldLogicalName: targetFieldFilter,
                formEvents: events,
                webResources: webResources,
                fieldDisplayNames: fieldDisplayNames);
            result.FieldDependencies = dependencies;

            // 5. Aggregate Alerts
            result.GhostOrMissingAlerts = events.Count(e => e.HealthStatus.StartsWith("❌"));
            result.DeprecatedApiAlerts = webResources.Values.Sum(w => w.DeprecatedCalls.Count);

            progress?.Invoke(100, $"Inspection complete. Found {events.Count} events, {dependencies.Count} field dependencies.");
            return result;
        }
    }
}
