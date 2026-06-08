using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2013;

[Guid("35500000-0173-0000-0000-000000000000")]
public interface ISPHelper
{
	uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError, out string strDefaultTenantID, out sRequestInfo RequestInfo);

	uint SetClaimsCookies(string claimsCookies, out sRequestInfo RequestInfo);

	uint AddHTTPHeader(string strHeaderName, string strHeaderValue, out sRequestInfo RequestInfo);

	uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet, out sRequestInfo RequestInfo);

	uint GetContent(string strUrl, int lObjectType, string strObjectId, string strFolderUrl, string strItemId, bool fRetrieveChildItems, bool fSecurityOnly, ref string strLastItemIdOnPage, out string strXML, out sRequestInfo RequestInfo);

	uint GetContentEx(string strUrl, int lVersion, string strXMLIn, out string strXML, out sRequestInfo RequestInfo);

	uint GetChangesEx(string strUrl, int lVersion, string strXMLIn, out string strXML, out sRequestInfo RequestInfo);

	uint GetSiteUrl(string strUrl, string strWSUrl, out string strSite, out string strSiteGuid, out sRequestInfo RequestInfo);

	uint ForceGCCollect();

	uint GetAutoDiscoveredProperty(string strName, string strType, string fieldType, out string strAutoPropertyName);

	uint HexToUnicodeString(string strHex, out string strUnicode);

	uint NormalizeUserFieldForAutoCreatedProperties(string strInput, out string strEncoded);

	uint NormalizeUserFieldForExpandedUserFields(string strInput, out string strEncoded);

	uint InternalNameToCrawledPropertyName(string strInternalName, out string strCrawledPropertyName);

	uint ConvertSimpleHtmlToText(string strSimpleHtml, out string strText);

	uint ParseTaxonomyCatchallProperty(string strCatchallPropertyValue, string strTaxPropValue, string strTaxHiddentTextPropValue, string strTaxFieldName, string strTaxFieldValue, out string strRetrievableProperty, out sPropValue[] vPropValues);
}
