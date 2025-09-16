using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using MyWebApp.Models;
using System.Text.Json;
using Swashbuckle.AspNetCore.Filters;
using System.Globalization;
using Swashbuckle.AspNetCore.Annotations;

namespace MyWebApp.Controllers
{
    /// <summary>
    /// Invoice management operations for QuickBooks Desktop
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IQbSessionService _qb;

        public InvoiceController(IQbSessionService qb)
        {
            _qb = qb;
        }

        /// <summary>
        /// Get invoices with optional pagination or specific invoice by TxnID
        /// </summary>
        /// <param name="TxnID">Optional invoice TxnID for specific invoice lookup</param>
        /// <param name="iteratorID">Optional iterator ID for pagination continuation</param>
        /// <returns>Invoice data in JSON format</returns>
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

            XmlElement rq = inputXMLDoc.CreateElement("InvoiceQueryRq");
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
        /// Create a new invoice
        /// </summary>
        /// <param name="dto">Invoice payload</param>
        /// <returns>Created invoice data in JSON format</returns>
        [HttpPost]
        [SwaggerRequestExample(typeof(InvoiceAddDto), typeof(MyWebApp.Swagger.Examples.InvoiceAddDtoExample))]
        [SwaggerResponse(200, "OK", typeof(object))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Post([FromBody] InvoiceAddDto dto)
        {
            string customerListId = dto.CustomerListID;

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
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

            var custRef = inputXMLDoc.CreateElement("CustomerRef");
            add.AppendChild(custRef);
            if (!string.IsNullOrWhiteSpace(dto.CustomerFullName))
            {
                custRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.CustomerFullName!;
            }
            else
            {
                custRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = customerListId;
            }

            if (!string.IsNullOrWhiteSpace(dto.TxnDate)) add.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = dto.TxnDate;
            if (!string.IsNullOrWhiteSpace(dto.RefNumber)) add.AppendChild(inputXMLDoc.CreateElement("RefNumber")).InnerText = dto.RefNumber;
            if (!string.IsNullOrWhiteSpace(dto.PONumber)) add.AppendChild(inputXMLDoc.CreateElement("PONumber")).InnerText = dto.PONumber;
            if (!string.IsNullOrWhiteSpace(dto.Memo)) add.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = dto.Memo;
            if (!string.IsNullOrWhiteSpace(dto.TermsListID))
            {
                var termsRef = inputXMLDoc.CreateElement("TermsRef"); add.AppendChild(termsRef);
                termsRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = dto.TermsListID;
            }


            if (dto.IsToBePrinted.HasValue) add.AppendChild(inputXMLDoc.CreateElement("IsToBePrinted")).InnerText = dto.IsToBePrinted.Value.ToString().ToLowerInvariant();
            if (dto.IsToBeEmailed.HasValue) add.AppendChild(inputXMLDoc.CreateElement("IsToBeEmailed")).InnerText = dto.IsToBeEmailed.Value.ToString().ToLowerInvariant();

            if (dto.Line != null)
            {
                foreach (var l in dto.Line)
                {
                    var lineAdd = inputXMLDoc.CreateElement("InvoiceLineAdd");
                    add.AppendChild(lineAdd);
                    var itemRef = inputXMLDoc.CreateElement("ItemRef");
                    lineAdd.AppendChild(itemRef);
                    itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = l.ItemListID;
                    if (!string.IsNullOrWhiteSpace(l.Desc)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = l.Desc;
                    if (l.Amount.HasValue)
                    {
                        lineAdd.AppendChild(inputXMLDoc.CreateElement("Amount")).InnerText = l.Amount.Value.ToString("0.00", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        if (l.Quantity.HasValue) lineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = l.Quantity.Value.ToString(CultureInfo.InvariantCulture);
                        if (l.Rate.HasValue) lineAdd.AppendChild(inputXMLDoc.CreateElement("Rate")).InnerText = l.Rate.Value.ToString("0.00", CultureInfo.InvariantCulture);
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
        /// Update an existing invoice (requires TxnID and EditSequence)
        /// </summary>
        /// <param name="dto">Invoice modification payload</param>
        /// <returns>Updated invoice data in JSON format</returns>
        [HttpPut]
        [SwaggerRequestExample(typeof(InvoiceModDto), typeof(MyWebApp.Swagger.Examples.InvoiceModDtoExample))]
        [SwaggerResponse(200, "OK", typeof(object))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Put([FromBody] InvoiceModDto dto)
        {
            string txnId = dto.TxnID;
            string editSeq = dto.EditSequence;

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

            if (!string.IsNullOrWhiteSpace(dto.RefNumber)) mod.AppendChild(inputXMLDoc.CreateElement("RefNumber")).InnerText = dto.RefNumber;
            if (!string.IsNullOrWhiteSpace(dto.PONumber)) mod.AppendChild(inputXMLDoc.CreateElement("PONumber")).InnerText = dto.PONumber;
            if (!string.IsNullOrWhiteSpace(dto.Memo)) mod.AppendChild(inputXMLDoc.CreateElement("Memo")).InnerText = dto.Memo;
            if (!string.IsNullOrWhiteSpace(dto.TxnDate)) mod.AppendChild(inputXMLDoc.CreateElement("TxnDate")).InnerText = dto.TxnDate;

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
        /// Delete an invoice
        /// </summary>
        /// <param name="TxnID">Invoice TxnID to delete</param>
        /// <returns>Deletion result in JSON format</returns>
        [HttpDelete]
        [SwaggerResponse(200, "OK", typeof(object))]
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
            rq.AppendChild(inputXMLDoc.CreateElement("TxnDelType")).InnerText = "Invoice";
            rq.AppendChild(inputXMLDoc.CreateElement("TxnID")).InnerText = TxnID;

            string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
            var xdoc = XDocument.Parse(response);
            var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
            return Content(json, "application/json");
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
            if (line.TryGetProperty("Desc", out var desc)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Desc")).InnerText = desc.GetString();
            if (line.TryGetProperty("Quantity", out var qty)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Quantity")).InnerText = qty.GetRawText();
            if (line.TryGetProperty("Rate", out var rate)) lineAdd.AppendChild(inputXMLDoc.CreateElement("Rate")).InnerText = rate.GetRawText();
        }
    }
}


