using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

[Guid("35500000-0177-0000-0000-000000000000")]
public interface ISTS3Helper
{
	uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError, bool fIgnoreTenantization, bool fValidateAamMappings);

	uint SetClaimsCookies(string claimsCookies);

	uint GetResponseCookies(out string strCookies);

	uint SetProtocolVersion(int wssVersion);

	uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet);

	uint GetSiteUrl(string strUrl, string strWSUrl, out string strSite, out string strSiteGuid);

	uint GetContentDBChangeId(string strVirtualServerUrl, string strContentDb, out string strChangeId, out string strId);

	uint GetContentDatabases(string strVirtualServerUrl, string strToken, out sContentDatabaseHeader[] vContentDatabases);

	uint GetSites(string strVirtualServerUrl, string strContentDatabaseId, string strToken, out sSite3Header[] vSites);

	uint GetVirtualServerPolicy(string strStsUrl, out sPolicyUser[] vUsers, out sPolicyUser anonymousUser, out string strVersion, out string[] vServerWFEs, out string[] vIRMSupportedTypes, out bool fIsHostHeader, out bool fIsAllUsersNT, out bool fIncludeSiteIdInCompactURL);

	uint GetSite(string strSiteUrl, out sSite3 site);

	uint GetGroupCollectionFromSite(string strSiteUrl, out sSecurityGroup[] vGroups, out bool fIsAllUsersNT);

	uint GetUserCollectionFromGroup(string strSiteUrl, string strGroup, out sSecurityUser[] vUsers);

	uint GetWeb(string strWebUrl, string strServerUrl, bool fEnumerate, out sWeb3 web, out sPropValue[] vIndexablePropValues);

	uint GetSubWebs(string strWebUrl, out sWeb3Header[] vWebs);

	uint GetLists(string strWebUrl, out sList3Header[] vLists);

	uint GetUserCollectionFromWeb(string strWebUrl, out sSecurityUser[] vUsers, out bool fIsAllUsersNT);

	uint GetWebPermissions(string strWebUrl, out sPermission3[] vPermissions);

	uint GetWebDefaultPage(string strWebUrl, out string strDefaultPageUrl);

	uint GetList(string strWebUrl, string strListName, out sList3 list, out sProperty[] vProperties, out string strTaxProperties, out sView[] views, out sPropValue[] vIndexablePropValues);

	uint GetListPermissions(string strWebUrl, string strListName, out sPermission3[] vPermissions);

	uint EnumerateListFolder(string strWebUrl, string strListName, string strFolder, bool fFetchSecurity, string strToken, bool fSecurityOnly, uint iRequestLoad, out uint iListItemCount, out sListItemWithBlob[] vListItemsWithBlob, out string strNewToken);

	uint EnumerateSecurityForListFolder(string strWeb, string strListName, string strFolder, out byte[] securityBlob);

	uint GetListItemScopeId([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] byte[] securityBlob, uint length, string strItemId, out string strScopeId, out uint ulPHFlags);

	uint GetListItem(string strWebUrl, string strListName, string strFolder, string strItemId, bool fFetchSecurity, bool fUpdateSecurityOnly, string strTaxProperties, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 8)] byte[] arrListItemXmlBytes, uint length, out string strScopeId, out uint lPHFlags, out sPropValue[] vPropValues);

	uint GetAttachments(string strWebUrl, string strListName, string strFolder, string strItemId, out string[] vAttachments);

	uint GetItemPermissions(string strWebUrl, string strListName, string strFolder, string strItemId, out sPermission3[] vPermissions);

	uint GetScopeId(string strWebUrl, string strListName, string strFolder, string strItemId, bool fFetchSecurity, out string strScopeId, out uint lPHFlags);

	uint EnumerateFPFolder(string strWebUrl, string strFolderUrl, out sFPUrl3[] vUrls);

	uint GetChanges(string strUrl, string strContentDatabaseId, bool fSiteChanges, uint lAmountOfChanges, uint lMaxItemSizeInKB, string strLastChangeId, string strCurrentChangeId, out string strLastChangeIdOut, out string strCurrentChangeIdOut, out sChange[] vChanges, out bool fMoreChanges);

	uint GetLastError(out string strLastError);

	uint AddHTTPHeader(string strHeaderName, string strHeaderValue);

	uint GetPostTimes(out uint lPostTime);

	uint GetNumPostRequests(out uint lNumPostRequests);

	uint GetHTTPGetTimes(out uint lHTTPGetTime);

	uint GetNumHTTPGetRequests(out uint lNumHTTPGetRequests);
}
