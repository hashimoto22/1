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
    public class customersModel : PageModel
    {
		public string MaxReturn = "10";
        RequestProcessor2 rp = null;
        string ticket = null;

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
		
		public Array getNext ( string response )
		{

			string[] values = { };


            XmlDocument outputXMLDoc = new XmlDocument();
            outputXMLDoc.LoadXml(response);
            XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("CustomerQueryRs");
			string iteratorID = "";
            if (qbXMLMsgsRsNodeList.Count > 0 )
			{
                XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
                //get the status Code, info and Severity
                iteratorID = rsAttributes.GetNamedItem("iteratorID").Value;
				//Console.WriteLine(iteratorID);
				//Console.WriteLine( getCustomers( iteratorID , "Continue" ) );
            }

			//XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			//string retStatusMessage = rsAttributes.GetNamedItem("retCount").Value;

			

                return values;

        }

		public string getCustomers ( string iteratorID , string iterator ) {
            XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"12.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement CustomerQueryRq = inputXMLDoc.CreateElement("CustomerQueryRq");
			qbXMLMsgsRq.AppendChild(CustomerQueryRq);

			string ListID = Request.Query["ListID"];
            if (ListID != null && ListID.Length > 0)
            {
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ListID;
            } 
			else {
				CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = "Name";
				CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = "ListID";
			}
            /*
            CustomerQueryRq.SetAttribute("iterator", iterator );
			if (iteratorID != null && iteratorID.Length > 0 )
			{
				CustomerQueryRq.SetAttribute("iteratorID", iteratorID);
			}
			*/

            //            XmlElement MaxReturned = inputXMLDoc.CreateElement("MaxReturned");
            //         CustomerQueryRq.AppendChild(MaxReturned);
            //           inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerQueryRq/MaxReturned").InnerText = MaxReturn;
            /*
                       XmlElement ListID = inputXMLDoc.CreateElement("ListID");
                       CustomerQueryRq.AppendChild(ListID);
                       inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/CustomerQueryRq/ListID").InnerText = "8000001D-1689874244";
            */
            string input = inputXMLDoc.OuterXml;
			Console.WriteLine( input );
			
			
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
            }
			return response;
		}


    }
}
