using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.Http;

[ComVisible(true)]
[Guid("0FF1CE16-001D-0000-0000-000000000000")]
[ProgId("OSearch16.CHttpHelper")]
internal class CHttpHelper : MarshalByRefObject, IHttpHelper
{
	private CProtocolHelper m_ProtocolHelper;

	private HttpWebResponse m_httpResponse;

	private Stream m_httpStream;

	public CHttpHelper()
	{
		ServicePointManager.DefaultConnectionLimit = 256;
		ServicePointManager.Expect100Continue = false;
		m_ProtocolHelper = new CProtocolHelper();
	}

	~CHttpHelper()
	{
		try
		{
			Cleanup();
		}
		catch (Exception)
		{
		}
	}

	public uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.Init(iAuthenticationType, strUser, strPassword, strProxyName, fBypassLocal, strBypassList, strProxyUserName, strProxyPassword, strUserAgent, iTimeout, CertData);
			if (fIgnoreCertCNError && ServicePointManager.ServerCertificateValidationCallback == null)
			{
				ServicePointManager.ServerCertificateValidationCallback = (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors SslPolicyErrors) => true;
			}
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072265u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "Init failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint SetClaimsCookies(string claimsCookies, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.ClaimsCookies = claimsCookies;
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072266u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "SetClaimsCookies failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint AddHTTPHeader(string strHeaderName, string strHeaderValue, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.AddHTTPHeader(strHeaderName, strHeaderValue);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072267u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "AddHTTPHeader failed error {0} {1} header {2}", result.ToString(), m_ProtocolHelper.GetLastError(), strHeaderName);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.SetCrawlTarget(strCrawlTarget, fUseSsl, fUseForIntranet);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072268u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "SetCrawlTarget failed error {0} {1} WFE {2}", result.ToString(), m_ProtocolHelper.GetLastError(), strCrawlTarget);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint InitRequest(string strURL, out uint dwStatusCode, out string[] vHeaders, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		dwStatusCode = 0u;
		vHeaders = null;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			Cleanup();
			HttpWebRequest httpWebRequest = m_ProtocolHelper.CreateWebRequest(new Uri(strURL));
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.Method = "GET";
			httpWebRequest.Credentials = m_ProtocolHelper.GetCredentials(strURL);
			httpWebRequest.Timeout = m_ProtocolHelper.Timeout;
			if (m_ProtocolHelper.UseCertificate())
			{
				httpWebRequest.ClientCertificates.Clear();
				httpWebRequest.ClientCertificates.Add(m_ProtocolHelper.Certificate);
			}
			m_httpResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			m_ProtocolHelper.ProcessResponse(m_httpResponse, out vHeaders);
			dwStatusCode = (uint)m_httpResponse.StatusCode;
			if (m_httpResponse.StatusCode == HttpStatusCode.OK)
			{
				m_httpStream = m_httpResponse.GetResponseStream();
			}
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072269u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "Init failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
			if (ex is WebException)
			{
				WebException ex2 = (WebException)ex;
				HttpWebResponse httpWebResponse = (HttpWebResponse)ex2.Response;
				if (httpWebResponse != null)
				{
					m_ProtocolHelper.ProcessResponse(httpWebResponse, out vHeaders);
				}
			}
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		RequestInfo.CorrelationID = m_ProtocolHelper.CorrelationID;
		RequestInfo.SPRequestDuration = m_ProtocolHelper.SPRequestDuration;
		RequestInfo.SPIISLatency = m_ProtocolHelper.SPIISLatency;
		RequestInfo.ContentLength = m_ProtocolHelper.ContentLength;
		RequestInfo.ResponseCookies = m_ProtocolHelper.ResponseCookies;
		return result;
	}

	public uint Read(int lSize, out byte[] pbBuffer, out int lActualSize, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		pbBuffer = null;
		lActualSize = 0;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			pbBuffer = new byte[lSize];
			lActualSize = m_httpStream.Read(pbBuffer, 0, lSize);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072270u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "Init failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint Cleanup(out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			Cleanup();
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147750404u);
			ULS.SendTraceTag(4072271u, ULSCat.msoulscat_SEARCH_PHHttp, ULSTraceLevel.Monitorable, "Init failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	private void Cleanup()
	{
		if (m_httpStream != null)
		{
			m_httpStream.Close();
			m_httpStream.Dispose();
			m_httpStream = null;
		}
		if (m_httpResponse != null)
		{
			m_httpResponse.Close();
			m_httpResponse.Dispose();
			m_httpResponse = null;
		}
	}
}
