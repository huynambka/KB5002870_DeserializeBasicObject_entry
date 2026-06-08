using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint;

internal sealed class WnsRequestFactory
{
	private const int c_notificationPayloadVersion = 1;

	private ISPWnsAuthTokenProvider m_WnsAuthTokenProvider;

	private ISPWnsConfigurationSettingsProvider m_settingsProvider;

	private static Guid KillNewConnectionsForRetryId = new Guid("8957b473-1f89-4daf-a118-5d7537948779");

	private static Guid ServicePointSettingsKillSwitchId = new Guid("90a2a8e8-4d93-4a95-bc1e-980afd1dd61e");

	private static readonly Guid KillWnsConnectionLimitV2Id = new Guid("371b8baa-c30c-4dd5-a721-076975d4006e");

	internal static bool KillNewConnectionsForRetry => SPKillSwitch.IsActivated(KillNewConnectionsForRetryId, "1/17/2017", "SNAP_NewWnsConnectionsForRetry");

	internal static bool KillWnsConnectionLimitV2 => SPKillSwitch.IsActivated(KillWnsConnectionLimitV2Id, "3/28/2017", "SNAP_KillWnsConnectionLimitV2");

	internal WnsRequestFactory(ISPWnsAuthTokenProvider authTokenProvider, ISPWnsConfigurationSettingsProvider settingsProvider)
	{
		m_WnsAuthTokenProvider = authTokenProvider;
		m_settingsProvider = settingsProvider;
	}

	internal HttpWebRequest CreateWebRequest(WnsWebRequestTaskContext wnr)
	{
		ULS.SendTraceTag(24932742u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Creating WnsNotification to channel: {0}.  Site: {1} List: {2} Alert: {3} UserId: {4}", wnr.WnsChannel, wnr.SiteId, wnr.ListId, wnr.AlertId, wnr.UserId);
		Uri uri = new Uri(wnr.WnsChannel);
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		if (!SPWnsNotifcationMgr.IsValidWnsChannel(settings, uri))
		{
			ULS.SendTraceTag(24932743u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Channel URI is not valid: {0}", wnr.ToString());
			throw new InvalidOperationException("Channel URI is not valid");
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GetPvtNotificationUri(uri, settings));
		httpWebRequest.Method = "POST";
		X509Certificate2 certificate = settings.Certificate;
		if (certificate == null)
		{
			ULS.SendTraceTag(24932744u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to load WNS client certificate");
			throw new InvalidOperationException("Unable to load WNS client certificate");
		}
		wnr.AccessToken = m_WnsAuthTokenProvider.GetAuthorizationToken();
		if (string.IsNullOrEmpty(wnr.AccessToken))
		{
			ULS.SendTraceTag(24932745u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to get access token");
			throw new InvalidOperationException("Unable to get access token");
		}
		httpWebRequest.ClientCertificates.Add(certificate);
		httpWebRequest.Headers.Add("X-Wns-Type", "wns/raw");
		httpWebRequest.Headers.Add("X-Wns-RequestForStatus", "false");
		AddAuthHeaders(httpWebRequest, wnr.AccessToken, settings);
		httpWebRequest.ContentType = "application/octet-stream";
		if (KillNewConnectionsForRetry)
		{
			httpWebRequest.KeepAlive = true;
		}
		else
		{
			httpWebRequest.KeepAlive = wnr.ConnectionFailureRetryCount == 0;
		}
		ConfigureServicePointSettings(httpWebRequest);
		return httpWebRequest;
	}

	internal static void ConfigureServicePointSettings(HttpWebRequest webRequest)
	{
		ServicePoint servicePoint = webRequest.ServicePoint;
		if (servicePoint == null)
		{
			return;
		}
		if (KillWnsConnectionLimitV2)
		{
			servicePoint.ConnectionLimit = 10;
		}
		else
		{
			if (servicePoint.ConnectionLimit < 30)
			{
				ULS.SendTraceTag(36737297u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WNS ServicePoint ConnectionLimit less than expected value: {0}", servicePoint.ConnectionLimit);
			}
			servicePoint.ConnectionLimit = 30;
		}
		servicePoint.MaxIdleTime = 30000;
	}

	internal static Uri GetPvtNotificationUri(Uri notificationUri, ISPWnsConfigurationSettings settings)
	{
		Uri uri = null;
		return GetSecureExternalNotificationUrl(notificationUri, settings);
	}

	internal static Uri GetSecureExternalNotificationUrl(Uri notificationUrl, ISPWnsConfigurationSettings settings)
	{
		Uri result = notificationUrl;
		if (notificationUrl == null)
		{
			throw new ArgumentNullException("notificationUrl");
		}
		if (settings.AllowedNotificationUrlDomainsInternal != null)
		{
			string host = notificationUrl.Host;
			foreach (string item in settings.AllowedNotificationUrlDomainsInternal)
			{
				int num = host.IndexOf(item, StringComparison.OrdinalIgnoreCase);
				if (num >= 0 && num + item.Length == host.Length)
				{
					UriBuilder uriBuilder = new UriBuilder(notificationUrl);
					uriBuilder.Host = string.Format(CultureInfo.InvariantCulture, "{0}s-{1}", new object[2]
					{
						host.Substring(0, num),
						host.Substring(num)
					});
					uriBuilder.Port = 443;
					uriBuilder.Scheme = "https";
					result = uriBuilder.Uri;
					break;
				}
			}
		}
		return result;
	}

	internal static void AddAuthHeaders(HttpWebRequest request, string accessToken, ISPWnsConfigurationSettings settings)
	{
		if (!string.IsNullOrEmpty(settings.ApplicationSidInternal))
		{
			request.Headers.Add("X-WNS-APPID", Convert.ToBase64String(Encoding.UTF8.GetBytes(settings.ApplicationSidInternal)));
		}
		if (!string.IsNullOrEmpty(accessToken))
		{
			request.Headers.Add(HttpRequestHeader.Authorization, string.Format(CultureInfo.InvariantCulture, "s2s {0}", new object[1] { accessToken }));
		}
	}

	internal static byte[] GetRequestPayload(WnsWebRequestTaskContext wnr)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		string notificationPayload = GetNotificationPayload(wnr);
		byte[] bytes = Encoding.UTF8.GetBytes(notificationPayload);
		ULS.SendTraceTag(24932746u, ULSCat.msoulscat_WSS_Alerts, SPFarm.CheckFlag((ServerDebugFlags)1078) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "GetRequestPayload: payload={0}, Reason={1}", notificationPayload, ((object)wnr.ReasonCode).ToString());
		return bytes;
	}

	private static string GetNotificationPayload(WnsWebRequestTaskContext wnr)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected I4, but got Unknown
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", 1, wnr.SyncNotificationId ?? string.Empty, wnr.CorrelationId.ToString("D"), (int)wnr.ReasonCode);
	}
}
