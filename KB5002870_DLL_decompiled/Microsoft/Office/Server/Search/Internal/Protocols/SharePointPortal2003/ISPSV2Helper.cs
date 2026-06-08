using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePointPortal2003;

[Guid("35500000-0176-0000-0000-000000000000")]
public interface ISPSV2Helper
{
	uint GetSite(string strSiteUrl, out SPSSite site);

	uint EnumerateSPSFolder(string strSiteUrl, string strFolder, string strCatalog, string strScope, out SPSItem[] vItems);

	uint EnumerateSPSBucket(string strSiteUrl, string strFolder, string strBucketId, string strCatalog, string strScope, out SPSItem[] vItems);

	uint GetSPSBucket(string strSiteUrl, string strFolder, string strBucketId, out SPSPropValue[] vPropValues);

	uint GetSPSItem(string strSiteUrl, string strFolder, string strItemId, out SPSPropValue[] vPropValues);

	uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError);

	uint SetClaimsCookies(string claimsCookies);

	uint GetResponseCookies(out string strCookies);

	uint GetLastError(out string strLastError);

	uint EnumerateMySiteHosts(string strWebAppUrl, string strBucketId, out SPSSite[] vSites);

	uint CheckMySiteHostExists(string partitionId, string strSiteUrl, out bool exists);

	uint EnumerateMySiteHostBuckets(string strWebAppUrl, out SPSItem[] vItems);

	uint GetRepositoryAccessTimes(out uint lRepositoryAccessTime);

	uint GetNumPostRequests(out uint lNumPostRequests);

	uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet);
}
