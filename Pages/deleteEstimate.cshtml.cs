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
    public class deleteEstimateModel : PageModel
    {
        public void OnGet()
        {
            ViewData["output"] = "";
            string ListIDNumber = Request.Query["ListID"];
            if (ListIDNumber == null || ListIDNumber.Length < 1) { return; }


            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"9.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
            XmlElement ListDelRq = inputXMLDoc.CreateElement("TxnDelRq");
            qbXMLMsgsRq.AppendChild(ListDelRq);

            XmlElement ListDelType = inputXMLDoc.CreateElement("TxnDelType");
            ListDelRq.AppendChild(ListDelType);
            inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/TxnDelRq/TxnDelType").InnerText = "Estimate";

            XmlElement ListID = inputXMLDoc.CreateElement("TxnID");
            ListDelRq.AppendChild(ListID);
            inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/TxnDelRq/TxnID").InnerText = ListIDNumber;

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
                //Console.WriteLine("COM Error Description = " + ex.Message, "COM error");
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
