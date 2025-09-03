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
using Interop.QBXMLRP2;
using System.Web;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyWebApp.Utils;

namespace MyWebApp.Pages
{
    public class queryModel : PageModel
    {
		RequestProcessor2 rp = null;
		string ticket = null;
		public void OnGet()
		{
			string ListID = Request.Query["ListID"];
			string TxnID = Request.Query["TxnID"];
			string Table = Request.Query["Table"];
			string Search = Request.Query["Search"];
			string MaxReturn = Request.Query["MaxReturn"];
			string Key = Request.Query["Key"];
			if (Table == null || Table.Length < 1)
			{
				ViewData["output"] = "<QBXML></QBXML>";
				return;
			}
			Table = char.ToUpper(Table[0]) + Table.Substring(1);

			int Max = 10;
			if (MaxReturn != null && MaxReturn.Length > 0)
			{
				Max = Int32.Parse(MaxReturn);
			}
			MaxReturn = Max.ToString();

			string StartString = Request.Query["Start"];
			string iterator = "Start";
			int start = 0;
			if (StartString != null && StartString.Length > 0)
			{
				start = Int32.Parse(StartString);
			}
			
			rp = new RequestProcessor2();
			rp.OpenConnection("Hmm", "OrdrTakr QuickBooks Desktop Integration");
			ticket = rp.BeginSession("", QBFileMode.qbFileOpenDoNotCare);

			string response = "";
			string iteratorID = "";
			string iteratorRemainingCount = "";

			
			for (int x = 0; x <= start * Max; x++ ) {
				if ( x > 0 )
				{
					iterator = "Continue";
				}
				response = getData(Table, iterator, ListID, TxnID, Search, MaxReturn , iteratorID , Key );
				iteratorID = getIterator(response, Table);
				if ( iteratorID == null )
				{
					return;
				}
				iteratorRemainingCount = getIteratorRemainingCount(response, Table);
				if (iteratorRemainingCount == "0" )
				{
					break;
				}
				//Console.WriteLine(iteratorRemainingCount);
				//Console.WriteLine( "ran" + x );
			}


			if (ticket != null)
			{
				rp.EndSession(ticket);
			}
			if (rp != null)
			{
				rp.CloseConnection();
			}
			
			// Convert XML to JSON
			var doc = XDocument.Parse(response);
			var jsonString = XmlJsonConverter.ConvertXmlToJsonString(doc);
			
			Response.Clear();
			Response.ContentType = "application/json";
			
			ViewData["output"] = jsonString;
		}

		public string getIterator(string response , string Table )
		{
			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName( Table + "QueryRs");
			string iteratorID = "";
			//Console.WriteLine( response );
			if (qbXMLMsgsRsNodeList.Count > 0)
			{
				XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
				
					
					iteratorID = rsAttributes.GetNamedItem("iteratorID")?.Value;
				
			}
			return iteratorID;

		}
		public string getIteratorRemainingCount(string response, string Table)
		{
			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName(Table + "QueryRs");
			string iteratorRemainingCount = "";
			if (qbXMLMsgsRsNodeList.Count > 0)
			{
				XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
				iteratorRemainingCount = rsAttributes.GetNamedItem("iteratorRemainingCount").Value;
			}
			return iteratorRemainingCount;

		}
		public string getData( string Table , string iterator , string ListID , string TxnID , string Search , string MaxReturn , string iteratorID , string Key )
		{ 
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"16.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement CustomerQueryRq = inputXMLDoc.CreateElement( Table + "QueryRq");
			qbXMLMsgsRq.AppendChild(CustomerQueryRq);

			CustomerQueryRq.SetAttribute("iterator", iterator);

			CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("MaxReturned")).InnerText = MaxReturn;
			if (iteratorID != null && iteratorID.Length > 0)
			{
				CustomerQueryRq.SetAttribute("iteratorID" , iteratorID);
			}
			if (ListID != null && ListID.Length > 0)
			{
				CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ListID;
			}
			else if (TxnID != null && TxnID.Length > 0)
			{
				CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = TxnID;
			}
			else
			{

				if (Search != null && Search.Length > 3)
				{
					if (Key != null && Key.Length > 3)
					{
						XmlElement NameFilter = inputXMLDoc.CreateElement("NameFilter");
						CustomerQueryRq.AppendChild(NameFilter);

						NameFilter.AppendChild(inputXMLDoc.CreateElement("MatchCriterion")).InnerText = "Contains";
						NameFilter.AppendChild(inputXMLDoc.CreateElement(Key)).InnerText = Search;
					}
				}
				
				string Include = Request.Query["Include"];
				if (Include != null && Include.Length > 3)
				{
					if (Include.Contains(","))
					{
						var IncludeArray = Include.Split(',');
						int y = IncludeArray.Length;
						for (int x = 0; x < y; x++)
						{
							CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = IncludeArray[x];
						}
					}
					else if (Include != null && Include.Length > 0)
					{
						CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = Include;
					}
				}

			}

			

			string input = inputXMLDoc.OuterXml;
			
			//Console.WriteLine( input );

			string response = null;
			try
			{
				response = rp.ProcessRequest(ticket, input);
			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				//MessageBox.Show( "COM Error Description = " +  ex.Message, "COM error" );
				return ex.Message;
			}
			
			return response;
			
		}


    }
}
