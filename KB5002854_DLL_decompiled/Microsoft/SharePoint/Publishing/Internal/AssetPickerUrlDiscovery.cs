using System;
using System.Net;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml;

namespace Microsoft.SharePoint.Publishing.Internal;

[WebServiceBinding(Name = "WebsSoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal class AssetPickerUrlDiscovery : SoapHttpClientProtocol
{
	internal AssetPickerUrlDiscovery(string candidateUrl)
	{
		base.Url = GetWebServiceUrl(candidateUrl);
		base.Credentials = CredentialCache.DefaultCredentials;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetAllSubWebCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public XmlNode GetAllSubWebCollection()
	{
		object[] array = Invoke("GetAllSubWebCollection", new object[0]);
		if (array.Length > 0)
		{
			return array[0] as XmlNode;
		}
		return null;
	}

	private static string GetWebServiceUrl(string url)
	{
		if (!url.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			return url + "/_vti_bin/webs.asmx";
		}
		return url + "_vti_bin/webs.asmx";
	}
}
