using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint
{
	// Token: 0x02001744 RID: 5956
	internal sealed class WnsRequestFactory
	{
		// Token: 0x0600F681 RID: 63105 RVA: 0x00604E11 File Offset: 0x00603011
		internal WnsRequestFactory(ISPWnsAuthTokenProvider authTokenProvider, ISPWnsConfigurationSettingsProvider settingsProvider)
		{
			this.m_WnsAuthTokenProvider = authTokenProvider;
			this.m_settingsProvider = settingsProvider;
		}

		// Token: 0x0600F682 RID: 63106 RVA: 0x00604E28 File Offset: 0x00603028
		internal HttpWebRequest CreateWebRequest(WnsWebRequestTaskContext wnr)
		{
			ULS.SendTraceTag(24932742U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Creating WnsNotification to channel: {0}.  Site: {1} List: {2} Alert: {3} UserId: {4}", new object[] { wnr.WnsChannel, wnr.SiteId, wnr.ListId, wnr.AlertId, wnr.UserId });
			Uri uri = new Uri(wnr.WnsChannel);
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			if (!SPWnsNotifcationMgr.IsValidWnsChannel(settings, uri))
			{
				ULS.SendTraceTag(24932743U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Channel URI is not valid: {0}", new object[] { wnr.ToString() });
				throw new InvalidOperationException("Channel URI is not valid");
			}
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(WnsRequestFactory.GetPvtNotificationUri(uri, settings));
			httpWebRequest.Method = "POST";
			X509Certificate2 certificate = settings.Certificate;
			if (certificate == null)
			{
				ULS.SendTraceTag(24932744U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to load WNS client certificate");
				throw new InvalidOperationException("Unable to load WNS client certificate");
			}
			wnr.AccessToken = this.m_WnsAuthTokenProvider.GetAuthorizationToken();
			if (string.IsNullOrEmpty(wnr.AccessToken))
			{
				ULS.SendTraceTag(24932745U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to get access token");
				throw new InvalidOperationException("Unable to get access token");
			}
			httpWebRequest.ClientCertificates.Add(certificate);
			httpWebRequest.Headers.Add("X-Wns-Type", "wns/raw");
			httpWebRequest.Headers.Add("X-Wns-RequestForStatus", "false");
			WnsRequestFactory.AddAuthHeaders(httpWebRequest, wnr.AccessToken, settings);
			httpWebRequest.ContentType = "application/octet-stream";
			if (WnsRequestFactory.KillNewConnectionsForRetry)
			{
				httpWebRequest.KeepAlive = true;
			}
			else
			{
				httpWebRequest.KeepAlive = wnr.ConnectionFailureRetryCount == 0U;
			}
			WnsRequestFactory.ConfigureServicePointSettings(httpWebRequest);
			return httpWebRequest;
		}

		// Token: 0x17004C19 RID: 19481
		// (get) Token: 0x0600F683 RID: 63107 RVA: 0x00604FED File Offset: 0x006031ED
		internal static bool KillNewConnectionsForRetry
		{
			get
			{
				return SPKillSwitch.IsActivated(WnsRequestFactory.KillNewConnectionsForRetryId, "1/17/2017", "SNAP_NewWnsConnectionsForRetry");
			}
		}

		// Token: 0x17004C1A RID: 19482
		// (get) Token: 0x0600F684 RID: 63108 RVA: 0x00605003 File Offset: 0x00603203
		internal static bool KillWnsConnectionLimitV2
		{
			get
			{
				return SPKillSwitch.IsActivated(WnsRequestFactory.KillWnsConnectionLimitV2Id, "3/28/2017", "SNAP_KillWnsConnectionLimitV2");
			}
		}

		// Token: 0x0600F685 RID: 63109 RVA: 0x0060501C File Offset: 0x0060321C
		internal static void ConfigureServicePointSettings(HttpWebRequest webRequest)
		{
			ServicePoint servicePoint = webRequest.ServicePoint;
			if (servicePoint != null)
			{
				if (WnsRequestFactory.KillWnsConnectionLimitV2)
				{
					servicePoint.ConnectionLimit = 10;
				}
				else
				{
					if (servicePoint.ConnectionLimit < 30)
					{
						ULS.SendTraceTag(36737297U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WNS ServicePoint ConnectionLimit less than expected value: {0}", new object[] { servicePoint.ConnectionLimit });
					}
					servicePoint.ConnectionLimit = 30;
				}
				servicePoint.MaxIdleTime = 30000;
			}
		}

		// Token: 0x0600F686 RID: 63110 RVA: 0x00605090 File Offset: 0x00603290
		internal static Uri GetPvtNotificationUri(Uri notificationUri, ISPWnsConfigurationSettings settings)
		{
			return WnsRequestFactory.GetSecureExternalNotificationUrl(notificationUri, settings);
		}

		// Token: 0x0600F687 RID: 63111 RVA: 0x006050A8 File Offset: 0x006032A8
		internal static Uri GetSecureExternalNotificationUrl(Uri notificationUrl, ISPWnsConfigurationSettings settings)
		{
			Uri uri = notificationUrl;
			if (notificationUrl == null)
			{
				throw new ArgumentNullException("notificationUrl");
			}
			if (settings.AllowedNotificationUrlDomainsInternal != null)
			{
				string host = notificationUrl.Host;
				foreach (string text in settings.AllowedNotificationUrlDomainsInternal)
				{
					int num = host.IndexOf(text, StringComparison.OrdinalIgnoreCase);
					if (num >= 0 && num + text.Length == host.Length)
					{
						uri = new UriBuilder(notificationUrl)
						{
							Host = string.Format(CultureInfo.InvariantCulture, "{0}s-{1}", new object[]
							{
								host.Substring(0, num),
								host.Substring(num)
							}),
							Port = 443,
							Scheme = "https"
						}.Uri;
						break;
					}
				}
			}
			return uri;
		}

		// Token: 0x0600F688 RID: 63112 RVA: 0x006051A0 File Offset: 0x006033A0
		internal static void AddAuthHeaders(HttpWebRequest request, string accessToken, ISPWnsConfigurationSettings settings)
		{
			if (!string.IsNullOrEmpty(settings.ApplicationSidInternal))
			{
				request.Headers.Add("X-WNS-APPID", Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.ApplicationSidInternal)));
			}
			if (!string.IsNullOrEmpty(accessToken))
			{
				request.Headers.Add(HttpRequestHeader.Authorization, string.Format(CultureInfo.InvariantCulture, "s2s {0}", new object[] { accessToken }));
			}
		}

		// Token: 0x0600F689 RID: 63113 RVA: 0x00605210 File Offset: 0x00603410
		internal static byte[] GetRequestPayload(WnsWebRequestTaskContext wnr)
		{
			string notificationPayload = WnsRequestFactory.GetNotificationPayload(wnr);
			byte[] bytes = Encoding.UTF8.GetBytes(notificationPayload);
			ULS.SendTraceTag(24932746U, ULSCat.msoulscat_WSS_Alerts, SPFarm.CheckFlag(ServerDebugFlags.LogWnsPayload) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "GetRequestPayload: payload={0}, Reason={1}", new object[]
			{
				notificationPayload,
				wnr.ReasonCode.ToString()
			});
			return bytes;
		}

		// Token: 0x0600F68A RID: 63114 RVA: 0x00605278 File Offset: 0x00603478
		private static string GetNotificationPayload(WnsWebRequestTaskContext wnr)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", new object[]
			{
				1,
				wnr.SyncNotificationId ?? string.Empty,
				wnr.CorrelationId.ToString("D"),
				(int)wnr.ReasonCode
			});
		}

		// Token: 0x0400992B RID: 39211
		private const int c_notificationPayloadVersion = 1;

		// Token: 0x0400992C RID: 39212
		private ISPWnsAuthTokenProvider m_WnsAuthTokenProvider;

		// Token: 0x0400992D RID: 39213
		private ISPWnsConfigurationSettingsProvider m_settingsProvider;

		// Token: 0x0400992E RID: 39214
		private static Guid KillNewConnectionsForRetryId = new Guid("8957b473-1f89-4daf-a118-5d7537948779");

		// Token: 0x0400992F RID: 39215
		private static Guid ServicePointSettingsKillSwitchId = new Guid("90a2a8e8-4d93-4a95-bc1e-980afd1dd61e");

		// Token: 0x04009930 RID: 39216
		private static readonly Guid KillWnsConnectionLimitV2Id = new Guid("371b8baa-c30c-4dd5-a721-076975d4006e");
	}
}
