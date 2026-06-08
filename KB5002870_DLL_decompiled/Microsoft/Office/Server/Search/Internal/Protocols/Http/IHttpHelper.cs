using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Internal.Protocols.Http;

[Guid("35500000-0174-0000-0000-000000000000")]
public interface IHttpHelper
{
	uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError, out sRequestInfo RequestInfo);

	uint SetClaimsCookies(string claimsCookies, out sRequestInfo RequestInfo);

	uint AddHTTPHeader(string strHeaderName, string strHeaderValue, out sRequestInfo RequestInfo);

	uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet, out sRequestInfo RequestInfo);

	uint InitRequest(string strURL, out uint dwStatusCode, out string[] vHeaders, out sRequestInfo RequestInfo);

	uint Read(int lSize, out byte[] pbBuffer, out int lActualSize, out sRequestInfo RequestInfo);

	uint Cleanup(out sRequestInfo RequestInfo);
}
