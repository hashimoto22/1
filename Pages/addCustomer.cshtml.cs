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
    public class addCustomerModel : PageModel
    {
	
		public void OnGet()
		{
			ViewData["output"] = "<QBXML></QBXML>";

			string FirstName = Request.Query["FirstName"];
			string LastName = Request.Query["LastName"];
			if (FirstName == null || FirstName.Length < 1) { return; }
			if (LastName == null || LastName.Length < 1) { return; }

			string amount = "0"; 
			if (amount == "error") { return; }


			
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0",null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("CustomerAddRq");
			qbXMLMsgsRq.AppendChild(custAddRq);

			custAddRq.SetAttribute("requestID", amount);
			XmlElement custAdd = inputXMLDoc.CreateElement("CustomerAdd");
			custAddRq.AppendChild(custAdd);

			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}


			string IsActive = Request.Query["IsActive"];
			if (IsActive != null && IsActive.Length > 0) {
				custAdd.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = IsActive;
			}

			string CompanyName = Request.Query["CompanyName"];
			if (	CompanyName != null && CompanyName.Length > 0 )
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("CompanyName")).InnerText = CompanyName;
			}

			string Salutation = Request.Query["Salutation"];
			if (Salutation != null && Salutation.Length > 0) {
				custAdd.AppendChild(inputXMLDoc.CreateElement("Salutation")).InnerText = Salutation;
			}

			custAdd.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = FirstName;
			custAdd.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = LastName;

			/*
			XmlElement BillAddress = inputXMLDoc.CreateElement("BillAddress");
			custAdd.AppendChild(BillAddress);

			string Addr1 = Request.Query["Addr1"];
			if (Addr1 != null && Addr1.Length > 0)
			{
				BillAddress.AppendChild(inputXMLDoc.CreateElement("Addr1")).InnerText = Addr1;
			}

			string City = Request.Query["City"];
			if (City != null && City.Length > 0)
			{
				BillAddress.AppendChild(inputXMLDoc.CreateElement("City")).InnerText = City;
			}

			string State = Request.Query["State"];
			if (State != null && State.Length > 0)
			{
				BillAddress.AppendChild(inputXMLDoc.CreateElement("State")).InnerText = State;
			}

			string PostalCode = Request.Query["PostalCode"];
			if (PostalCode != null && PostalCode.Length > 0)
			{
				BillAddress.AppendChild(inputXMLDoc.CreateElement("PostalCode")).InnerText = PostalCode;
			}
			*/




			/*
			XmlElement ShipToAddress = inputXMLDoc.CreateElement("ShipToAddress");
			custAdd.AppendChild(ShipToAddress);

			string ShipAddr1 = Request.Query["ShipAddr1"];
			if (ShipAddr1 != null && ShipAddr1.Length > 0)
			{
				ShipToAddress.AppendChild(inputXMLDoc.CreateElement("Addr1")).InnerText = ShipAddr1;
			}

			string ShipCity = Request.Query["ShipCity"];
			if (ShipCity != null && ShipCity.Length > 0)
			{
				ShipToAddress.AppendChild(inputXMLDoc.CreateElement("City")).InnerText = ShipCity;
			}

			string ShipState = Request.Query["ShipState"];
			if (ShipState != null && ShipState.Length > 0)
			{
				ShipToAddress.AppendChild(inputXMLDoc.CreateElement("ShipState")).InnerText = ShipState;
			}

			string ShipPostalCode = Request.Query["ShipPostalCode"];
			if (ShipPostalCode != null && ShipPostalCode.Length > 0)
			{
				ShipToAddress.AppendChild(inputXMLDoc.CreateElement("PostalCode")).InnerText = ShipPostalCode;
			}
			*/





			string Phone = Request.Query["Phone"];
			if (Phone != null && Phone.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Phone")).InnerText = Phone;
			}

			string Email = Request.Query["Email"];
			if (Email != null && Email.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Email")).InnerText = Email;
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
            string JobStatus = Request.Query["JobStatus"];
            if (JobStatus != null && JobStatus.Length > 0)
            {
                custAdd.AppendChild(inputXMLDoc.CreateElement("JobStatus")).InnerText = JobStatus;
            }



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
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				//var message = XDocument.Parse(ex.Message);
				Console.WriteLine( ex );
                ViewData["output"] = "<qbXML></qbXML>";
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
		public string returnCount()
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

				//Console.WriteLine(response);
			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				return "error";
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



			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("CustomerQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string retStatusMessage = rsAttributes.GetNamedItem("retCount").Value;

			if ( retStatusMessage == null ) { return "0"; }
			if (retStatusMessage.Length < 1) { return "0"; }


			return retStatusMessage;
		}
	}
}
