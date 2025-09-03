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
using Microsoft.Extensions.Options;
using System.Collections.Generic;

namespace MyWebApp.Pages
{
    public class editInvoiceModel : PageModel
    {
		RequestProcessor2 rp = null;
		string ticket = null;
		public void OnGet()
		{
			ViewData["output"] = "<QBXML></QBXML>";
			string ListIDString = Request.Query["TxnID"];
			if (ListIDString == null || ListIDString.Length < 1) { return; }
            rp = new RequestProcessor2();
            rp.OpenConnection("Hmm", "OrdrTakr QuickBooks Desktop Integration");
            ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);
            string response = search(ListIDString);


			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("InvoiceQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string statusCode = rsAttributes.GetNamedItem("statusCode").Value;
			Console.WriteLine(statusCode);
			if (statusCode != "0")
			{
				//var doc = XDocument.Parse(response);
				ViewData["output"] = response;
				return;
			}

			XmlNodeList custInfo = qbXMLMsgsRsNodeList.Item(0).ChildNodes;
			if (custInfo.Count < 1)
			{
				return;
			}
			Console.WriteLine(custInfo.Count);
			XmlNodeList custRetNodeList = custInfo.Item(0).ChildNodes;
			string EditSequenceString = "";
			foreach (XmlNode custEles in custRetNodeList)
			{
				if (custEles.Name == "EditSequence")
				{
					//Console.WriteLine(custEles.Name + " - " + custEles.InnerText);
					EditSequenceString = custEles.InnerText;
					break;
				}
			}


			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"6.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("InvoiceModRq");
			qbXMLMsgsRq.AppendChild(custAddRq);
			custAddRq.SetAttribute("requestID", "0");

			XmlElement custAdd = inputXMLDoc.CreateElement("InvoiceMod");
			custAddRq.AppendChild(custAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("TxnID");
			custAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/InvoiceModRq/InvoiceMod/TxnID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			custAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/InvoiceModRq/InvoiceMod/EditSequence").InnerText = EditSequenceString;


			

			

			string TxnDate = Request.Query["TxnDate"];
			if (TxnDate != null && TxnDate.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = TxnDate;
			}
			string Memo = Request.Query["Memo"];
			if (Memo != null && Memo.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = Memo;
			}


			



			string input = inputXMLDoc.OuterXml;

			Console.WriteLine(input);
			//step3: do the qbXMLRP request

			try
			{

				response = rp.ProcessRequest(ticket, input);

			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				// var message = XDocument.Parse(ex.Message);
				Console.WriteLine(ex);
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
			Console.WriteLine(response);

			var doc = XDocument.Parse(response);
			ViewData["output"] = doc;
		}
		public string search(string ListID)
		{
			string input = "<?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><InvoiceQueryRq requestID=\"2\"><TxnID>" + ListID + "</TxnID></InvoiceQueryRq></QBXMLMsgsRq></QBXML>";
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
			var doc = XDocument.Parse(response);
			ViewData["output"] = doc;
			return response;
		}
	}
}
