using System;
using System.Collections.Generic;
using System.Xml.Linq;
using FormJavaScriptEventInspector.Models;

namespace FormJavaScriptEventInspector.Services
{
    public class FormXmlParserService
    {
        public List<FormEventItem> ParseFormEvents(string formXml, Dictionary<string, string>? fieldDisplayNames = null)
        {
            var events = new List<FormEventItem>();
            if (string.IsNullOrWhiteSpace(formXml)) return events;

            try
            {
                var doc = XDocument.Parse(formXml);

                // 1. Form-level events (<form><events><event ...>)
                var formLevelEvents = doc.Root?.Element("events")?.Elements("event");
                if (formLevelEvents != null)
                {
                    foreach (var evt in formLevelEvents)
                    {
                        ExtractEventHandlers(evt, "Form", "Form", "Form Level", events);
                    }
                }

                // 2. Tab-level events (<tabs><tab name="..."><events>)
                var tabs = doc.Descendants("tab");
                foreach (var tab in tabs)
                {
                    string tabName = tab.Attribute("name")?.Value ?? "Unnamed Tab";
                    string tabLabel = tab.Element("labels")?.Element("label")?.Attribute("description")?.Value ?? tabName;
                    var tabEvents = tab.Element("events")?.Elements("event");
                    if (tabEvents != null)
                    {
                        foreach (var evt in tabEvents)
                        {
                            ExtractEventHandlers(evt, "Tab", tabName, $"Tab: {tabLabel}", events);
                        }
                    }
                }

                // 3. Control / Field-level events (<control id="telephone1"><events>)
                var controls = doc.Descendants("control");
                foreach (var ctrl in controls)
                {
                    string ctrlId = ctrl.Attribute("id")?.Value ?? ctrl.Attribute("datafieldname")?.Value ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(ctrlId)) continue;

                    var ctrlEvents = ctrl.Element("events")?.Elements("event");
                    if (ctrlEvents != null)
                    {
                        string fieldDisplayName = ctrlId;
                        if (fieldDisplayNames != null && fieldDisplayNames.TryGetValue(ctrlId, out var dn))
                        {
                            fieldDisplayName = dn;
                        }

                        foreach (var evt in ctrlEvents)
                        {
                            ExtractEventHandlers(evt, "Field", ctrlId, fieldDisplayName, events);
                        }
                    }
                }

                // 4. Header controls (<header><rows><row><cell><control...>)
                var headerControls = doc.Descendants("header").Descendants("control");
                foreach (var ctrl in headerControls)
                {
                    string ctrlId = ctrl.Attribute("id")?.Value ?? ctrl.Attribute("datafieldname")?.Value ?? string.Empty;
                    if (string.IsNullOrWhiteSpace(ctrlId)) continue;

                    var ctrlEvents = ctrl.Element("events")?.Elements("event");
                    if (ctrlEvents != null)
                    {
                        string fieldDisplayName = ctrlId;
                        if (fieldDisplayNames != null && fieldDisplayNames.TryGetValue(ctrlId, out var dn))
                        {
                            fieldDisplayName = dn;
                        }

                        foreach (var evt in ctrlEvents)
                        {
                            ExtractEventHandlers(evt, "Header Field", ctrlId, fieldDisplayName, events);
                        }
                    }
                }
            }
            catch
            {
                // Return whatever events were successfully extracted
            }

            return events;
        }

        public List<string> ParseFormLibraries(string formXml)
        {
            var libraries = new List<string>();
            if (string.IsNullOrWhiteSpace(formXml)) return libraries;

            try
            {
                var doc = XDocument.Parse(formXml);
                var libElements = doc.Descendants("formLibraries").Descendants("Library");
                foreach (var lib in libElements)
                {
                    string name = lib.Attribute("name")?.Value ?? string.Empty;
                    if (!string.IsNullOrWhiteSpace(name) && !libraries.Contains(name))
                    {
                        libraries.Add(name);
                    }
                }
            }
            catch
            {
                // ignore XML parsing errors
            }

            return libraries;
        }

        private static void ExtractEventHandlers(
            XElement eventElem,
            string scope,
            string targetName,
            string targetDisplayName,
            List<FormEventItem> list)
        {
            string eventName = eventElem.Attribute("name")?.Value ?? "Event";
            var handlers = eventElem.Descendants("Handler");

            foreach (var h in handlers)
            {
                string funcName = h.Attribute("functionName")?.Value ?? string.Empty;
                string libName = h.Attribute("libraryName")?.Value ?? string.Empty;
                bool passContext = string.Equals(h.Attribute("passExecutionContext")?.Value, "true", StringComparison.OrdinalIgnoreCase);
                bool enabled = !string.Equals(h.Attribute("enabled")?.Value, "false", StringComparison.OrdinalIgnoreCase);
                string parameters = h.Attribute("parameters")?.Value ?? string.Empty;

                list.Add(new FormEventItem
                {
                    Scope = scope,
                    TargetName = targetName,
                    TargetDisplayName = targetDisplayName,
                    EventType = FormatEventName(eventName),
                    FunctionName = funcName,
                    LibraryName = libName,
                    PassExecutionContext = passContext,
                    IsEnabled = enabled,
                    Parameters = parameters
                });
            }
        }

        private static string FormatEventName(string raw)
        {
            return raw.ToLowerInvariant() switch
            {
                "onload" => "OnLoad",
                "onsave" => "OnSave",
                "onchange" => "OnChange",
                "tabstatechange" => "TabStateChange",
                "onrecordselect" => "OnRecordSelect",
                _ => raw
            };
        }
    }
}
