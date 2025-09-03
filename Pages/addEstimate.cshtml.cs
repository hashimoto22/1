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
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Linq;

namespace MyWebApp.Pages
{
	
	public class addEstimateModel : PageModel
    {
        public void OnGet()
        {
			ViewData["output"] = "";

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"6.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");
			XmlElement custAddRq = inputXMLDoc.CreateElement("EstimateAddRq");
			qbXMLMsgsRq.AppendChild(custAddRq);
			custAddRq.SetAttribute("requestID", "0");

			XmlElement custAdd = inputXMLDoc.CreateElement("EstimateAdd");
			custAddRq.AppendChild(custAdd);
			

			
			XmlElement CustomerRef = inputXMLDoc.CreateElement("CustomerRef");
			custAdd.AppendChild(CustomerRef);

			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				CustomerRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = Name;
			}

			string TxnDate = Request.Query["TxnDate"];
			if (TxnDate != null && TxnDate.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = TxnDate;
			}
			string Memo = Request.Query["Memo"];
			if (Memo != null && Memo.Length > 0)
			{
				custAdd.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = Memo;
			}


			// Multiple Here
			// 2048 the longest url can be
			string ItemListID = Request.Query["ItemListID"];
			string ItemQuantity = Request.Query["ItemQuantity"];
            //Console.WriteLine( ItemListID );
            
			if ( ItemListID.Contains(",") ) {
                var ItemListIDArray = ItemListID.Split(',');
                var ItemQuantityArray = ItemQuantity.Split(',');
                int y = ItemListIDArray.Length;
                for (int x = 0; x < y; x++)
                {
                    XmlElement EstimateLineAdd = inputXMLDoc.CreateElement("EstimateLineAdd");
                    custAdd.AppendChild(EstimateLineAdd);
                    XmlElement ItemRef = inputXMLDoc.CreateElement("ItemRef");
                    EstimateLineAdd.AppendChild(ItemRef);

                    ItemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ItemListIDArray[x];
                    EstimateLineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = ItemQuantityArray[x];
                }
            }
			else if (ItemListID != null && ItemListID.Length > 0) 
			{
                    XmlElement EstimateLineAdd = inputXMLDoc.CreateElement("EstimateLineAdd");
                    custAdd.AppendChild(EstimateLineAdd);
                    XmlElement ItemRef = inputXMLDoc.CreateElement("ItemRef");
                    EstimateLineAdd.AppendChild(ItemRef);

                    ItemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ItemListID;
                    EstimateLineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = ItemQuantity;
            }

			




            string input = inputXMLDoc.OuterXml;

			//Console.WriteLine( input );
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
				// var message = XDocument.Parse(ex.Message);
				//Console.WriteLine( ex );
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
			Console.WriteLine( response );

			var doc = XDocument.Parse(response);
			ViewData["output"] = doc;
		}
    }
}
