using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using System.Text.Json;
using MyWebApp.Models;
using Swashbuckle.AspNetCore.Filters;

namespace MyWebApp.Controllers
{
    /// <summary>
    /// Item management operations for QuickBooks Desktop (Inventory and Service items)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IQbSessionService _qb;

        public ItemsController(IQbSessionService qb)
        {
            _qb = qb;
        }

        /// <summary>
        /// Get items with optional pagination or specific item by ListID
        /// </summary>
        /// <param name="ListID">Optional item ListID for specific item lookup</param>
        /// <param name="iteratorID">Optional iterator ID for pagination continuation</param>
        /// <returns>Item data in JSON format</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.ItemGetResponseExample))]
        public IActionResult Get([FromQuery] string? ListID, [FromQuery] string? iteratorID)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("ItemQueryRq");
            qbXMLMsgsRq.AppendChild(rq);

            bool isIdQuery = !string.IsNullOrEmpty(ListID);
            if (!isIdQuery)
            {
                string iterator = string.IsNullOrEmpty(iteratorID) ? "Start" : "Continue";
                rq.SetAttribute("iterator", iterator);
                if (!string.IsNullOrEmpty(iteratorID)) rq.SetAttribute("iteratorID", iteratorID);
                XmlElement max = inputXMLDoc.CreateElement("MaxReturned");
                max.InnerText = "10";
                rq.AppendChild(max);
            }
            else
            {
                rq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ListID!;
            }

            XmlElement owner = inputXMLDoc.CreateElement("OwnerID");
            owner.InnerText = "0";
            rq.AppendChild(owner);

