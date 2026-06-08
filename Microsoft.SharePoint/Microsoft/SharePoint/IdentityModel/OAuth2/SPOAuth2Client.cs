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

namespace Microsoft.SharePoint.IdentityModel.OAuth2
{
	// Token: 0x02001D4A RID: 7498
	internal static class SPOAuth2Client
	{
		// Token: 0x060128EF RID: 76015 RVA: 0x0071E2B8 File Offset: 0x0071C4B8
		public static OAuth2AccessTokenResponse RequestOAuthToken(Uri stsUrl, OAuth2AccessTokenRequest request)
		{
			ULS.SendTraceTag(2185029U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Requesting OAuth2 token for '{0}' from '{1}'.", new object[]
			{
				request.Resource,
				stsUrl.ToString()
			});
			OAuth2AccessTokenResponse oauth2AccessTokenResponse;
			using (new SPOutboundCallScope("ACS_SPOAuth2Client_RequestOAuthToken"))
			{
				oauth2AccessTokenResponse = SPOAuth2Client.GetResponse(stsUrl, request) as OAuth2AccessTokenResponse;
			}
			return oauth2AccessTokenResponse;
		}

		// Token: 0x060128F0 RID: 76016 RVA: 0x0071E32C File Offset: 0x0071C52C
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
				ULS.SendTraceTag(2185030U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "OAuth2 Message to {0} for resource '{1}'", new object[] { stsUrl, message.Resource });
			}
			OAuth2Message oauth2Message;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("External OAuth2 request"))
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
							ULS.SendTraceTag(8259229U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "Updating TcpKeepAlive for request. Url: '{0}'. keepAliveTime: '{1}'. keepAliveInterval: '{2}'.", new object[] { stsUrl, 1000, 2000 });
							httpWebRequest.ServicePoint.SetTcpKeepAlive(true, 1000, 2000);
						}
						else
						{
							ULS.SendTraceTag(8259230U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Medium, "No ServicePoint associated with HttpWebRequest. Url: '{0}'.", new object[] { stsUrl });
						}
					}
					using (StreamWriter streamWriter = new StreamWriter(httpWebRequest.GetRequestStream(), Encoding.UTF8))
					{
						streamWriter.Write(message.ToString());
						streamWriter.Flush();
					}
					WebResponse response = httpWebRequest.GetResponse();
					string text = response.Headers["request-id"];
					if (text != null)
					{
						ULS.SendTraceTag(2185031U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "OAuth2 request-id: {0}", new object[] { text });
					}
					using (StreamReader streamReader = new StreamReader(response.GetResponseStream()))
					{
						oauth2Message = OAuth2MessageFactory.CreateFromEncodedResponse(streamReader);
					}
					OAuth2ErrorResponse oauth2ErrorResponse = oauth2Message as OAuth2ErrorResponse;
					if (oauth2ErrorResponse != null)
					{
						ULS.SendTraceTag(2466707U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Unexpected, "The server at {0} responded with an OAuth2 error message. Details: '{1}'", new object[]
						{
							stsUrl,
							oauth2ErrorResponse.ToString()
						});
						throw new SPOAuth2ErrorResponseException(oauth2ErrorResponse.ToString());
					}
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestExternalS2SToken, 1L);
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonSet(PCID.RequestExternalS2STokenLatency, (long)spmonitoredScope.m_ExecutionTime.ElapsedTime.TotalMilliseconds);
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException)
					{
						throw;
					}
					SPAuthenticationPerformanceCounters.PerfmonInstance.PerfmonIncrement(PCID.RequestExternalS2STokenErrors, 1L);
					string webExceptionResponse = SPOAuth2Client.GetWebExceptionResponse(ex);
					ULS.SendTraceTag(2185032U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.High, "An exception occurred during OAuth2 request to {0}. Response: '{1}'.  Exception Details: {2}", new object[]
					{
						stsUrl,
						webExceptionResponse,
						ex.ToString()
					});
					ULS.SendExceptionTag(2185033U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ex);
					throw new SPOAuth2ErrorResponseException(webExceptionResponse, ex);
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(2185034U, ULSCat.msoulscat_WSS_ApplicationAuthentication, ULSTraceLevel.Verbose, "OAuth2 Response from {0} Token: {1}", new object[]
				{
					stsUrl,
					(oauth2Message == null) ? "(null)" : SPOAuth2SecurityTokenManager.GetCompactJwtDisplayString(oauth2Message.Message["access_token"])
				});
			}
			return oauth2Message;
		}

		// Token: 0x060128F1 RID: 76017 RVA: 0x0071E6E4 File Offset: 0x0071C8E4
		private static string GetWebExceptionResponse(Exception e)
		{
			string text = string.Empty;
			try
			{
				WebException ex = e as WebException;
				if (ex != null)
				{
					using (WebResponse response = ex.Response)
					{
						if (response != null)
						{
							using (Stream responseStream = response.GetResponseStream())
							{
								if (responseStream != null)
								{
									using (StreamReader streamReader = new StreamReader(responseStream))
									{
										text = streamReader.ReadToEnd();
									}
								}
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return text;
		}

		// Token: 0x0400C396 RID: 50070
		private static Guid GenevaLogSwitch = new Guid("1aa3d3b6-7957-43b3-90d6-efe085a0600b");
	}
}
