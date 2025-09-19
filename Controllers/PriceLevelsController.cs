using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using MyWebApp.Models;
using Swashbuckle.AspNetCore.Filters;

namespace MyWebApp.Controllers
{
    /// <summary>
    /// Price Level management operations for QuickBooks Desktop
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PriceLevelsController : ControllerBase
    {
        private readonly IQbSessionService _qb;

        public PriceLevelsController(IQbSessionService qb)
        {
            _qb = qb;
        }

        /// <summary>
        /// Get price levels with optional pagination or specific price level by ListID
        /// </summary>
        /// <param name="ListID">Optional price level ListID for specific lookup</param>
        /// <param name="iteratorID">Optional iterator ID for pagination continuation</param>
        /// <returns>Price level data in JSON format</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.PriceLevelGetResponseExample))]
        public IActionResult Get([FromQuery] string? ListID, [FromQuery] string? iteratorID)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("PriceLevelQueryRq");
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
        /// Create a new price level
        /// </summary>
        /// <param name="dto">Price level payload</param>
        /// <returns>Created price level data in JSON format</returns>
        [HttpPost]
        [SwaggerRequestExample(typeof(PriceLevelAddDto), typeof(MyWebApp.Swagger.Examples.PriceLevelAddDtoExample))]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.PriceLevelAddResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Post([FromBody] PriceLevelAddDto dto)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("PriceLevelAddRq");
            qbXMLMsgsRq.AppendChild(rq);
            XmlElement add = inputXMLDoc.CreateElement("PriceLevelAdd");
            rq.AppendChild(add);

            if (!string.IsNullOrWhiteSpace(dto.Name)) add.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.IsActive)) add.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = dto.IsActive;

            if (dto.PriceLevelPerItem != null && dto.PriceLevelPerItem.Count > 0)
            {
                foreach (var item in dto.PriceLevelPerItem)
                {
                    var perItem = inputXMLDoc.CreateElement("PriceLevelPerItemRet");
                    add.AppendChild(perItem);
                    
                    if (!string.IsNullOrWhiteSpace(item.ItemRefListID))
                    {
                        var itemRef = inputXMLDoc.CreateElement("ItemRef");
                        perItem.AppendChild(itemRef);
                        itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = item.ItemRefListID;
                    }
                    if (!string.IsNullOrWhiteSpace(item.ItemRefFullName))
                    {
                        var itemRef = inputXMLDoc.CreateElement("ItemRef");
                        perItem.AppendChild(itemRef);
                        itemRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = item.ItemRefFullName;
                    }
                    if (item.CustomPrice.HasValue) perItem.AppendChild(inputXMLDoc.CreateElement("CustomPrice")).InnerText = item.CustomPrice.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
                    if (item.CustomPricePercent.HasValue) perItem.AppendChild(inputXMLDoc.CreateElement("CustomPricePercent")).InnerText = item.CustomPricePercent.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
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
        /// Update an existing price level
        /// </summary>
        /// <param name="dto">Price level modification payload</param>
        /// <returns>Updated price level data in JSON format</returns>
        [HttpPut]
        [SwaggerRequestExample(typeof(PriceLevelModDto), typeof(MyWebApp.Swagger.Examples.PriceLevelModDtoExample))]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.PriceLevelModResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Put([FromBody] PriceLevelModDto dto)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("PriceLevelModRq");
            qbXMLMsgsRq.AppendChild(rq);
            XmlElement mod = inputXMLDoc.CreateElement("PriceLevelMod");
            rq.AppendChild(mod);
            mod.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = dto.ListID;
            mod.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = dto.EditSequence;

            if (!string.IsNullOrWhiteSpace(dto.Name)) mod.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.IsActive)) mod.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = dto.IsActive;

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
        /// Delete a price level
        /// </summary>
        /// <param name="ListID">Price level ListID to delete</param>
        /// <returns>Deletion result in JSON format</returns>
        [HttpDelete]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.PriceLevelDeleteResponseExample))]
        public IActionResult Delete([FromQuery] string ListID)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("ListDelRq");
            qbXMLMsgsRq.AppendChild(rq);
            rq.AppendChild(inputXMLDoc.CreateElement("ListDelType")).InnerText = "PriceLevel";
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
