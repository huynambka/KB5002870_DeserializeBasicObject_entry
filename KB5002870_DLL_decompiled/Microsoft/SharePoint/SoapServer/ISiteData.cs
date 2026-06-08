namespace Microsoft.SharePoint.SoapServer;

public interface ISiteData
{
	uint GetSiteAndWeb(string strUrl, out string strSite, out string strWeb);

	uint GetSite(out _sSiteMetadata sSiteMetadata, out _sWebWithTime[] vWebs, out SoapString strUsers, out SoapString strGroups, out SoapString[] vGroups);

	uint GetWeb(out _sWebMetadata sWebMetadata, out _sWebWithTime[] vWebs, out _sListWithTime[] vLists, out _sFPUrl[] vFPUrls, out SoapString strRoles, out SoapString[] vRolesUsers, out SoapString[] vRolesGroups);

	uint GetList(string strListName, out _sListMetadata sListMetadata, out _sProperty[] vProperties);

	SoapString GetListItems(string strListName, string strQuery, string strViewFields, uint uRowLimit);

	uint GetAttachments(string strListName, string strItemId, out string[] vAttachments);

	uint EnumerateFolder(string strFolderUrl, out _sFPUrl[] vItems);

	bool GetURLSegments(string strURL, out string strWebID, out string strBucketID, out string strListID, out string strItemID);

	uint GetListCollection(out _sList[] vLists);

	SoapString GetContent(ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage);

	uint GetSiteUrl(string Url, out string siteUrl, out string siteId);

	SoapString GetChanges(ObjectType objectType, string ContentDatabaseId, ref string StartChangeId, ref string EndChangeId, int Timeout, out bool moreChanges);

	SoapString GetChangesEx(int version, string xmlInput);

	SoapString GetContentEx(int version, string xmlInput);
}
