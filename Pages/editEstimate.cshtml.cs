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
    public class editEstimateModel : PageModel
    {
        RequestProcessor2 rp = null;
        string ticket = null;
        public void OnGet()
        {
			ViewData["output"] = "";
			string ListIDString = Request.Query["TxnID"];
			if (ListIDString == null || ListIDString.Length < 1 ) { return; }
            rp = new RequestProcessor2();
            rp.OpenConnection("Hmm", "OrdrTakr QuickBooks Desktop Integration");
            ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);

            string response = search(ListIDString);

			
			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("EstimateQueryRs");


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
			XmlElement custAddRq = inputXMLDoc.CreateElement("EstimateModRq");
			qbXMLMsgsRq.AppendChild(custAddRq);
			custAddRq.SetAttribute("requestID", "0");

			XmlElement custAdd = inputXMLDoc.CreateElement("EstimateMod");
			custAddRq.AppendChild(custAdd);

			XmlElement TxnID = inputXMLDoc.CreateElement("TxnID");
			custAdd.AppendChild(TxnID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/EstimateModRq/EstimateMod/TxnID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			custAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/EstimateModRq/EstimateMod/EditSequence").InnerText = EditSequenceString;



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

			/*
			// Multiple Here
			// 2048 the longest url can be
			string ItemListID = Request.Query["ItemListID"];
			string ItemQuantity = Request.Query["ItemQuantity"];
			var ItemListIDArray = ItemListID.Split(',');
			var ItemQuantityArray = ItemQuantity.Split(',');
			int y = ItemListIDArray.Length;
			for (int x = 0; x < y; x++)
			{
				XmlElement EstimateLineAdd = inputXMLDoc.CreateElement("EstimateLineAdd");
				custAdd.AppendChild(EstimateLineAdd);
				XmlElement ItemRef = inputXMLDoc.CreateElement("ItemRef");
				EstimateLineAdd.AppendChild(ItemRef);

				ItemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ItemListIDArray[x];
				EstimateLineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = ItemQuantityArray[x];

			}
			*/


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
				ViewData["output"] = ex;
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
		public string search ( string ListID)
		{
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"12.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement CustomerQueryRq = inputXMLDoc.CreateElement("EstimateQueryRq");
            qbXMLMsgsRq.AppendChild(CustomerQueryRq);

            string TxnID = Request.Query["TxnID"];
            if (TxnID != null && TxnID.Length > 0)
            {
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = TxnID;
            }
            else
            {
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = "TxnID";
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = "TxnDate";
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = "CustomerRef";
            }

            string input = inputXMLDoc.OuterXml;

			string response = null;
			try
			{
				
				response = rp.ProcessRequest(ticket, input);
				
			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				//var message = XDocument.Parse(ex.Message);
				ViewData["output"] = ex.Message;
				return ex.Message;
			}
			
			var doc = XDocument.Parse(response);
			ViewData["output"] = doc;
			return response;
		}
    }
}
