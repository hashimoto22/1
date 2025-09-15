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
using MyWebApp.Utils;
using System.Diagnostics;
using System.Collections.Specialized;

namespace MyWebApp.Pages
{
    public class itemsModel : PageModel
    {
        public void OnGet()
        {
            //string input = "<?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemQueryRq requestID=\"2\"></ItemQueryRq></QBXMLMsgsRq></QBXML>";
            /*
			string ListIDNumber = Request.Query["ListID"];
            string input = "";
            if (ListIDNumber == null || ListIDNumber.Length < 1)
            {
                input = "<?qbxml version=\"16.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemQueryRq requestID=\"2\"></ItemQueryRq></QBXMLMsgsRq></QBXML>";
            }
            else
            {
				input = "<?qbxml version=\"16.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemQueryRq requestID=\"2\"><ListID >" + ListIDNumber + "</ListID></ItemQueryRq></QBXMLMsgsRq></QBXML>";
			}
            */
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement CustomerQueryRq = inputXMLDoc.CreateElement("ItemQueryRq");
            qbXMLMsgsRq.AppendChild(CustomerQueryRq);

            string ListID = Request.Query["ListID"];
            bool isIdQuery = (ListID != null && ListID.Length > 0);
            
            // iterator support only when NOT querying by ListID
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

            if (ListID != null && ListID.Length > 0)
            {
                CustomerQueryRq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ListID;
            }
            else
            {
                // Return all standard fields (omit IncludeRetElement filters)
            }

            // include custom fields (DataExtRet)
            XmlElement OwnerID = inputXMLDoc.CreateElement("OwnerID");
            OwnerID.InnerText = "0";
            CustomerQueryRq.AppendChild(OwnerID);


            //string input = "<?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><AccountQueryRq requestID=\"2\"></AccountQueryRq></QBXMLMsgsRq></QBXML>";

            string input = inputXMLDoc.OuterXml;
            //80000026-1690231431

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
            
            // Convert XML to JSON
            var jsonString = XmlJsonConverter.ConvertXmlToJsonString(doc);
            
            Response.Clear();
            Response.ContentType = "application/json";
            
            ViewData["output"] = jsonString;
        }
    }
}
