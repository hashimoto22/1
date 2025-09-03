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
    public class depositModel : PageModel
    {
        public void OnGet()
        {
			string ListIDNumber = Request.Query["ListID"];
			string input = "";
			if (ListIDNumber == null || ListIDNumber.Length < 1)
			{
				input = "<?qbxml version=\"16.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><IncomeAccountRefQueryRq requestID=\"2\"></IncomeAccountRefQueryRq></QBXMLMsgsRq></QBXML>";
			}
			else
			{
				input = "<?qbxml version=\"16.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><DepositQueryRq requestID=\"2\"><ListID >" + ListIDNumber + "</ListID></DepositQueryRq></QBXMLMsgsRq></QBXML>";
			}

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
				Console.WriteLine(ex.Message);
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
