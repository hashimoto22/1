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
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net.Sockets;

namespace MyWebApp.Pages
{
    public class editItemModel : PageModel
    {
		RequestProcessor2 rp = null;
		string ticket = null;
		public void OnGet()
        {
			// http://localhost:5269/editItem?listID=80000027-1690231462
			ViewData["output"] = "";
			string ListIDNumber = Request.Query["ListID"];
			if (ListIDNumber == null || ListIDNumber.Length < 1) { return; }

			string response = search(ListIDNumber);
			//Console.WriteLine( response );
			XmlDocument outputXMLDoc = new XmlDocument();
			outputXMLDoc.LoadXml(response);
			XmlNodeList qbXMLMsgsRsNodeList = outputXMLDoc.GetElementsByTagName("ItemQueryRs");


			XmlAttributeCollection rsAttributes = qbXMLMsgsRsNodeList.Item(0).Attributes;
			string statusCode = rsAttributes.GetNamedItem("statusCode").Value;
			//Console.WriteLine(statusCode);
			if (statusCode != "0")
			{
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				return;
			}
			XmlNodeList custInfo = qbXMLMsgsRsNodeList.Item(0).ChildNodes;
			string type = custInfo.Item(0).Name;
			type = type.Substring(0, type.Length - 3);

			if (custInfo.Count < 1)
			{
				return;
			}
			//Console.WriteLine(custInfo.Count);
			XmlNodeList custRetNodeList = custInfo.Item(0).ChildNodes;
			string EditSequence = "";
			foreach (XmlNode custEles in custRetNodeList)
			{
				if (custEles.Name == "EditSequence")
				{
					//Console.WriteLine(custEles.Name + " - " + custEles.InnerText);
					EditSequence = custEles.InnerText;
					break;
				}
			}

			//Console.WriteLine( type + " - " + EditSequence );
			string input = "";
			// TODO:  Start Here
			



			if (type == "ItemService")
			{
				input = service(ListIDNumber, EditSequence);
			}
			else if (type == "ItemInventory")
			{
				//input = inventory();
				input = inventory(ListIDNumber, EditSequence);
			}
			else if (type == "ItemNonInventory")
			{
				//input = noninventory();
				input = noninventory(ListIDNumber, EditSequence);
			}
			else if (type == "ItemOtherCharge")
			{
				input = other(ListIDNumber, EditSequence);
			}
			else if (type == "ItemSubtotal")
			{
				input = subtotal(ListIDNumber, EditSequence);
			}
			else if (type == "ItemGroup")
			{
				input = group(ListIDNumber, EditSequence);
			}
			else if (type == "ItemDiscount")
			{
				input = discount(ListIDNumber, EditSequence);
			}
			else if (type == "ItemPayment")
			{
				input = payment(ListIDNumber, EditSequence);
			}


			Console.WriteLine( input );
			try
			{

				response = rp.ProcessRequest(ticket, input);
				//ViewData["output"] = response;
				var doc = XDocument.Parse(response);
				ViewData["output"] = doc;
				Console.WriteLine(response);

			}
			catch (System.Runtime.InteropServices.COMException ex)
			{
				Console.WriteLine("COM Error Description = " + ex.Message, "COM error");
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
		}


		public string other(string ListIDString, string EditSequenceString)
		{

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"16.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemOtherChargeModRq");
            qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
            ItemInventoryAddRq.SetAttribute("requestID", "1");

            XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemOtherChargeMod");
            ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

            XmlElement ListID = inputXMLDoc.CreateElement("ListID");
            ItemInventoryAdd.AppendChild(ListID);
            inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemOtherChargeModRq/ItemOtherChargeMod/ListID").InnerText = ListIDString;

            XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
            ItemInventoryAdd.AppendChild(EditSequence);
            inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemOtherChargeModRq/ItemOtherChargeMod/EditSequence").InnerText = EditSequenceString;

            string Name = Request.Query["Name"];

            if (Name != null && Name.Length > 0)
            {
                ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
            }

            XmlElement SalesOrPurchase = inputXMLDoc.CreateElement("SalesOrPurchaseMod");
            ItemInventoryAdd.AppendChild(SalesOrPurchase);

            string Desc = Request.Query["Desc"];

            if (Desc != null && Desc.Length > 0)
            {
                SalesOrPurchase.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = Desc;
            }

            string Price = Request.Query["Price"];

            if (Price != null && Price.Length > 0)
            {
                SalesOrPurchase.AppendChild(inputXMLDoc.CreateElement("Price")).InnerText = Price;
            }


            string input = inputXMLDoc.OuterXml;
			Console.WriteLine(input);
			return input;
		}

		public string service(string ListIDString, string EditSequenceString)
		{
			
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemServiceModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemServiceMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemServiceModRq/ItemServiceMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemServiceModRq/ItemServiceMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];

			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			XmlElement SalesOrPurchase = inputXMLDoc.CreateElement("SalesOrPurchaseMod");
			ItemInventoryAdd.AppendChild(SalesOrPurchase);

			string Desc = Request.Query["Desc"];

			if (Desc != null && Desc.Length > 0)
			{
				SalesOrPurchase.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = Desc;
			}

			string Price = Request.Query["Price"];

			if (Price != null && Price.Length > 0)
			{
				SalesOrPurchase.AppendChild(inputXMLDoc.CreateElement("Price")).InnerText = Price;
			}

			/*
			XmlElement AccountRef = inputXMLDoc.CreateElement("AccountRef");
			SalesOrPurchase.AppendChild(AccountRef);

			string FullName = Request.Query["AccountRef"];

			if (FullName != null && FullName.Length > 0)
			{
				AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = FullName;
			}
			*/



			string input = inputXMLDoc.OuterXml;
			Console.WriteLine(input);
			return input;
		}


