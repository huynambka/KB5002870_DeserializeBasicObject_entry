using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebServiceBinding(Name = "WebsSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class Webs : SoapHttpClientProtocol
{
	public Webs()
	{
		base.Url = "http://localhost/_vti_bin/webs.asmx";
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/WebUrlFromPageUrl", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string WebUrlFromPageUrl(string pageUrl)
	{
		object[] array = Invoke("WebUrlFromPageUrl", new object[1] { pageUrl });
		return (string)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetWeb", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetWeb(string webUrl)
	{
		object[] array = Invoke("GetWeb", new object[1] { webUrl });
		return (XmlNode)array[0];
	}
}
