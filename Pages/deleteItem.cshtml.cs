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
using System.Diagnostics;
using System.Collections.Specialized;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MyWebApp.Pages
{
    public class deleteItemModel : PageModel
    {
        public void OnGet()
        {
			ViewData["output"] = "";
			string ListIDNumber = Request.Query["ListID"];
			if (ListIDNumber == null || ListIDNumber.Length < 1) { return; }
			// ViewData["output"]

			// http://localhost:5269/deleteItem?listID=80000026-1690231431
			string response = search( ListIDNumber );
			//Console.WriteLine( response );



			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("ItemQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string statusCode = rsAttributes.GetNamedItem("statusCode").Value;
			//Console.WriteLine(statusCode);
			if (statusCode != "0")
			{
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				return;
			}


			XmlNodeList custInfo = qbXMLMsgsRsNodeList.Item(0).ChildNodes;
			string type = custInfo.Item(0).Name;
			type = type.Substring(0, type.Length - 3);
			delete( ListIDNumber , type );
		}
		public string search(string ListIDNumber)
		{
			
			string input  = "<?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemQueryRq requestID=\"2\"><ListID >" + ListIDNumber + "</ListID></ItemQueryRq></QBXMLMsgsRq></QBXML>";
			

			//80000026-1690231431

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

			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				//var message = XDocument.Parse(ex.Message);
				//ViewData["output"] = ex.Message;
				return ex.Message;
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
			//var doc = XDocument.Parse(response);
			//ViewData["output"] = doc;
			return response;
		}
		public void delete(string ListIDNumber, string Type)
		{
			


			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"9.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement ListDelRq = inputXMLDoc.CreateElement("ListDelRq");
			qbXMLMsgsRq.AppendChild(ListDelRq);

			XmlElement ListDelType = inputXMLDoc.CreateElement("ListDelType");
			ListDelRq.AppendChild(ListDelType);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ListDelRq/ListDelType").InnerText = Type;

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ListDelRq.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ListDelRq/ListID").InnerText = ListIDNumber;

			string input = inputXMLDoc.OuterXml;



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
				//Console.WriteLine("COM Error Description = " + ex.Message, "COM error");
				var message = XDocument.Parse(ex.Message);
				ViewData["output"] = message;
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
			ViewData["output"] = doc;
        }
    }
}
