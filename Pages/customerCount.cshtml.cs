using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Xml;
using System.Xml.Linq;
using Interop.QBXMLRP2;
using System.Web;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MyWebApp.Pages
{
    public class customerCountModel : PageModel
    {
        public void OnGet()
        {
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"4.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "continueOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("CustomerQueryRq");
			qbXMLMsgsRq.AppendChild(custAddRq);
			custAddRq.SetAttribute("requestID", "0");
			custAddRq.SetAttribute("metaData", "MetaDataOnly");

			string input = inputXMLDoc.OuterXml;

			//Console.WriteLine(input);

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
				//ViewData["output"] = response;
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				
			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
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
			
		}
    }
}
