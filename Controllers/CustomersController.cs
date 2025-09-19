using Microsoft.AspNetCore.Mvc;
using MyWebApp.Services;
using System.Xml;
using System.Xml.Linq;
using MyWebApp.Utils;
using MyWebApp.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Globalization;
using System.Text.Json;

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
        /// Get customers with comprehensive query options including pagination, filtering, and specific lookups
        /// </summary>
        /// <param name="ListID">Optional customer ListID(s) for specific customer lookup</param>
        /// <param name="FullName">Optional customer FullName(s) for specific customer lookup</param>
        /// <param name="iteratorID">Optional iterator ID for pagination continuation</param>
        /// <param name="metaData">Optional metadata level (NoMetaData, MetaDataOnly, MetaDataAndResponseData)</param>
        /// <param name="iterator">Optional iterator type (Start, Continue, Stop)</param>
        /// <param name="MaxReturned">Optional maximum number of records to return</param>
        /// <param name="ActiveStatus">Optional active status filter (ActiveOnly, InactiveOnly, All)</param>
        /// <param name="FromModifiedDate">Optional start date for modified date range filter</param>
        /// <param name="ToModifiedDate">Optional end date for modified date range filter</param>
        /// <param name="NameFilterMatchCriterion">Optional name filter criterion (StartsWith, Contains, EndsWith)</param>
        /// <param name="NameFilterName">Optional name filter value</param>
        /// <param name="NameRangeFilterFromName">Optional name range filter start name</param>
        /// <param name="NameRangeFilterToName">Optional name range filter end name</param>
        /// <param name="TotalBalanceFilterOperator">Optional total balance filter operator (LessThan, LessThanEqual, Equal, GreaterThan, GreaterThanEqual)</param>
        /// <param name="TotalBalanceFilterAmount">Optional total balance filter amount</param>
        /// <param name="CurrencyFilterListID">Optional currency filter ListID(s)</param>
        /// <param name="CurrencyFilterFullName">Optional currency filter FullName(s)</param>
        /// <param name="ClassFilterListID">Optional class filter ListID(s)</param>
        /// <param name="ClassFilterFullName">Optional class filter FullName(s)</param>
        /// <param name="ClassFilterListIDWithChildren">Optional class filter ListID with children</param>
        /// <param name="ClassFilterFullNameWithChildren">Optional class filter FullName with children</param>
        /// <param name="IncludeRetElement">Optional specific fields to return</param>
        /// <param name="OwnerID">Optional owner ID for custom fields</param>
        /// <returns>Customer data in JSON format</returns>
        [HttpGet]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerGetResponseExample))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerGetFilteredResponseExample))]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerGetPaginationResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.CustomerGetErrorResponseExample))]
        [Produces("application/json")]
        public IActionResult Get(
            [FromQuery] string[]? ListID,
            [FromQuery] string[]? FullName,
            [FromQuery] string? iteratorID,
            [FromQuery] string? metaData,
            [FromQuery] string? iterator,
            [FromQuery] int? MaxReturned,
            [FromQuery] string? ActiveStatus,
            [FromQuery] string? FromModifiedDate,
            [FromQuery] string? ToModifiedDate,
            [FromQuery] string? NameFilterMatchCriterion,
            [FromQuery] string? NameFilterName,
            [FromQuery] string? NameRangeFilterFromName,
            [FromQuery] string? NameRangeFilterToName,
            [FromQuery] string? TotalBalanceFilterOperator,
            [FromQuery] decimal? TotalBalanceFilterAmount,
            [FromQuery] string[]? CurrencyFilterListID,
            [FromQuery] string[]? CurrencyFilterFullName,
            [FromQuery] string[]? ClassFilterListID,
            [FromQuery] string[]? ClassFilterFullName,
            [FromQuery] string? ClassFilterListIDWithChildren,
            [FromQuery] string? ClassFilterFullNameWithChildren,
            [FromQuery] string[]? IncludeRetElement,
            [FromQuery] string[]? OwnerID)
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

            // Set optional attributes
            if (!string.IsNullOrWhiteSpace(metaData)) rq.SetAttribute("metaData", metaData);
            if (!string.IsNullOrWhiteSpace(iterator)) rq.SetAttribute("iterator", iterator);
            if (!string.IsNullOrWhiteSpace(iteratorID)) rq.SetAttribute("iteratorID", iteratorID);

            // Determine query type and build accordingly
            bool hasListID = ListID != null && ListID.Length > 0;
            bool hasFullName = FullName != null && FullName.Length > 0;
            bool hasFilterCriteria = MaxReturned.HasValue || !string.IsNullOrWhiteSpace(ActiveStatus) || 
                                   !string.IsNullOrWhiteSpace(FromModifiedDate) || !string.IsNullOrWhiteSpace(ToModifiedDate) ||
                                   !string.IsNullOrWhiteSpace(NameFilterName) || !string.IsNullOrWhiteSpace(NameRangeFilterFromName) ||
                                   TotalBalanceFilterAmount.HasValue || (CurrencyFilterListID != null && CurrencyFilterListID.Length > 0) ||
                                   (CurrencyFilterFullName != null && CurrencyFilterFullName.Length > 0) ||
                                   (ClassFilterListID != null && ClassFilterListID.Length > 0) ||
                                   (ClassFilterFullName != null && ClassFilterFullName.Length > 0) ||
                                   !string.IsNullOrWhiteSpace(ClassFilterListIDWithChildren) ||
                                   !string.IsNullOrWhiteSpace(ClassFilterFullNameWithChildren);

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

                // Total balance filter
                if (TotalBalanceFilterAmount.HasValue)
                {
                    var totalBalanceFilter = inputXMLDoc.CreateElement("TotalBalanceFilter");
                    rq.AppendChild(totalBalanceFilter);
                    if (!string.IsNullOrWhiteSpace(TotalBalanceFilterOperator))
                    {
                        totalBalanceFilter.AppendChild(inputXMLDoc.CreateElement("Operator")).InnerText = TotalBalanceFilterOperator;
                    }
                    totalBalanceFilter.AppendChild(inputXMLDoc.CreateElement("Amount")).InnerText = TotalBalanceFilterAmount.Value.ToString("0.00", CultureInfo.InvariantCulture);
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

                // Class filter
                if ((ClassFilterListID != null && ClassFilterListID.Length > 0) || (ClassFilterFullName != null && ClassFilterFullName.Length > 0) ||
                    !string.IsNullOrWhiteSpace(ClassFilterListIDWithChildren) || !string.IsNullOrWhiteSpace(ClassFilterFullNameWithChildren))
                {
                    var classFilter = inputXMLDoc.CreateElement("ClassFilter");
                    rq.AppendChild(classFilter);
                    if (ClassFilterListID != null)
                    {
                        foreach (var id in ClassFilterListID)
                        {
                            if (!string.IsNullOrWhiteSpace(id))
                            {
                                classFilter.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = id;
                            }
                        }
                    }
                    if (ClassFilterFullName != null)
                    {
                        foreach (var name in ClassFilterFullName)
                        {
                            if (!string.IsNullOrWhiteSpace(name))
                            {
                                classFilter.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = name;
                            }
                        }
                    }
                    if (!string.IsNullOrWhiteSpace(ClassFilterListIDWithChildren))
                    {
                        classFilter.AppendChild(inputXMLDoc.CreateElement("ListIDWithChildren")).InnerText = ClassFilterListIDWithChildren;
                    }
                    if (!string.IsNullOrWhiteSpace(ClassFilterFullNameWithChildren))
                    {
                        classFilter.AppendChild(inputXMLDoc.CreateElement("FullNameWithChildren")).InnerText = ClassFilterFullNameWithChildren;
                    }
                }
            }
            else
            {
                // Default query with pagination
                string iteratorType = string.IsNullOrEmpty(iteratorID) ? "Start" : "Continue";
                rq.SetAttribute("iterator", iteratorType);
                if (!string.IsNullOrEmpty(iteratorID)) rq.SetAttribute("iteratorID", iteratorID);
                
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

            // Owner ID for custom fields
            if (OwnerID != null && OwnerID.Length > 0)
            {
                foreach (var owner in OwnerID)
                {
                    if (!string.IsNullOrWhiteSpace(owner))
                    {
                        rq.AppendChild(inputXMLDoc.CreateElement("OwnerID")).InnerText = owner;
                    }
                }
            }
            else
            {
                // Default owner ID
                rq.AppendChild(inputXMLDoc.CreateElement("OwnerID")).InnerText = "0";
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
        /// Create a new customer with comprehensive field support
        /// </summary>
        /// <param name="body">Customer data including all QuickBooks Desktop fields</param>
        /// <returns>Created customer data in JSON format</returns>
        [HttpPost]
        [SwaggerRequestExample(typeof(CustomerAddDto), typeof(MyWebApp.Swagger.Examples.CustomerAddDtoExample))]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerAddResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.CustomerAddErrorResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Post([FromBody] CustomerAddDto body)
        {
            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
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

            // Basic info
            if (!string.IsNullOrWhiteSpace(body.Name)) add.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = body.Name;
            if (!string.IsNullOrWhiteSpace(body.IsActive)) add.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = body.IsActive;

            // Class and Parent references
            if (!string.IsNullOrWhiteSpace(body.ClassListID) || !string.IsNullOrWhiteSpace(body.ClassFullName))
            {
                var classRef = inputXMLDoc.CreateElement("ClassRef");
                add.AppendChild(classRef);
                if (!string.IsNullOrWhiteSpace(body.ClassListID)) classRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.ClassListID;
                if (!string.IsNullOrWhiteSpace(body.ClassFullName)) classRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ClassFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.ParentListID) || !string.IsNullOrWhiteSpace(body.ParentFullName))
            {
                var parentRef = inputXMLDoc.CreateElement("ParentRef");
                add.AppendChild(parentRef);
                if (!string.IsNullOrWhiteSpace(body.ParentListID)) parentRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.ParentListID;
                if (!string.IsNullOrWhiteSpace(body.ParentFullName)) parentRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ParentFullName;
            }

            // Company and personal info
            if (!string.IsNullOrWhiteSpace(body.CompanyName)) add.AppendChild(inputXMLDoc.CreateElement("CompanyName")).InnerText = body.CompanyName;
            if (!string.IsNullOrWhiteSpace(body.Salutation)) add.AppendChild(inputXMLDoc.CreateElement("Salutation")).InnerText = body.Salutation;
            if (!string.IsNullOrWhiteSpace(body.FirstName)) add.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = body.FirstName;
            if (!string.IsNullOrWhiteSpace(body.MiddleName)) add.AppendChild(inputXMLDoc.CreateElement("MiddleName")).InnerText = body.MiddleName;
            if (!string.IsNullOrWhiteSpace(body.LastName)) add.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = body.LastName;
            if (!string.IsNullOrWhiteSpace(body.Suffix)) add.AppendChild(inputXMLDoc.CreateElement("Suffix")).InnerText = body.Suffix;
            if (!string.IsNullOrWhiteSpace(body.JobTitle)) add.AppendChild(inputXMLDoc.CreateElement("JobTitle")).InnerText = body.JobTitle;

            // Addresses
            if (body.BillAddress != null)
            {
                var bill = inputXMLDoc.CreateElement("BillAddress");
                add.AppendChild(bill);
                AppendAddressFields(inputXMLDoc, bill, body.BillAddress);
            }
            if (body.ShipAddress != null)
            {
                var ship = inputXMLDoc.CreateElement("ShipAddress");
                add.AppendChild(ship);
                AppendAddressFields(inputXMLDoc, ship, body.ShipAddress);
            }
            if (body.ShipToAddress != null)
            {
                foreach (var shipTo in body.ShipToAddress)
                {
                    var shipToAddr = inputXMLDoc.CreateElement("ShipToAddress");
                    add.AppendChild(shipToAddr);
                    if (!string.IsNullOrWhiteSpace(shipTo.Name)) shipToAddr.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = shipTo.Name;
                    AppendAddressFields(inputXMLDoc, shipToAddr, shipTo);
                    if (!string.IsNullOrWhiteSpace(shipTo.DefaultShipTo)) shipToAddr.AppendChild(inputXMLDoc.CreateElement("DefaultShipTo")).InnerText = shipTo.DefaultShipTo;
                }
            }

            // Contact info
            if (!string.IsNullOrWhiteSpace(body.PrintAs)) add.AppendChild(inputXMLDoc.CreateElement("PrintAs")).InnerText = body.PrintAs;
            if (!string.IsNullOrWhiteSpace(body.Phone)) add.AppendChild(inputXMLDoc.CreateElement("Phone")).InnerText = body.Phone;
            if (!string.IsNullOrWhiteSpace(body.Mobile)) add.AppendChild(inputXMLDoc.CreateElement("Mobile")).InnerText = body.Mobile;
            if (!string.IsNullOrWhiteSpace(body.Pager)) add.AppendChild(inputXMLDoc.CreateElement("Pager")).InnerText = body.Pager;
            if (!string.IsNullOrWhiteSpace(body.AltPhone)) add.AppendChild(inputXMLDoc.CreateElement("AltPhone")).InnerText = body.AltPhone;
            if (!string.IsNullOrWhiteSpace(body.Fax)) add.AppendChild(inputXMLDoc.CreateElement("Fax")).InnerText = body.Fax;
            if (!string.IsNullOrWhiteSpace(body.Email)) add.AppendChild(inputXMLDoc.CreateElement("Email")).InnerText = body.Email;
            if (!string.IsNullOrWhiteSpace(body.Cc)) add.AppendChild(inputXMLDoc.CreateElement("Cc")).InnerText = body.Cc;
            if (!string.IsNullOrWhiteSpace(body.Contact)) add.AppendChild(inputXMLDoc.CreateElement("Contact")).InnerText = body.Contact;
            if (!string.IsNullOrWhiteSpace(body.AltContact)) add.AppendChild(inputXMLDoc.CreateElement("AltContact")).InnerText = body.AltContact;

            // Additional contacts
            if (body.AdditionalContactRef != null)
            {
                foreach (var contact in body.AdditionalContactRef)
                {
                    var addContact = inputXMLDoc.CreateElement("AdditionalContactRef");
                    add.AppendChild(addContact);
                    if (!string.IsNullOrWhiteSpace(contact.ContactName)) addContact.AppendChild(inputXMLDoc.CreateElement("ContactName")).InnerText = contact.ContactName;
                    if (!string.IsNullOrWhiteSpace(contact.ContactValue)) addContact.AppendChild(inputXMLDoc.CreateElement("ContactValue")).InnerText = contact.ContactValue;
                }
            }

            // Contacts
            if (body.Contacts != null)
            {
                foreach (var contact in body.Contacts)
                {
                    var contactEl = inputXMLDoc.CreateElement("Contacts");
                    add.AppendChild(contactEl);
                    if (!string.IsNullOrWhiteSpace(contact.Salutation)) contactEl.AppendChild(inputXMLDoc.CreateElement("Salutation")).InnerText = contact.Salutation;
                    if (!string.IsNullOrWhiteSpace(contact.FirstName)) contactEl.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = contact.FirstName;
                    if (!string.IsNullOrWhiteSpace(contact.MiddleName)) contactEl.AppendChild(inputXMLDoc.CreateElement("MiddleName")).InnerText = contact.MiddleName;
                    if (!string.IsNullOrWhiteSpace(contact.LastName)) contactEl.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = contact.LastName;
                    if (!string.IsNullOrWhiteSpace(contact.JobTitle)) contactEl.AppendChild(inputXMLDoc.CreateElement("JobTitle")).InnerText = contact.JobTitle;
                    if (contact.AdditionalContactRef != null)
                    {
                        foreach (var addContact in contact.AdditionalContactRef)
                        {
                            var addContactEl = inputXMLDoc.CreateElement("AdditionalContactRef");
                            contactEl.AppendChild(addContactEl);
                            if (!string.IsNullOrWhiteSpace(addContact.ContactName)) addContactEl.AppendChild(inputXMLDoc.CreateElement("ContactName")).InnerText = addContact.ContactName;
                            if (!string.IsNullOrWhiteSpace(addContact.ContactValue)) addContactEl.AppendChild(inputXMLDoc.CreateElement("ContactValue")).InnerText = addContact.ContactValue;
                        }
                    }
                }
            }

            // References
            if (!string.IsNullOrWhiteSpace(body.CustomerTypeListID) || !string.IsNullOrWhiteSpace(body.CustomerTypeFullName))
            {
                var customerTypeRef = inputXMLDoc.CreateElement("CustomerTypeRef");
                add.AppendChild(customerTypeRef);
                if (!string.IsNullOrWhiteSpace(body.CustomerTypeListID)) customerTypeRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.CustomerTypeListID;
                if (!string.IsNullOrWhiteSpace(body.CustomerTypeFullName)) customerTypeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.CustomerTypeFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.TermsListID) || !string.IsNullOrWhiteSpace(body.TermsFullName))
            {
                var termsRef = inputXMLDoc.CreateElement("TermsRef");
                add.AppendChild(termsRef);
                if (!string.IsNullOrWhiteSpace(body.TermsListID)) termsRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.TermsListID;
                if (!string.IsNullOrWhiteSpace(body.TermsFullName)) termsRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.TermsFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.SalesRepListID) || !string.IsNullOrWhiteSpace(body.SalesRepFullName))
            {
                var salesRepRef = inputXMLDoc.CreateElement("SalesRepRef");
                add.AppendChild(salesRepRef);
                if (!string.IsNullOrWhiteSpace(body.SalesRepListID)) salesRepRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.SalesRepListID;
                if (!string.IsNullOrWhiteSpace(body.SalesRepFullName)) salesRepRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.SalesRepFullName;
            }

            // Financial info
            if (body.OpenBalance.HasValue) add.AppendChild(inputXMLDoc.CreateElement("OpenBalance")).InnerText = body.OpenBalance.Value.ToString("0.00", CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(body.OpenBalanceDate)) add.AppendChild(inputXMLDoc.CreateElement("OpenBalanceDate")).InnerText = body.OpenBalanceDate;
            if (!string.IsNullOrWhiteSpace(body.SalesTaxCodeListID) || !string.IsNullOrWhiteSpace(body.SalesTaxCodeFullName))
            {
                var salesTaxCodeRef = inputXMLDoc.CreateElement("SalesTaxCodeRef");
                add.AppendChild(salesTaxCodeRef);
                if (!string.IsNullOrWhiteSpace(body.SalesTaxCodeListID)) salesTaxCodeRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.SalesTaxCodeListID;
                if (!string.IsNullOrWhiteSpace(body.SalesTaxCodeFullName)) salesTaxCodeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.SalesTaxCodeFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.ItemSalesTaxListID) || !string.IsNullOrWhiteSpace(body.ItemSalesTaxFullName))
            {
                var itemSalesTaxRef = inputXMLDoc.CreateElement("ItemSalesTaxRef");
                add.AppendChild(itemSalesTaxRef);
                if (!string.IsNullOrWhiteSpace(body.ItemSalesTaxListID)) itemSalesTaxRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.ItemSalesTaxListID;
                if (!string.IsNullOrWhiteSpace(body.ItemSalesTaxFullName)) itemSalesTaxRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ItemSalesTaxFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.SalesTaxCountry)) add.AppendChild(inputXMLDoc.CreateElement("SalesTaxCountry")).InnerText = body.SalesTaxCountry;
            if (!string.IsNullOrWhiteSpace(body.ResaleNumber)) add.AppendChild(inputXMLDoc.CreateElement("ResaleNumber")).InnerText = body.ResaleNumber;
            if (!string.IsNullOrWhiteSpace(body.AccountNumber)) add.AppendChild(inputXMLDoc.CreateElement("AccountNumber")).InnerText = body.AccountNumber;
            if (body.CreditLimit.HasValue) add.AppendChild(inputXMLDoc.CreateElement("CreditLimit")).InnerText = body.CreditLimit.Value.ToString("0.00", CultureInfo.InvariantCulture);

            // Payment info
            if (!string.IsNullOrWhiteSpace(body.PreferredPaymentMethodListID) || !string.IsNullOrWhiteSpace(body.PreferredPaymentMethodFullName))
            {
                var paymentMethodRef = inputXMLDoc.CreateElement("PreferredPaymentMethodRef");
                add.AppendChild(paymentMethodRef);
                if (!string.IsNullOrWhiteSpace(body.PreferredPaymentMethodListID)) paymentMethodRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.PreferredPaymentMethodListID;
                if (!string.IsNullOrWhiteSpace(body.PreferredPaymentMethodFullName)) paymentMethodRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.PreferredPaymentMethodFullName;
            }
            if (body.CreditCardInfo != null)
            {
                var creditCard = inputXMLDoc.CreateElement("CreditCardInfo");
                add.AppendChild(creditCard);
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.CreditCardNumber)) creditCard.AppendChild(inputXMLDoc.CreateElement("CreditCardNumber")).InnerText = body.CreditCardInfo.CreditCardNumber;
                if (body.CreditCardInfo.ExpirationMonth.HasValue) creditCard.AppendChild(inputXMLDoc.CreateElement("ExpirationMonth")).InnerText = body.CreditCardInfo.ExpirationMonth.Value.ToString();
                if (body.CreditCardInfo.ExpirationYear.HasValue) creditCard.AppendChild(inputXMLDoc.CreateElement("ExpirationYear")).InnerText = body.CreditCardInfo.ExpirationYear.Value.ToString();
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.NameOnCard)) creditCard.AppendChild(inputXMLDoc.CreateElement("NameOnCard")).InnerText = body.CreditCardInfo.NameOnCard;
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.CreditCardAddress)) creditCard.AppendChild(inputXMLDoc.CreateElement("CreditCardAddress")).InnerText = body.CreditCardInfo.CreditCardAddress;
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.CreditCardPostalCode)) creditCard.AppendChild(inputXMLDoc.CreateElement("CreditCardPostalCode")).InnerText = body.CreditCardInfo.CreditCardPostalCode;
            }

            // Job info
            if (!string.IsNullOrWhiteSpace(body.JobStatus)) add.AppendChild(inputXMLDoc.CreateElement("JobStatus")).InnerText = body.JobStatus;
            if (!string.IsNullOrWhiteSpace(body.JobStartDate)) add.AppendChild(inputXMLDoc.CreateElement("JobStartDate")).InnerText = body.JobStartDate;
            if (!string.IsNullOrWhiteSpace(body.JobProjectedEndDate)) add.AppendChild(inputXMLDoc.CreateElement("JobProjectedEndDate")).InnerText = body.JobProjectedEndDate;
            if (!string.IsNullOrWhiteSpace(body.JobEndDate)) add.AppendChild(inputXMLDoc.CreateElement("JobEndDate")).InnerText = body.JobEndDate;
            if (!string.IsNullOrWhiteSpace(body.JobDesc)) add.AppendChild(inputXMLDoc.CreateElement("JobDesc")).InnerText = body.JobDesc;
            if (!string.IsNullOrWhiteSpace(body.JobTypeListID) || !string.IsNullOrWhiteSpace(body.JobTypeFullName))
            {
                var jobTypeRef = inputXMLDoc.CreateElement("JobTypeRef");
                add.AppendChild(jobTypeRef);
                if (!string.IsNullOrWhiteSpace(body.JobTypeListID)) jobTypeRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.JobTypeListID;
                if (!string.IsNullOrWhiteSpace(body.JobTypeFullName)) jobTypeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.JobTypeFullName;
            }

            // Notes
            if (!string.IsNullOrWhiteSpace(body.Notes)) add.AppendChild(inputXMLDoc.CreateElement("Notes")).InnerText = body.Notes;
            if (body.AdditionalNotes != null)
            {
                foreach (var note in body.AdditionalNotes)
                {
                    var addNote = inputXMLDoc.CreateElement("AdditionalNotes");
                    add.AppendChild(addNote);
                    if (!string.IsNullOrWhiteSpace(note.Note)) addNote.AppendChild(inputXMLDoc.CreateElement("Note")).InnerText = note.Note;
                }
            }

            // Delivery
            if (!string.IsNullOrWhiteSpace(body.IsStatementWithParent)) add.AppendChild(inputXMLDoc.CreateElement("IsStatementWithParent")).InnerText = body.IsStatementWithParent;
            if (!string.IsNullOrWhiteSpace(body.DeliveryMethod)) add.AppendChild(inputXMLDoc.CreateElement("DeliveryMethod")).InnerText = body.DeliveryMethod;
            if (!string.IsNullOrWhiteSpace(body.PreferredDeliveryMethod)) add.AppendChild(inputXMLDoc.CreateElement("PreferredDeliveryMethod")).InnerText = body.PreferredDeliveryMethod;

            // Price level
            if (!string.IsNullOrWhiteSpace(body.PriceLevelListID) || !string.IsNullOrWhiteSpace(body.PriceLevelFullName))
            {
                var priceLevelRef = inputXMLDoc.CreateElement("PriceLevelRef");
                add.AppendChild(priceLevelRef);
                if (!string.IsNullOrWhiteSpace(body.PriceLevelListID)) priceLevelRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.PriceLevelListID;
                if (!string.IsNullOrWhiteSpace(body.PriceLevelFullName)) priceLevelRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.PriceLevelFullName;
            }

            // Additional
            if (!string.IsNullOrWhiteSpace(body.ExternalGUID)) add.AppendChild(inputXMLDoc.CreateElement("ExternalGUID")).InnerText = body.ExternalGUID;
            if (!string.IsNullOrWhiteSpace(body.TaxRegistrationNumber)) add.AppendChild(inputXMLDoc.CreateElement("TaxRegistrationNumber")).InnerText = body.TaxRegistrationNumber;
            if (!string.IsNullOrWhiteSpace(body.CurrencyListID) || !string.IsNullOrWhiteSpace(body.CurrencyFullName))
            {
                var currencyRef = inputXMLDoc.CreateElement("CurrencyRef");
                add.AppendChild(currencyRef);
                if (!string.IsNullOrWhiteSpace(body.CurrencyListID)) currencyRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.CurrencyListID;
                if (!string.IsNullOrWhiteSpace(body.CurrencyFullName)) currencyRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.CurrencyFullName;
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
        /// Update an existing customer with comprehensive field support
        /// </summary>
        /// <param name="body">Customer modification payload with all supported fields</param>
        /// <returns>Updated customer data in JSON format</returns>
        [HttpPut]
        [SwaggerRequestExample(typeof(CustomerModDto), typeof(MyWebApp.Swagger.Examples.CustomerModDtoExample))]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerModResponseExample))]
        [SwaggerResponseExample(400, typeof(MyWebApp.Swagger.Examples.CustomerModErrorResponseExample))]
        [Consumes("application/json")]
        [Produces("application/json")]
        public IActionResult Put([FromBody] CustomerModDto body)
        {
            string listId = body.ListID;
            string editSeq = body.EditSequence;

            XmlDocument inputXMLDoc = new XmlDocument();
            inputXMLDoc.AppendChild(inputXMLDoc.CreateXmlDeclaration("1.0", "utf-8", null));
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

            // Basic info
            if (!string.IsNullOrWhiteSpace(body.Name)) mod.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = body.Name;
            if (!string.IsNullOrWhiteSpace(body.IsActive)) mod.AppendChild(inputXMLDoc.CreateElement("IsActive")).InnerText = body.IsActive;

            // Class and Parent references
            if (!string.IsNullOrWhiteSpace(body.ClassListID) || !string.IsNullOrWhiteSpace(body.ClassFullName))
            {
                var classRef = inputXMLDoc.CreateElement("ClassRef");
                mod.AppendChild(classRef);
                if (!string.IsNullOrWhiteSpace(body.ClassListID)) classRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.ClassListID;
                if (!string.IsNullOrWhiteSpace(body.ClassFullName)) classRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ClassFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.ParentListID) || !string.IsNullOrWhiteSpace(body.ParentFullName))
            {
                var parentRef = inputXMLDoc.CreateElement("ParentRef");
                mod.AppendChild(parentRef);
                if (!string.IsNullOrWhiteSpace(body.ParentListID)) parentRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.ParentListID;
                if (!string.IsNullOrWhiteSpace(body.ParentFullName)) parentRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ParentFullName;
            }

            // Company and personal info
            if (!string.IsNullOrWhiteSpace(body.CompanyName)) mod.AppendChild(inputXMLDoc.CreateElement("CompanyName")).InnerText = body.CompanyName;
            if (!string.IsNullOrWhiteSpace(body.Salutation)) mod.AppendChild(inputXMLDoc.CreateElement("Salutation")).InnerText = body.Salutation;
            if (!string.IsNullOrWhiteSpace(body.FirstName)) mod.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = body.FirstName;
            if (!string.IsNullOrWhiteSpace(body.MiddleName)) mod.AppendChild(inputXMLDoc.CreateElement("MiddleName")).InnerText = body.MiddleName;
            if (!string.IsNullOrWhiteSpace(body.LastName)) mod.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = body.LastName;
            if (!string.IsNullOrWhiteSpace(body.Suffix)) mod.AppendChild(inputXMLDoc.CreateElement("Suffix")).InnerText = body.Suffix;
            if (!string.IsNullOrWhiteSpace(body.JobTitle)) mod.AppendChild(inputXMLDoc.CreateElement("JobTitle")).InnerText = body.JobTitle;

            // Addresses
            if (body.BillAddress != null)
            {
                var bill = inputXMLDoc.CreateElement("BillAddress");
                mod.AppendChild(bill);
                AppendAddressFields(inputXMLDoc, bill, body.BillAddress);
            }
            if (body.ShipAddress != null)
            {
                var ship = inputXMLDoc.CreateElement("ShipAddress");
                mod.AppendChild(ship);
                AppendAddressFields(inputXMLDoc, ship, body.ShipAddress);
            }
            if (body.ShipToAddress != null)
            {
                foreach (var shipTo in body.ShipToAddress)
                {
                    var shipToAddr = inputXMLDoc.CreateElement("ShipToAddress");
                    mod.AppendChild(shipToAddr);
                    if (!string.IsNullOrWhiteSpace(shipTo.Name)) shipToAddr.AppendChild(inputXMLDoc.CreateElement("Name")).InnerText = shipTo.Name;
                    AppendAddressFields(inputXMLDoc, shipToAddr, shipTo);
                    if (!string.IsNullOrWhiteSpace(shipTo.DefaultShipTo)) shipToAddr.AppendChild(inputXMLDoc.CreateElement("DefaultShipTo")).InnerText = shipTo.DefaultShipTo;
                }
            }

            // Contact info
            if (!string.IsNullOrWhiteSpace(body.PrintAs)) mod.AppendChild(inputXMLDoc.CreateElement("PrintAs")).InnerText = body.PrintAs;
            if (!string.IsNullOrWhiteSpace(body.Phone)) mod.AppendChild(inputXMLDoc.CreateElement("Phone")).InnerText = body.Phone;
            if (!string.IsNullOrWhiteSpace(body.Mobile)) mod.AppendChild(inputXMLDoc.CreateElement("Mobile")).InnerText = body.Mobile;
            if (!string.IsNullOrWhiteSpace(body.Pager)) mod.AppendChild(inputXMLDoc.CreateElement("Pager")).InnerText = body.Pager;
            if (!string.IsNullOrWhiteSpace(body.AltPhone)) mod.AppendChild(inputXMLDoc.CreateElement("AltPhone")).InnerText = body.AltPhone;
            if (!string.IsNullOrWhiteSpace(body.Fax)) mod.AppendChild(inputXMLDoc.CreateElement("Fax")).InnerText = body.Fax;
            if (!string.IsNullOrWhiteSpace(body.Email)) mod.AppendChild(inputXMLDoc.CreateElement("Email")).InnerText = body.Email;
            if (!string.IsNullOrWhiteSpace(body.Cc)) mod.AppendChild(inputXMLDoc.CreateElement("Cc")).InnerText = body.Cc;
            if (!string.IsNullOrWhiteSpace(body.Contact)) mod.AppendChild(inputXMLDoc.CreateElement("Contact")).InnerText = body.Contact;
            if (!string.IsNullOrWhiteSpace(body.AltContact)) mod.AppendChild(inputXMLDoc.CreateElement("AltContact")).InnerText = body.AltContact;

            // Additional contacts
            if (body.AdditionalContactRef != null)
            {
                foreach (var contact in body.AdditionalContactRef)
                {
                    var addContact = inputXMLDoc.CreateElement("AdditionalContactRef");
                    mod.AppendChild(addContact);
                    if (!string.IsNullOrWhiteSpace(contact.ContactName)) addContact.AppendChild(inputXMLDoc.CreateElement("ContactName")).InnerText = contact.ContactName;
                    if (!string.IsNullOrWhiteSpace(contact.ContactValue)) addContact.AppendChild(inputXMLDoc.CreateElement("ContactValue")).InnerText = contact.ContactValue;
                }
            }

            // Contacts modification
            if (body.ContactsMod != null)
            {
                foreach (var contact in body.ContactsMod)
                {
                    var contactMod = inputXMLDoc.CreateElement("ContactsMod");
                    mod.AppendChild(contactMod);
                    contactMod.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = contact.ListID;
                    contactMod.AppendChild(inputXMLDoc.CreateElement("EditSequence")).InnerText = contact.EditSequence;
                    if (!string.IsNullOrWhiteSpace(contact.Salutation)) contactMod.AppendChild(inputXMLDoc.CreateElement("Salutation")).InnerText = contact.Salutation;
                    if (!string.IsNullOrWhiteSpace(contact.FirstName)) contactMod.AppendChild(inputXMLDoc.CreateElement("FirstName")).InnerText = contact.FirstName;
                    if (!string.IsNullOrWhiteSpace(contact.MiddleName)) contactMod.AppendChild(inputXMLDoc.CreateElement("MiddleName")).InnerText = contact.MiddleName;
                    if (!string.IsNullOrWhiteSpace(contact.LastName)) contactMod.AppendChild(inputXMLDoc.CreateElement("LastName")).InnerText = contact.LastName;
                    if (!string.IsNullOrWhiteSpace(contact.JobTitle)) contactMod.AppendChild(inputXMLDoc.CreateElement("JobTitle")).InnerText = contact.JobTitle;
                    if (contact.AdditionalContactRef != null)
                    {
                        foreach (var addContact in contact.AdditionalContactRef)
                        {
                            var addContactEl = inputXMLDoc.CreateElement("AdditionalContactRef");
                            contactMod.AppendChild(addContactEl);
                            if (!string.IsNullOrWhiteSpace(addContact.ContactName)) addContactEl.AppendChild(inputXMLDoc.CreateElement("ContactName")).InnerText = addContact.ContactName;
                            if (!string.IsNullOrWhiteSpace(addContact.ContactValue)) addContactEl.AppendChild(inputXMLDoc.CreateElement("ContactValue")).InnerText = addContact.ContactValue;
                        }
                    }
                }
            }

            // References
            if (!string.IsNullOrWhiteSpace(body.CustomerTypeListID) || !string.IsNullOrWhiteSpace(body.CustomerTypeFullName))
            {
                var customerTypeRef = inputXMLDoc.CreateElement("CustomerTypeRef");
                mod.AppendChild(customerTypeRef);
                if (!string.IsNullOrWhiteSpace(body.CustomerTypeListID)) customerTypeRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.CustomerTypeListID;
                if (!string.IsNullOrWhiteSpace(body.CustomerTypeFullName)) customerTypeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.CustomerTypeFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.TermsListID) || !string.IsNullOrWhiteSpace(body.TermsFullName))
            {
                var termsRef = inputXMLDoc.CreateElement("TermsRef");
                mod.AppendChild(termsRef);
                if (!string.IsNullOrWhiteSpace(body.TermsListID)) termsRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.TermsListID;
                if (!string.IsNullOrWhiteSpace(body.TermsFullName)) termsRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.TermsFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.SalesRepListID) || !string.IsNullOrWhiteSpace(body.SalesRepFullName))
            {
                var salesRepRef = inputXMLDoc.CreateElement("SalesRepRef");
                mod.AppendChild(salesRepRef);
                if (!string.IsNullOrWhiteSpace(body.SalesRepListID)) salesRepRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.SalesRepListID;
                if (!string.IsNullOrWhiteSpace(body.SalesRepFullName)) salesRepRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.SalesRepFullName;
            }

            // Financial info
            if (!string.IsNullOrWhiteSpace(body.SalesTaxCodeListID) || !string.IsNullOrWhiteSpace(body.SalesTaxCodeFullName))
            {
                var salesTaxCodeRef = inputXMLDoc.CreateElement("SalesTaxCodeRef");
                mod.AppendChild(salesTaxCodeRef);
                if (!string.IsNullOrWhiteSpace(body.SalesTaxCodeListID)) salesTaxCodeRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.SalesTaxCodeListID;
                if (!string.IsNullOrWhiteSpace(body.SalesTaxCodeFullName)) salesTaxCodeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.SalesTaxCodeFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.ItemSalesTaxListID) || !string.IsNullOrWhiteSpace(body.ItemSalesTaxFullName))
            {
                var itemSalesTaxRef = inputXMLDoc.CreateElement("ItemSalesTaxRef");
                mod.AppendChild(itemSalesTaxRef);
                if (!string.IsNullOrWhiteSpace(body.ItemSalesTaxListID)) itemSalesTaxRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.ItemSalesTaxListID;
                if (!string.IsNullOrWhiteSpace(body.ItemSalesTaxFullName)) itemSalesTaxRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.ItemSalesTaxFullName;
            }
            if (!string.IsNullOrWhiteSpace(body.SalesTaxCountry)) mod.AppendChild(inputXMLDoc.CreateElement("SalesTaxCountry")).InnerText = body.SalesTaxCountry;
            if (!string.IsNullOrWhiteSpace(body.ResaleNumber)) mod.AppendChild(inputXMLDoc.CreateElement("ResaleNumber")).InnerText = body.ResaleNumber;
            if (!string.IsNullOrWhiteSpace(body.AccountNumber)) mod.AppendChild(inputXMLDoc.CreateElement("AccountNumber")).InnerText = body.AccountNumber;
            if (body.CreditLimit.HasValue) mod.AppendChild(inputXMLDoc.CreateElement("CreditLimit")).InnerText = body.CreditLimit.Value.ToString("0.00", CultureInfo.InvariantCulture);

            // Payment info
            if (!string.IsNullOrWhiteSpace(body.PreferredPaymentMethodListID) || !string.IsNullOrWhiteSpace(body.PreferredPaymentMethodFullName))
            {
                var paymentMethodRef = inputXMLDoc.CreateElement("PreferredPaymentMethodRef");
                mod.AppendChild(paymentMethodRef);
                if (!string.IsNullOrWhiteSpace(body.PreferredPaymentMethodListID)) paymentMethodRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.PreferredPaymentMethodListID;
                if (!string.IsNullOrWhiteSpace(body.PreferredPaymentMethodFullName)) paymentMethodRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.PreferredPaymentMethodFullName;
            }
            if (body.CreditCardInfo != null)
            {
                var creditCard = inputXMLDoc.CreateElement("CreditCardInfo");
                mod.AppendChild(creditCard);
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.CreditCardNumber)) creditCard.AppendChild(inputXMLDoc.CreateElement("CreditCardNumber")).InnerText = body.CreditCardInfo.CreditCardNumber;
                if (body.CreditCardInfo.ExpirationMonth.HasValue) creditCard.AppendChild(inputXMLDoc.CreateElement("ExpirationMonth")).InnerText = body.CreditCardInfo.ExpirationMonth.Value.ToString();
                if (body.CreditCardInfo.ExpirationYear.HasValue) creditCard.AppendChild(inputXMLDoc.CreateElement("ExpirationYear")).InnerText = body.CreditCardInfo.ExpirationYear.Value.ToString();
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.NameOnCard)) creditCard.AppendChild(inputXMLDoc.CreateElement("NameOnCard")).InnerText = body.CreditCardInfo.NameOnCard;
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.CreditCardAddress)) creditCard.AppendChild(inputXMLDoc.CreateElement("CreditCardAddress")).InnerText = body.CreditCardInfo.CreditCardAddress;
                if (!string.IsNullOrWhiteSpace(body.CreditCardInfo.CreditCardPostalCode)) creditCard.AppendChild(inputXMLDoc.CreateElement("CreditCardPostalCode")).InnerText = body.CreditCardInfo.CreditCardPostalCode;
            }

            // Job info
            if (!string.IsNullOrWhiteSpace(body.JobStatus)) mod.AppendChild(inputXMLDoc.CreateElement("JobStatus")).InnerText = body.JobStatus;
            if (!string.IsNullOrWhiteSpace(body.JobStartDate)) mod.AppendChild(inputXMLDoc.CreateElement("JobStartDate")).InnerText = body.JobStartDate;
            if (!string.IsNullOrWhiteSpace(body.JobProjectedEndDate)) mod.AppendChild(inputXMLDoc.CreateElement("JobProjectedEndDate")).InnerText = body.JobProjectedEndDate;
            if (!string.IsNullOrWhiteSpace(body.JobEndDate)) mod.AppendChild(inputXMLDoc.CreateElement("JobEndDate")).InnerText = body.JobEndDate;
            if (!string.IsNullOrWhiteSpace(body.JobDesc)) mod.AppendChild(inputXMLDoc.CreateElement("JobDesc")).InnerText = body.JobDesc;
            if (!string.IsNullOrWhiteSpace(body.JobTypeListID) || !string.IsNullOrWhiteSpace(body.JobTypeFullName))
            {
                var jobTypeRef = inputXMLDoc.CreateElement("JobTypeRef");
                mod.AppendChild(jobTypeRef);
                if (!string.IsNullOrWhiteSpace(body.JobTypeListID)) jobTypeRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.JobTypeListID;
                if (!string.IsNullOrWhiteSpace(body.JobTypeFullName)) jobTypeRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.JobTypeFullName;
            }

            // Notes
            if (!string.IsNullOrWhiteSpace(body.Notes)) mod.AppendChild(inputXMLDoc.CreateElement("Notes")).InnerText = body.Notes;
            if (body.AdditionalNotesMod != null)
            {
                foreach (var note in body.AdditionalNotesMod)
                {
                    var addNoteMod = inputXMLDoc.CreateElement("AdditionalNotesMod");
                    mod.AppendChild(addNoteMod);
                    addNoteMod.AppendChild(inputXMLDoc.CreateElement("NoteID")).InnerText = note.NoteID.ToString();
                    if (!string.IsNullOrWhiteSpace(note.Note)) addNoteMod.AppendChild(inputXMLDoc.CreateElement("Note")).InnerText = note.Note;
                }
            }

            // Delivery
            if (!string.IsNullOrWhiteSpace(body.IsStatementWithParent)) mod.AppendChild(inputXMLDoc.CreateElement("IsStatementWithParent")).InnerText = body.IsStatementWithParent;
            if (!string.IsNullOrWhiteSpace(body.DeliveryMethod)) mod.AppendChild(inputXMLDoc.CreateElement("DeliveryMethod")).InnerText = body.DeliveryMethod;
            if (!string.IsNullOrWhiteSpace(body.PreferredDeliveryMethod)) mod.AppendChild(inputXMLDoc.CreateElement("PreferredDeliveryMethod")).InnerText = body.PreferredDeliveryMethod;

            // Price level
            if (!string.IsNullOrWhiteSpace(body.PriceLevelListID) || !string.IsNullOrWhiteSpace(body.PriceLevelFullName))
            {
                var priceLevelRef = inputXMLDoc.CreateElement("PriceLevelRef");
                mod.AppendChild(priceLevelRef);
                if (!string.IsNullOrWhiteSpace(body.PriceLevelListID)) priceLevelRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.PriceLevelListID;
                if (!string.IsNullOrWhiteSpace(body.PriceLevelFullName)) priceLevelRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.PriceLevelFullName;
            }

            // Additional
            if (!string.IsNullOrWhiteSpace(body.TaxRegistrationNumber)) mod.AppendChild(inputXMLDoc.CreateElement("TaxRegistrationNumber")).InnerText = body.TaxRegistrationNumber;
            if (!string.IsNullOrWhiteSpace(body.CurrencyListID) || !string.IsNullOrWhiteSpace(body.CurrencyFullName))
            {
                var currencyRef = inputXMLDoc.CreateElement("CurrencyRef");
                mod.AppendChild(currencyRef);
                if (!string.IsNullOrWhiteSpace(body.CurrencyListID)) currencyRef.AppendChild(inputXMLDoc.CreateElement("ListID")).InnerText = body.CurrencyListID;
                if (!string.IsNullOrWhiteSpace(body.CurrencyFullName)) currencyRef.AppendChild(inputXMLDoc.CreateElement("FullName")).InnerText = body.CurrencyFullName;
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
        /// Delete a customer
        /// </summary>
        /// <param name="ListID">Customer ListID to delete</param>
        /// <returns>Deletion result in JSON format</returns>
        [HttpDelete]
        [ProducesResponseType(typeof(object), 200)]
        [SwaggerResponseExample(200, typeof(MyWebApp.Swagger.Examples.CustomerDeleteResponseExample))]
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
            rq.AppendChild(inputXMLDoc.CreateElement("ListDelType")).InnerText = "Customer";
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

        private static void AppendAddressFields(XmlDocument inputXMLDoc, XmlElement addressElement, CustomerAddressDto address)
        {
            if (!string.IsNullOrWhiteSpace(address.Addr1)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr1")).InnerText = address.Addr1;
            if (!string.IsNullOrWhiteSpace(address.Addr2)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr2")).InnerText = address.Addr2;
            if (!string.IsNullOrWhiteSpace(address.Addr3)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr3")).InnerText = address.Addr3;
            if (!string.IsNullOrWhiteSpace(address.Addr4)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr4")).InnerText = address.Addr4;
            if (!string.IsNullOrWhiteSpace(address.Addr5)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr5")).InnerText = address.Addr5;
            if (!string.IsNullOrWhiteSpace(address.City)) addressElement.AppendChild(inputXMLDoc.CreateElement("City")).InnerText = address.City;
            if (!string.IsNullOrWhiteSpace(address.State)) addressElement.AppendChild(inputXMLDoc.CreateElement("State")).InnerText = address.State;
            if (!string.IsNullOrWhiteSpace(address.PostalCode)) addressElement.AppendChild(inputXMLDoc.CreateElement("PostalCode")).InnerText = address.PostalCode;
            if (!string.IsNullOrWhiteSpace(address.Country)) addressElement.AppendChild(inputXMLDoc.CreateElement("Country")).InnerText = address.Country;
            if (!string.IsNullOrWhiteSpace(address.Note)) addressElement.AppendChild(inputXMLDoc.CreateElement("Note")).InnerText = address.Note;
        }

        private static void AppendAddressFields(XmlDocument inputXMLDoc, XmlElement addressElement, ShipToAddressDto address)
        {
            if (!string.IsNullOrWhiteSpace(address.Addr1)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr1")).InnerText = address.Addr1;
            if (!string.IsNullOrWhiteSpace(address.Addr2)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr2")).InnerText = address.Addr2;
            if (!string.IsNullOrWhiteSpace(address.Addr3)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr3")).InnerText = address.Addr3;
            if (!string.IsNullOrWhiteSpace(address.Addr4)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr4")).InnerText = address.Addr4;
            if (!string.IsNullOrWhiteSpace(address.Addr5)) addressElement.AppendChild(inputXMLDoc.CreateElement("Addr5")).InnerText = address.Addr5;
            if (!string.IsNullOrWhiteSpace(address.City)) addressElement.AppendChild(inputXMLDoc.CreateElement("City")).InnerText = address.City;
            if (!string.IsNullOrWhiteSpace(address.State)) addressElement.AppendChild(inputXMLDoc.CreateElement("State")).InnerText = address.State;
            if (!string.IsNullOrWhiteSpace(address.PostalCode)) addressElement.AppendChild(inputXMLDoc.CreateElement("PostalCode")).InnerText = address.PostalCode;
            if (!string.IsNullOrWhiteSpace(address.Country)) addressElement.AppendChild(inputXMLDoc.CreateElement("Country")).InnerText = address.Country;
            if (!string.IsNullOrWhiteSpace(address.Note)) addressElement.AppendChild(inputXMLDoc.CreateElement("Note")).InnerText = address.Note;
        }
    }
}