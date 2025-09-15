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
//using Interop.QBXMLRP2;
using QBFC16Lib;
using QBXMLRP2Lib;
using System.Web;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyWebApp.Utils;

namespace MyWebApp.Pages
{
    public class customersModel : PageModel
    {
		public string MaxReturn = "10";

        public void OnGet()
		{

			string iteratorID = Request.Query["iteratorID"];
			string iterator = "Start";

			if (iteratorID != null && iteratorID.Length > 0) {
				iterator = "Continue";
            }
            string response = getCustomers( iteratorID , iterator );
			
			
            var doc = XDocument.Parse(response);
            
            // Convert XML to JSON
            var jsonString = XmlJsonConverter.ConvertXmlToJsonString(doc);
            
            Response.Clear();
            Response.ContentType = "application/json";
            
            ViewData["output"] = jsonString;
        }
		
		public string getNext(string response)
		{
			try
			{
				XmlDocument outputXMLDoc = new XmlDocument();
				outputXMLDoc.LoadXml(response);
				XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("CustomerQueryRs");
				string iteratorID = "";
				if (qbXMLMsgsRsNodeList.Count > 0)
				{
					XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
					//get the iteratorID for pagination
					if (rsAttributes.GetNamedItem("iteratorID") != null)
					{
						iteratorID = rsAttributes.GetNamedItem("iteratorID").Value;
					}
				}
				return iteratorID;
			}
			catch
			{
				return "";
			}
		}

		public string getCustomers(string? iteratorID, string iterator)
		{
			RequestProcessor2? rp = null;
			string? ticket = null;

			try
			{
				// Create QBXML request
				XmlDocument inputXMLDoc = new XmlDocument();
				inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
				inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
				
				XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
				inputXMLDoc.AppendChild(qbXML);
				
				XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
				qbXML.AppendChild(qbXMLMsgsRq);
				qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

				XmlElement CustomerQueryRq = inputXMLDoc.CreateElement("CustomerQueryRq");
				qbXMLMsgsRq.AppendChild(CustomerQueryRq);

				// Determine if this is an ID-based query
				string? ListID = Request.Query["ListID"];
				bool isIdQuery = !string.IsNullOrEmpty(ListID);

				// Only use iterator/MaxReturned when NOT querying by ListID
				if (!isIdQuery)
				{
					CustomerQueryRq.SetAttribute("iterator", iterator);
					if (!string.IsNullOrEmpty(iteratorID))
					{
						CustomerQueryRq.SetAttribute("iteratorID", iteratorID);
					}

					XmlElement MaxReturned = inputXMLDoc.CreateElement("MaxReturned");
					MaxReturned.InnerText = MaxReturn;
					CustomerQueryRq.AppendChild(MaxReturned);
				}

				// Handle specific ListID query
				if (isIdQuery)
				{
					XmlElement ListIDElement = inputXMLDoc.CreateElement("ListID");
					ListIDElement.InnerText = ListID;
					CustomerQueryRq.AppendChild(ListIDElement);
				}
				else
				{
					// Include comprehensive customer fields
					string[] fields = {
						"Name", "ListID", "CompanyName", "FirstName", "LastName", "Phone", "Email",
						"BillAddress", "ShipAddress", "CreditLimit", "Balance", "TotalBalance",
						"IsActive", "JobStatus", "Fax", "Website", "Notes", "CustomerTypeRef",
						"TermsRef", "SalesRepRef", "PriceLevelRef", "CurrencyRef", "ItemSalesTaxRef",
						"ResaleNumber", "AccountNumber", "CreditCardNumber", "JobStartDate",
						"JobEndDate", "JobProjectedEndDate", "JobDescription", "JobTypeRef",
						"AdditionalContactRef", "DefaultShipMethodRef", "DeliveryMethod",
						"TaxRegistrationNumber", "IsUsingCustomerTaxCode", "CustomFieldList"
					};

					foreach (string field in fields)
					{
						XmlElement includeElement = inputXMLDoc.CreateElement("IncludeRetElement");
						includeElement.InnerText = field;
						CustomerQueryRq.AppendChild(includeElement);
					}
				}

				string input = inputXMLDoc.OuterXml;
				Console.WriteLine(input);

				// Process request with QuickBooks
				rp = new RequestProcessor2();
				rp.OpenConnection("", "OrdrTakr QuickBooks Desktop Integration");
				ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);
				return rp.ProcessRequest(ticket, input);
			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				return ex.Message;
			}
			catch (Exception ex)
			{
				return ex.Message;
			}
			finally
			{
				if (ticket != null)
				{
					rp?.EndSession(ticket);
				}
				if (rp != null)
				{
					rp.CloseConnection();
				}
			}
		}


    }
}
