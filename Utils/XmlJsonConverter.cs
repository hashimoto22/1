using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

namespace MyWebApp.Utils
{
    public static class XmlJsonConverter
    {
        public static object ConvertXmlToJson(XDocument doc)
        {
            return ConvertXElementToObject(doc.Root);
        }

        public static string ConvertXmlToJsonString(XDocument doc, bool writeIndented = true)
        {
            var jsonObject = ConvertXmlToJson(doc);
            return JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = writeIndented });
        }

        private static object ConvertXElementToObject(XElement element)
        {
            if (element == null) return null;

            var result = new Dictionary<string, object>();

            // Add attributes if any
            foreach (var attr in element.Attributes())
            {
                result["@" + attr.Name.LocalName] = attr.Value;
            }

            // Group child elements by name
            var childGroups = element.Elements().GroupBy(e => e.Name.LocalName);

            foreach (var group in childGroups)
            {
                var groupList = group.ToList();
                if (groupList.Count == 1)
                {
                    var child = groupList[0];
                    if (!child.HasElements && child.Attributes().Count() == 0)
                    {
                        // Simple text element
                        result[child.Name.LocalName] = child.Value;
                    }
                    else
                    {
                        // Complex element
                        result[child.Name.LocalName] = ConvertXElementToObject(child);
                    }
                }
                else
                {
                    // Multiple elements with same name - create array
                    result[group.Key] = groupList.Select(e => ConvertXElementToObject(e)).ToArray();
                }
            }

            // If element has only text content and no attributes/children
            if (!element.HasElements && element.Attributes().Count() == 0 && !string.IsNullOrEmpty(element.Value))
            {
                return element.Value;
            }

            // If element has text content and attributes/children
            if (!string.IsNullOrWhiteSpace(element.Value) && element.HasElements)
            {
                result["#text"] = element.Value;
            }

            return result.Count == 0 ? element.Value : result;
        }
    }
}
