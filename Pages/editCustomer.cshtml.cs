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
    public class editCustomerModel : PageModel
    {
		RequestProcessor2 rp = null;
		string ticket = null;

		public void OnGet() {
			ViewData["output"] = "";

			string ListID = Request.Query["ListID"];
			if (ListID == null || ListID.Length < 1) { return; }
			rp = new RequestProcessor2();
			rp.OpenConnection("Hmm", "OrdrTakr QuickBooks Desktop Integration");
			ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);

			string response = getEditNumber(ListID);

			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("CustomerQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string statusCode = rsAttributes.GetNamedItem("statusCode").Value;
			Console.WriteLine( statusCode);
			if ( statusCode != "0" )
			{
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				return;
			}

			XmlNodeList custInfo = qbXMLMsgsRsNodeList.Item(0).ChildNodes;
			if ( custInfo.Count < 1 )
			{
				return;
			}
			Console.WriteLine( custInfo.Count );
			XmlNodeList custRetNodeList = custInfo.Item(0).ChildNodes;
			string EditSequence = "";
			foreach (XmlNode custEles in custRetNodeList)
			{
				if ( custEles.Name == "EditSequence" ) {
					//Console.WriteLine(custEles.Name + " - " + custEles.InnerText);
					EditSequence = custEles.InnerText;
					break;
				}
			}
			edit( ListID , EditSequence );	
		}
		public string getEditNumber ( string ListID )
		{
			string input = "<?xml version=\"1.0\" encoding=\"utf-8\"?><?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError = \"stopOnError\"><CustomerQueryRq><ListID>" + ListID + "</ListID></CustomerQueryRq></QBXMLMsgsRq></QBXML>";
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
		public void edit ( string ListIDString , string EditSequenceString ) { 

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"12.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement DataExtModRq = inputXMLDoc.CreateElement("CustomerModRq");
			qbXMLMsgsRq.AppendChild(DataExtModRq);

			XmlElement CustomerMod = inputXMLDoc.CreateElement("CustomerMod");
			DataExtModRq.AppendChild(CustomerMod);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			CustomerMod.AppendChild(ListID);
            inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/ListID").InnerText = ListIDString;

            XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			CustomerMod.AppendChild(EditSequence);
            inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/EditSequence").InnerText = EditSequenceString;


			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				XmlElement NameEle = inputXMLDoc.CreateElement("Name");
				CustomerMod.AppendChild(NameEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/Name").InnerText = Name;
			}


			string IsActive = Request.Query["IsActive"];
			if (IsActive != null && IsActive.Length > 0)
			{
				XmlElement IsActiveEle = inputXMLDoc.CreateElement("IsActive");
				CustomerMod.AppendChild(IsActiveEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/IsActive").InnerText = IsActive;
			}

			string CompanyName = Request.Query["CompanyName"];
			if (CompanyName != null && CompanyName.Length > 0)
			{
				XmlElement CompanyNameEle = inputXMLDoc.CreateElement("CompanyName");
				CustomerMod.AppendChild(CompanyNameEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/CompanyName").InnerText = CompanyName;
			}

			string Salutation = Request.Query["Salutation"];
			if (Salutation != null && Salutation.Length > 0)
			{
				XmlElement SalutationEle = inputXMLDoc.CreateElement("Salutation");
				CustomerMod.AppendChild(SalutationEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/Salutation").InnerText = Salutation;
			}

			string FirstName = Request.Query["FirstName"];
			if (FirstName != null && FirstName.Length > 0)
			{
				XmlElement FirstNameEle = inputXMLDoc.CreateElement("FirstName");
				CustomerMod.AppendChild(FirstNameEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/FirstName").InnerText = FirstName;
			}

			string LastName = Request.Query["LastName"];
			if (LastName != null && LastName.Length > 0)
			{
				XmlElement LastNameEle = inputXMLDoc.CreateElement("LastName");
				CustomerMod.AppendChild(LastNameEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/LastName").InnerText = LastName;
			}

            string PostalCode = Request.Query["PostalCode"];
            string State = Request.Query["State"];
            string City = Request.Query["City"];
            string Addr1 = Request.Query["Addr1"];
            string BillAddressString = Request.Query["BillAddress"];


			if (BillAddressString != null && BillAddressString.Length > 0)
			{
				XmlElement BillAddress = inputXMLDoc.CreateElement("BillAddress");
				CustomerMod.AppendChild(BillAddress);



				if (Addr1 != null && Addr1.Length > 0)
				{
					XmlElement Addr1Ele = inputXMLDoc.CreateElement("Addr1");
					BillAddress.AppendChild(Addr1Ele);
					inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/BillAddress/Addr1").InnerText = Addr1;
				}


				if (City != null && City.Length > 0)
				{
					XmlElement CityEle = inputXMLDoc.CreateElement("City");
					BillAddress.AppendChild(CityEle);
					inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/BillAddress/City").InnerText = City;
				}


				if (State != null && State.Length > 0)
				{
					XmlElement StateEle = inputXMLDoc.CreateElement("State");
					BillAddress.AppendChild(StateEle);
					inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/BillAddress/State").InnerText = State;
				}


				if (PostalCode != null && PostalCode.Length > 0)
				{
					XmlElement PostalCodeEle = inputXMLDoc.CreateElement("PostalCode");
					BillAddress.AppendChild(PostalCodeEle);
					inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/BillAddress/PostalCode").InnerText = PostalCode;
				}
			}
			

			string Phone = Request.Query["Phone"];
			if (Phone != null && Phone.Length > 0)
			{
				XmlElement PhoneEle = inputXMLDoc.CreateElement("Phone");
				CustomerMod.AppendChild(PhoneEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/Phone").InnerText = Phone;
			}

            string Fax = Request.Query["Fax"];
            if (Fax != null && Fax.Length > 0)
            {
                XmlElement FaxEle = inputXMLDoc.CreateElement("Fax");
                CustomerMod.AppendChild(FaxEle);
                inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/Fax").InnerText = Fax;
            }

            string Email = Request.Query["Email"];
			if (Email != null && Email.Length > 0)
			{
				XmlElement EmailEle = inputXMLDoc.CreateElement("Email");
				CustomerMod.AppendChild(EmailEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/Email").InnerText = Email;
			}

			string Balance = Request.Query["Balance"];
			if (Balance != null && Balance.Length > 0)
			{
				XmlElement BalanceEle = inputXMLDoc.CreateElement("Balance");
				CustomerMod.AppendChild(BalanceEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/BalanceEle").InnerText = Balance;
			}
			string TotalBalance = Request.Query["TotalBalance"];
			if (TotalBalance != null && TotalBalance.Length > 0)
			{
				XmlElement TotalBalanceEle = inputXMLDoc.CreateElement("TotalBalance");
				CustomerMod.AppendChild(TotalBalanceEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/TotalBalanceEle").InnerText = TotalBalance;
			}
			string JobStatus = Request.Query["JobStatus"];
			if (JobStatus != null && JobStatus.Length > 0)
			{
				XmlElement JobStatusEle = inputXMLDoc.CreateElement("JobStatus");
				CustomerMod.AppendChild(JobStatusEle);
				inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerModRq/CustomerMod/JobStatusEle").InnerText = JobStatus;
			}



			string input = inputXMLDoc.OuterXml;
			//string input = "<?xml version=\"1.0\" encoding=\"utf-8\"?><?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError = \"stopOnError\"><CustomerModRq requestID = \"0\"><CustomerMod><ListID>8000001E-1689874582</ListID><EditSequence>1689824581</EditSequence><Name>Harry Potter</Name></CustomerMod></CustomerModRq></QBXMLMsgsRq></QBXML>";

			//string input = "<?xml version=\"1.0\" encoding=\"utf-8\"?><?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError = \"stopOnError\"><CustomerQueryRq iterator=\"Start\"><MaxReturned>1</MaxReturned></CustomerQueryRq></QBXMLMsgsRq></QBXML>";
			//string input = "<?xml version=\"1.0\" encoding=\"utf-8\"?><?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError = \"stopOnError\"><CustomerQueryRq><FullName>Billy Madison</FullName></CustomerQueryRq></QBXMLMsgsRq></QBXML>";
			//Console.WriteLine(input);

			//step3: do the qbXMLRP request
			Console.WriteLine( input );
			string response = null;
			try
			{
				
				response = rp.ProcessRequest(ticket, input);
				//ViewData["output"] = response;
				var doc = XDocument.Parse(response);
				ViewData["output"] = response;
				//Console.WriteLine(response);

			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				Console.WriteLine( "COM Error Description = " +  ex.Message, "COM error" );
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

			return;

			/*
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "continueOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("CustomerQueryRq");
			qbXMLMsgsRq.AppendChild(custAddRq);
			custAddRq.SetAttribute("requestID", "2");
			



			string input = inputXMLDoc.OuterXml;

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
				//ViewData["output"] = response;
				var doc = XDocument.Parse(response);
				//ViewData["output"] = doc;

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

			//Console.WriteLine(response);

			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("CustomerQueryRs");

			if (qbXMLMsgsRsNodeList.Count == 1) //it's always true, since we added a single Customer
			{
				System.Text.StringBuilder popupMessage = new System.Text.StringBuilder();

				XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
				//get the status Code, info and Severity
				
				//get the CustomerRet node for detailed info

				//a CustomerAddRs contains max one childNode for "CustomerRet"
				XmlNodeList custAddRsNodeList = qbXMLMsgsRsNodeList.Item(0).ChildNodes;


				//Console.WriteLine(response);

				

				if (custAddRsNodeList.Count > 0 )
				{

					Console.WriteLine(custAddRsNodeList.Count);
					foreach (XmlNode custRetNode in custAddRsNodeList)
					{
						foreach (XmlNode targets in custRetNode) {
						Console.WriteLine(targets.Name + " - " + targets.InnerText );

						if (targets.Name.Equals("FullName"))
						{
							popupMessage.AppendFormat("{0}", targets.InnerText);
						}
						}
					}
				} // End of customerRet
				ViewData["output"] = popupMessage.ToString();
				//MessageBox.Show(popupMessage.ToString(), "QuickBooks response");
				//8000001C-1689873021
			}
			*/
		}
	}
}
