using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using MyWebApp.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Globalization;
using System.Text.Json;
using Swashbuckle.AspNetCore.Annotations;

namespace MyWebApp.Controllers
{
    /// <summary>
    /// Customer management operations for QuickBooks Desktop
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly IQbSessionService _qb;

        public CustomersController(IQbSessionService qb)
        {
            _qb = qb;
        }

        /// <summary>
        /// Get customers with optional pagination or specific customer by ListID
        /// </summary>
        /// <param name="ListID">Optional customer ListID for specific customer lookup</param>
        /// <param name="iteratorID">Optional iterator ID for pagination continuation</param>
        /// <returns>Customer data in JSON format</returns>
        [HttpGet]
        [SwaggerResponse(200, "OK", typeof(object))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerGetResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.CustomerGetErrorResponseExample))]
        [Produces("application/json")]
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

            XmlElement rq = inputXMLDoc.CreateElement("CustomerQueryRq");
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
        /// Create a new customer
        /// </summary>
        /// <param name="body">Customer data including Name, FirstName, LastName, etc.</param>
        /// <returns>Created customer data in JSON format</returns>
        [HttpPost]
        [SwaggerRequestExample(typeof(CustomerAddDto), typeof(MyWebApp.Swagger.Examples.CustomerAddDtoExample))]
        [SwaggerResponse(200, "OK", typeof(object))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerAddResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Post([FromBody] CustomerAddDto body)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("CustomerAddRq");
            qbXMLMsgsRq.AppendChild(rq);
            XmlElement add = inputXMLDoc.CreateElement("CustomerAdd");
            rq.AppendChild(add);

            if (!string.IsNullOrWhiteSpace(body.Name)) add.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = body.Name;
            if (!string.IsNullOrWhiteSpace(body.IsActive)) add.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = body.IsActive;
            if (!string.IsNullOrWhiteSpace(body.CompanyName)) add.AppendChild(inputXMLDoc.CreateElement("CompanyName")).InnerText = body.CompanyName;
            if (!string.IsNullOrWhiteSpace(body.Salutation)) add.AppendChild(inputXMLDoc.CreateElement("Salutation")).InnerText = body.Salutation;
            if (!string.IsNullOrWhiteSpace(body.FirstName)) add.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = body.FirstName;
            if (!string.IsNullOrWhiteSpace(body.LastName)) add.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = body.LastName;
            if (body.BillAddress != null)
            {
                var bill = inputXMLDoc.CreateElement("BillAddress");
                add.AppendChild(bill);
                if (!string.IsNullOrWhiteSpace(body.BillAddress.Addr1)) bill.AppendChild(inputXMLDoc.CreateElement("Addr1")).InnerText = body.BillAddress.Addr1;
                if (!string.IsNullOrWhiteSpace(body.BillAddress.City)) bill.AppendChild(inputXMLDoc.CreateElement("City")).InnerText = body.BillAddress.City;
                if (!string.IsNullOrWhiteSpace(body.BillAddress.State)) bill.AppendChild(inputXMLDoc.CreateElement("State")).InnerText = body.BillAddress.State;
                if (!string.IsNullOrWhiteSpace(body.BillAddress.PostalCode)) bill.AppendChild(inputXMLDoc.CreateElement("PostalCode")).InnerText = body.BillAddress.PostalCode;
            }
            if (!string.IsNullOrWhiteSpace(body.Phone)) add.AppendChild(inputXMLDoc.CreateElement("Phone")).InnerText = body.Phone;
            if (!string.IsNullOrWhiteSpace(body.AltPhone)) add.AppendChild(inputXMLDoc.CreateElement("AltPhone")).InnerText = body.AltPhone;
            if (!string.IsNullOrWhiteSpace(body.Email)) add.AppendChild(inputXMLDoc.CreateElement("Email")).InnerText = body.Email;
            if (!string.IsNullOrWhiteSpace(body.TermsFullName))
            {
                var terms = inputXMLDoc.CreateElement("TermsRef"); add.AppendChild(terms);
                terms.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.TermsFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.ParentFullName))
            {
                var parent = inputXMLDoc.CreateElement("ParentRef"); add.AppendChild(parent);
                parent.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ParentFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.JobStatus)) add.AppendChild(inputXMLDoc.CreateElement("JobStatus")).InnerText = body.JobStatus;
            if (!string.IsNullOrWhiteSpace(body.JobStartDate)) add.AppendChild(inputXMLDoc.CreateElement("JobStartDate")).InnerText = body.JobStartDate;
            if (!string.IsNullOrWhiteSpace(body.JobProjectedEndDate)) add.AppendChild(inputXMLDoc.CreateElement("JobProjectedEndDate")).InnerText = body.JobProjectedEndDate;
            if (!string.IsNullOrWhiteSpace(body.JobEndDate)) add.AppendChild(inputXMLDoc.CreateElement("JobEndDate")).InnerText = body.JobEndDate;
            if (!string.IsNullOrWhiteSpace(body.JobDesc)) add.AppendChild(inputXMLDoc.CreateElement("JobDesc")).InnerText = body.JobDesc;
            if (!string.IsNullOrWhiteSpace(body.AccountNumber)) add.AppendChild(inputXMLDoc.CreateElement("AccountNumber")).InnerText = body.AccountNumber;
            if (body.CreditLimit.HasValue) add.AppendChild(inputXMLDoc.CreateElement("CreditLimit")).InnerText = body.CreditLimit.Value.ToString("0.00", CultureInfo.InvariantCulture);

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
        /// Update an existing customer
        /// </summary>
        /// <param name="body">Customer data including ListID, EditSequence, and fields to update</param>
        /// <returns>Updated customer data in JSON format</returns>
        [HttpPut]
        [SwaggerRequestExample(typeof(CustomerModDto), typeof(MyWebApp.Swagger.Examples.CustomerModDtoExample))]
        [SwaggerResponse(200, "OK", typeof(object))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerModResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.CustomerModErrorResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Put([FromBody] CustomerModDto body)
        {
            string listId = body.ListID;
            string editSeq = body.EditSequence;

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", null, null));
            inputXMLDoc.AppendChild(inputXMLDoc.CreateProcessingInstruction("qbxml", "version=\"13.0\""));
            XmlElement qbXML = inputXMLDoc.CreateElement("QBXML");
            inputXMLDoc.AppendChild(qbXML);
            XmlElement qbXMLMsgsRq = inputXMLDoc.CreateElement("QBXMLMsgsRq");
            qbXML.AppendChild(qbXMLMsgsRq);
            qbXMLMsgsRq.SetAttribute("onError", "stopOnError");

            XmlElement rq = inputXMLDoc.CreateElement("CustomerModRq");
            qbXMLMsgsRq.AppendChild(rq);
            XmlElement mod = inputXMLDoc.CreateElement("CustomerMod");
            rq.AppendChild(mod);
            mod.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = listId;
            mod.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = editSeq;

            if (!string.IsNullOrWhiteSpace(body.Name)) mod.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = body.Name;
            if (!string.IsNullOrWhiteSpace(body.FirstName)) mod.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = body.FirstName;
            if (!string.IsNullOrWhiteSpace(body.LastName)) mod.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = body.LastName;
            if (!string.IsNullOrWhiteSpace(body.CompanyName)) mod.AppendChild(inputXMLDoc.CreateElement("CompanyName")).InnerText = body.CompanyName;
            if (!string.IsNullOrWhiteSpace(body.Phone)) mod.AppendChild(inputXMLDoc.CreateElement("Phone")).InnerText = body.Phone;
            if (!string.IsNullOrWhiteSpace(body.Email)) mod.AppendChild(inputXMLDoc.CreateElement("Email")).InnerText = body.Email;
            if (!string.IsNullOrWhiteSpace(body.IsActive)) mod.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = body.IsActive;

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
        /// Delete a customer
        /// </summary>
        /// <param name="ListID">Customer ListID to delete</param>
        /// <returns>Deletion result in JSON format</returns>
        [HttpDelete]
        [SwaggerResponse(200, "OK", typeof(object))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerDeleteResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.CustomerDeleteErrorResponseExample))]
        [Produces("application/json")]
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
            rq.AppendChild(inputXMLDoc.CreateElement("ListDelType")).InnerText = "Customer";
            rq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ListID;

            string response = _qb.ProcessRequest(inputXMLDoc.OuterXml);
            var xdoc = XDocument.Parse(response);
            var json = XmlJsonConverter.ConvertXmlToJsonString(xdoc);
            return Content(json, "application/json");
        }
    }
}


