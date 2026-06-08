using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IContentTypes
{
	SPChunkedStringBuffer GetListContentTypes(string listName, string contentTypeId);

	SPChunkedStringBuffer GetListContentTypesAndProps(string listName, string contentTypeId, IListData iListData, string propPrefix, bool includeWebProps);

	SPChunkedStringBuffer GetListContentType(string listName, string contentTypeId);

	string CreateContentType(string listName, string displayName, string parentType, string Fields, string contentTypeProperties, string addToView);

	SPChunkedStringBuffer UpdateContentType(string listName, string contentTypeId, string contentTypeProperties, string newFields, string updateFields, string deleteFields, string addToView);

	string DeleteContentType(string listName, string contentTypeId);

	string UpdateContentTypeXmlDocument(string listName, string contentTypeId, string newDocument);

	string DeleteContentTypeXmlDocument(string listName, string contentTypeId, string documentUri);

	string ApplyContentTypeTemplateToList(string webUrl, string contentTypeId, string listName);

	SPChunkedStringBuffer GetContentTypeTemplates();

	SPChunkedStringBuffer GetContentTypeTemplate(string contentTypeId);

	string CreateContentTypeTemplate(string displayName, string parentType, string newFields, string contentTypeProperties);

	SPChunkedStringBuffer UpdateContentTypeTemplate(string contentTypeId, string contentTypeProperties, string newFields, string updateFields, string deleteFields);

	string DeleteContentTypeTemplate(string contentTypeId);

	string UpdateContentTypeTemplateXmlDocument(string contentTypeId, string newDocument);

	string RemoveContentTypeTemplateXmlDocument(string contentTypeId, string documentUri);

	SPChunkedStringBuffer GetColumnTemplates();

	SPChunkedStringBuffer UpdateColumnTemplates(string newFields, string updateFields, string deleteFields);
}
