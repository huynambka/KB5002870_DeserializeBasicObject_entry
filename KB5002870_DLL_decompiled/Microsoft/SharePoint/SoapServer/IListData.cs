using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

internal interface IListData
{
	SPChunkedStringBuffer GetListItems(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strWebID);

	SPChunkedStringBuffer GetListItemChanges(string strListName, string strViewFields, string strSince, string strContains);

	SPChunkedStringBuffer GetListItemChangesWithKnowledge(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strSyncScope, string knowledge, string strContains);

	SPChunkedStringBuffer GetListItemChangesSinceToken(string strListName, string strViewName, string strQuery, string strViewFields, string strRowLimit, string strQueryOptions, string strChangeToken, string strContains);

	SPChunkedStringBuffer UpdateListItems(string strListName, string updates);

	SPChunkedStringBuffer UpdateListItemsWithKnowledge(string strListName, string updates, string strSyncScope, string knowledge);

	SPChunkedStringBuffer AddDiscussionBoardItem(string strListName, byte[] message);

	SPChunkedStringBuffer AddWikiPage(string strListName, string listRelPageUrl, string wikiContent);

	SPChunkedStringBuffer GetVersionCollection(string strListID, string strListItemID, string strFieldName);

	string AddAttachment(string ListName, string ListItemID, string FileName, byte[] Attachment);

	SPChunkedStringBuffer GetAttachmentCollection(string ListName, string ListItemID);

	void DeleteAttachment(string ListName, string ListItemID, string Url);

	bool CheckOutFile(string pageUrl, string fToLocal, string lastmodified, UrlMetadata urlMetadata);

	bool CheckInFile(string pageUrl, string comment, string CheckinType, UrlMetadata urlMetadata);

	bool UndoCheckOut(string pageUrl, UrlMetadata urlMetadata);

	SPChunkedStringBuffer GetListWebPropertiesWithPrefix(string listName, string propertyPrefix, bool includeWebProperties);

	SPChunkedStringBuffer GetListWebPropertiesWithPrefix(SPList list, string propertyPrefix, bool includeWebProperties);
}
