using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Xml;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPWnsNotifcationMgr
{
	internal delegate bool WebPushNotificationValidator(SPWebApplication webapp, string channel, string webPushAppServerPublicKey, out SPWebRequestSendResult taskResult);

	internal enum WnsRequestSendReceiveStatus
	{
		NotStarted,
		GetRequestStream,
		GetResponse
	}

	internal class WnsNotificationRequest
	{
		private Stopwatch m_requestDurationTimer;

		public string SyncNotificationId { get; set; }

		public Guid DatabaseId { get; set; }

		public Guid SiteId { get; set; }

		public Guid WebId { get; set; }

		public Guid ListId { get; set; }

		public Guid AlertId { get; set; }

		public int UserId { get; set; }

		public DateTime EnqueueTime { get; set; }

		public int DelayToSendSeconds { get; set; }

		public DateTime ResponseReceivedTime { get; set; }

		public string WnsChannel { get; set; }

		public HttpWebRequest WebRequest { get; set; }

		public IAsyncResult Result { get; set; }

		public HttpStatusCode Status { get; set; }

		public WebExceptionStatus WebExceptionStatus { get; set; }

		public NameValueCollection WnsResponseHeaders { get; set; }

		public bool Error { get; set; }

		public uint AuthFailureRetryCount { get; set; }

		public uint ConnectionFailureRetryCount { get; set; }

		public uint ChannelThrottleTimeout { get; set; }

		public string AccessToken { get; set; }

		public WnsRequestSendReceiveStatus RequestSendReceiveStatus { get; set; }

		public Guid CorrelationId { get; set; }

		public WnsReasonCode ReasonCode { get; set; }

		public TimeSpan Latency => ResponseReceivedTime - EnqueueTime;

		public TimeSpan WnsReponseTime
		{
			get
			{
				if (m_requestDurationTimer != null)
				{
					return m_requestDurationTimer.Elapsed;
				}
				return TimeSpan.MinValue;
			}
		}

		public bool CanSendToWnsNow
		{
			get
			{
				if (DelayToSendSeconds > 0)
				{
					return DateTime.UtcNow >= EnqueueTime.AddSeconds(DelayToSendSeconds);
				}
				return true;
			}
		}

		public TimeSpan DurationToSendToWns
		{
			get
			{
				DateTime dateTime = EnqueueTime.AddSeconds(DelayToSendSeconds);
				return dateTime - DateTime.UtcNow;
			}
		}

		public override string ToString()
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			return string.Format(CultureInfo.InvariantCulture, "[S={0}][L={1}][A={2}][N={3}][R={4}]", SiteId.ToString(), ListId.ToString(), AlertId.ToString(), SyncNotificationId ?? string.Empty, ((object)ReasonCode).ToString());
		}

		public void MarkRequestSent()
		{
			m_requestDurationTimer = Stopwatch.StartNew();
		}

		public void MarkResponseReceived()
		{
			if (m_requestDurationTimer != null)
			{
				m_requestDurationTimer.Stop();
			}
			ResponseReceivedTime = DateTime.UtcNow;
		}

		internal void RestartWaitTimer()
		{
			if (m_requestDurationTimer != null)
			{
				m_requestDurationTimer.Restart();
			}
		}

		internal void Reset()
		{
			WebRequest = null;
			Result = null;
			Status = (HttpStatusCode)0;
			WebExceptionStatus = WebExceptionStatus.Success;
			WnsResponseHeaders = null;
			ChannelThrottleTimeout = 0u;
			RequestSendReceiveStatus = WnsRequestSendReceiveStatus.NotStarted;
			Error = false;
		}
	}

	internal const int WnsAlertDeliveryChannels = 3;

	internal const string c_strSyncNotificationId = "syncnotificationid";

	internal const string c_strWnsChannel = "wnschannel";

	internal const string c_strCreatedUTC = "createdutc";

	internal const string c_strExpirationUTC = "expirationutc";

	internal const int c_MaxNotificationIdLength = 128;

	internal const int c_InstantNotificationsDelayToSendSeconds = 2;

	internal const int c_SleepMilliSecondsForInstantNotificationsDelay = 100;

	internal const int c_MaxSubscriptionExpirationHours = 24;

	internal const string c_strWebPushAppServerPublicKey = "wpspub";

	private const string XWnsStatusHeader = "X-WNS-Status";

	private const string XWnsStatusChannelThrottled = "channelthrottled";

	private const string XWnsContinueAfterHeader = "X-WNS-CONTINUE-AFTER";

	private const string XWnsStatusDropped = "dropped";

	private const string XWnsNotificationStatusHeader = "X-Wns-NotificationStatus";

	private const int c_notificationPayloadVersion = 1;

	internal static readonly TimeSpan TicksToMillisecondsRounddownCorrection = TimeSpan.FromMilliseconds(1.0);

	internal static WebPushNotificationValidator s_WebPushNotificationValidator = NotifyWebPushChannelWithPublicKeyInternal;

	private ConcurrentQueue<WnsNotificationRequest> m_rgwnr;

	private ConcurrentQueue<WnsNotificationRequest> m_rgwnrRetry;

	private int m_currentFlushThreadsCount;

	private ISPWnsConfigurationSettingsProvider m_settingsProvider;

	private ISPWnsAuthTokenProvider m_WnsAuthTokenProvider;

	private ISPWnsSubscriptionManager m_WnsSubscriptionManager;

	private SPWebRequestSender m_webClient;

	private WebPushRequestFactory m_webPushRequestFactory;

	private WnsAsyncWebRequestTaskHandler m_wnsResponseHandler;

	private WnsRequestFactory m_wnsRequestFactory;

	private static readonly string[] c_WnsResponseHeadersToLog = new string[6] { "X-WNS-Status", "X-Wns-Debug-Trace", "X-Wns-DeviceConnection", "X-Wns-Error-Description", "X-Wns-Msg-ID", "X-Wns-NotificationStatus" };

	private static ConcurrentDictionary<Guid, SPWnsNotifcationMgr> s_wnsMgrDict = new ConcurrentDictionary<Guid, SPWnsNotifcationMgr>();

	private static Guid KillClearListExpiredChannelsId = new Guid("a203647e-ab06-46ae-b098-037d35aef1cd");

	private static Guid WnsCilLoggingKillSwitchId = new Guid("d6ebab94-8ee3-412e-9849-e2bfdbac59ab");

	private static Guid KillHostNameInCilEventId = new Guid("8fff3252-8fd7-49d7-9aa4-5b403e18f901");

	internal static void EnsureNotificationChannel(SPList list, Uri channel, string notificationId, uint expirationHours, string webPushAppServerPublicKey, out DateTime creationTime, out DateTime expirationTime)
	{
		if (string.IsNullOrWhiteSpace(notificationId))
		{
			throw new ArgumentException("notificationId");
		}
		if (notificationId.Length > 128)
		{
			throw new ArgumentOutOfRangeException("notificationId");
		}
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (expirationHours == 0)
		{
			throw new ArgumentOutOfRangeException("expirationHours");
		}
		if (list.ParentWeb.CurrentUser == null)
		{
			throw new InvalidOperationException("Cannot get current user");
		}
		if (SPWnsConfigurationSettings.UseWebPushFramework && expirationHours > 24)
		{
			throw new ArgumentOutOfRangeException("expirationHours");
		}
		SPWebApplication webApplication = list.ParentWeb.Site.WebApplication;
		SPWnsConfigurationSettings wnsConfigurationSettings = webApplication.WnsConfigurationSettings;
		bool flag = !string.IsNullOrEmpty(webPushAppServerPublicKey);
		if (flag)
		{
			if (!wnsConfigurationSettings.WebPushEnabled)
			{
				throw new InvalidOperationException("WebPush has been disabled");
			}
			NotifyWebPushChannelWithPublicKey(webApplication, channel.AbsoluteUri, webPushAppServerPublicKey);
		}
		else
		{
			if (wnsConfigurationSettings.ClientId == null)
			{
				throw new InvalidOperationException("Wns notifications are not configured");
			}
			if (!IsValidWnsChannel(wnsConfigurationSettings, channel))
			{
				throw new ArgumentException("channel");
			}
		}
		int num = 0;
		StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
		Guid guid = Guid.Empty;
		SPAlertCollection alertsForCurrentUser = list.ParentWeb.AlertsForCurrentUser;
		List<Guid> list2 = new List<Guid>();
		foreach (SPAlert item in alertsForCurrentUser)
		{
			if (item.DeliveryChannels == (SPAlertDeliveryChannels)3 && !(item.ListID != list.ID))
			{
				bool flag2 = false;
				if (ordinalIgnoreCase.Equals(item.Properties["syncnotificationid"], notificationId))
				{
					guid = item.ID;
				}
				if (item.Properties.ContainsKey("expirationutc") && DateTime.Parse(item.Properties["expirationutc"]) < DateTime.UtcNow)
				{
					flag2 = true;
				}
				if (flag2)
				{
					list2.Add(item.ID);
				}
				else
				{
					num++;
				}
			}
		}
		foreach (Guid item2 in list2)
		{
			ULS.SendTraceTag(5007107u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Deleting expired alert [Id={0}]", item2);
			try
			{
				alertsForCurrentUser.Delete(item2);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode != -2147024865)
				{
					throw;
				}
			}
		}
		if (guid != Guid.Empty && alertsForCurrentUser.Contains(guid))
		{
			SPAlert sPAlert2 = alertsForCurrentUser[guid];
			creationTime = DateTime.MinValue;
			if (sPAlert2.Properties.ContainsKey("createdutc"))
			{
				creationTime = DateTime.Parse(sPAlert2.Properties["createdutc"]);
			}
			expirationTime = DateTime.UtcNow.AddHours(expirationHours);
			sPAlert2.Properties["expirationutc"] = expirationTime.ToString();
			sPAlert2.Properties["wnschannel"] = channel.AbsoluteUri;
			if (flag)
			{
				sPAlert2.Properties["wpspub"] = webPushAppServerPublicKey;
			}
			else
			{
				sPAlert2.Properties.Remove("wpspub");
			}
			sPAlert2.Update(bSendMail: false);
			ULS.SendTraceTag(4478673u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Updated existing Wns alert for [Id = {2}][ListId = {0}][NotificationId = {1}]", list.ID, notificationId, guid);
			return;
		}
		if (num > wnsConfigurationSettings.MaxAlertsPerListForUser)
		{
			ULS.SendTraceTag(18998811u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failed to add Wns alert because MaxAlertsPerListForUser exceeded. [ListId = {0}][NotificationId = {1}][AlertsInListForUser = {2}]", list.ID, notificationId, num);
			throw new SPException("Exceeded the max alerts count per user on the list", -2147024860);
		}
		if (list.WnsSubscriptionCount >= wnsConfigurationSettings.MaxAlertsPerList)
		{
			ULS.SendTraceTag(18998812u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failed to add Wns alert because MaxAlertsPerList exceeded. [ListId = {0}][NotificationId = {1}][TotalAlertsInList = {2}]", list.ID, notificationId, list.WnsSubscriptionCount);
			throw new SPException("Exceeded the max alerts count on the list", -2147024860);
		}
		creationTime = DateTime.UtcNow;
		expirationTime = creationTime.AddHours(expirationHours);
		SPAlert sPAlert3 = alertsForCurrentUser.Add();
		sPAlert3.AlertType = SPAlertType.List;
		sPAlert3.AlertFrequency = SPAlertFrequency.Immediate;
		sPAlert3.DeliveryChannels = (SPAlertDeliveryChannels)3;
		sPAlert3.List = list;
		sPAlert3.Status = SPAlertStatus.On;
		sPAlert3.EventType = SPEventType.All;
		sPAlert3.Title = list.Title + " " + notificationId;
		sPAlert3.AlertTemplate = list.AlertTemplate;
		sPAlert3.User = list.ParentWeb.CurrentUser;
		sPAlert3.Properties["wnschannel"] = channel.AbsoluteUri;
		sPAlert3.Properties["syncnotificationid"] = notificationId;
		sPAlert3.Properties["createdutc"] = creationTime.ToString();
		sPAlert3.Properties["expirationutc"] = expirationTime.ToString();
		if (flag)
		{
			sPAlert3.Properties["wpspub"] = webPushAppServerPublicKey;
		}
		sPAlert3.Update(bSendMail: false);
		ULS.SendTraceTag(4478674u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Added new Wns alert for [ListId = {0}][NotificationId = {1}]", list.ID, notificationId);
	}

	internal static bool GetNotificationChannel(SPList list, string notificationId, out Uri channelUri, out DateTime creationTime, out DateTime expirationTime)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
		channelUri = null;
		creationTime = DateTime.MinValue;
		expirationTime = DateTime.MinValue;
		foreach (SPAlert item in list.ParentWeb.AlertsForCurrentUser)
		{
			if (item.DeliveryChannels == (SPAlertDeliveryChannels)3 && !(item.ListID != list.ID) && ordinalIgnoreCase.Equals(item.Properties["syncnotificationid"], notificationId))
			{
				channelUri = new Uri(item.Properties["wnschannel"]);
				if (item.Properties.ContainsKey("createdutc"))
				{
					creationTime = DateTime.Parse(item.Properties["createdutc"]);
				}
				if (item.Properties.ContainsKey("expirationutc"))
				{
					expirationTime = DateTime.Parse(item.Properties["expirationutc"]);
				}
				return true;
			}
		}
		return false;
	}

	internal static bool ClearNotificationChannel(SPList list, string notificationId, bool deleteAll)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
		List<Guid> list2 = new List<Guid>();
		List<string> list3 = new List<string>();
		SPAlertCollection alertsForCurrentUser = list.ParentWeb.AlertsForCurrentUser;
		foreach (SPAlert item in alertsForCurrentUser)
		{
			if (item.DeliveryChannels != (SPAlertDeliveryChannels)3 || item.ListID != list.ID)
			{
				continue;
			}
			string text = item.Properties["syncnotificationid"];
			if (deleteAll || ordinalIgnoreCase.Equals(text, notificationId))
			{
				list2.Add(item.ID);
				list3.Add(text ?? string.Empty);
				if (!deleteAll)
				{
					break;
				}
			}
		}
		if (list2.Count > 0)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				Guid guid = list2[i];
				alertsForCurrentUser.Delete(guid);
				string text2 = ((i < list3.Count) ? list3[i] : string.Empty);
				ULS.SendTraceTag(4478675u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Removed Wns alert for [Id = {2}][ListId = {0}][NotificationId = {1}][deleteAll = {3}]", list.ID, text2, guid, deleteAll);
			}
			return true;
		}
		return deleteAll;
	}

	internal static bool IsValidWnsChannel(ISPWnsConfigurationSettings wnsSettings, Uri channel)
	{
		if (channel == null)
		{
			throw new ArgumentNullException("channel");
		}
		if (wnsSettings == null)
		{
			throw new ArgumentNullException("wnsSettings");
		}
		if (string.Equals(channel.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
		{
			return wnsSettings.IsNotificationUrlAllowed(channel);
		}
		return false;
	}

	internal static SPWnsNotifcationMgr GetInstance(Guid webappId)
	{
		return s_wnsMgrDict.GetOrAdd(webappId, delegate
		{
			SPWnsNotifcationMgr sPWnsNotifcationMgr = new SPWnsNotifcationMgr();
			sPWnsNotifcationMgr.Init(webappId);
			return sPWnsNotifcationMgr;
		});
	}

	internal SPWnsNotifcationMgr()
	{
	}

	internal void Init(Guid webAppId)
	{
		ULS.SendTraceTag(16819742u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Initializing WnsNotificationMgr for webAppId {0}. ", webAppId);
		SPWebApplication sPWebApplication = SPFarm.LocalOrThrow.GetObject(webAppId) as SPWebApplication;
		if (sPWebApplication == null)
		{
			ULS.SendTraceTag(16819743u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "WebApplication is null.");
			throw new ArgumentException("web application does not exist", "webAppId");
		}
		SPWnsConfigurationSettingsProvider settingsProvider = new SPWnsConfigurationSettingsProvider(sPWebApplication.WnsConfigurationSettings.Id);
		Init(new SPWnsAuthorizationTokenProvider(settingsProvider), settingsProvider, new SPWnsSubscriptionManager());
	}

	internal static void NotifyWebPushChannelWithAppServerKey(SPWebApplication webapp, string webpushChannel, string webPushAppServerKey)
	{
		SPWnsConfigurationSettings wnsConfigurationSettings = webapp.WnsConfigurationSettings;
		wnsConfigurationSettings.SetWebPushAppServerKey(webPushAppServerKey);
		wnsConfigurationSettings.WebPushEnabled = true;
		NotifyWebPushChannelWithPublicKey(webapp, webpushChannel, wnsConfigurationSettings.WebPushAppServerPublicKey);
	}

	internal static void NotifyWebPushChannelWithPublicKey(SPWebApplication webapp, string channel, string webPushAppServerPublicKey)
	{
		ULS.SendTraceTag(24932693u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Begin notification test.");
		try
		{
			SPWebRequestSendResult taskResult = null;
			if (!s_WebPushNotificationValidator(webapp, channel, webPushAppServerPublicKey, out taskResult))
			{
				Exception innerEx = null;
				if (taskResult != null)
				{
					innerEx = ((taskResult.WebException != null) ? taskResult.WebException : taskResult.GenericException);
				}
				SPException ex = new SPException("Failed to send a notification", innerEx);
				ex.ErrorCode = -2130575127;
				throw ex;
			}
		}
		catch (Exception innerEx2)
		{
			SPException ex2 = new SPException("Failed to send a notification", innerEx2);
			ex2.ErrorCode = -2130575127;
			throw ex2;
		}
		ULS.SendTraceTag(24932694u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "End notification test.");
	}

	internal static bool NotifyWebPushChannelWithPublicKeyInternal(SPWebApplication webapp, string webpushChannel, string webPushAppServerPublicKey, out SPWebRequestSendResult notificationResult)
	{
		notificationResult = null;
		SPWnsNotifcationMgr sPWnsNotifcationMgr = new SPWnsNotifcationMgr();
		sPWnsNotifcationMgr.Init(webapp.Id);
		ULS.SendTraceTag(24932695u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Add notification to queue");
		WnsWebRequestTaskContext wnsWebRequestTaskContext = new WnsWebRequestTaskContext();
		wnsWebRequestTaskContext.WnsChannel = webpushChannel;
		wnsWebRequestTaskContext.WebPushAppServerPublicKey = webPushAppServerPublicKey;
		wnsWebRequestTaskContext.TransientError = sPWnsNotifcationMgr.HandleTransientWebPushError;
		new Uri(webpushChannel);
		HttpWebRequest httpWebRequest = sPWnsNotifcationMgr.m_webPushRequestFactory.CreateWebRequest(wnsWebRequestTaskContext);
		sPWnsNotifcationMgr.m_webClient.AddToQueue(sPWnsNotifcationMgr.m_wnsResponseHandler, 0, wnsWebRequestTaskContext, httpWebRequest, null);
		sPWnsNotifcationMgr.m_webClient.FlushQueue();
		if (!wnsWebRequestTaskContext.Succeeded)
		{
			sPWnsNotifcationMgr.m_webPushRequestFactory.LogRequestHeaders(httpWebRequest);
			notificationResult = wnsWebRequestTaskContext.FailedResult;
		}
		return wnsWebRequestTaskContext.Succeeded;
	}

	internal static bool SendWnsNotificationWithCert(SPWebApplication webApp, string certificateThumbprint, string wnsChannel)
	{
		if (string.IsNullOrEmpty(certificateThumbprint))
		{
			throw new ArgumentNullException("certificateThumbprint");
		}
		if (string.IsNullOrEmpty(wnsChannel))
		{
			throw new ArgumentNullException("wnsChannel");
		}
		SPWnsNotifcationMgr sPWnsNotifcationMgr = new SPWnsNotifcationMgr();
		sPWnsNotifcationMgr.Init(webApp.Id);
		SPWnsConfigurationSettings sPWnsConfigurationSettings = sPWnsNotifcationMgr.m_settingsProvider.Settings as SPWnsConfigurationSettings;
		sPWnsConfigurationSettings.CertificateThumbprint = certificateThumbprint;
		ULS.SendTraceTag(23728518u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Add notification to queue");
		sPWnsNotifcationMgr.AddToQueue(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, string.Empty, -1, wnsChannel, null, 0, autoFlush: false, default(Guid), (WnsReasonCode)0);
		sPWnsNotifcationMgr.m_rgwnr.TryPeek(out var result);
		if (result == null)
		{
			throw new InvalidOperationException("Failed to queue Wns Notification Request");
		}
		sPWnsNotifcationMgr.FlushQueue();
		ULS.SendTraceTag(23728519u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Send Result: [Error:{0}][StatusCode:{1}][WebExceptionStatus:{2}]", result.Error, result.Status, result.WebExceptionStatus);
		if (!result.Error)
		{
			return result.Status == HttpStatusCode.OK;
		}
		return false;
	}

	internal void Init(ISPWnsAuthTokenProvider authTokenProvider, ISPWnsConfigurationSettingsProvider settingsProvider, ISPWnsSubscriptionManager subscriptionMgr)
	{
		m_WnsAuthTokenProvider = authTokenProvider;
		m_WnsSubscriptionManager = subscriptionMgr;
		m_settingsProvider = settingsProvider;
		m_rgwnr = new ConcurrentQueue<WnsNotificationRequest>();
		m_rgwnrRetry = new ConcurrentQueue<WnsNotificationRequest>();
		m_webClient = new SPWebRequestSender(settingsProvider);
		m_webPushRequestFactory = new WebPushRequestFactory(settingsProvider);
		m_wnsResponseHandler = new WnsAsyncWebRequestTaskHandler(settingsProvider, subscriptionMgr);
		m_wnsRequestFactory = new WnsRequestFactory(authTokenProvider, settingsProvider);
	}

	internal void PostNotifications(Guid databaseId, Guid siteId, Guid webId, object objSubscriptions, int subscriptionCount, int columnCount, string strNotificationIdToIgnore, WnsReasonCode reasonCode)
	{
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		if (objSubscriptions == null)
		{
			throw new ArgumentNullException("objSubscriptions");
		}
		if (!objSubscriptions.GetType().IsArray || ((Array)objSubscriptions).Rank != 2)
		{
			throw new ArgumentException("objSubscriptions is not well-formed", "objSubscriptions");
		}
		object[,] array = (object[,])objSubscriptions;
		for (int i = 0; i < subscriptionCount; i++)
		{
			Guid alertId = new Guid((byte[])array[0, i]);
			Guid listId = new Guid((byte[])array[1, i]);
			int userId = (int)array[2, i];
			string strContent = (string)array[3, i];
			Guid guid = ((columnCount >= 5) ? new Guid((byte[])array[4, i]) : Guid.Empty);
			if (guid != Guid.Empty && webId != guid)
			{
				ULS.SendTraceTag(18474979u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Processing subscription for another Web. webId: {0} webIdSubscription: {1}", webId.ToString(), guid.ToString());
			}
			string text = null;
			string wnsThrottleExpireTime = null;
			string text2 = string.Empty;
			string webPushAppServerPublicKey = null;
			DateTime value = DateTime.UtcNow;
			try
			{
				StringDictionary stringDictionary = SPAlert.ParseMiscXml(strContent);
				if (stringDictionary != null)
				{
					text = stringDictionary["wnschannel"];
					wnsThrottleExpireTime = stringDictionary["wnsthrottleexpires"];
					text2 = stringDictionary["syncnotificationid"];
					webPushAppServerPublicKey = stringDictionary["wpspub"];
					value = DateTime.Parse(stringDictionary["expirationutc"]);
				}
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(16819745u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failed to parse alerts property xml - Exception: " + ex.ToString());
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(16819746u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Invalid/empty WnsChannel");
			}
			else if (!string.IsNullOrEmpty(strNotificationIdToIgnore) && text2 == strNotificationIdToIgnore)
			{
				ULS.SendTraceTag(18642390u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "PostNotifications: Notification ignored. syncNotificationId: {0} Reason: {1}", text2, ((object)reasonCode).ToString());
			}
			else
			{
				AddToQueue(databaseId, siteId, (guid != Guid.Empty) ? guid : webId, listId, alertId, text2, userId, text, wnsThrottleExpireTime, 2, autoFlush: false, ULS.CorrelationGetVisibleID(), reasonCode, webPushAppServerPublicKey, value);
			}
		}
		if (SPWnsConfigurationSettings.UseWebPushFramework)
		{
			m_webClient.FlushQueueAsync();
		}
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		if (m_currentFlushThreadsCount < settings.MaxConcurrentThreads)
		{
			SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState((WaitCallback callback, object state) => SPThreadPool.QueueUserWorkItemWithImpersonation(callback, state), HandleFlushEvent, this);
		}
	}

	internal void AddToQueue(Guid databaseId, Guid siteId, Guid webId, Guid listId, Guid alertId, string syncNotificationId, int userId, string WnsChannel, string wnsThrottleExpireTime, int delayToSendSeconds, bool autoFlush = true, Guid correlationId = default(Guid), WnsReasonCode reasonCode = (WnsReasonCode)0, string webPushAppServerPublicKey = null, DateTime? channelExpireUtc = null)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Invalid comparison between Unknown and I4
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Invalid comparison between Unknown and I4
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		if (m_rgwnr == null)
		{
			ULS.SendTraceTag(16819747u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Init() has not been called.");
			throw new NotSupportedException();
		}
		string text = string.Format(CultureInfo.InvariantCulture, "[S={0}][L={1}][A={2}][N={3}][R={4}]", siteId.ToString(), listId.ToString(), alertId.ToString(), syncNotificationId ?? string.Empty, ((object)reasonCode).ToString());
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		if (m_rgwnr.Count >= settings.MaxQueueLength)
		{
			ULS.SendTraceTag(16819777u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Reached max queue length. Dropping notifications. {0}", text);
			ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
			ULS.PerfmonIncrement(PCID.WnsNotificationFailures, 1L);
			LogCilQueueEvent((QosErrorType)2, "QueueOverflow", "Dropping notifications.");
			return;
		}
		if (!SPKillSwitch.IsActivated(KillClearListExpiredChannelsId, "1/17/2018", "SNAP_ClearListExpiredChannels") && channelExpireUtc.HasValue && channelExpireUtc < DateTime.UtcNow)
		{
			ULS.SendTraceTag(35984717u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Notification requested to be added after channel expiration time. Deleting.{0}", text);
			m_WnsSubscriptionManager.DeleteSubscription(databaseId, siteId, alertId, userId);
			LogCilQueueEvent((QosErrorType)1, "ExpiredChannel", "Drop notifications to expired channel.");
			return;
		}
		if (ParseChannelTimeoutString(wnsThrottleExpireTime) > DateTime.UtcNow)
		{
			ULS.SendTraceTag(16819778u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Notification requested to be added before channel expiration time. Ignoring.{0}", text);
			LogCilQueueEvent((QosErrorType)1, "ExpiredChannel", "Drop notifications to expired channel.");
			return;
		}
		Uri uri = new Uri(WnsChannel);
		if (SPFarm.CheckFlag((ServerDebugFlags)1086) && (int)reasonCode >= 14 && (int)reasonCode <= 27)
		{
			ULS.SendTraceTag(19711900u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding Perms Wns Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", text, uri.Query ?? string.Empty, uri.Host ?? string.Empty);
		}
		if (!string.IsNullOrEmpty(webPushAppServerPublicKey) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableWebRequestSenderForWns))
		{
			WnsWebRequestTaskContext wnsWebRequestTaskContext = new WnsWebRequestTaskContext();
			wnsWebRequestTaskContext.DatabaseId = databaseId;
			wnsWebRequestTaskContext.SiteId = siteId;
			wnsWebRequestTaskContext.WebId = webId;
			wnsWebRequestTaskContext.ListId = listId;
			wnsWebRequestTaskContext.AlertId = alertId;
			wnsWebRequestTaskContext.SyncNotificationId = syncNotificationId;
			wnsWebRequestTaskContext.UserId = userId;
			wnsWebRequestTaskContext.WnsChannel = WnsChannel;
			wnsWebRequestTaskContext.CorrelationId = correlationId;
			wnsWebRequestTaskContext.ReasonCode = reasonCode;
			wnsWebRequestTaskContext.WnsChannel = WnsChannel;
			wnsWebRequestTaskContext.WebPushAppServerPublicKey = webPushAppServerPublicKey;
			AddToQueueInternal(wnsWebRequestTaskContext, delayToSendSeconds, autoFlush);
			return;
		}
		WnsNotificationRequest wnsNotificationRequest = new WnsNotificationRequest();
		wnsNotificationRequest.DatabaseId = databaseId;
		wnsNotificationRequest.SiteId = siteId;
		wnsNotificationRequest.WebId = webId;
		wnsNotificationRequest.ListId = listId;
		wnsNotificationRequest.AlertId = alertId;
		wnsNotificationRequest.SyncNotificationId = syncNotificationId;
		wnsNotificationRequest.UserId = userId;
		wnsNotificationRequest.WnsChannel = WnsChannel;
		wnsNotificationRequest.EnqueueTime = DateTime.UtcNow;
		wnsNotificationRequest.DelayToSendSeconds = delayToSendSeconds;
		wnsNotificationRequest.CorrelationId = correlationId;
		wnsNotificationRequest.ReasonCode = reasonCode;
		ULS.SendTraceTag(16819779u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding Wns Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", wnsNotificationRequest.ToString(), uri.Query ?? string.Empty, uri.Host ?? string.Empty);
		ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
		m_rgwnr.Enqueue(wnsNotificationRequest);
		LogCilQueueEvent((QosErrorType)0, "Success", string.Empty);
		if (autoFlush && m_rgwnr.Count >= settings.NotificationBatchSize)
		{
			FlushQueueInternal();
		}
	}

	private void AddToQueueInternal(WnsWebRequestTaskContext wnr, int delayToSendSeconds, bool autoFlush)
	{
		Uri uri = new Uri(wnr.WnsChannel);
		try
		{
			if (!string.IsNullOrEmpty(wnr.WebPushAppServerPublicKey))
			{
				wnr.TransientError = HandleTransientWebPushError;
				HttpWebRequest webRequest = m_webPushRequestFactory.CreateWebRequest(wnr);
				byte[] requestPayload = WnsRequestFactory.GetRequestPayload(wnr);
				ULS.SendTraceTag(24932696u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding WebPush Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", wnr.ToString(), uri.Query ?? string.Empty, uri.Host ?? string.Empty);
				m_webClient.AddToQueue(m_wnsResponseHandler, delayToSendSeconds, wnr, webRequest, requestPayload, autoFlush);
			}
			else
			{
				wnr.TransientError = HandleTransientWnsError;
				HttpWebRequest webRequest2 = m_wnsRequestFactory.CreateWebRequest(wnr);
				byte[] requestPayload2 = WnsRequestFactory.GetRequestPayload(wnr);
				ULS.SendTraceTag(24932697u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding Wns Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", wnr.ToString(), uri.Query ?? string.Empty, uri.Host ?? string.Empty);
				m_webClient.AddToQueue(m_wnsResponseHandler, delayToSendSeconds, wnr, webRequest2, requestPayload2, autoFlush);
			}
			ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
			LogCilQueueEvent((QosErrorType)0, "Success", string.Empty);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24932698u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Failed to add notification to queue: {0} [WebPushAppServerPublicKey={1}][ChannelQuery={2}][ChannelHost={3}][Exception={4}]", wnr.ToString(), wnr.WebPushAppServerPublicKey ?? string.Empty, uri.Query ?? string.Empty, uri.Host ?? string.Empty, ex.ToString());
			ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
			ULS.PerfmonIncrement(PCID.WnsNotificationFailures, 1L);
			LogCilQueueEvent((QosErrorType)2, "AddToQueueFailure", ex.Message);
		}
	}

	private void HandleTransientWebPushError(WnsWebRequestTaskContext wnr, bool isAuthError)
	{
		AddToQueueInternal(wnr, 0, autoFlush: false);
	}

	private void HandleTransientWnsError(WnsWebRequestTaskContext wnr, bool isAuthError)
	{
		if (isAuthError)
		{
			m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
			wnr.AccessToken = null;
		}
		AddToQueueInternal(wnr, 0, autoFlush: false);
	}

	internal void FlushQueue()
	{
		FlushQueueInternal();
		if (SPWnsConfigurationSettings.UseWebPushFramework)
		{
			m_webClient.FlushQueue();
		}
	}

	private void PostProcessWnsResponses(List<WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		if (rgwnrProcessed == null || rgwnrProcessed.Count == 0)
		{
			return;
		}
		bool flag = !SPKillSwitch.IsActivated(WnsCilLoggingKillSwitchId, "8/7/2017", "SNAP_WnsCilLogging");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (WnsNotificationRequest item in rgwnrProcessed)
		{
			stringBuilder.AppendFormat("{0};", item.Latency.TotalMilliseconds);
			if (item.AuthFailureRetryCount != 0 || item.ConnectionFailureRetryCount != 0)
			{
				num5++;
			}
			if (item.Error)
			{
				if (item.Status == HttpStatusCode.Gone)
				{
					num4++;
					try
					{
						ULS.SendTraceTag(16819780u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel is gone. Deleting alert. {0}", item.ToString());
						m_WnsSubscriptionManager.DeleteSubscription(item.DatabaseId, item.SiteId, item.AlertId, item.UserId);
						if (flag)
						{
							LogCilSendEvent((QosErrorType)1, "ExpiredChannel", item.WnsChannel, item.ToString());
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(16819781u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to delete Wns Notification channel. {0} Exception {1}", item.ToString(), ex);
					}
					continue;
				}
				if (item.Status == HttpStatusCode.NotAcceptable && item.ChannelThrottleTimeout != 0)
				{
					try
					{
						ULS.SendTraceTag(16819782u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel has been throttled. Updating channel throttle timeout. {0} Timeout: {1}", item.ToString(), item.ChannelThrottleTimeout);
						num++;
						string channelTimeout = ConvertChannelTimeoutToString(item.ChannelThrottleTimeout);
						m_WnsSubscriptionManager.SetChannelTimeout(item.SiteId, item.WebId, item.AlertId, channelTimeout);
						if (flag)
						{
							LogCilSendEvent((QosErrorType)1, "Throttle", item.WnsChannel, item.ToString());
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(16819783u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to update Wns Notification channel with channel timeout. {0} Exception {1}", item.ToString(), ex2);
					}
					continue;
				}
				if (item.WnsReponseTime > TimeSpan.FromMilliseconds(settings.NotificationBatchTimeout))
				{
					num6++;
					ULS.SendTraceTag(17044195u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel timed out. {0}", item.ToString());
					if (flag)
					{
						LogCilSendEvent((QosErrorType)2, "Timeout", item.WnsChannel, string.Empty);
					}
					continue;
				}
				ULS.SendTraceTag(17044224u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Error send wns notification. {0}", item.ToString());
				if (flag)
				{
					string errorCode = HttpStatusCode.InternalServerError.ToString();
					if (item.AuthFailureRetryCount >= settings.MaxAuthFailureRetries || item.Status == HttpStatusCode.Unauthorized)
					{
						errorCode = HttpStatusCode.Unauthorized.ToString();
					}
					else if (item.ConnectionFailureRetryCount >= settings.MaxConnectionFailureRetries)
					{
						errorCode = "ConnectionFailureRetry";
					}
					LogCilSendEvent((QosErrorType)2, errorCode, item.WnsChannel, item.ToString());
				}
				num3++;
			}
			else
			{
				ULS.SendTraceTag(17044225u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Successfully sent wns notification. {0}", item.ToString());
				num2++;
				if (flag)
				{
					LogCilSendEvent((QosErrorType)0, "Success", item.WnsChannel, string.Empty);
				}
			}
		}
		ULS.PerfmonIncrement(PCID.WnsNotificationSuccess, num2 + num4 + num);
		ULS.PerfmonIncrement(PCID.WnsNotificationFailures, num3 + num6);
		ULS.SendTraceTag(16819784u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns FlushQueue() completed. Sent: {0} Retried: {1} Expired: {2} TimedOut: {3} Error: {4} [Throttled:{5}][ResponseTimes - {6}]", num2, num5, num4, num6, num3, num, (stringBuilder.Length > 0) ? stringBuilder.ToString(0, stringBuilder.Length - 1) : string.Empty);
		rgwnrProcessed.Clear();
	}

	internal static void LogCilSendEvent(QosErrorType errorType, string errorCode, string wnsChannel, string errorInfo)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		if (!string.IsNullOrEmpty(wnsChannel) && !SPKillSwitch.IsActivated(KillHostNameInCilEventId, "1/18/2018", "SNAP_HostNameInWnsCilSendEvent"))
		{
			Uri uri = new Uri(wnsChannel);
			empty = uri.Host;
			errorInfo = $"[Host={empty}]{errorInfo ?? string.Empty}";
		}
		OutgoingRequestQosEvent val = new OutgoingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SharePoint_FileSync_WnsSend), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.SharePoint), NullableEnum.op_Implicit((Enum)SPFeatureId.SharePoint_FileSync), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult(errorType, errorCode, 0, errorInfo);
		SPLogger.LogEvent(val, SPLogLevel.Information, "LogCilSendEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spwns.cs", 1396);
	}

	private void LogCilQueueEvent(QosErrorType errorType, string errorCode, string errorInfo)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!SPKillSwitch.IsActivated(WnsCilLoggingKillSwitchId, "8/7/2017", "SNAP_WnsCilLogging"))
		{
			IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SharePoint_FileSync_WnsQueue), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.SharePoint), NullableEnum.op_Implicit((Enum)SPFeatureId.SharePoint_FileSync), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), false, (string)null, default(Guid));
			((QosEventBase)val).SetResult(errorType, errorCode, 0, errorInfo);
			SPLogger.LogEvent(val, SPLogLevel.Information, "LogCilQueueEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spwns.cs", 1414);
		}
	}

	private static void HandleFlushEvent(object state)
	{
		SPWnsNotifcationMgr wnsMgr = (SPWnsNotifcationMgr)state;
		try
		{
			Interlocked.Increment(ref wnsMgr.m_currentFlushThreadsCount);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				wnsMgr.DoNotifications();
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16819785u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Failed to send notifications. Uncaught exception - " + ex.ToString());
		}
		finally
		{
			Interlocked.Decrement(ref wnsMgr.m_currentFlushThreadsCount);
		}
	}

	private void FlushQueueInternal()
	{
		ULS.SendTraceTag(16819786u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Flushing Wns Notification Queue");
		DoNotifications();
		if (m_rgwnr.Count != 0)
		{
			ULS.SendTraceTag(16819787u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Request queue not empty at end of FlushQueueInternal.");
		}
	}

	private void DoNotifications()
	{
		ULS.SendTraceTag(16819788u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Starting to process Wns notifications.");
		if (m_rgwnr.Count == 0)
		{
			return;
		}
		List<WnsNotificationRequest> rgwnrProcessed = new List<WnsNotificationRequest>();
		string authorizationToken = m_WnsAuthTokenProvider.GetAuthorizationToken();
		if (authorizationToken == null)
		{
			ULS.SendTraceTag(16819789u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Could not get an authorization token for Wns to send current queue of {0} notifications. Ensure current Wns settings are correct.", m_rgwnr.Count);
			if (!SPKillSwitch.IsActivated(WnsCilLoggingKillSwitchId, "8/7/2017", "SNAP_WnsCilLogging"))
			{
				LogCilSendEvent((QosErrorType)2, HttpStatusCode.Unauthorized.ToString(), string.Empty, "Failed to get AccessToken.");
			}
			return;
		}
		ISPWnsConfigurationSettings settings = m_settingsProvider.Settings;
		List<WnsNotificationRequest> list = new List<WnsNotificationRequest>();
		while (!m_rgwnr.IsEmpty || !m_rgwnrRetry.IsEmpty || list.Count > 0)
		{
			while (list.Count < settings.NotificationBatchSize)
			{
				WnsNotificationRequest wnsNotificationRequest = DequeueNextWnsRequest();
				if (wnsNotificationRequest == null)
				{
					break;
				}
				if (SendRequestAsync(wnsNotificationRequest, rgwnrProcessed, settings) && !wnsNotificationRequest.Error)
				{
					list.Add(wnsNotificationRequest);
				}
			}
			int count = list.Count;
			if (count == 0)
			{
				SleepTillNextWnrReady();
				continue;
			}
			ProcessSignaledRequests(list, rgwnrProcessed, settings);
			if (count <= list.Count && list.Count != 0)
			{
				WnsNotificationRequest maxWaitedRequest = null;
				WaitHandle[] unsignaledRequests = GetUnsignaledRequests(list, out maxWaitedRequest);
				if (unsignaledRequests.Length != 0)
				{
					int millisecondsTimeout = Math.Max((int)settings.NotificationBatchTimeout - (int)maxWaitedRequest.WnsReponseTime.TotalMilliseconds, 0);
					ULS.SendTraceTag(16819790u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - begin wait with wait handles count = " + unsignaledRequests.Length);
					int num = WaitHandle.WaitAny(unsignaledRequests, millisecondsTimeout);
					ULS.SendTraceTag(16819791u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - end wait with wait handles result = " + num);
					ProcessSignaledRequests(list, rgwnrProcessed, settings);
				}
			}
		}
	}

	private bool SendRequestAsync(WnsNotificationRequest wnr, List<WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		ULS.SendTraceTag(16819793u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Creating WnsNotification to channel: {0}.  Site: {1} List: {2} Alert: {3} UserId: {4}", wnr.WnsChannel, wnr.SiteId, wnr.ListId, wnr.AlertId, wnr.UserId);
		Uri uri = new Uri(wnr.WnsChannel);
		if (!IsValidWnsChannel(settings, uri))
		{
			wnr.Error = true;
			ULS.SendTraceTag(16819794u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Channel URI is not valid: {0}", wnr.ToString());
			return false;
		}
		long num = Convert.ToInt64((DateTime.UtcNow - wnr.EnqueueTime).TotalSeconds);
		if (num > 60)
		{
			ULS.SendTraceTag(16819795u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns notification queue wait time - {0} seconds", num);
		}
		try
		{
			wnr.WebRequest = (HttpWebRequest)WebRequest.Create(WnsRequestFactory.GetPvtNotificationUri(uri, settings));
			wnr.WebRequest.Method = "POST";
			X509Certificate2 certificate = settings.Certificate;
			if (certificate == null)
			{
				wnr.Error = true;
				ULS.SendTraceTag(16819796u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to load WNS client certificate");
				return false;
			}
			wnr.AccessToken = m_WnsAuthTokenProvider.GetAuthorizationToken();
			wnr.WebRequest.ClientCertificates.Add(certificate);
			wnr.WebRequest.Headers.Add("X-Wns-Type", "wns/raw");
			wnr.WebRequest.Headers.Add("X-Wns-RequestForStatus", "false");
			WnsRequestFactory.AddAuthHeaders(wnr.WebRequest, wnr.AccessToken, settings);
			wnr.WebRequest.ContentType = "application/octet-stream";
			if (WnsRequestFactory.KillNewConnectionsForRetry)
			{
				wnr.WebRequest.KeepAlive = true;
			}
			else
			{
				wnr.WebRequest.KeepAlive = wnr.ConnectionFailureRetryCount == 0;
			}
			WnsRequestFactory.ConfigureServicePointSettings(wnr.WebRequest);
			ULS.SendTraceTag(16819797u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling BeginGetRequestStream - Channel={1}", wnr.AlertId.ToString(), wnr.WebRequest.RequestUri.ToString());
			using (new SPMonitoredScope(0u, ULSCat.msoulscat_WSS_Alerts, TraceSeverity.Verbose, "SPWnsNotificationMgr.BeginGetRequestStream"))
			{
				wnr.Result = wnr.WebRequest.BeginGetRequestStream(null, null);
				wnr.RequestSendReceiveStatus = WnsRequestSendReceiveStatus.GetRequestStream;
				wnr.MarkRequestSent();
			}
		}
		catch (WebException e)
		{
			HandleWebException(e, wnr, settings);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16819798u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. {0} Exception: {1}", wnr.ToString(), ex.ToString());
			wnr.MarkResponseReceived();
			wnr.Error = true;
		}
		if (wnr.Error)
		{
			if (ShouldRetry(wnr, settings))
			{
				if (IsAuthRetryError(wnr.Status))
				{
					m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
				}
				AddRequestToRetry(wnr, settings);
			}
			else
			{
				rgwnrProcessed.Add(wnr);
			}
			return false;
		}
		return true;
	}

	private void ProcessSignaledRequests(List<WnsNotificationRequest> workingSet, List<WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		int num = 0;
		while (num < workingSet.Count)
		{
			WnsNotificationRequest wnsNotificationRequest = workingSet[num];
			if (wnsNotificationRequest.RequestSendReceiveStatus == WnsRequestSendReceiveStatus.GetRequestStream)
			{
				if (wnsNotificationRequest.Result == null)
				{
					ULS.SendTraceTag(16819799u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.RequestStreamResult=null.", wnsNotificationRequest.ToString());
					workingSet.RemoveAt(num);
					continue;
				}
				if (wnsNotificationRequest.Result.IsCompleted)
				{
					if (!EndSendRequestAsync(wnsNotificationRequest, rgwnrProcessed, settings) || wnsNotificationRequest.Error)
					{
						workingSet.RemoveAt(num);
					}
					continue;
				}
			}
			else if (wnsNotificationRequest.RequestSendReceiveStatus == WnsRequestSendReceiveStatus.GetResponse)
			{
				if (wnsNotificationRequest.Result == null)
				{
					ULS.SendTraceTag(16819800u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.Result=null.", wnsNotificationRequest.ToString());
					workingSet.RemoveAt(num);
					continue;
				}
				if (wnsNotificationRequest.Result.IsCompleted)
				{
					ProcessResponse(wnsNotificationRequest, rgwnrProcessed, settings);
					workingSet.RemoveAt(num);
					continue;
				}
			}
			if (wnsNotificationRequest.WnsReponseTime.TotalMilliseconds > (double)settings.NotificationBatchTimeout)
			{
				wnsNotificationRequest.MarkResponseReceived();
				wnsNotificationRequest.WebRequest.Abort();
				wnsNotificationRequest.Error = true;
				wnsNotificationRequest.WebExceptionStatus = WebExceptionStatus.Timeout;
				if (ShouldRetry(wnsNotificationRequest, settings))
				{
					AddRequestToRetry(wnsNotificationRequest, settings);
				}
				else
				{
					rgwnrProcessed.Add(wnsNotificationRequest);
				}
				workingSet.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		PostProcessWnsResponses(rgwnrProcessed, settings);
	}

	private bool EndSendRequestAsync(WnsNotificationRequest wnr, List<WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ULS.SendTraceTag(16819801u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling EndGetRequestStream", wnr.AlertId.ToString());
			using (Stream stream = wnr.WebRequest.EndGetRequestStream(wnr.Result))
			{
				string notificationPayload = GetNotificationPayload(wnr);
				byte[] bytes = Encoding.UTF8.GetBytes(notificationPayload);
				stream.Write(bytes, 0, bytes.Length);
				ULS.SendTraceTag(18974744u, ULSCat.msoulscat_WSS_Alerts, SPFarm.CheckFlag((ServerDebugFlags)1078) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "EndSendRequestAsync: payload={0}, Reason={1}", notificationPayload, ((object)wnr.ReasonCode).ToString());
			}
			ULS.SendTraceTag(16819802u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling BeginGetResponse", wnr.AlertId.ToString());
			wnr.Result = wnr.WebRequest.BeginGetResponse(null, null);
			wnr.RequestSendReceiveStatus = WnsRequestSendReceiveStatus.GetResponse;
			wnr.RestartWaitTimer();
		}
		catch (WebException e)
		{
			HandleWebException(e, wnr, settings);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16819803u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}]Failure sending Wns notification. Exception: {1}", wnr.ToString(), ex.ToString());
			wnr.MarkResponseReceived();
			wnr.Error = true;
		}
		if (wnr.Error)
		{
			if (ShouldRetry(wnr, settings))
			{
				if (IsAuthRetryError(wnr.Status))
				{
					m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
				}
				AddRequestToRetry(wnr, settings);
			}
			else
			{
				rgwnrProcessed.Add(wnr);
			}
			return false;
		}
		return true;
	}

	private string GetNotificationPayload(WnsNotificationRequest wnr)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected I4, but got Unknown
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", 1, wnr.SyncNotificationId ?? string.Empty, wnr.CorrelationId.ToString("D"), (int)wnr.ReasonCode);
	}

	private void ProcessResponse(WnsNotificationRequest wnr, List<WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
	{
		try
		{
			ULS.SendTraceTag(16819804u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling EndGetResponse", wnr.AlertId.ToString());
			HttpWebResponse httpWebResponse = wnr.WebRequest.EndGetResponse(wnr.Result) as HttpWebResponse;
			wnr.Status = httpWebResponse.StatusCode;
			httpWebResponse.Close();
			wnr.MarkResponseReceived();
		}
		catch (WebException e)
		{
			HandleWebException(e, wnr, settings);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(16819805u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] Failure getting Wns notification response. Exception: {1}", wnr.ToString(), ex.ToString());
			wnr.MarkResponseReceived();
			wnr.Error = true;
		}
		if (wnr.Error && ShouldRetry(wnr, settings))
		{
			if (IsAuthRetryError(wnr.Status))
			{
				m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
			}
			AddRequestToRetry(wnr, settings);
		}
		else
		{
			rgwnrProcessed.Add(wnr);
		}
	}

	private WaitHandle[] GetUnsignaledRequests(List<WnsNotificationRequest> workingSet, out WnsNotificationRequest maxWaitedRequest)
	{
		List<WaitHandle> list = new List<WaitHandle>();
		TimeSpan timeSpan = TimeSpan.MinValue;
		maxWaitedRequest = null;
		for (int i = 0; i < workingSet.Count; i++)
		{
			WnsNotificationRequest wnsNotificationRequest = workingSet[i];
			IAsyncResult result = wnsNotificationRequest.Result;
			if (result != null)
			{
				TimeSpan wnsReponseTime = wnsNotificationRequest.WnsReponseTime;
				list.Add(result.AsyncWaitHandle);
				if (maxWaitedRequest == null || wnsReponseTime > timeSpan)
				{
					timeSpan = wnsReponseTime;
					maxWaitedRequest = wnsNotificationRequest;
				}
			}
			else
			{
				ULS.SendTraceTag(16819806u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "[WnsNotificationId={0}] - WaitHandle not found. State={1}", wnsNotificationRequest.ToString(), wnsNotificationRequest.RequestSendReceiveStatus.ToString());
			}
		}
		return list.ToArray();
	}

	private WnsNotificationRequest DequeueNextWnsRequest()
	{
		ConcurrentQueue<WnsNotificationRequest> concurrentQueue = null;
		if (!m_rgwnrRetry.IsEmpty)
		{
			concurrentQueue = m_rgwnrRetry;
		}
		else if (!m_rgwnr.IsEmpty)
		{
			concurrentQueue = m_rgwnr;
		}
		WnsNotificationRequest result = null;
		if (concurrentQueue != null)
		{
			lock (this)
			{
				if (concurrentQueue.TryPeek(out result) && result.CanSendToWnsNow && concurrentQueue.TryDequeue(out result))
				{
					return result;
				}
			}
		}
		return null;
	}

	private void SleepTillNextWnrReady()
	{
		WnsNotificationRequest result = null;
		TimeSpan zero = TimeSpan.Zero;
		if (!m_rgwnr.IsEmpty && m_rgwnr.TryPeek(out result) && (zero = result.DurationToSendToWns) > TimeSpan.Zero)
		{
			Thread.Sleep(zero.Add(TicksToMillisecondsRounddownCorrection));
		}
	}

	internal static bool ShouldRetry(WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
	{
		if (!IsAuthRetryError(wnr.Status) || wnr.AuthFailureRetryCount >= settings.MaxAuthFailureRetries)
		{
			if (IsConnectionRetryError(wnr))
			{
				return wnr.ConnectionFailureRetryCount < settings.MaxConnectionFailureRetries;
			}
			return false;
		}
		return true;
	}

	internal static bool IsAuthRetryError(HttpStatusCode status)
	{
		return status == HttpStatusCode.Unauthorized;
	}

	internal static bool IsConnectionRetryError(WnsNotificationRequest wnr)
	{
		bool flag = false;
		if (wnr.WnsResponseHeaders != null)
		{
			string a = wnr.WnsResponseHeaders["X-Wns-NotificationStatus"];
			flag = wnr.Status == HttpStatusCode.BadRequest && string.Equals(a, "dropped", StringComparison.OrdinalIgnoreCase);
		}
		WebExceptionStatus webExceptionStatus = wnr.WebExceptionStatus;
		if (!flag && webExceptionStatus != WebExceptionStatus.SendFailure && webExceptionStatus != WebExceptionStatus.ReceiveFailure && webExceptionStatus != WebExceptionStatus.ConnectionClosed && webExceptionStatus != WebExceptionStatus.KeepAliveFailure && webExceptionStatus != WebExceptionStatus.Timeout && webExceptionStatus != WebExceptionStatus.RequestCanceled)
		{
			return webExceptionStatus == WebExceptionStatus.NameResolutionFailure;
		}
		return true;
	}

	internal static void HandleWebException(WebException e, WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
	{
		wnr.Error = true;
		wnr.WebExceptionStatus = e.Status;
		if (e.Status == WebExceptionStatus.NameResolutionFailure)
		{
			ULS.SendTraceTag(17334883u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Could not resolve address - {0}", e.ToString());
		}
		if (e.InnerException != null && e.InnerException is SocketException { SocketErrorCode: SocketError.TimedOut })
		{
			string text = ((wnr.WebRequest != null) ? wnr.WebRequest.Address.ToString() : wnr.WnsChannel);
			ULS.SendTraceTag(17334912u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to connect to specified socket - {0}", text);
		}
		wnr.MarkResponseReceived();
		HttpWebResponse httpWebResponse = (HttpWebResponse)e.Response;
		if (httpWebResponse != null)
		{
			WnsAsyncWebRequestTaskHandler.LogResponseHeaders(httpWebResponse);
			wnr.WnsResponseHeaders = new NameValueCollection(httpWebResponse.Headers);
			wnr.Status = httpWebResponse.StatusCode;
			if (httpWebResponse.StatusCode == HttpStatusCode.NotAcceptable)
			{
				HandleChannelThrottledError(httpWebResponse, wnr, settings);
			}
			return;
		}
		wnr.Status = HttpStatusCode.InternalServerError;
		if (ShouldRetry(wnr, settings))
		{
			ULS.SendTraceTag(5007110u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Expected error getting Wns notification response. Status: {0} Wnr: {1}", wnr.Status, wnr.ToString());
		}
		else
		{
			ULS.SendTraceTag(4478720u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. [Status: {1}] [Wnr: {2}] [WebException: {0}]", e.ToString(), wnr.Status, wnr.ToString());
		}
	}

	private static void HandleChannelThrottledError(HttpWebResponse resp, WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
	{
		string a = resp.Headers["X-WNS-Status"];
		if (!string.Equals(a, "channelthrottled", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string text = resp.Headers["X-WNS-CONTINUE-AFTER"];
		ULS.SendTraceTag(7968390u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "ContinueAfterValue Header from Wns. {0}", text ?? "-1");
		uint result = settings.DefaultContinueAfterSeconds;
		if (text != null && uint.TryParse(text, out result))
		{
			if (result < settings.MinContinueAfterSeconds || result > settings.MaxContinueAfterSeconds)
			{
				ULS.SendTraceTag(7968391u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "ContinueAfterValue Header from Wns is out of supported range. Resorting to default [Original:{0}][Fallback:{1}]", result, settings.DefaultContinueAfterSeconds);
				result = settings.DefaultContinueAfterSeconds;
			}
			wnr.ChannelThrottleTimeout = result;
		}
	}

	private void AddRequestToRetry(WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
	{
		if (ShouldRetry(wnr, settings))
		{
			if (IsAuthRetryError(wnr.Status))
			{
				wnr.AuthFailureRetryCount++;
			}
			if (IsConnectionRetryError(wnr))
			{
				wnr.ConnectionFailureRetryCount++;
			}
			wnr.Reset();
			m_rgwnrRetry.Enqueue(wnr);
			ULS.SendTraceTag(16819807u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Retrying notification request - {0} [RetryCount={1}]", wnr.ToString(), wnr.AuthFailureRetryCount + wnr.ConnectionFailureRetryCount);
		}
	}

	internal static string ConvertChannelTimeoutToString(uint channelTimeout)
	{
		return DateTime.UtcNow.AddSeconds(channelTimeout).ToString("u", CultureInfo.InvariantCulture);
	}

	internal static DateTime ParseChannelTimeoutString(string channelTimeoutStr)
	{
		DateTime result = DateTime.MinValue;
		if (!DateTime.TryParseExact(channelTimeoutStr, "u", CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
		{
			result = DateTime.MinValue;
		}
		return result;
	}
}
