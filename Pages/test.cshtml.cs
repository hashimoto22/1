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

namespace MyWebApp.Pages
{
    public class testModel : PageModel
    {
        
            public void OnPost()
        {
            string Name = Request.Form["Name"];
            Console.WriteLine(Name + "here");
        }
      
        public void OnGet ()
        {
            Console.WriteLine( "get");
        }
    }

}
