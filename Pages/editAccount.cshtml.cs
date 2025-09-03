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

namespace MyWebApp.Pages
{
    public class editAccountModel : PageModel
    {
		RequestProcessor2 rp = null;
		string ticket = null;

		public void OnGet()
		{
			ViewData["output"] = "";

			string ListID = Request.Query["ListID"];
			
			if (ListID == null || ListID.Length < 1) { return; }
			rp = new RequestProcessor2();
			rp.OpenConnection("Hmm", "OrdrTakr QuickBooks Desktop Integration");
			ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);

			string response = getEditNumber(ListID);

			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("AccountQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string statusCode = rsAttributes.GetNamedItem("statusCode").Value;
			Console.WriteLine(statusCode);
			if (statusCode != "0")
			{
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				return;
			}

			XmlNodeList custInfo = qbXMLMsgsRsNodeList.Item(0).ChildNodes;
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
			edit(ListID, EditSequence);
		}
		public string getEditNumber(string ListID)
		{
			string input = "<?xml version=\"1.0\" encoding=\"utf-8\"?><?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError = \"stopOnError\"><AccountQueryRq><ListID>" + ListID + "</ListID></AccountQueryRq></QBXMLMsgsRq></QBXML>";
			string response = null;
			try
			{
				response = rp.ProcessRequest(ticket, input);
			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				return ex.Message;
			}
			return response;
		}
		public void edit(string ListIDString, string EditSequenceString)
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"12.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement DataExtModRq = inputXMLDoc.CreateElement("AccountModRq");
			qbXMLMsgsRq.AppendChild(DataExtModRq);

			XmlElement CustomerMod = inputXMLDoc.CreateElement("AccountMod");
			DataExtModRq.AppendChild(CustomerMod);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			CustomerMod.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/AccountModRq/AccountMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			CustomerMod.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/AccountModRq/AccountMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}


			string IsActive = Request.Query["IsActive"];
			if (IsActive != null && IsActive.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = IsActive;
			}

			string ParentRef = Request.Query["ParentRef"];
			if (ParentRef != null && ParentRef.Length > 0)
			{
				XmlElement ParentRefEle = inputXMLDoc.CreateElement("ParentRef");
				CustomerMod.AppendChild(ParentRefEle);
				ParentRefEle.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = ParentRef;
			}


			string AccountType = Request.Query["AccountType"];
			if (AccountType != null && AccountType.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("AccountType")).InnerText = AccountType;
			}

			string AccountNumber = Request.Query["AccountNumber"];
			if (AccountNumber != null && AccountNumber.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("AccountNumber")).InnerText = AccountNumber;
			}

			string Desc = Request.Query["Desc"];
			if (Desc != null && Desc.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = Desc;
			}

			string Balance = Request.Query["Balance"];
			if (Balance != null && Balance.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("Balance")).InnerText = Balance;
			}

			string TotalBalance = Request.Query["TotalBalance"];
			if (TotalBalance != null && TotalBalance.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("TotalBalance")).InnerText = TotalBalance;
			}

			string CashFlowClassification = Request.Query["CashFlowClassification"];
			if (CashFlowClassification != null && CashFlowClassification.Length > 0)
			{
				CustomerMod.AppendChild(inputXMLDoc.CreateElement("CashFlowClassification")).InnerText = CashFlowClassification;
			}


			string input = inputXMLDoc.OuterXml;
			
			Console.WriteLine(input);
			string response = null;
			try
			{

				response = rp.ProcessRequest(ticket, input);
				//ViewData["output"] = response;
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				Console.WriteLine(response);

			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				Console.WriteLine("COM Error Description = " + ex.Message, "COM error");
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
		}
	}
}
