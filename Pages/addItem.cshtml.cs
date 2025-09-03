using System.Xml;
using System.Xml.Linq;
using Interop.QBXMLRP2;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyWebApp.Pages
{
	public class addItemModel : PageModel
    {
        public void OnGet()
        {
			ViewData["output"] = "";
			string Name = Request.Query["Name"];
			//if (Name == null || Name.Length < 1) { return; }
			string type = Request.Query["type"];
			string input = "";
			if (type == null || type.Length < 1) { return; }
           
			if ( type == "service")
            {
				input = service();
            }
			else if ( type == "inventory" )
			{
				input = inventory();
			}
			else if (type == "noninventory")
			{
				input = noninventory();
			}
			else if (type == "other")
			{
				input = other();
			}
			else if (type == "subtotal")
			{
				input = subtotal();
			}
			else if (type == "group")
			{
				input = group();
			}
			else if (type == "discount")
			{
				input = discount();
			}
			else if (type == "payment")
			{
				input = payment();
			}

			//input = "<QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemDiscountAddRq requestID = \"2\"> <ItemDiscountAdd><Name>Blood</Name><SalesTaxCodeRef><FullName>Tax</FullName></SalesTaxCodeRef><DiscountRate>30.00</DiscountRate><AccountRef><FullName>Cat Groomer</FullName></AccountRef></ItemDiscountAdd></ItemDiscountAddRq></QBXMLMsgsRq></QBXML>";

			Console.WriteLine( input );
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
				Console.WriteLine(ex);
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
		public string payment ()
		{
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemPaymentAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemPaymentAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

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



			string input = inputXMLDoc.OuterXml;
			return input;
		}
		public string discount ()
		{
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemDiscountAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemDiscountAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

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

			XmlElement SalesTaxCodeRef = inputXMLDoc.CreateElement("SalesTaxCodeRef");
			ItemInventoryAdd.AppendChild(SalesTaxCodeRef);
			SalesTaxCodeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = "Tax";

            string DiscountRate = Request.Query["DiscountRate"];
            if (DiscountRate != null && DiscountRate.Length > 0)
            {
                ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("DiscountRate")).InnerText = DiscountRate;
            }


            string AccountRefString = Request.Query["AccountRef"];
			if (AccountRefString != null && AccountRefString.Length > 0)
			{
                XmlElement AccountRef = inputXMLDoc.CreateElement("AccountRef");
                ItemInventoryAdd.AppendChild(AccountRef);
                AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = AccountRefString;
			}

			

			string input = inputXMLDoc.OuterXml;
			return input;
		}
		public string group ()
		{
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemGroupAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemGroupAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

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
		public string subtotal()
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemSubtotalAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemSubtotalAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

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

		public string noninventory()
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemNonInventoryAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemNonInventoryAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			string Name = Request.Query["Name"];
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

            



            XmlElement SalesOrPurchase = inputXMLDoc.CreateElement("SalesOrPurchase");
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

			XmlElement AccountRef = inputXMLDoc.CreateElement("AccountRef");
			SalesOrPurchase.AppendChild(AccountRef);

			string AccountRefString = Request.Query["AccountRef"];
			if (AccountRefString != null && AccountRefString.Length > 0)
			{
				AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = AccountRefString;
			}



			string input = inputXMLDoc.OuterXml;
			return input;
		}

		public string service()
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemServiceAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemServiceAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			string Name = Request.Query["Name"];
			
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			XmlElement SalesOrPurchase = inputXMLDoc.CreateElement("SalesOrPurchase");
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

			XmlElement AccountRef = inputXMLDoc.CreateElement("AccountRef");
			SalesOrPurchase.AppendChild(AccountRef);

			string FullName = Request.Query["AccountRef"];
			
			if (FullName != null && FullName.Length > 0)
			{
				AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = FullName;
			}



			string input = inputXMLDoc.OuterXml;
			Console.WriteLine(input);
			return input;
		}
		public string other ()
		{
			
			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemOtherChargeAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemOtherChargeAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

			string Name = Request.Query["Name"];
			
			if (Name != null && Name.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = Name;
			}

			XmlElement SalesOrPurchase = inputXMLDoc.CreateElement("SalesOrPurchase");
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

			XmlElement AccountRef = inputXMLDoc.CreateElement("AccountRef");
			SalesOrPurchase.AppendChild(AccountRef);

			string AccountRefString = Request.Query["AccountRef"];
			
			if (AccountRefString != null && AccountRefString.Length > 0)
			{
				AccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = AccountRefString;
			}



			string input = inputXMLDoc.OuterXml;
			Console.WriteLine(input);
			return input;
		}
		public string inventory ()
		{

			XmlDocument inputXMLDoc = new XmlDocument();
			inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
			inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"2.0\""));
			XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
			inputXMLDoc.AppendChild(qbXML);
			XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
			qbXML.AppendChild(qbXMLMsgsRq);
			qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

			XmlElement ItemInventoryAddRq = inputXMLDoc.CreateElement("ItemInventoryAddRq");
			qbXMLMsgsRq.AppendChild(ItemInventoryAddRq);
			ItemInventoryAddRq.SetAttribute("requestID", "1");

			XmlElement ItemInventoryAdd = inputXMLDoc.CreateElement("ItemInventoryAdd");
			ItemInventoryAddRq.AppendChild(ItemInventoryAdd);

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

			string IncomeAccountRefString = Request.Query["IncomeAccountRef"];
			if (IncomeAccountRefString != null && IncomeAccountRefString.Length > 0)
			{
				XmlElement IncomeAccountRef = inputXMLDoc.CreateElement("IncomeAccountRef");
				ItemInventoryAdd.AppendChild(IncomeAccountRef);
				IncomeAccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = IncomeAccountRefString;
			}


			string PurchaseCost = Request.Query["PurchaseCost"];
			PurchaseCost = "77";
			if (PurchaseCost != null && PurchaseCost.Length > 0)
			{
				ItemInventoryAdd.AppendChild(inputXMLDoc.CreateElement("PurchaseCost")).InnerText = PurchaseCost;
			}


			string COGSAccountRefString = Request.Query["COGSAccountRef"];
			if (COGSAccountRefString != null && COGSAccountRefString.Length > 0)
			{
				XmlElement COGSAccountRef = inputXMLDoc.CreateElement("COGSAccountRef");
				ItemInventoryAdd.AppendChild(COGSAccountRef);
				COGSAccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = COGSAccountRefString;
			}

			string AssetAccountRefString = Request.Query["AssetAccountRef"];
			if (AssetAccountRefString != null && AssetAccountRefString.Length > 0)
			{
				XmlElement AssetAccountRef = inputXMLDoc.CreateElement("AssetAccountRef");
				ItemInventoryAdd.AppendChild(AssetAccountRef);
				AssetAccountRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = AssetAccountRefString;
			}

			string input = inputXMLDoc.OuterXml;
			//input = "<?xml version=\"1.0\"?><?qbxml version=\"2.0\"?><QBXML><QBXMLMsgsRq onError=\"stopOnError\"><ItemInventoryAddRq requestID=\"2\"><ItemInventoryAdd><Name>Bro cat</Name><IncomeAccountRef><FullName>Cat Groomer</FullName></IncomeAccountRef><COGSAccountRef><FullName>Cost Of Goods Sold</FullName></COGSAccountRef><AssetAccountRef><FullName>Cat Groomer</FullName></AssetAccountRef></ItemInventoryAdd></ItemInventoryAddRq></QBXMLMsgsRq></QBXML>";
			Console.WriteLine(input);
			return input;
			
			
		}
    }
}
