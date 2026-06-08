using System;
using System.ComponentModel;
using System.Net;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace Microsoft.SharePoint;

[DesignerCategory("code")]
[WebServiceBinding(Name = "RecordsRepositorySoap", Namespace = "http://schemas.microsoft.com/sharepoint/soap/officialfile/")]
internal class OfficialFileSoap : SoapHttpClientProtocol
{
	public string GetServerInformation => GetServerInfo();

	public OfficialFileSoap(string url)
	{
		base.Url = url;
	}

	public OfficialFileSoap(Uri uri)
	{
		base.Url = uri.AbsoluteUri;
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/SubmitFile", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string SubmitFile([XmlElement(DataType = "base64Binary")] byte[] fileToSubmit, [XmlArrayItem(IsNullable = false)] RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName)
	{
		object[] array = Invoke("SubmitFile", new object[5] { fileToSubmit, properties, recordRouting, sourceUrl, userName });
		return (string)array[0];
	}

	public IAsyncResult BeginSubmitFile(byte[] fileToSubmit, RecordsRepositoryProperty[] properties, string recordRouting, string sourceUrl, string userName, AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("SubmitFile", new object[5] { fileToSubmit, properties, recordRouting, sourceUrl, userName }, callback, asyncState);
	}

	public string EndSubmitFile(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	[SoapDocumentMethod("http://schemas.microsoft.com/sharepoint/soap/recordsrepository/GetServerInfo", RequestNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", ResponseNamespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
	public string GetServerInfo()
	{
		object[] array = Invoke("GetServerInfo", new object[0]);
		return (string)array[0];
	}

	public IAsyncResult BeginGetServerInfo(AsyncCallback callback, object asyncState)
	{
		return BeginInvoke("GetServerInfo", new object[0], callback, asyncState);
	}

	public string EndGetServerInfo(IAsyncResult asyncResult)
	{
		object[] array = EndInvoke(asyncResult);
		return (string)array[0];
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		WebRequest webRequest = base.GetWebRequest(uri);
		webRequest.Headers["X-FORMS_BASED_AUTH_ACCEPTED"] = "f";
		return webRequest;
	}
}