            try
            {
                string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
                var xdoc = XDocument.Parse(response);
                var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
                return Content(json, "application/json");
            }
            catch (QbSdkException ex)
            {
                return StatusCode(500, new { errorCode = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = "UNEXPECTED_ERROR", message = ex.Message });
            }
        }

        /// <summary>
        /// Create a new item (Inventory or Service)
        /// </summary>
        /// <param name="dto">Item payload</param>
        /// <returns>Created item data in JSON format</returns>
        [HttpPost]
        [SwaggerRequestExample(typeof(ItemAddDto), typeof(MyWebApp.Swagger.Examples.ItemAddDtoExample))]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.ItemAddResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Post([FromBody] ItemAddDto dto)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            string itemType = string.IsNullOrWhiteSpace(dto.ItemType) ? "Inventory" : dto.ItemType;
            
            XmlElement rq = inputXMLDoc.CreateElement(itemType == "Inventory" ? "ItemInventoryAddRq" : "ItemServiceAddRq");
            qbXMLMsgsRq.AppendChild(rq);
            
            XmlElement add = inputXMLDoc.CreateElement(itemType == "Inventory" ? "ItemInventoryAdd" : "ItemServiceAdd");
            rq.AppendChild(add);

            if (!string.IsNullOrWhiteSpace(dto.Name)) add.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Description)) add.AppendChild(inputXMLDoc.CreateElement("Description")).InnerText = dto.Description;
            if (!string.IsNullOrWhiteSpace(dto.IsActive)) add.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = dto.IsActive;
            
            if (itemType == "Inventory")
            {
                if (dto.PurchaseCost.HasValue) add.AppendChild(inputXMLDoc.CreateElement("PurchaseCost")).InnerText = dto.PurchaseCost.Value.ToString();
                if (dto.SalesPrice.HasValue) add.AppendChild(inputXMLDoc.CreateElement("SalesPrice")).InnerText = dto.SalesPrice.Value.ToString();
                if (dto.QuantityOnHand.HasValue) add.AppendChild(inputXMLDoc.CreateElement("QuantityOnHand")).InnerText = dto.QuantityOnHand.Value.ToString();
                if (!string.IsNullOrWhiteSpace(dto.IncomeAccountFullName))
                {
                    var income = inputXMLDoc.CreateElement("IncomeAccountRef"); add.AppendChild(income);
                    income.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.IncomeAccountFullName;
                }
                if (!string.IsNullOrWhiteSpace(dto.CogsAccountFullName))
                {
                    var cogs = inputXMLDoc.CreateElement("COGSAccountRef"); add.AppendChild(cogs);
                    cogs.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.CogsAccountFullName;
                }
                if (!string.IsNullOrWhiteSpace(dto.AssetAccountFullName))
                {
                    var asset = inputXMLDoc.CreateElement("AssetAccountRef"); add.AppendChild(asset);
                    asset.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.AssetAccountFullName;
                }
            }
            else
            {
                if (dto.Rate.HasValue || !string.IsNullOrWhiteSpace(dto.Description) || !string.IsNullOrWhiteSpace(dto.AccountRefFullName))
                {
                    var sop = inputXMLDoc.CreateElement("SalesOrPurchase");
                    add.AppendChild(sop);
                    if (!string.IsNullOrWhiteSpace(dto.Description)) sop.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = dto.Description;
                    if (dto.Rate.HasValue) sop.AppendChild(inputXMLDoc.CreateElement("Price")).InnerText = dto.Rate.Value.ToString();
                    if (!string.IsNullOrWhiteSpace(dto.AccountRefFullName))
                    {
                        var acct = inputXMLDoc.CreateElement("AccountRef"); sop.AppendChild(acct);
                        acct.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.AccountRefFullName;
                    }
                }
            }

            try
            {
                string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
                var xdoc = XDocument.Parse(response);
                var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
                return Content(json, "application/json");
            }
            catch (QbSdkException ex)
            {
                return StatusCode(500, new { errorCode = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = "UNEXPECTED_ERROR", message = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing item
        /// </summary>
        /// <param name="dto">Item modification payload</param>
        /// <returns>Updated item data in JSON format</returns>
        [HttpPut]
        [SwaggerRequestExample(typeof(ItemModDto), typeof(MyWebApp.Swagger.Examples.ItemModDtoExample))]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.ItemModResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Put([FromBody] ItemModDto dto)
        {
            string listId = dto.ListID;
            string editSeq = dto.EditSequence;
            string itemType = string.IsNullOrWhiteSpace(dto.ItemType) ? "Inventory" : dto.ItemType;

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement(itemType == "Inventory" ? "ItemInventoryModRq" : "ItemServiceModRq");
            qbXMLMsgsRq.AppendChild(rq);
            
            XmlElement mod = inputXMLDoc.CreateElement(itemType == "Inventory" ? "ItemInventoryMod" : "ItemServiceMod");
            rq.AppendChild(mod);
            mod.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = listId;
            mod.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = editSeq;

            if (!string.IsNullOrWhiteSpace(dto.Name)) mod.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Description)) mod.AppendChild(inputXMLDoc.CreateElement("Description")).InnerText = dto.Description;
            if (!string.IsNullOrWhiteSpace(dto.IsActive)) mod.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = dto.IsActive;
            
            if (itemType == "Inventory")
            {
                if (dto.PurchaseCost.HasValue) mod.AppendChild(inputXMLDoc.CreateElement("PurchaseCost")).InnerText = dto.PurchaseCost.Value.ToString();
                if (dto.SalesPrice.HasValue) mod.AppendChild(inputXMLDoc.CreateElement("SalesPrice")).InnerText = dto.SalesPrice.Value.ToString();
                if (!string.IsNullOrWhiteSpace(dto.IncomeAccountFullName))
                {
                    var income = inputXMLDoc.CreateElement("IncomeAccountRef"); mod.AppendChild(income);
                    income.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.IncomeAccountFullName;
                }
                if (!string.IsNullOrWhiteSpace(dto.CogsAccountFullName))
                {
                    var cogs = inputXMLDoc.CreateElement("COGSAccountRef"); mod.AppendChild(cogs);
                    cogs.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.CogsAccountFullName;
                }
                if (!string.IsNullOrWhiteSpace(dto.AssetAccountFullName))
                {
                    var asset = inputXMLDoc.CreateElement("AssetAccountRef"); mod.AppendChild(asset);
                    asset.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.AssetAccountFullName;
                }
            }
            else
            {
                if (dto.Rate.HasValue || !string.IsNullOrWhiteSpace(dto.Description) || !string.IsNullOrWhiteSpace(dto.AccountRefFullName))
                {
                    var sop = inputXMLDoc.CreateElement("SalesOrPurchase");
                    mod.AppendChild(sop);
                    if (!string.IsNullOrWhiteSpace(dto.Description)) sop.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = dto.Description;
                    if (dto.Rate.HasValue) sop.AppendChild(inputXMLDoc.CreateElement("Price")).InnerText = dto.Rate.Value.ToString();
                    if (!string.IsNullOrWhiteSpace(dto.AccountRefFullName))
                    {
                        var acct = inputXMLDoc.CreateElement("AccountRef"); sop.AppendChild(acct);
                        acct.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.AccountRefFullName;
                    }
                }
            }

            try
            {
                string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
                var xdoc = XDocument.Parse(response);
                var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
                return Content(json, "application/json");
            }
            catch (QbSdkException ex)
            {
                return StatusCode(500, new { errorCode = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = "UNEXPECTED_ERROR", message = ex.Message });
            }
        }

        /// <summary>
        /// Delete an item
        /// </summary>
        /// <param name="ListID">Item ListID to delete</param>
        /// <returns>Deletion result in JSON format</returns>
        [HttpDelete]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.ItemDeleteResponseExample))]
        public IActionResult Delete([FromQuery] string ListID)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("ListDelRq");
            qbXMLMsgsRq.AppendChild(rq);
            rq.AppendChild(inputXMLDoc.CreateElement("ListDelType")).InnerText = "Item";
            rq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ListID;

            try
            {
                string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
                var xdoc = XDocument.Parse(response);
                var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
                return Content(json, "application/json");
            }
            catch (QbSdkException ex)
            {
                return StatusCode(500, new { errorCode = ex.ErrorCode, message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { errorCode = "UNEXPECTED_ERROR", message = ex.Message });
            }
        }
    }
}


