using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Text;
using System.Threading;
using Microsoft.IdentityModel.S2S.Protocols.OAuth2;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.IdentityModel.OAuth2;

internal static class SPOAuth2Client
{
	private static Guid GenevaLogSwitch = new Guid("1aa3d3b6-7957-43b3-90d6-efe085a0600b");

	public static OAuth2AccessTokenResponse RequestOAuthToken(Uri stsUrl, OAuth2AccessTokenRequest request)
	{
		ULS.SendTraceTag(2185029u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Requesting OAuth2 token for '{0}' from '{1}'.", request.Resource, stsUrl.ToString());
		using (new SPOutboundCallScope("ACS_SPOAuth2Client_RequestOAuthToken"))
		{
			OAuth2Message response = GetResponse(stsUrl, request);
			return (OAuth2AccessTokenResponse)(object)((response is OAuth2AccessTokenResponse) ? response : null);
		}
	}

	private static OAuth2Message GetResponse(Uri stsUrl, OAuth2AccessTokenRequest message)
	{
		if (null == stsUrl)
		{
			throw new ArgumentNullException("stsUrl");
		}
		if (message == null)
		{
			throw new ArgumentNullException("message");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2185030u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "OAuth2 Message to {0} for resource '{1}'", stsUrl, message.Resource);
		}
		OAuth2Message val;
		using (SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("External OAuth2 request"))
		{
			try
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(stsUrl);
				httpWebRequest.AuthenticationLevel = AuthenticationLevel.None;
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				httpWebRequest.AllowAutoRedirect = false;
				httpWebRequest.Headers.Add("client-request-id", ULS.CorrelationGet().ToString("D"));
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenACSProxyTcpKeepAlive))
				{
					if (httpWebRequest.ServicePoint != null)
					{
						ULS.SendTraceTag(8259229u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Updating TcpKeepAlive for request. Url: '{0}'. keepAliveTime: '{1}'. keepAliveInterval: '{2}'.", stsUrl, 1000, 2000);
						httpWebRequest.ServicePoint.SetTcpKeepAlive(enabled: true, 1000, 2000);
					}
					else
					{
						ULS.SendTraceTag(8259230u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "No ServicePoint associated with HttpWebRequest. Url: '{0}'.", stsUrl);
					}
				}
				using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.UTF8))
				{
					streamWriter.Write(((object)message).ToString());
					streamWriter.Flush();
				}
				WebResponse response = httpWebRequest.GetResponse();
				string text = response.Headers["request-id"];
				if (text != null)
				{
					ULS.SendTraceTag(2185031u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "OAuth2 request-id: {0}", text);
				}
				using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
				{
					val = OAuth2MessageFactory.CreateFromEncodedResponse(streamReader);
				}
				OAuth2ErrorResponse val2 = (OAuth2ErrorResponse)(object)((val is OAuth2ErrorResponse) ? val : null);
				if (val2 != null)
				{
					ULS.SendTraceTag(2466707u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The server at {0} responded with an OAuth2 error message. Details: '{1}'", stsUrl, ((object)val2).ToString());
					throw new SPOAuth2ErrorResponseException(((object)val2).ToString());
				}
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestExternalS2SToken, 1L);
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.RequestExternalS2STokenLatency, (long)sPMonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException)
				{
					throw;
				}
				SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestExternalS2STokenErrors, 1L);
				string webExceptionResponse = GetWebExceptionResponse(ex);
				ULS.SendTraceTag(2185032u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "An exception occurred during OAuth2 request to {0}. Response: '{1}'.  Exception Details: {2}", stsUrl, webExceptionResponse, ex.ToString());
				ULS.SendExceptionTag(2185033u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
				throw new SPOAuth2ErrorResponseException(webExceptionResponse, ex);
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(2185034u, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "OAuth2 Response from {0} Token: {1}", stsUrl, (val == null) ? "(null)" : SPOAuth2SecurityTokenManager.GetCompactJwtDisplayString(val.Message["access_token"]));
		}
		return val;
	}

	private static string GetWebExceptionResponse(Exception e)
	{
		string result = string.Empty;
		try
		{
			if (e is WebException { Response: var response })
			{
				try
				{
					if (response != null)
					{
						using Stream stream = response.GetResponseStream();
						if (stream != null)
						{
							using StreamReader streamReader = new StreamReader(stream);
							result = streamReader.ReadToEnd();
						}
					}
				}
				finally
				{
					((IDisposable)response)?.Dispose();
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}
}
