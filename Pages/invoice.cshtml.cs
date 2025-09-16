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
using System.IO;
using System.Threading.Tasks;

namespace MyWebApp.Pages
{
	[IgnoreAntiforgeryToken]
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

		public async Task OnPost()
		{
			using var reader = new StreamReader(Request.Body);
			var body = await reader.ReadToEndAsync();
			using var docIn = JsonDocument.Parse(body);

			string customerListId = docIn.RootElement.GetProperty("CustomerRef").GetProperty("ListID").GetString();

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement rq = inputXMLDoc.CreateElement("InvoiceAddRq");
			qbXMLMsgsRq.AppendChild(rq);
			XmlElement add = inputXMLDoc.CreateElement("InvoiceAdd");
			rq.AppendChild(add);

			XmlElement custRef = inputXMLDoc.CreateElement("CustomerRef");
			add.AppendChild(custRef);
			custRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = customerListId;

			if (docIn.RootElement.TryGetProperty("TxnDate", out var txnDate))
			{
				add.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = txnDate.GetString();
			}
			if (docIn.RootElement.TryGetProperty("RefNumber", out var refNum))
			{
				add.AppendChild(inputXMLDoc.CreateElement("RefNumber")).InnerText = refNum.GetString();
			}
			if (docIn.RootElement.TryGetProperty("PONumber", out var po))
			{
				add.AppendChild(inputXMLDoc.CreateElement("PONumber")).InnerText = po.GetString();
			}
			if (docIn.RootElement.TryGetProperty("Memo", out var memo))
			{
				add.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = memo.GetString();
			}
			if (docIn.RootElement.TryGetProperty("TermsRef", out var terms) && terms.TryGetProperty("ListID", out var termsListId))
			{
				var termsRef = inputXMLDoc.CreateElement("TermsRef");
				add.AppendChild(termsRef);
				termsRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = termsListId.GetString();
			}

			if (docIn.RootElement.TryGetProperty("Line", out var line))
			{
				if (line.ValueKind == JsonValueKind.Array)
				{
					foreach (var l in line.EnumerateArray())
					{
						AppendInvoiceLineAdd(inputXMLDoc, add, l);
					}
				}
				else if (line.ValueKind == JsonValueKind.Object)
				{
					AppendInvoiceLineAdd(inputXMLDoc, add, line);
				}
			}

			string input = inputXMLDoc.OuterXml;
			var response = _qb.ProcessRequest(input);
			var xdoc = XDocument.Parse(response);
			var jsonString = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
			Response.Clear();
			Response.ContentType = "application/json";
			ViewData["output"] = jsonString;
		}

		public async Task OnPut()
		{
			using var reader = new StreamReader(Request.Body);
			var body = await reader.ReadToEndAsync();
			using var docIn = JsonDocument.Parse(body);

			string txnId = docIn.RootElement.GetProperty("TxnID").GetString();
			string editSeq = docIn.RootElement.GetProperty("EditSequence").GetString();

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement rq = inputXMLDoc.CreateElement("InvoiceModRq");
			qbXMLMsgsRq.AppendChild(rq);
			XmlElement mod = inputXMLDoc.CreateElement("InvoiceMod");
			rq.AppendChild(mod);
			mod.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = txnId;
			mod.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = editSeq;

			if (docIn.RootElement.TryGetProperty("RefNumber", out var refNum))
			{
				mod.AppendChild(inputXMLDoc.CreateElement("RefNumber")).InnerText = refNum.GetString();
			}
			if (docIn.RootElement.TryGetProperty("PONumber", out var po))
			{
				mod.AppendChild(inputXMLDoc.CreateElement("PONumber")).InnerText = po.GetString();
			}
			if (docIn.RootElement.TryGetProperty("Memo", out var memo))
			{
				mod.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = memo.GetString();
			}
			if (docIn.RootElement.TryGetProperty("TxnDate", out var txnDate))
			{
				mod.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = txnDate.GetString();
			}

			string input = inputXMLDoc.OuterXml;
			var response = _qb.ProcessRequest(input);
			var xdoc = XDocument.Parse(response);
			var jsonString = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
			Response.Clear();
			Response.ContentType = "application/json";
			ViewData["output"] = jsonString;
		}

		public void OnDelete()
		{
			string txnId = Request.Query["TxnID"];

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement rq = inputXMLDoc.CreateElement("TxnDelRq");
			qbXMLMsgsRq.AppendChild(rq);
			rq.AppendChild(inputXMLDoc.CreateElement("TxnDelType")).InnerText = "Invoice";
			rq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = txnId;

			string input = inputXMLDoc.OuterXml;
			var response = _qb.ProcessRequest(input);
			var xdoc = XDocument.Parse(response);
			var jsonString = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
			Response.Clear();
			Response.ContentType = "application/json";
			ViewData["output"] = jsonString;
		}

		private static void AppendInvoiceLineAdd(XmlDocument inputXMLDoc, XmlElement add, JsonElement line)
		{
			var lineAdd = inputXMLDoc.CreateElement("InvoiceLineAdd");
			add.AppendChild(lineAdd);
			var itemRef = inputXMLDoc.CreateElement("ItemRef");
			lineAdd.AppendChild(itemRef);
			if (line.TryGetProperty("ItemRef", out var item) && item.TryGetProperty("ListID", out var itemListId))
			{
				itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = itemListId.GetString();
			}
			if (line.TryGetProperty("Desc", out var desc))
			{
				lineAdd.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = desc.GetString();
			}
			if (line.TryGetProperty("Quantity", out var qty))
			{
				lineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = qty.GetRawText();
			}
			if (line.TryGetProperty("Rate", out var rate))
			{
				lineAdd.AppendChild(inputXMLDoc.CreateElement("Rate")).InnerText = rate.GetRawText();
			}
		}
	}
}
