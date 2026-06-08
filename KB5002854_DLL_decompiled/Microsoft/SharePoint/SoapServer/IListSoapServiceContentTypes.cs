namespace Microsoft.SharePoint.SoapServer;

public interface IListSoapServiceContentTypes
{
	SoapXmlElement GetListContentTypes(string listName, string contentTypeId);

	SoapXmlElement GetListContentType(string listName, string contentTypeId);

	string CreateContentType(string listName, string displayName, string parentType, SoapXmlElement Fields, SoapXmlElement contentTypeProperties, string addToView);

	SoapXmlElement UpdateContentType(string listName, string contentTypeId, SoapXmlElement contentTypeProperties, SoapXmlElement newFields, SoapXmlElement updateFields, SoapXmlElement deleteFields, string addToView);

	SoapXmlElement DeleteContentType(string listName, string contentTypeId);

	SoapXmlElement UpdateContentTypeXmlDocument(string listName, string contentTypeId, SoapXmlElement newDocument);

	SoapXmlElement DeleteContentTypeXmlDocument(string listName, string contentTypeId, string documentUri);

	SoapXmlElement ApplyContentTypeToList(string webUrl, string contentTypeId, string listName);
}