		public string noninventory(string ListIDString, string EditSequenceString)
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemNonInventoryModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemNonInventoryMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemNonInventoryModRq/ItemNonInventoryMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemNonInventoryModRq/ItemNonInventoryMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];
			
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}


			XmlElement SalesOrPurchase = inputXMLDoc.CreateElement("SalesOrPurchaseMod");
			ItemInventoryAdd.AppendChild(SalesOrPurchase);

			string Desc = Request.Query["Desc"];
			
			if (Desc != null && Desc.Length > 0)
			{
				SalesOrPurchase.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = Desc;
			}

			string Price = Request.Query["Price"];
			
			if (Price != null && Price.Length > 0)
			{
				SalesOrPurchase.AppendChild(inputXMLDoc.CreateElement("Price")).InnerText = Price;
			}

			
			/*
			string FullName = Request.Query["FullName"];
			FullName = "Cat Groomer";
			if (FullName != null && FullName.Length > 0)
			{
				XmlElement AccountRef = inputXMLDoc.CreateElement("AccountRef");
				SalesOrPurchase.AppendChild(AccountRef);
				AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = FullName;
			}
			*/


			string input = inputXMLDoc.OuterXml;
			return input;
		}



		public string subtotal(string ListIDString, string EditSequenceString)
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemSubtotalModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemSubtotalMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemSubtotalModRq/ItemSubtotalMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemSubtotalModRq/ItemSubtotalMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];

			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			string ItemDesc = Request.Query["ItemDesc"];

			if (ItemDesc != null && ItemDesc.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("ItemDesc")).InnerText = ItemDesc;
			}



			string input = inputXMLDoc.OuterXml;
			return input;
		}

		public string group(string ListIDString, string EditSequenceString)
		{
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemGroupModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemGroupMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemGroupModRq/ItemGroupMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemGroupModRq/ItemGroupMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];

			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			string ItemDesc = Request.Query["ItemDesc"];

			if (ItemDesc != null && ItemDesc.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("ItemDesc")).InnerText = ItemDesc;
			}


			string input = inputXMLDoc.OuterXml;
			return input;
		}

		public string discount(string ListIDString, string EditSequenceString)
		{
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("7.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"7.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemDiscountModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemDiscountMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemDiscountModRq/ItemDiscountMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemDiscountModRq/ItemDiscountMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			string ItemDesc = Request.Query["ItemDesc"];
			if (ItemDesc != null && ItemDesc.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("ItemDesc")).InnerText = ItemDesc;
			}

            string DiscountRate = Request.Query["DiscountRate"];
            if (DiscountRate != null && DiscountRate.Length > 0)
            {
                ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("DiscountRate")).InnerText = DiscountRate;
            }



            string input = inputXMLDoc.OuterXml;
			return input;
		}
		public string payment(string ListIDString, string EditSequenceString)
		{
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"7.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemPaymentModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemPaymentMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);


			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemPaymentModRq/ItemPaymentMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemPaymentModRq/ItemPaymentMod/EditSequence").InnerText = EditSequenceString;


			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			string ItemDesc = Request.Query["ItemDesc"];
			if (ItemDesc != null && ItemDesc.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("ItemDesc")).InnerText = ItemDesc;
			}

			
			/*
			string DepositToAccountRef = Request.Query["DepositToAccountRef"];
			if (DepositToAccountRef != null && DepositToAccountRef.Length > 0)
			{
				XmlElement SalesTaxCodeRef = inputXMLDoc.CreateElement("DepositToAccountRef");
				ItemInventoryAdd.AppendChild(SalesTaxCodeRef);
				SalesTaxCodeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = DepositToAccountRef;
			}

			string AccountRefString = Request.Query["PaymentMethodRef"];
			if (AccountRefString != null && AccountRefString.Length > 0)
			{
				XmlElement AccountRef = inputXMLDoc.CreateElement("PaymentMethodRef");
				ItemInventoryAdd.AppendChild(AccountRef);
				AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = AccountRefString;
			}
			*/


			string input = inputXMLDoc.OuterXml;
			return input;
		}

		public string inventory( string ListIDString , string EditSequenceString)
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"16.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemInventoryModRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			//ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemInventoryMod");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			XmlElement ListID = inputXMLDoc.CreateElement("ListID");
			ItemInventoryAdd.AppendChild(ListID);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemInventoryModRq/ItemInventoryMod/ListID").InnerText = ListIDString;

			XmlElement EditSequence = inputXMLDoc.CreateElement("EditSequence");
			ItemInventoryAdd.AppendChild(EditSequence);
			inputXMLDoc.SelectSingleNode("QBXML/QBXMLMsgsRq/ItemInventoryModRq/ItemInventoryMod/EditSequence").InnerText = EditSequenceString;

			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}
			string SalesPrice = Request.Query["SalesPrice"];
			if (SalesPrice != null && SalesPrice.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("SalesPrice")).InnerText = SalesPrice;
			}



			string PurchaseCost = Request.Query["PurchaseCost"];
			if (PurchaseCost != null && PurchaseCost.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("PurchaseCost")).InnerText = PurchaseCost;
			}



			string input = inputXMLDoc.OuterXml;
			Console.WriteLine(input);
			return input;


		}




		public string search(string ListIDNumber)
		{

			string input = "<?qbxml version=\"16.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemQueryRq requestID=\"2\"><ListID >" + ListIDNumber + "</ListID></ItemQueryRq></QBXMLMsgsRq></QBXML>";


			//80000026-1690231431

			//Console.WriteLine(input);
			//step3: do the qbXMLRP request
			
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
				//ViewData["output"] = ex.Message;
				return ex.Message;
			}
			
			//var doc = XDocument.Parse(response);
			//ViewData["output"] = doc;
			return response;
		}
	}

}
