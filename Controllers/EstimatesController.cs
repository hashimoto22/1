using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using MyWebApp.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Text.Json;

namespace MyWebApp.Controllers
{
    /// <summary>
    /// Estimate management operations for QuickBooks Desktop
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EstimatesController : ControllerBase
    {
        private readonly IQbSessionService _qb;

        public EstimatesController(IQbSessionService qb)
        {
            _qb = qb;
        }

        /// <summary>
        /// Get estimates with optional pagination or specific estimate by TxnID
        /// </summary>
        /// <param name="TxnID">Optional estimate TxnID for specific estimate lookup</param>
        /// <param name="iteratorID">Optional iterator ID for pagination continuation</param>
        /// <returns>Estimate data in JSON format</returns>
        [HttpGet]
        public IActionResult Get([FromQuery] string? TxnID, [FromQuery] string? iteratorID)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("EstimateQueryRq");
            qbXMLMsgsRq.AppendChild(rq);

            bool isIdQuery = !string.IsNullOrEmpty(TxnID);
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
                rq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = TxnID!;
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
        /// Create a new estimate
        /// </summary>
        /// <param name="body">Estimate data including CustomerRef, TxnDate, Line items, etc.</param>
        /// <returns>Created estimate data in JSON format</returns>
        [HttpPost]
        [SwaggerRequestExample(typeof(EstimateAddDto), typeof(MyWebApp.Swagger.Examples.EstimateAddDtoExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Post([FromBody] EstimateAddDto body)
        {
            string customerListId = body.CustomerListID;

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("EstimateAddRq");
            qbXMLMsgsRq.AppendChild(rq);
            XmlElement add = inputXMLDoc.CreateElement("EstimateAdd");
            rq.AppendChild(add);

            var custRef = inputXMLDoc.CreateElement("CustomerRef");
            add.AppendChild(custRef);
            custRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = customerListId;

            if (!string.IsNullOrWhiteSpace(body.TxnDate)) add.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = body.TxnDate;
            if (!string.IsNullOrWhiteSpace(body.RefNumber)) add.AppendChild(inputXMLDoc.CreateElement("RefNumber")).InnerText = body.RefNumber;
            if (!string.IsNullOrWhiteSpace(body.PONumber)) add.AppendChild(inputXMLDoc.CreateElement("PONumber")).InnerText = body.PONumber;
            if (!string.IsNullOrWhiteSpace(body.Memo)) add.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = body.Memo;
            if (!string.IsNullOrWhiteSpace(body.TermsListID))
            {
                var termsRef = inputXMLDoc.CreateElement("TermsRef"); add.AppendChild(termsRef);
                termsRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.TermsListID;
            }

            if (body.Line != null)
            {
                foreach (var l in body.Line)
                {
                    var lineAdd = inputXMLDoc.CreateElement("EstimateLineAdd");
                    add.AppendChild(lineAdd);
                    var itemRef = inputXMLDoc.CreateElement("ItemRef");
                    lineAdd.AppendChild(itemRef);
                    itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = l.ItemListID;
                    if (!string.IsNullOrWhiteSpace(l.Desc)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = l.Desc;
                    if (l.Quantity.HasValue) lineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = l.Quantity.Value.ToString();
                    if (l.Rate.HasValue) lineAdd.AppendChild(inputXMLDoc.CreateElement("Rate")).InnerText = l.Rate.Value.ToString();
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
        /// Update an existing estimate
        /// </summary>
        /// <param name="body">Estimate modification payload</param>
        /// <returns>Updated estimate data in JSON format</returns>
        [HttpPut]
        [SwaggerRequestExample(typeof(EstimateModDto), typeof(MyWebApp.Swagger.Examples.EstimateModDtoExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Put([FromBody] EstimateModDto body)
        {
            string txnId = body.TxnID;
            string editSeq = body.EditSequence;

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("EstimateModRq");
            qbXMLMsgsRq.AppendChild(rq);
            XmlElement mod = inputXMLDoc.CreateElement("EstimateMod");
            rq.AppendChild(mod);
            mod.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = txnId;
            mod.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = editSeq;

            if (!string.IsNullOrWhiteSpace(body.RefNumber)) mod.AppendChild(inputXMLDoc.CreateElement("RefNumber")).InnerText = body.RefNumber;
            if (!string.IsNullOrWhiteSpace(body.PONumber)) mod.AppendChild(inputXMLDoc.CreateElement("PONumber")).InnerText = body.PONumber;
            if (!string.IsNullOrWhiteSpace(body.Memo)) mod.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = body.Memo;
            if (!string.IsNullOrWhiteSpace(body.TxnDate)) mod.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = body.TxnDate;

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
        /// Delete an estimate
        /// </summary>
        /// <param name="TxnID">Estimate TxnID to delete</param>
        /// <returns>Deletion result in JSON format</returns>
        [HttpDelete]
        public IActionResult Delete([FromQuery] string TxnID)
        {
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
            rq.AppendChild(inputXMLDoc.CreateElement("TxnDelType")).InnerText = "Estimate";
            rq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = TxnID;

            string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
            var xdoc = XDocument.Parse(response);
            var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
            return Content(json, "application/json");
        }

        private static void AppendEstimateLineAdd(XmlDocument inputXMLDoc, XmlElement add, JsonElement line)
        {
            var lineAdd = inputXMLDoc.CreateElement("EstimateLineAdd");
            add.AppendChild(lineAdd);
            var itemRef = inputXMLDoc.CreateElement("ItemRef");
            lineAdd.AppendChild(itemRef);
            if (line.TryGetProperty("ItemRef", out var item) && item.TryGetProperty("ListID", out var itemListId))
            {
                itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = itemListId.GetString();
            }
            if (line.TryGetProperty("Desc", out var desc)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = desc.GetString();
            if (line.TryGetProperty("Quantity", out var qty)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = qty.GetRawText();
            if (line.TryGetProperty("Rate", out var rate)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Rate")).InnerText = rate.GetRawText();
        }
    }
}


