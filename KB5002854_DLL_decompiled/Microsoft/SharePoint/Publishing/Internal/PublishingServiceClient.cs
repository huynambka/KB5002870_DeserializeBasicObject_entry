using System.Collections.ObjectModel;
using System.Net;
using System.Reflection;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using Microsoft.SharePoint.Publishing.WebServices;

namespace Microsoft.SharePoint.Publishing.Internal;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
[WebServiceBinding(Name = "RemoteBinding", Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
internal class PublishingServiceClient : SoapHttpClientProtocol
{
	public PublishingServiceClient(string siteUrl)
	{
		base.Url = PublishingService.GetWebServiceUrl(siteUrl);
		base.Credentials = CredentialCache.DefaultCredentials;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetObjectStatus", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public PublishingObjectStatus GetObjectStatus(string objectUrl)
	{
		object[] array = Invoke("GetObjectStatus", new object[1] { objectUrl });
		PublishingObjectStatus result = null;
		if (array.Length == 1)
		{
			result = (PublishingObjectStatus)array[0];
		}
		return result;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/GetObjectStatusCollection", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public Collection<PublishingObjectStatus> GetObjectStatusCollection(string[] objectUrls)
	{
		object[] array = Invoke("GetObjectStatusCollection", new object[1] { objectUrls });
		Collection<PublishingObjectStatus> result = new Collection<PublishingObjectStatus>();
		if (array.Length == 1)
		{
			result = (Collection<PublishingObjectStatus>)array[0];
		}
		return result;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ExportObjects", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	[return: XmlElement(DataType = "base64Binary")]
	public byte[] ExportObjects(string webUrl)
	{
		object[] array = Invoke("ExportObjects", new object[1] { webUrl });
		return (byte[])array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/ImportObjects", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public bool ImportObjects(string siteUrl, byte[] cabFileContent)
	{
		object[] array = Invoke("ImportObjects", new object[2] { siteUrl, cabFileContent });
		return (bool)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/CreatePageLayout", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string CreatePageLayout(string pageLayoutName, string associatedContentTypeId, string title, string description, string siteUrl)
	{
		object[] array = Invoke("CreatePageLayout", new object[5] { pageLayoutName, associatedContentTypeId, title, description, siteUrl });
		string result = null;
		if (array.Length == 1)
		{
			result = (string)array[0];
		}
		return result;
	}
}
