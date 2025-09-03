using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Interop.QBXMLRP2;
using System.Web;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.AccessControl;
using System.Text;
using System.Net;
using System.Xml.Serialization;

namespace MyWebApp.Pages
{

    public class messageModel : PageModel
    {
        public ActionResult XmlContent()
        {
            string xml = @"<profile>
                     
                   </profile>";
            return Content(xml, "text/xml");
        }
        public void OnGet()
        {
			string input = "<?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><CustomerMsgQueryRq requestID=\"2\"></CustomerMsgQueryRq></QBXMLMsgsRq></QBXML>";
			Console.WriteLine(input);
			//step3: do the qbXMLRP request
			RequestProcessor2 rp = null;
			string ticket = null;
			string response = null;
			try
			{
				rp = new RequestProcessor2();
				rp.OpenConnection("Hmm", "OrdrTakr QuickBooks Desktop Integration");
				ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);
				response = rp.ProcessRequest(ticket, input);

			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				//var message = XDocument.Parse(ex.Message);
				ViewData["output"] = ex.Message;
				return;
			}
			finally
			{
				if (ticket != null)
				{
					rp.EndSession(ticket);
				}
				if (rp != null)
				{
					rp.CloseConnection();
				}
			};
					var doc = XDocument.Parse(response);

		// Convert XML to JSON
		var jsonObject = ConvertXmlToJson(doc);
		var jsonString = JsonSerializer.Serialize(jsonObject, new JsonSerializerOptions { WriteIndented = true });

		Response.Clear();
		Response.ContentType = "application/json";
		
		ViewData["output"] = jsonString;
			

		}
        public string ToXML()
        {
            using (var stringwriter = new System.IO.StringWriter())
            {
                var serializer = new XmlSerializer(this.GetType());
                serializer.Serialize(stringwriter, this);
                return stringwriter.ToString();
            }
        }

        private object ConvertXmlToJson(XDocument doc)
        {
            return ConvertXElementToObject(doc.Root);
        }

        private object ConvertXElementToObject(XElement element)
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
