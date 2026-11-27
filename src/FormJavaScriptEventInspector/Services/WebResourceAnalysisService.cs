using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using FormJavaScriptEventInspector.Models;

namespace FormJavaScriptEventInspector.Services
{
    public class WebResourceAnalysisService
    {
        private readonly IOrganizationService _service;

        // Regex patterns to capture functions in JS files
        private static readonly Regex FunctionDeclRegex = new Regex(
            @"(?:function\s+([a-zA-Z0-9_$]+)\s*\(|([a-zA-Z0-9_$]+)\s*[:=]\s*(?:async\s+)?function\s*\(|([a-zA-Z0-9_$]+)\s*[:=]\s*(?:async\s+)?\([^)]*\)\s*=>|window\.([a-zA-Z0-9_$]+)\s*=)",
            RegexOptions.Compiled);

        // Regex patterns to identify deprecated legacy APIs
        private static readonly Regex DeprecatedApiRegex = new Regex(
            @"\b(Xrm\.Page(?:\.[a-zA-Z0-9_$]+)+)",
            RegexOptions.Compiled);

        public WebResourceAnalysisService(IOrganizationService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        public Dictionary<string, WebResourceCodeItem> FetchAndAnalyzeWebResources(IEnumerable<string> libraryNames)
        {
            var results = new Dictionary<string, WebResourceCodeItem>(StringComparer.OrdinalIgnoreCase);
            var namesList = libraryNames.Where(n => !string.IsNullOrWhiteSpace(n)).Distinct().ToList();
            if (namesList.Count == 0) return results;

            // Query Dataverse for web resources (chunks of 50)
            for (int i = 0; i < namesList.Count; i += 50)
            {
                var chunk = namesList.Skip(i).Take(50).ToArray();
                var qe = new QueryExpression("webresource")
                {
                    ColumnSet = new ColumnSet("webresourceid", "name", "displayname", "content", "webresourcetype"),
                    Criteria = new FilterExpression(LogicalOperator.And)
                };
                qe.Criteria.AddCondition("name", ConditionOperator.In, (object[])chunk);

                var response = _service.RetrieveMultiple(qe);
                foreach (var entity in response.Entities)
                {
                    string name = entity.GetAttributeValue<string>("name") ?? string.Empty;
                    string displayName = entity.GetAttributeValue<string>("displayname") ?? name;
                    string contentB64 = entity.GetAttributeValue<string>("content") ?? string.Empty;

                    string jsCode = string.Empty;
                    if (!string.IsNullOrEmpty(contentB64))
                    {
                        try
                        {
                            byte[] bytes = Convert.FromBase64String(contentB64);
                            jsCode = Encoding.UTF8.GetString(bytes);
                        }
                        catch
                        {
                            jsCode = "// Failed to decode Base64 web resource payload.";
                        }
                    }

                    var item = AnalyzeJavaScriptCode(name, displayName, jsCode, entity.Id);
                    results[name] = item;
                }
            }

            // For any requested library not found in Dataverse
            foreach (var requestedName in namesList)
            {
                if (!results.ContainsKey(requestedName))
                {
                    results[requestedName] = new WebResourceCodeItem
                    {
                        Name = requestedName,
                        DisplayName = requestedName,
                        ExistsInOrg = false,
                        ContentJavaScript = "// ❌ ERROR: Web Resource does not exist in Dataverse environment!"
                    };
                }
            }

            return results;
        }

        public WebResourceCodeItem AnalyzeJavaScriptCode(string name, string displayName, string jsCode, Guid id)
        {
            var item = new WebResourceCodeItem
            {
                Id = id,
                Name = name,
                DisplayName = displayName,
                ContentJavaScript = jsCode,
                LineCount = jsCode.Split('\n').Length,
                ExistsInOrg = true
            };

            // Discover all declared functions
            var matches = FunctionDeclRegex.Matches(jsCode);
            var funcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (Match m in matches)
            {
                for (int g = 1; g < m.Groups.Count; g++)
                {
                    if (m.Groups[g].Success && !string.IsNullOrWhiteSpace(m.Groups[g].Value))
                    {
                        funcs.Add(m.Groups[g].Value.Trim());
                        break;
                    }
                }
            }
            item.DiscoveredFunctions = funcs.OrderBy(f => f).ToList();

            // Detect deprecated Xrm.Page references
            var depMatches = DeprecatedApiRegex.Matches(jsCode);
            var depCalls = new HashSet<string>();
            foreach (Match m in depMatches)
            {
                if (m.Success) depCalls.Add(m.Value);
            }
            item.DeprecatedCalls = depCalls.OrderBy(c => c).ToList();

            return item;
        }

        public void EvaluateEventHealth(
            List<FormEventItem> events,
            Dictionary<string, WebResourceCodeItem> webResources)
        {
            foreach (var ev in events)
            {
                if (string.IsNullOrWhiteSpace(ev.LibraryName))
                {
                    ev.HealthStatus = "⚠️ No Library Specified";
                    ev.HealthDetails = "Handler does not specify a JavaScript Web Resource library.";
                    continue;
                }

                if (!webResources.TryGetValue(ev.LibraryName, out var wr) || !wr.ExistsInOrg)
                {
                    ev.HealthStatus = "❌ Missing Web Resource";
                    ev.HealthDetails = $"Web Resource '{ev.LibraryName}' does not exist in this Dataverse environment.";
                    continue;
                }

                // Check function existence in library
                // Note: FunctionName might be namespaced, e.g. "MyNamespace.onLoad" or bare "onLoad"
                string bareFunc = ev.FunctionName.Contains(".") 
                    ? ev.FunctionName.Substring(ev.FunctionName.LastIndexOf('.') + 1) 
                    : ev.FunctionName;

                bool funcFound = wr.DiscoveredFunctions.Contains(bareFunc, StringComparer.OrdinalIgnoreCase) ||
                                 wr.ContentJavaScript.IndexOf(ev.FunctionName, StringComparison.OrdinalIgnoreCase) >= 0;

                if (!string.IsNullOrEmpty(ev.FunctionName) && !funcFound)
                {
                    ev.HealthStatus = "❌ Missing Function";
                    ev.HealthDetails = $"Function '{ev.FunctionName}' was not found in JavaScript code of '{ev.LibraryName}'.";
                    continue;
                }

                if (!ev.PassExecutionContext)
                {
                    ev.HealthStatus = "⚠️ No Execution Context";
                    ev.HealthDetails = "Handler does not pass executionContext. Recommended to enable for modern UCI formContext support.";
                    continue;
                }

                ev.HealthStatus = "✓ Healthy";
                ev.HealthDetails = $"Verified in '{ev.LibraryName}' with execution context passed.";
            }
        }
    }
}
