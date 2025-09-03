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
using System.Net.Sockets;

namespace MyWebApp.Pages
{
    public class editMessageModel : PageModel
    {
		RequestProcessor2 rp = null;
		string ticket = null;

		public void OnGet()
        {
			string Name = Request.Query["Name"];
			Name = "Message Change";
			if (Name == null || Name.Length < 1) { return; }
			string listID = Request.Query["ListID"];
			listID = "80000006-1690286596";
			if (listID == null || listID.Length < 1) { return; }

			string response = search(listID);

			Console.WriteLine(response);
			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("CustomerMsgQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string statusCode = rsAttributes.GetNamedItem("statusCode").Value;
			//Console.WriteLine(statusCode);
			if (statusCode != "0")
			{
				var stuff = XDocument.Parse(response);
				ViewData["output"] = stuff;
				return;
			}
			XmlNodeList custInfo = qbXMLMsgsRsNodeList.Item(0).ChildNodes;
			string type = custInfo.Item(0).Name;
			type = type.Substring(0, type.Length - 3);

			if (custInfo.Count < 1)
			{
				return;
			}
			Console.WriteLine(custInfo.Count);
			XmlNodeList custRetNodeList = custInfo.Item(0).ChildNodes;
			string EditSequence = "";
			foreach (XmlNode custEles in custRetNodeList)
			{
				if (custEles.Name == "EditSequence")
				{
					//Console.WriteLine(custEles.Name + " - " + custEles.InnerText);
					EditSequence = custEles.InnerText;
					break;
				}
			}


		


			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("CustomerMsgMoqRq");
			qbXMLMsgsRq.AppendChild(custAddRq);


			XmlElement custAdd = inputXMLDoc.CreateElement("CustomerMsgMod");
			custAddRq.AppendChild(custAdd);


			custAdd.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = listID;
			custAdd.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = EditSequence;
			custAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;

			string input = inputXMLDoc.OuterXml;

			Console.WriteLine(input);
			try
			{
				
				
				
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
			ViewData["output"] = doc;

		}

		public string search(string ListIDNumber)
		{

			string input = "<?qbxml version=\"16.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><CustomerMsgQueryRq requestID=\"2\"><ListID >" + ListIDNumber + "</ListID></CustomerMsgQueryRq></QBXMLMsgsRq></QBXML>";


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

			//var doc = XDocument.Parse(response);
			//ViewData["output"] = doc;
			return response;
		}
	}
}
