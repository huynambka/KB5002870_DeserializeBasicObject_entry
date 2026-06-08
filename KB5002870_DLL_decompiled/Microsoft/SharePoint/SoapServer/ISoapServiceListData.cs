namespace Microsoft.SharePoint.SoapServer;

public interface ISoapServiceListData
{
	SoapXmlElement GetListItems(string strListName, string strViewName, SoapXmlElement strQuery, SoapXmlElement strViewFields, string strRowLimit, SoapXmlElement strQueryOptions, string strWebID);

	SoapXmlElement GetListItemChanges(string strListName, SoapXmlElement strViewFields, string strSince, SoapXmlElement strContains);

	SoapXmlElement GetListItemChangesWithKnowledge(string strListName, string strViewName, SoapXmlElement strQuery, SoapXmlElement strViewFields, string strRowLimit, SoapXmlElement strQueryOptions, string strSyncScope, SoapXmlElement knowledge, SoapXmlElement strContains);

	SoapXmlElement GetListItemChangesSinceToken(string strListName, string strViewName, SoapXmlElement strQuery, SoapXmlElement strViewFields, string strRowLimit, SoapXmlElement strQueryOptions, string strChangeToken, SoapXmlElement strContains);

	SoapXmlElement UpdateListItems(string strListName, SoapXmlElement updates);

	SoapXmlElement UpdateListItemsWithKnowledge(string strListName, SoapXmlElement updates, string strSyncScope, SoapXmlElement knowledge);

	SoapXmlElement AddDiscussionBoardItem(string strListName, byte[] message);

	SoapXmlElement AddWikiPage(string strListName, string listRelPageUrl, string wikiContent);

	SoapXmlElement GetVersionCollection(string strListID, string strListItemID, string strFieldName);

	string AddAttachment(string ListName, string ListItemID, string FileName, byte[] Attachment);

	SoapXmlElement GetAttachmentCollection(string ListName, string ListItemID);

	void DeleteAttachment(string ListName, string ListItemID, string Url);

	bool CheckOutFile(string pageUrl, string fToLocal, string lastmodified);

	bool CheckInFile(string pageUrl, string comment, string CheckinType);

	bool UndoCheckOut(string pageUrl);
}
