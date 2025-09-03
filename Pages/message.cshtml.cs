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
using System.Security.AccessControl;
using System.Text;
using System.Net;
using System.Xml.Serialization;
using MyWebApp.Utils;

namespace MyWebApp.Pages
{

    public class messageModel : PageModel
    {
        public ActionResult XmlContent()
        {
            string xml = @"<profile>
                     
                   </profile>";
            return Content(xml, "text/xml");
        }
        public void OnGet()
        {
			string input = "<?qbxml version=\"12.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><CustomerMsgQueryRq requestID=\"2\"></CustomerMsgQueryRq></QBXMLMsgsRq></QBXML>";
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
        public string ToXML()
        {
            using (var stringwriter = new System.IO.StringWriter())
            {
                var serializer = new XmlSerializer(this.GetType());
                serializer.Serialize(stringwriter, this);
                return stringwriter.ToString();
            }
        }





    }
}
