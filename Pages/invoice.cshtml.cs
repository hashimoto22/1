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
using MyWebApp.Services;
using System.Web;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using MyWebApp.Utils;
using System.Diagnostics;
using System.Collections.Specialized;
using System.Data.SqlTypes;

namespace MyWebApp.Pages
{
    public class invoiceModel : PageModel
    {
        private readonly IQbSessionService _qb;

        public invoiceModel(IQbSessionService qb)
        {
            _qb = qb;
        }
        public void OnGet()
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement CustomerQueryRq = inputXMLDoc.CreateElement("InvoiceQueryRq");
            qbXMLMsgsRq.AppendChild(CustomerQueryRq);

            string TxnID = Request.Query["TxnID"];
            bool isIdQuery = (TxnID != null && TxnID.Length > 0);
            
            // iterator support only when NOT querying by TxnID
            if (!isIdQuery)
            {
                string iteratorID = Request.Query["iteratorID"];
                string iterator = "Start";
                if (iteratorID != null && iteratorID.Length > 0)
                {
                    iterator = "Continue";
                }
                CustomerQueryRq.SetAttribute("iterator", iterator);
                if (!string.IsNullOrEmpty(iteratorID))
                {
                    CustomerQueryRq.SetAttribute("iteratorID", iteratorID);
                }

                // limit batch size
                XmlElement MaxReturned = inputXMLDoc.CreateElement("MaxReturned");
                MaxReturned.InnerText = "10";
                CustomerQueryRq.AppendChild(MaxReturned);
            }

            if (TxnID != null && TxnID.Length > 0)
            {
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = TxnID;
            }
            else
            {
                // Return all standard fields (omit IncludeRetElement filters)
            }

            // include custom fields (DataExtRet)
            XmlElement OwnerID = inputXMLDoc.CreateElement("OwnerID");
            OwnerID.InnerText = "0";
            CustomerQueryRq.AppendChild(OwnerID);

            string input = inputXMLDoc.OuterXml;

            //80000026-1690231431

            Console.WriteLine(input);
            //step3: do the qbXMLRP request via shared session
            string response = _qb.ProcessRequest(input);
			
			var doc = XDocument.Parse(response);
			
			// Convert XML to JSON
			var jsonString = XmlJsonConverter.ConvertXmlToJsonString(doc);
			
			Response.Clear();
			Response.ContentType = "application/json";
			
			ViewData["output"] = jsonString;
		}


    }
}
