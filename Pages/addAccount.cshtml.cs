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
    public class addAccountModel : PageModel
    {
        public void OnGet()
        {
			ViewData["output"] = "";

			string Name = Request.Query["Name"];
			if (Name == null || Name.Length < 1) { return; }

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("AccountAddRq");
			qbXMLMsgsRq.AppendChild(custAddRq);

			custAddRq.SetAttribute("requestID", "0");
			XmlElement custAdd = inputXMLDoc.CreateElement("AccountAdd");
			custAddRq.AppendChild(custAdd);


			custAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;



			string IsActive = Request.Query["IsActive"];
			if (IsActive != null && IsActive.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = IsActive;
			}

			string ParentRef = Request.Query["ParentRef"];
			if (ParentRef != null && ParentRef.Length > 0)
			{
				XmlElement ParentRefEle = inputXMLDoc.CreateElement("ParentRef");
				custAdd.AppendChild(ParentRefEle);
				ParentRefEle.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = ParentRef;
			}


			string AccountType = Request.Query["AccountType"];
			if (AccountType != null && AccountType.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("AccountType")).InnerText = AccountType;
			}

			string AccountNumber = Request.Query["AccountNumber"];
			if (AccountNumber != null && AccountNumber.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("AccountNumber")).InnerText = AccountNumber;
			}

			string Desc = Request.Query["Desc"];
			if (Desc != null && Desc.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = Desc;
			}

			string Balance = Request.Query["Balance"];
			if (Balance != null && Balance.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Balance")).InnerText = Balance;
			}

			string TotalBalance = Request.Query["TotalBalance"];
			if (TotalBalance != null && TotalBalance.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("TotalBalance")).InnerText = TotalBalance;
			}

			string CashFlowClassification = Request.Query["CashFlowClassification"];
			if (CashFlowClassification != null && CashFlowClassification.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("CashFlowClassification")).InnerText = CashFlowClassification;
			}

			string input = inputXMLDoc.OuterXml;
			//string input = "<?qbxml version=\"2.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><AccountAddRq requestID=\"0\"><AccountAdd><Name>Testing Account</Name><AccountType>Income</AccountType><Desc>This is the Description</Desc></AccountAdd></AccountAddRq></QBXMLMsgsRq></QBXML>";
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
			ViewData["output"] = doc;
		}
    }
}
