using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using MyWebApp.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Globalization;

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
        /// Get price levels with comprehensive query options including pagination, filtering, and specific lookups
        /// </summary>
        /// <param name="ListID">Optional price level ListID(s) for specific price level lookup</param>
        /// <param name="FullName">Optional price level FullName(s) for specific price level lookup</param>
        /// <param name="metaData">Optional metadata level (NoMetaData, MetaDataOnly, MetaDataAndResponseData)</param>
        /// <param name="MaxReturned">Optional maximum number of records to return</param>
        /// <param name="ActiveStatus">Optional active status filter (ActiveOnly, InactiveOnly, All)</param>
        /// <param name="FromModifiedDate">Optional start date for modified date range filter</param>
        /// <param name="ToModifiedDate">Optional end date for modified date range filter</param>
        /// <param name="NameFilterMatchCriterion">Optional name filter criterion (StartsWith, Contains, EndsWith)</param>
        /// <param name="NameFilterName">Optional name filter value</param>
        /// <param name="NameRangeFilterFromName">Optional name range filter start name</param>
        /// <param name="NameRangeFilterToName">Optional name range filter end name</param>
        /// <param name="ItemRefListID">Optional item reference ListID for filtering</param>
        /// <param name="ItemRefFullName">Optional item reference FullName for filtering</param>
        /// <param name="CurrencyFilterListID">Optional currency filter ListID(s)</param>
        /// <param name="CurrencyFilterFullName">Optional currency filter FullName(s)</param>
        /// <param name="IncludeRetElement">Optional specific fields to return</param>
        /// <returns>Price level data in JSON format</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.PriceLevelGetResponseExample))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.PriceLevelGetFilteredResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.PriceLevelErrorResponseExample))]
        [Produces("application/json")]
        public IActionResult Get(
            [FromQuery] string[]? ListID,
            [FromQuery] string[]? FullName,
            [FromQuery] string? metaData,
            [FromQuery] int? MaxReturned,
            [FromQuery] string? ActiveStatus,
            [FromQuery] string? FromModifiedDate,
            [FromQuery] string? ToModifiedDate,
            [FromQuery] string? NameFilterMatchCriterion,
            [FromQuery] string? NameFilterName,
            [FromQuery] string? NameRangeFilterFromName,
            [FromQuery] string? NameRangeFilterToName,
            [FromQuery] string? ItemRefListID,
            [FromQuery] string? ItemRefFullName,
            [FromQuery] string[]? CurrencyFilterListID,
            [FromQuery] string[]? CurrencyFilterFullName,
            [FromQuery] string[]? IncludeRetElement)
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

            // Set optional attributes
            if (!string.IsNullOrWhiteSpace(metaData)) rq.SetAttribute("metaData", metaData);

            // Determine query type and build accordingly
            bool hasListID = ListID != null && ListID.Length > 0;
            bool hasFullName = FullName != null && FullName.Length > 0;
            bool hasFilterCriteria = MaxReturned.HasValue || !string.IsNullOrWhiteSpace(ActiveStatus) || 
                                   !string.IsNullOrWhiteSpace(FromModifiedDate) || !string.IsNullOrWhiteSpace(ToModifiedDate) ||
                                   !string.IsNullOrWhiteSpace(NameFilterName) || !string.IsNullOrWhiteSpace(NameRangeFilterFromName) ||
                                   !string.IsNullOrWhiteSpace(ItemRefListID) || !string.IsNullOrWhiteSpace(ItemRefFullName) ||
                                   (CurrencyFilterListID != null && CurrencyFilterListID.Length > 0) ||
                                   (CurrencyFilterFullName != null && CurrencyFilterFullName.Length > 0);

            if (hasListID)
            {
                // Query by ListID(s)
                foreach (var id in ListID)
                {
                    if (!string.IsNullOrWhiteSpace(id))
                    {
                        rq.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = id;
                    }
                }
            }
            else if (hasFullName)
            {
                // Query by FullName(s)
                foreach (var name in FullName)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        rq.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = name;
                    }
                }
            }
            else if (hasFilterCriteria)
            {
                // Query with filter criteria
                if (MaxReturned.HasValue)
                {
                    rq.AppendChild(inputXMLDoc.CreateElement("MaxReturned")).InnerText = MaxReturned.Value.ToString();
                }
                if (!string.IsNullOrWhiteSpace(ActiveStatus))
                {
                    rq.AppendChild(inputXMLDoc.CreateElement("ActiveStatus")).InnerText = ActiveStatus;
                }
                if (!string.IsNullOrWhiteSpace(FromModifiedDate))
                {
                    rq.AppendChild(inputXMLDoc.CreateElement("FromModifiedDate")).InnerText = FromModifiedDate;
                }
                if (!string.IsNullOrWhiteSpace(ToModifiedDate))
                {
                    rq.AppendChild(inputXMLDoc.CreateElement("ToModifiedDate")).InnerText = ToModifiedDate;
                }

                // Name filter
                if (!string.IsNullOrWhiteSpace(NameFilterName))
                {
                    var nameFilter = inputXMLDoc.CreateElement("NameFilter");
                    rq.AppendChild(nameFilter);
                    if (!string.IsNullOrWhiteSpace(NameFilterMatchCriterion))
                    {
                        nameFilter.AppendChild(inputXMLDoc.CreateElement("MatchCriterion")).InnerText = NameFilterMatchCriterion;
                    }
                    nameFilter.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = NameFilterName;
                }

                // Name range filter
                if (!string.IsNullOrWhiteSpace(NameRangeFilterFromName) || !string.IsNullOrWhiteSpace(NameRangeFilterToName))
                {
                    var nameRangeFilter = inputXMLDoc.CreateElement("NameRangeFilter");
                    rq.AppendChild(nameRangeFilter);
                    if (!string.IsNullOrWhiteSpace(NameRangeFilterFromName))
                    {
                        nameRangeFilter.AppendChild(inputXMLDoc.CreateElement("FromName")).InnerText = NameRangeFilterFromName;
                    }
                    if (!string.IsNullOrWhiteSpace(NameRangeFilterToName))
                    {
                        nameRangeFilter.AppendChild(inputXMLDoc.CreateElement("ToName")).InnerText = NameRangeFilterToName;
                    }
                }

                // Item reference filter
                if (!string.IsNullOrWhiteSpace(ItemRefListID) || !string.IsNullOrWhiteSpace(ItemRefFullName))
                {
                    var itemRef = inputXMLDoc.CreateElement("ItemRef");
                    rq.AppendChild(itemRef);
                    if (!string.IsNullOrWhiteSpace(ItemRefListID))
                    {
                        itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = ItemRefListID;
                    }
                    if (!string.IsNullOrWhiteSpace(ItemRefFullName))
                    {
                        itemRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = ItemRefFullName;
                    }
                }

                // Currency filter
                if ((CurrencyFilterListID != null && CurrencyFilterListID.Length > 0) || (CurrencyFilterFullName != null && CurrencyFilterFullName.Length > 0))
                {
                    var currencyFilter = inputXMLDoc.CreateElement("CurrencyFilter");
                    rq.AppendChild(currencyFilter);
                    if (CurrencyFilterListID != null)
                    {
                        foreach (var id in CurrencyFilterListID)
                        {
                            if (!string.IsNullOrWhiteSpace(id))
                            {
                                currencyFilter.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = id;
                            }
                        }
                    }
                    if (CurrencyFilterFullName != null)
                    {
                        foreach (var name in CurrencyFilterFullName)
                        {
                            if (!string.IsNullOrWhiteSpace(name))
                            {
                                currencyFilter.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = name;
                            }
                        }
                    }
                }
            }
            else
            {
                // Default query with pagination
                var max = inputXMLDoc.CreateElement("MaxReturned");
                max.InnerText = MaxReturned?.ToString() ?? "10";
                rq.AppendChild(max);
            }

            // Include return elements
            if (IncludeRetElement != null && IncludeRetElement.Length > 0)
            {
                foreach (var element in IncludeRetElement)
                {
                    if (!string.IsNullOrWhiteSpace(element))
                    {
                        rq.AppendChild(inputXMLDoc.CreateElement("IncludeRetElement")).InnerText = element;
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

            add.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.IsActive)) add.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = dto.IsActive;

            // Fixed percentage pricing (mutually exclusive with PriceLevelPerItem + CurrencyRef)
            if (dto.PriceLevelFixedPercentage.HasValue)
            {
                add.AppendChild(inputXMLDoc.CreateElement("PriceLevelFixedPercentage")).InnerText = dto.PriceLevelFixedPercentage.Value.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else if (dto.PriceLevelPerItem != null && dto.PriceLevelPerItem.Count > 0)
            {
                // Item-specific pricing (requires CurrencyRef)
                foreach (var item in dto.PriceLevelPerItem)
                {
                    var perItem = inputXMLDoc.CreateElement("PriceLevelPerItem");
                    add.AppendChild(perItem);

                    // Item reference
                    if (!string.IsNullOrWhiteSpace(item.ItemRefListID) || !string.IsNullOrWhiteSpace(item.ItemRefFullName))
                    {
                        var itemRef = inputXMLDoc.CreateElement("ItemRef");
                        perItem.AppendChild(itemRef);
                        if (!string.IsNullOrWhiteSpace(item.ItemRefListID))
                        {
                            itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = item.ItemRefListID;
                        }
                        if (!string.IsNullOrWhiteSpace(item.ItemRefFullName))
                        {
                            itemRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = item.ItemRefFullName;
                        }
                    }

                    // Pricing options (mutually exclusive)
                    if (item.CustomPrice.HasValue)
                    {
                        perItem.AppendChild(inputXMLDoc.CreateElement("CustomPrice")).InnerText = item.CustomPrice.Value.ToString("0.00", CultureInfo.InvariantCulture);
                    }
                    else if (item.CustomPricePercent.HasValue)
                    {
                        perItem.AppendChild(inputXMLDoc.CreateElement("CustomPricePercent")).InnerText = item.CustomPricePercent.Value.ToString("0.00", CultureInfo.InvariantCulture);
                    }
                    else if (item.AdjustPercentage.HasValue)
                    {
                        perItem.AppendChild(inputXMLDoc.CreateElement("AdjustPercentage")).InnerText = item.AdjustPercentage.Value.ToString("0.00", CultureInfo.InvariantCulture);
                        if (!string.IsNullOrWhiteSpace(item.AdjustRelativeTo))
                        {
                            perItem.AppendChild(inputXMLDoc.CreateElement("AdjustRelativeTo")).InnerText = item.AdjustRelativeTo;
                        }
                    }
                }

                // Currency reference (required when using PriceLevelPerItem)
                if (!string.IsNullOrWhiteSpace(dto.CurrencyListID) || !string.IsNullOrWhiteSpace(dto.CurrencyFullName))
                {
                    var currencyRef = inputXMLDoc.CreateElement("CurrencyRef");
                    add.AppendChild(currencyRef);
                    if (!string.IsNullOrWhiteSpace(dto.CurrencyListID))
                    {
                        currencyRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = dto.CurrencyListID;
                    }
                    if (!string.IsNullOrWhiteSpace(dto.CurrencyFullName))
                    {
                        currencyRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.CurrencyFullName;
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

            // Fixed percentage pricing (mutually exclusive with PriceLevelPerItem + CurrencyRef)
            if (dto.PriceLevelFixedPercentage.HasValue)
            {
                mod.AppendChild(inputXMLDoc.CreateElement("PriceLevelFixedPercentage")).InnerText = dto.PriceLevelFixedPercentage.Value.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else if (dto.PriceLevelPerItem != null && dto.PriceLevelPerItem.Count > 0)
            {
                // Item-specific pricing (requires CurrencyRef)
                foreach (var item in dto.PriceLevelPerItem)
                {
                    var perItem = inputXMLDoc.CreateElement("PriceLevelPerItem");
                    mod.AppendChild(perItem);

                    // Item reference
                    if (!string.IsNullOrWhiteSpace(item.ItemRefListID) || !string.IsNullOrWhiteSpace(item.ItemRefFullName))
                    {
                        var itemRef = inputXMLDoc.CreateElement("ItemRef");
                        perItem.AppendChild(itemRef);
                        if (!string.IsNullOrWhiteSpace(item.ItemRefListID))
                        {
                            itemRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = item.ItemRefListID;
                        }
                        if (!string.IsNullOrWhiteSpace(item.ItemRefFullName))
                        {
                            itemRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = item.ItemRefFullName;
                        }
                    }

                    // Pricing options (mutually exclusive)
                    if (item.CustomPrice.HasValue)
                    {
                        perItem.AppendChild(inputXMLDoc.CreateElement("CustomPrice")).InnerText = item.CustomPrice.Value.ToString("0.00", CultureInfo.InvariantCulture);
                    }
                    else if (item.CustomPricePercent.HasValue)
                    {
                        perItem.AppendChild(inputXMLDoc.CreateElement("CustomPricePercent")).InnerText = item.CustomPricePercent.Value.ToString("0.00", CultureInfo.InvariantCulture);
                    }
                    else if (item.AdjustPercentage.HasValue)
                    {
                        perItem.AppendChild(inputXMLDoc.CreateElement("AdjustPercentage")).InnerText = item.AdjustPercentage.Value.ToString("0.00", CultureInfo.InvariantCulture);
                        if (!string.IsNullOrWhiteSpace(item.AdjustRelativeTo))
                        {
                            perItem.AppendChild(inputXMLDoc.CreateElement("AdjustRelativeTo")).InnerText = item.AdjustRelativeTo;
                        }
                    }
                }

                // Currency reference (required when using PriceLevelPerItem)
                if (!string.IsNullOrWhiteSpace(dto.CurrencyListID) || !string.IsNullOrWhiteSpace(dto.CurrencyFullName))
                {
                    var currencyRef = inputXMLDoc.CreateElement("CurrencyRef");
                    mod.AppendChild(currencyRef);
                    if (!string.IsNullOrWhiteSpace(dto.CurrencyListID))
                    {
                        currencyRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = dto.CurrencyListID;
                    }
                    if (!string.IsNullOrWhiteSpace(dto.CurrencyFullName))
                    {
                        currencyRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = dto.CurrencyFullName;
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
