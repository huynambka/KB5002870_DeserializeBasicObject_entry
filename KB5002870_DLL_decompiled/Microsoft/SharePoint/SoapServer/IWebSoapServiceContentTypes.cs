namespace Microsoft.SharePoint.SoapServer;

public interface IWebSoapServiceContentTypes
{
	SoapXmlElement GetContentTypes();

	SoapXmlElement GetContentType(string contentTypeId);

	string CreateContentType(string displayName, string parentType, SoapXmlElement newFields, SoapXmlElement contentTypeProperties);

	SoapXmlElement UpdateContentType(string contentTypeId, SoapXmlElement contentTypeProperties, SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields);

	SoapXmlElement DeleteContentType(string contentTypeId);

	SoapXmlElement UpdateContentTypeXmlDocument(string contentTypeId, SoapXmlElement newDocument);

	SoapXmlElement RemoveContentTypeXmlDocument(string contentTypeId, string documentUri);

	SoapXmlElement GetColumns();

	SoapXmlElement UpdateColumns(SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields);
}
