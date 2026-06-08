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
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001737 RID: 5943
	internal class SPWnsNotifcationMgr
	{
		// Token: 0x0600F5D4 RID: 62932 RVA: 0x00600BB0 File Offset: 0x005FEDB0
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
			if (expirationHours == 0U)
			{
				throw new ArgumentOutOfRangeException("expirationHours");
			}
			if (list.ParentWeb.CurrentUser == null)
			{
				throw new InvalidOperationException("Cannot get current user");
			}
			if (SPWnsConfigurationSettings.UseWebPushFramework && expirationHours > 24U)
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
				SPWnsNotifcationMgr.NotifyWebPushChannelWithPublicKey(webApplication, channel.AbsoluteUri, webPushAppServerPublicKey);
			}
			else
			{
				if (wnsConfigurationSettings.ClientId == null)
				{
					throw new InvalidOperationException("Wns notifications are not configured");
				}
				if (!SPWnsNotifcationMgr.IsValidWnsChannel(wnsConfigurationSettings, channel))
				{
					throw new ArgumentException("channel");
				}
			}
			int num = 0;
			StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
			Guid guid = Guid.Empty;
			SPAlertCollection alertsForCurrentUser = list.ParentWeb.AlertsForCurrentUser;
			List<Guid> list2 = new List<Guid>();
			foreach (object obj in alertsForCurrentUser)
			{
				SPAlert spalert = (SPAlert)obj;
				if (spalert.DeliveryChannels == (SPAlertDeliveryChannels)3 && !(spalert.ListID != list.ID))
				{
					bool flag2 = false;
					if (ordinalIgnoreCase.Equals(spalert.Properties["syncnotificationid"], notificationId))
					{
						guid = spalert.ID;
					}
					if (spalert.Properties.ContainsKey("expirationutc") && DateTime.Parse(spalert.Properties["expirationutc"]) < DateTime.UtcNow)
					{
						flag2 = true;
					}
					if (flag2)
					{
						list2.Add(spalert.ID);
					}
					else
					{
						num++;
					}
				}
			}
			foreach (Guid guid2 in list2)
			{
				ULS.SendTraceTag(5007107U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Deleting expired alert [Id={0}]", new object[] { guid2 });
				try
				{
					alertsForCurrentUser.Delete(guid2);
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
				SPAlert spalert2 = alertsForCurrentUser[guid];
				creationTime = DateTime.MinValue;
				if (spalert2.Properties.ContainsKey("createdutc"))
				{
					creationTime = DateTime.Parse(spalert2.Properties["createdutc"]);
				}
				expirationTime = DateTime.UtcNow.AddHours(expirationHours);
				spalert2.Properties["expirationutc"] = expirationTime.ToString();
				spalert2.Properties["wnschannel"] = channel.AbsoluteUri;
				if (flag)
				{
					spalert2.Properties["wpspub"] = webPushAppServerPublicKey;
				}
				else
				{
					spalert2.Properties.Remove("wpspub");
				}
				spalert2.Update(false);
				ULS.SendTraceTag(4478673U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Updated existing Wns alert for [Id = {2}][ListId = {0}][NotificationId = {1}]", new object[] { list.ID, notificationId, guid });
				return;
			}
			if ((long)num > wnsConfigurationSettings.MaxAlertsPerListForUser)
			{
				ULS.SendTraceTag(18998811U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failed to add Wns alert because MaxAlertsPerListForUser exceeded. [ListId = {0}][NotificationId = {1}][AlertsInListForUser = {2}]", new object[] { list.ID, notificationId, num });
				throw new SPException("Exceeded the max alerts count per user on the list", -2147024860);
			}
			if ((long)list.WnsSubscriptionCount >= wnsConfigurationSettings.MaxAlertsPerList)
			{
				ULS.SendTraceTag(18998812U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failed to add Wns alert because MaxAlertsPerList exceeded. [ListId = {0}][NotificationId = {1}][TotalAlertsInList = {2}]", new object[] { list.ID, notificationId, list.WnsSubscriptionCount });
				throw new SPException("Exceeded the max alerts count on the list", -2147024860);
			}
			creationTime = DateTime.UtcNow;
			expirationTime = creationTime.AddHours(expirationHours);
			SPAlert spalert3 = alertsForCurrentUser.Add();
			spalert3.AlertType = SPAlertType.List;
			spalert3.AlertFrequency = SPAlertFrequency.Immediate;
			spalert3.DeliveryChannels = (SPAlertDeliveryChannels)3;
			spalert3.List = list;
			spalert3.Status = SPAlertStatus.On;
			spalert3.EventType = SPEventType.All;
			spalert3.Title = list.Title + " " + notificationId;
			spalert3.AlertTemplate = list.AlertTemplate;
			spalert3.User = list.ParentWeb.CurrentUser;
			spalert3.Properties["wnschannel"] = channel.AbsoluteUri;
			spalert3.Properties["syncnotificationid"] = notificationId;
			spalert3.Properties["createdutc"] = creationTime.ToString();
			spalert3.Properties["expirationutc"] = expirationTime.ToString();
			if (flag)
			{
				spalert3.Properties["wpspub"] = webPushAppServerPublicKey;
			}
			spalert3.Update(false);
			ULS.SendTraceTag(4478674U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Added new Wns alert for [ListId = {0}][NotificationId = {1}]", new object[] { list.ID, notificationId });
		}

		// Token: 0x0600F5D5 RID: 62933 RVA: 0x00601160 File Offset: 0x005FF360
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
			foreach (object obj in list.ParentWeb.AlertsForCurrentUser)
			{
				SPAlert spalert = (SPAlert)obj;
				if (spalert.DeliveryChannels == (SPAlertDeliveryChannels)3 && !(spalert.ListID != list.ID) && ordinalIgnoreCase.Equals(spalert.Properties["syncnotificationid"], notificationId))
				{
					channelUri = new Uri(spalert.Properties["wnschannel"]);
					if (spalert.Properties.ContainsKey("createdutc"))
					{
						creationTime = DateTime.Parse(spalert.Properties["createdutc"]);
					}
					if (spalert.Properties.ContainsKey("expirationutc"))
					{
						expirationTime = DateTime.Parse(spalert.Properties["expirationutc"]);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600F5D6 RID: 62934 RVA: 0x006012A4 File Offset: 0x005FF4A4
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
			foreach (object obj in alertsForCurrentUser)
			{
				SPAlert spalert = (SPAlert)obj;
				if (spalert.DeliveryChannels == (SPAlertDeliveryChannels)3 && !(spalert.ListID != list.ID))
				{
					string text = spalert.Properties["syncnotificationid"];
					if (deleteAll || ordinalIgnoreCase.Equals(text, notificationId))
					{
						list2.Add(spalert.ID);
						list3.Add(text ?? string.Empty);
						if (!deleteAll)
						{
							break;
						}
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
					ULS.SendTraceTag(4478675U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Removed Wns alert for [Id = {2}][ListId = {0}][NotificationId = {1}][deleteAll = {3}]", new object[] { list.ID, text2, guid, deleteAll });
				}
				return true;
			}
			return deleteAll;
		}

		// Token: 0x0600F5D7 RID: 62935 RVA: 0x00601424 File Offset: 0x005FF624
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
			return string.Equals(channel.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) && wnsSettings.IsNotificationUrlAllowed(channel);
		}

		// Token: 0x0600F5D8 RID: 62936 RVA: 0x0060148C File Offset: 0x005FF68C
		internal static SPWnsNotifcationMgr GetInstance(Guid webappId)
		{
			return SPWnsNotifcationMgr.s_wnsMgrDict.GetOrAdd(webappId, delegate(Guid id)
			{
				SPWnsNotifcationMgr spwnsNotifcationMgr = new SPWnsNotifcationMgr();
				spwnsNotifcationMgr.Init(webappId);
				return spwnsNotifcationMgr;
			});
		}

		// Token: 0x0600F5D9 RID: 62937 RVA: 0x006014C4 File Offset: 0x005FF6C4
		internal SPWnsNotifcationMgr()
		{
		}

		// Token: 0x0600F5DA RID: 62938 RVA: 0x006014CC File Offset: 0x005FF6CC
		internal void Init(Guid webAppId)
		{
			ULS.SendTraceTag(16819742U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Initializing WnsNotificationMgr for webAppId {0}. ", new object[] { webAppId });
			SPWebApplication spwebApplication = SPFarm.LocalOrThrow.GetObject(webAppId) as SPWebApplication;
			if (spwebApplication == null)
			{
				ULS.SendTraceTag(16819743U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "WebApplication is null.");
				throw new ArgumentException("web application does not exist", "webAppId");
			}
			SPWnsConfigurationSettingsProvider spwnsConfigurationSettingsProvider = new SPWnsConfigurationSettingsProvider(spwebApplication.WnsConfigurationSettings.Id);
			this.Init(new SPWnsAuthorizationTokenProvider(spwnsConfigurationSettingsProvider), spwnsConfigurationSettingsProvider, new SPWnsSubscriptionManager());
		}

		// Token: 0x0600F5DB RID: 62939 RVA: 0x00601564 File Offset: 0x005FF764
		internal static void NotifyWebPushChannelWithAppServerKey(SPWebApplication webapp, string webpushChannel, string webPushAppServerKey)
		{
			SPWnsConfigurationSettings wnsConfigurationSettings = webapp.WnsConfigurationSettings;
			wnsConfigurationSettings.SetWebPushAppServerKey(webPushAppServerKey);
			wnsConfigurationSettings.WebPushEnabled = true;
			SPWnsNotifcationMgr.NotifyWebPushChannelWithPublicKey(webapp, webpushChannel, wnsConfigurationSettings.WebPushAppServerPublicKey);
		}

		// Token: 0x0600F5DC RID: 62940 RVA: 0x00601594 File Offset: 0x005FF794
		internal static void NotifyWebPushChannelWithPublicKey(SPWebApplication webapp, string channel, string webPushAppServerPublicKey)
		{
			ULS.SendTraceTag(24932693U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Begin notification test.");
			try
			{
				SPWebRequestSendResult spwebRequestSendResult = null;
				if (!SPWnsNotifcationMgr.s_WebPushNotificationValidator(webapp, channel, webPushAppServerPublicKey, out spwebRequestSendResult))
				{
					Exception ex = null;
					if (spwebRequestSendResult != null)
					{
						ex = ((spwebRequestSendResult.WebException != null) ? spwebRequestSendResult.WebException : spwebRequestSendResult.GenericException);
					}
					throw new SPException("Failed to send a notification", ex)
					{
						ErrorCode = -2130575127
					};
				}
			}
			catch (Exception ex2)
			{
				throw new SPException("Failed to send a notification", ex2)
				{
					ErrorCode = -2130575127
				};
			}
			ULS.SendTraceTag(24932694U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "End notification test.");
		}

		// Token: 0x0600F5DD RID: 62941 RVA: 0x00601644 File Offset: 0x005FF844
		internal static bool NotifyWebPushChannelWithPublicKeyInternal(SPWebApplication webapp, string webpushChannel, string webPushAppServerPublicKey, out SPWebRequestSendResult notificationResult)
		{
			notificationResult = null;
			SPWnsNotifcationMgr spwnsNotifcationMgr = new SPWnsNotifcationMgr();
			spwnsNotifcationMgr.Init(webapp.Id);
			ULS.SendTraceTag(24932695U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Add notification to queue");
			WnsWebRequestTaskContext wnsWebRequestTaskContext = new WnsWebRequestTaskContext();
			wnsWebRequestTaskContext.WnsChannel = webpushChannel;
			wnsWebRequestTaskContext.WebPushAppServerPublicKey = webPushAppServerPublicKey;
			wnsWebRequestTaskContext.TransientError = new WnsWebRequestTaskContext.OnTransientErrorDelegate(spwnsNotifcationMgr.HandleTransientWebPushError);
			new Uri(webpushChannel);
			HttpWebRequest httpWebRequest = spwnsNotifcationMgr.m_webPushRequestFactory.CreateWebRequest(wnsWebRequestTaskContext);
			spwnsNotifcationMgr.m_webClient.AddToQueue(spwnsNotifcationMgr.m_wnsResponseHandler, 0, wnsWebRequestTaskContext, httpWebRequest, null, true);
			spwnsNotifcationMgr.m_webClient.FlushQueue();
			if (!wnsWebRequestTaskContext.Succeeded)
			{
				spwnsNotifcationMgr.m_webPushRequestFactory.LogRequestHeaders(httpWebRequest);
				notificationResult = wnsWebRequestTaskContext.FailedResult;
			}
			return wnsWebRequestTaskContext.Succeeded;
		}

		// Token: 0x0600F5DE RID: 62942 RVA: 0x006016FC File Offset: 0x005FF8FC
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
			SPWnsNotifcationMgr spwnsNotifcationMgr = new SPWnsNotifcationMgr();
			spwnsNotifcationMgr.Init(webApp.Id);
			SPWnsConfigurationSettings spwnsConfigurationSettings = spwnsNotifcationMgr.m_settingsProvider.Settings as SPWnsConfigurationSettings;
			spwnsConfigurationSettings.CertificateThumbprint = certificateThumbprint;
			ULS.SendTraceTag(23728518U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Add notification to queue");
			spwnsNotifcationMgr.AddToQueue(Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, string.Empty, -1, wnsChannel, null, 0, false, default(Guid), WnsReasonCode.WnsUnknown, null, null);
			SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest;
			spwnsNotifcationMgr.m_rgwnr.TryPeek(out wnsNotificationRequest);
			if (wnsNotificationRequest == null)
			{
				throw new InvalidOperationException("Failed to queue Wns Notification Request");
			}
			spwnsNotifcationMgr.FlushQueue();
			ULS.SendTraceTag(23728519U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Send Result: [Error:{0}][StatusCode:{1}][WebExceptionStatus:{2}]", new object[] { wnsNotificationRequest.Error, wnsNotificationRequest.Status, wnsNotificationRequest.WebExceptionStatus });
			return !wnsNotificationRequest.Error && wnsNotificationRequest.Status == HttpStatusCode.OK;
		}

		// Token: 0x0600F5DF RID: 62943 RVA: 0x00601834 File Offset: 0x005FFA34
		internal void Init(ISPWnsAuthTokenProvider authTokenProvider, ISPWnsConfigurationSettingsProvider settingsProvider, ISPWnsSubscriptionManager subscriptionMgr)
		{
			this.m_WnsAuthTokenProvider = authTokenProvider;
			this.m_WnsSubscriptionManager = subscriptionMgr;
			this.m_settingsProvider = settingsProvider;
			this.m_rgwnr = new ConcurrentQueue<SPWnsNotifcationMgr.WnsNotificationRequest>();
			this.m_rgwnrRetry = new ConcurrentQueue<SPWnsNotifcationMgr.WnsNotificationRequest>();
			this.m_webClient = new SPWebRequestSender(settingsProvider);
			this.m_webPushRequestFactory = new WebPushRequestFactory(settingsProvider);
			this.m_wnsResponseHandler = new WnsAsyncWebRequestTaskHandler(settingsProvider, subscriptionMgr);
			this.m_wnsRequestFactory = new WnsRequestFactory(authTokenProvider, settingsProvider);
		}

		// Token: 0x0600F5E0 RID: 62944 RVA: 0x006018A8 File Offset: 0x005FFAA8
		internal void PostNotifications(Guid databaseId, Guid siteId, Guid webId, object objSubscriptions, int subscriptionCount, int columnCount, string strNotificationIdToIgnore, WnsReasonCode reasonCode)
		{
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
				Guid guid = new Guid((byte[])array[0, i]);
				Guid guid2 = new Guid((byte[])array[1, i]);
				int num = (int)array[2, i];
				string text = (string)array[3, i];
				Guid guid3 = ((columnCount >= 5) ? new Guid((byte[])array[4, i]) : Guid.Empty);
				if (guid3 != Guid.Empty && webId != guid3)
				{
					ULS.SendTraceTag(18474979U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Processing subscription for another Web. webId: {0} webIdSubscription: {1}", new object[]
					{
						webId.ToString(),
						guid3.ToString()
					});
				}
				string text2 = null;
				string text3 = null;
				string text4 = string.Empty;
				string text5 = null;
				DateTime dateTime = DateTime.UtcNow;
				try
				{
					StringDictionary stringDictionary = SPAlert.ParseMiscXml(text);
					if (stringDictionary != null)
					{
						text2 = stringDictionary["wnschannel"];
						text3 = stringDictionary["wnsthrottleexpires"];
						text4 = stringDictionary["syncnotificationid"];
						text5 = stringDictionary["wpspub"];
						dateTime = DateTime.Parse(stringDictionary["expirationutc"]);
					}
				}
				catch (XmlException ex)
				{
					ULS.SendTraceTag(16819745U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failed to parse alerts property xml - Exception: " + ex.ToString());
				}
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(16819746U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Invalid/empty WnsChannel");
				}
				else if (!string.IsNullOrEmpty(strNotificationIdToIgnore) && text4 == strNotificationIdToIgnore)
				{
					ULS.SendTraceTag(18642390U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "PostNotifications: Notification ignored. syncNotificationId: {0} Reason: {1}", new object[]
					{
						text4,
						reasonCode.ToString()
					});
				}
				else
				{
					this.AddToQueue(databaseId, siteId, (guid3 != Guid.Empty) ? guid3 : webId, guid2, guid, text4, num, text2, text3, 2, false, ULS.CorrelationGetVisibleID(), reasonCode, text5, new DateTime?(dateTime));
				}
			}
			if (SPWnsConfigurationSettings.UseWebPushFramework)
			{
				this.m_webClient.FlushQueueAsync();
			}
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			if ((long)this.m_currentFlushThreadsCount < (long)((ulong)settings.MaxConcurrentThreads))
			{
				SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState((WaitCallback callback, object state) => SPThreadPool.QueueUserWorkItemWithImpersonation(callback, state), new WaitCallback(SPWnsNotifcationMgr.HandleFlushEvent), this);
			}
		}

		// Token: 0x0600F5E1 RID: 62945 RVA: 0x00601B7C File Offset: 0x005FFD7C
		internal void AddToQueue(Guid databaseId, Guid siteId, Guid webId, Guid listId, Guid alertId, string syncNotificationId, int userId, string WnsChannel, string wnsThrottleExpireTime, int delayToSendSeconds, bool autoFlush = true, Guid correlationId = default(Guid), WnsReasonCode reasonCode = WnsReasonCode.WnsUnknown, string webPushAppServerPublicKey = null, DateTime? channelExpireUtc = null)
		{
			if (this.m_rgwnr == null)
			{
				ULS.SendTraceTag(16819747U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Init() has not been called.");
				throw new NotSupportedException();
			}
			string text = string.Format(CultureInfo.InvariantCulture, "[S={0}][L={1}][A={2}][N={3}][R={4}]", new object[]
			{
				siteId.ToString(),
				listId.ToString(),
				alertId.ToString(),
				syncNotificationId ?? string.Empty,
				reasonCode.ToString()
			});
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			if ((long)this.m_rgwnr.Count >= (long)((ulong)settings.MaxQueueLength))
			{
				ULS.SendTraceTag(16819777U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Reached max queue length. Dropping notifications. {0}", new object[] { text });
				ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
				ULS.PerfmonIncrement(PCID.WnsNotificationFailures, 1L);
				this.LogCilQueueEvent(QosErrorType.UnexpectedFailure, "QueueOverflow", "Dropping notifications.");
				return;
			}
			if (!SPKillSwitch.IsActivated(SPWnsNotifcationMgr.KillClearListExpiredChannelsId, "1/17/2018", "SNAP_ClearListExpiredChannels") && channelExpireUtc != null && channelExpireUtc < DateTime.UtcNow)
			{
				ULS.SendTraceTag(35984717U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Notification requested to be added after channel expiration time. Deleting.{0}", new object[] { text });
				this.m_WnsSubscriptionManager.DeleteSubscription(databaseId, siteId, alertId, userId);
				this.LogCilQueueEvent(QosErrorType.ExpectedFailure, "ExpiredChannel", "Drop notifications to expired channel.");
				return;
			}
			if (SPWnsNotifcationMgr.ParseChannelTimeoutString(wnsThrottleExpireTime) > DateTime.UtcNow)
			{
				ULS.SendTraceTag(16819778U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Notification requested to be added before channel expiration time. Ignoring.{0}", new object[] { text });
				this.LogCilQueueEvent(QosErrorType.ExpectedFailure, "ExpiredChannel", "Drop notifications to expired channel.");
				return;
			}
			Uri uri = new Uri(WnsChannel);
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableWnsPermsLogging) && reasonCode >= WnsReasonCode.WnsRemoveUserFromGroup && reasonCode <= WnsReasonCode.WnsRemoveRoleDef)
			{
				ULS.SendTraceTag(19711900U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding Perms Wns Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", new object[]
				{
					text,
					uri.Query ?? string.Empty,
					uri.Host ?? string.Empty
				});
			}
			if (!string.IsNullOrEmpty(webPushAppServerPublicKey) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableWebRequestSenderForWns))
			{
				this.AddToQueueInternal(new WnsWebRequestTaskContext
				{
					DatabaseId = databaseId,
					SiteId = siteId,
					WebId = webId,
					ListId = listId,
					AlertId = alertId,
					SyncNotificationId = syncNotificationId,
					UserId = userId,
					WnsChannel = WnsChannel,
					CorrelationId = correlationId,
					ReasonCode = reasonCode,
					WnsChannel = WnsChannel,
					WebPushAppServerPublicKey = webPushAppServerPublicKey
				}, delayToSendSeconds, autoFlush);
				return;
			}
			SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest = new SPWnsNotifcationMgr.WnsNotificationRequest();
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
			ULS.SendTraceTag(16819779U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding Wns Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", new object[]
			{
				wnsNotificationRequest.ToString(),
				uri.Query ?? string.Empty,
				uri.Host ?? string.Empty
			});
			ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
			this.m_rgwnr.Enqueue(wnsNotificationRequest);
			this.LogCilQueueEvent(QosErrorType.Success, "Success", string.Empty);
			if (autoFlush && (long)this.m_rgwnr.Count >= (long)((ulong)settings.NotificationBatchSize))
			{
				this.FlushQueueInternal();
			}
		}

		// Token: 0x0600F5E2 RID: 62946 RVA: 0x00601F70 File Offset: 0x00600170
		private void AddToQueueInternal(WnsWebRequestTaskContext wnr, int delayToSendSeconds, bool autoFlush)
		{
			Uri uri = new Uri(wnr.WnsChannel);
			try
			{
				if (!string.IsNullOrEmpty(wnr.WebPushAppServerPublicKey))
				{
					wnr.TransientError = new WnsWebRequestTaskContext.OnTransientErrorDelegate(this.HandleTransientWebPushError);
					HttpWebRequest httpWebRequest = this.m_webPushRequestFactory.CreateWebRequest(wnr);
					byte[] requestPayload = WnsRequestFactory.GetRequestPayload(wnr);
					ULS.SendTraceTag(24932696U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding WebPush Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", new object[]
					{
						wnr.ToString(),
						uri.Query ?? string.Empty,
						uri.Host ?? string.Empty
					});
					this.m_webClient.AddToQueue(this.m_wnsResponseHandler, delayToSendSeconds, wnr, httpWebRequest, requestPayload, autoFlush);
				}
				else
				{
					wnr.TransientError = new WnsWebRequestTaskContext.OnTransientErrorDelegate(this.HandleTransientWnsError);
					HttpWebRequest httpWebRequest2 = this.m_wnsRequestFactory.CreateWebRequest(wnr);
					byte[] requestPayload2 = WnsRequestFactory.GetRequestPayload(wnr);
					ULS.SendTraceTag(24932697U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Adding Wns Notification to queue: {0} [ChannelQuery={1}][ChannelHost={2}]", new object[]
					{
						wnr.ToString(),
						uri.Query ?? string.Empty,
						uri.Host ?? string.Empty
					});
					this.m_webClient.AddToQueue(this.m_wnsResponseHandler, delayToSendSeconds, wnr, httpWebRequest2, requestPayload2, autoFlush);
				}
				ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
				this.LogCilQueueEvent(QosErrorType.Success, "Success", string.Empty);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24932698U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Failed to add notification to queue: {0} [WebPushAppServerPublicKey={1}][ChannelQuery={2}][ChannelHost={3}][Exception={4}]", new object[]
				{
					wnr.ToString(),
					wnr.WebPushAppServerPublicKey ?? string.Empty,
					uri.Query ?? string.Empty,
					uri.Host ?? string.Empty,
					ex.ToString()
				});
				ULS.PerfmonIncrement(PCID.WnsNotificationTotal, 1L);
				ULS.PerfmonIncrement(PCID.WnsNotificationFailures, 1L);
				this.LogCilQueueEvent(QosErrorType.UnexpectedFailure, "AddToQueueFailure", ex.Message);
			}
		}

		// Token: 0x0600F5E3 RID: 62947 RVA: 0x00602194 File Offset: 0x00600394
		private void HandleTransientWebPushError(WnsWebRequestTaskContext wnr, bool isAuthError)
		{
			this.AddToQueueInternal(wnr, 0, false);
		}

		// Token: 0x0600F5E4 RID: 62948 RVA: 0x0060219F File Offset: 0x0060039F
		private void HandleTransientWnsError(WnsWebRequestTaskContext wnr, bool isAuthError)
		{
			if (isAuthError)
			{
				this.m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
				wnr.AccessToken = null;
			}
			this.AddToQueueInternal(wnr, 0, false);
		}

		// Token: 0x0600F5E5 RID: 62949 RVA: 0x006021C5 File Offset: 0x006003C5
		internal void FlushQueue()
		{
			this.FlushQueueInternal();
			if (SPWnsConfigurationSettings.UseWebPushFramework)
			{
				this.m_webClient.FlushQueue();
			}
		}

		// Token: 0x0600F5E6 RID: 62950 RVA: 0x006021E0 File Offset: 0x006003E0
		private void PostProcessWnsResponses(List<SPWnsNotifcationMgr.WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			if (rgwnrProcessed == null || rgwnrProcessed.Count == 0)
			{
				return;
			}
			bool flag = !SPKillSwitch.IsActivated(SPWnsNotifcationMgr.WnsCilLoggingKillSwitchId, "8/7/2017", "SNAP_WnsCilLogging");
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest in rgwnrProcessed)
			{
				stringBuilder.AppendFormat("{0};", wnsNotificationRequest.Latency.TotalMilliseconds);
				if (wnsNotificationRequest.AuthFailureRetryCount > 0U || wnsNotificationRequest.ConnectionFailureRetryCount > 0U)
				{
					num5++;
				}
				if (wnsNotificationRequest.Error)
				{
					if (wnsNotificationRequest.Status == HttpStatusCode.Gone)
					{
						num4++;
						try
						{
							ULS.SendTraceTag(16819780U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel is gone. Deleting alert. {0}", new object[] { wnsNotificationRequest.ToString() });
							this.m_WnsSubscriptionManager.DeleteSubscription(wnsNotificationRequest.DatabaseId, wnsNotificationRequest.SiteId, wnsNotificationRequest.AlertId, wnsNotificationRequest.UserId);
							if (flag)
							{
								SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.ExpectedFailure, "ExpiredChannel", wnsNotificationRequest.WnsChannel, wnsNotificationRequest.ToString());
							}
							continue;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(16819781U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to delete Wns Notification channel. {0} Exception {1}", new object[]
							{
								wnsNotificationRequest.ToString(),
								ex
							});
							continue;
						}
					}
					if (wnsNotificationRequest.Status == HttpStatusCode.NotAcceptable && wnsNotificationRequest.ChannelThrottleTimeout > 0U)
					{
						try
						{
							ULS.SendTraceTag(16819782U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel has been throttled. Updating channel throttle timeout. {0} Timeout: {1}", new object[]
							{
								wnsNotificationRequest.ToString(),
								wnsNotificationRequest.ChannelThrottleTimeout
							});
							num++;
							string text = SPWnsNotifcationMgr.ConvertChannelTimeoutToString(wnsNotificationRequest.ChannelThrottleTimeout);
							this.m_WnsSubscriptionManager.SetChannelTimeout(wnsNotificationRequest.SiteId, wnsNotificationRequest.WebId, wnsNotificationRequest.AlertId, text);
							if (flag)
							{
								SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.ExpectedFailure, "Throttle", wnsNotificationRequest.WnsChannel, wnsNotificationRequest.ToString());
							}
							continue;
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(16819783U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Ignoring error while trying to update Wns Notification channel with channel timeout. {0} Exception {1}", new object[]
							{
								wnsNotificationRequest.ToString(),
								ex2
							});
							continue;
						}
					}
					if (wnsNotificationRequest.WnsReponseTime > TimeSpan.FromMilliseconds(settings.NotificationBatchTimeout))
					{
						num6++;
						ULS.SendTraceTag(17044195U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns Notification channel timed out. {0}", new object[] { wnsNotificationRequest.ToString() });
						if (flag)
						{
							SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.UnexpectedFailure, "Timeout", wnsNotificationRequest.WnsChannel, string.Empty);
						}
					}
					else
					{
						ULS.SendTraceTag(17044224U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Error send wns notification. {0}", new object[] { wnsNotificationRequest.ToString() });
						if (flag)
						{
							string text2 = HttpStatusCode.InternalServerError.ToString();
							if (wnsNotificationRequest.AuthFailureRetryCount >= settings.MaxAuthFailureRetries || wnsNotificationRequest.Status == HttpStatusCode.Unauthorized)
							{
								text2 = HttpStatusCode.Unauthorized.ToString();
							}
							else if (wnsNotificationRequest.ConnectionFailureRetryCount >= settings.MaxConnectionFailureRetries)
							{
								text2 = "ConnectionFailureRetry";
							}
							SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.UnexpectedFailure, text2, wnsNotificationRequest.WnsChannel, wnsNotificationRequest.ToString());
						}
						num3++;
					}
				}
				else
				{
					ULS.SendTraceTag(17044225U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Successfully sent wns notification. {0}", new object[] { wnsNotificationRequest.ToString() });
					num2++;
					if (flag)
					{
						SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.Success, "Success", wnsNotificationRequest.WnsChannel, string.Empty);
					}
				}
			}
			ULS.PerfmonIncrement(PCID.WnsNotificationSuccess, (long)(num2 + num4 + num));
			ULS.PerfmonIncrement(PCID.WnsNotificationFailures, (long)(num3 + num6));
			ULS.SendTraceTag(16819784U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns FlushQueue() completed. Sent: {0} Retried: {1} Expired: {2} TimedOut: {3} Error: {4} [Throttled:{5}][ResponseTimes - {6}]", new object[]
			{
				num2,
				num5,
				num4,
				num6,
				num3,
				num,
				(stringBuilder.Length > 0) ? stringBuilder.ToString(0, stringBuilder.Length - 1) : string.Empty
			});
			rgwnrProcessed.Clear();
		}

		// Token: 0x0600F5E7 RID: 62951 RVA: 0x00602698 File Offset: 0x00600898
		internal static void LogCilSendEvent(QosErrorType errorType, string errorCode, string wnsChannel, string errorInfo)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(wnsChannel) && !SPKillSwitch.IsActivated(SPWnsNotifcationMgr.KillHostNameInCilEventId, "1/18/2018", "SNAP_HostNameInWnsCilSendEvent"))
			{
				Uri uri = new Uri(wnsChannel);
				text = uri.Host;
				errorInfo = string.Format("[Host={0}]{1}", text, errorInfo ?? string.Empty);
			}
			OutgoingRequestQosEvent outgoingRequestQosEvent = new OutgoingRequestQosEvent(SPOperationId.SharePoint_FileSync_WnsSend, SPScenarioId.SharePoint, SPComponentId.SharePoint, SPFeatureId.SharePoint_FileSync, SPPropertyId.SharePoint, null, SPPropertyId.SharePoint, false, null, default(Guid), default(Guid));
			outgoingRequestQosEvent.SetResult(errorType, errorCode, 0, errorInfo);
			SPLogger.LogEvent(outgoingRequestQosEvent, SPLogLevel.Information, "LogCilSendEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spwns.cs", 1396);
		}

		// Token: 0x0600F5E8 RID: 62952 RVA: 0x00602778 File Offset: 0x00600978
		private void LogCilQueueEvent(QosErrorType errorType, string errorCode, string errorInfo)
		{
			if (!SPKillSwitch.IsActivated(SPWnsNotifcationMgr.WnsCilLoggingKillSwitchId, "8/7/2017", "SNAP_WnsCilLogging"))
			{
				IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(SPOperationId.SharePoint_FileSync_WnsQueue, SPScenarioId.SharePoint, SPComponentId.SharePoint, SPFeatureId.SharePoint_FileSync, SPPropertyId.SharePoint, false, null, default(Guid));
				incomingRequestQosEvent.SetResult(errorType, errorCode, 0, errorInfo);
				SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "LogCilQueueEvent", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\spwns.cs", 1414);
			}
		}

		// Token: 0x0600F5E9 RID: 62953 RVA: 0x00602820 File Offset: 0x00600A20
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
				ULS.SendTraceTag(16819785U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Failed to send notifications. Uncaught exception - " + ex.ToString());
			}
			finally
			{
				Interlocked.Decrement(ref wnsMgr.m_currentFlushThreadsCount);
			}
		}

		// Token: 0x0600F5EA RID: 62954 RVA: 0x006028C0 File Offset: 0x00600AC0
		private void FlushQueueInternal()
		{
			ULS.SendTraceTag(16819786U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Flushing Wns Notification Queue");
			this.DoNotifications();
			if (this.m_rgwnr.Count != 0)
			{
				ULS.SendTraceTag(16819787U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Request queue not empty at end of FlushQueueInternal.");
			}
		}

		// Token: 0x0600F5EB RID: 62955 RVA: 0x0060290C File Offset: 0x00600B0C
		private void DoNotifications()
		{
			ULS.SendTraceTag(16819788U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Starting to process Wns notifications.");
			if (this.m_rgwnr.Count == 0)
			{
				return;
			}
			List<SPWnsNotifcationMgr.WnsNotificationRequest> list = new List<SPWnsNotifcationMgr.WnsNotificationRequest>();
			if (this.m_WnsAuthTokenProvider.GetAuthorizationToken() == null)
			{
				ULS.SendTraceTag(16819789U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Could not get an authorization token for Wns to send current queue of {0} notifications. Ensure current Wns settings are correct.", new object[] { this.m_rgwnr.Count });
				if (!SPKillSwitch.IsActivated(SPWnsNotifcationMgr.WnsCilLoggingKillSwitchId, "8/7/2017", "SNAP_WnsCilLogging"))
				{
					SPWnsNotifcationMgr.LogCilSendEvent(QosErrorType.UnexpectedFailure, HttpStatusCode.Unauthorized.ToString(), string.Empty, "Failed to get AccessToken.");
				}
				return;
			}
			ISPWnsConfigurationSettings settings = this.m_settingsProvider.Settings;
			List<SPWnsNotifcationMgr.WnsNotificationRequest> list2 = new List<SPWnsNotifcationMgr.WnsNotificationRequest>();
			while (!this.m_rgwnr.IsEmpty || !this.m_rgwnrRetry.IsEmpty || list2.Count > 0)
			{
				while ((long)list2.Count < (long)((ulong)settings.NotificationBatchSize))
				{
					SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest = this.DequeueNextWnsRequest();
					if (wnsNotificationRequest == null)
					{
						break;
					}
					if (this.SendRequestAsync(wnsNotificationRequest, list, settings) && !wnsNotificationRequest.Error)
					{
						list2.Add(wnsNotificationRequest);
					}
				}
				int count = list2.Count;
				if (count == 0)
				{
					this.SleepTillNextWnrReady();
				}
				else
				{
					this.ProcessSignaledRequests(list2, list, settings);
					if (count <= list2.Count && list2.Count != 0)
					{
						SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest2 = null;
						WaitHandle[] unsignaledRequests = this.GetUnsignaledRequests(list2, out wnsNotificationRequest2);
						if (unsignaledRequests.Length != 0)
						{
							int num = Math.Max((int)(settings.NotificationBatchTimeout - (uint)((int)wnsNotificationRequest2.WnsReponseTime.TotalMilliseconds)), 0);
							ULS.SendTraceTag(16819790U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - begin wait with wait handles count = " + unsignaledRequests.Length);
							int num2 = WaitHandle.WaitAny(unsignaledRequests, num);
							ULS.SendTraceTag(16819791U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Wns notification - end wait with wait handles result = " + num2);
							this.ProcessSignaledRequests(list2, list, settings);
						}
					}
				}
			}
		}

		// Token: 0x0600F5EC RID: 62956 RVA: 0x00602B00 File Offset: 0x00600D00
		private bool SendRequestAsync(SPWnsNotifcationMgr.WnsNotificationRequest wnr, List<SPWnsNotifcationMgr.WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			ULS.SendTraceTag(16819793U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Creating WnsNotification to channel: {0}.  Site: {1} List: {2} Alert: {3} UserId: {4}", new object[] { wnr.WnsChannel, wnr.SiteId, wnr.ListId, wnr.AlertId, wnr.UserId });
			Uri uri = new Uri(wnr.WnsChannel);
			if (!SPWnsNotifcationMgr.IsValidWnsChannel(settings, uri))
			{
				wnr.Error = true;
				ULS.SendTraceTag(16819794U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Channel URI is not valid: {0}", new object[] { wnr.ToString() });
				return false;
			}
			long num = Convert.ToInt64((DateTime.UtcNow - wnr.EnqueueTime).TotalSeconds);
			if (num > 60L)
			{
				ULS.SendTraceTag(16819795U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Wns notification queue wait time - {0} seconds", new object[] { num });
			}
			try
			{
				wnr.WebRequest = (HttpWebRequest)WebRequest.Create(WnsRequestFactory.GetPvtNotificationUri(uri, settings));
				wnr.WebRequest.Method = "POST";
				X509Certificate2 certificate = settings.Certificate;
				if (certificate == null)
				{
					wnr.Error = true;
					ULS.SendTraceTag(16819796U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to load WNS client certificate");
					return false;
				}
				wnr.AccessToken = this.m_WnsAuthTokenProvider.GetAuthorizationToken();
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
					wnr.WebRequest.KeepAlive = wnr.ConnectionFailureRetryCount == 0U;
				}
				WnsRequestFactory.ConfigureServicePointSettings(wnr.WebRequest);
				ULS.SendTraceTag(16819797U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling BeginGetRequestStream - Channel={1}", new object[]
				{
					wnr.AlertId.ToString(),
					wnr.WebRequest.RequestUri.ToString()
				});
				using (new SPMonitoredScope(0U, ULSCat.msoulscat_WSS_Alerts, TraceSeverity.Verbose, "SPWnsNotificationMgr.BeginGetRequestStream", new ISPScopedPerformanceMonitor[0]))
				{
					wnr.Result = wnr.WebRequest.BeginGetRequestStream(null, null);
					wnr.RequestSendReceiveStatus = SPWnsNotifcationMgr.WnsRequestSendReceiveStatus.GetRequestStream;
					wnr.MarkRequestSent();
				}
			}
			catch (WebException ex)
			{
				SPWnsNotifcationMgr.HandleWebException(ex, wnr, settings);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(16819798U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. {0} Exception: {1}", new object[]
				{
					wnr.ToString(),
					ex2.ToString()
				});
				wnr.MarkResponseReceived();
				wnr.Error = true;
			}
			if (wnr.Error)
			{
				if (SPWnsNotifcationMgr.ShouldRetry(wnr, settings))
				{
					if (SPWnsNotifcationMgr.IsAuthRetryError(wnr.Status))
					{
						this.m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
					}
					this.AddRequestToRetry(wnr, settings);
				}
				else
				{
					rgwnrProcessed.Add(wnr);
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600F5ED RID: 62957 RVA: 0x00602E88 File Offset: 0x00601088
		private void ProcessSignaledRequests(List<SPWnsNotifcationMgr.WnsNotificationRequest> workingSet, List<SPWnsNotifcationMgr.WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			int i = 0;
			while (i < workingSet.Count)
			{
				SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest = workingSet[i];
				if (wnsNotificationRequest.RequestSendReceiveStatus == SPWnsNotifcationMgr.WnsRequestSendReceiveStatus.GetRequestStream)
				{
					if (wnsNotificationRequest.Result == null)
					{
						ULS.SendTraceTag(16819799U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.RequestStreamResult=null.", new object[] { wnsNotificationRequest.ToString() });
						workingSet.RemoveAt(i);
						continue;
					}
					if (wnsNotificationRequest.Result.IsCompleted)
					{
						if (!this.EndSendRequestAsync(wnsNotificationRequest, rgwnrProcessed, settings) || wnsNotificationRequest.Error)
						{
							workingSet.RemoveAt(i);
							continue;
						}
						continue;
					}
				}
				else if (wnsNotificationRequest.RequestSendReceiveStatus == SPWnsNotifcationMgr.WnsRequestSendReceiveStatus.GetResponse)
				{
					if (wnsNotificationRequest.Result == null)
					{
						ULS.SendTraceTag(16819800U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] wnr.Result=null.", new object[] { wnsNotificationRequest.ToString() });
						workingSet.RemoveAt(i);
						continue;
					}
					if (wnsNotificationRequest.Result.IsCompleted)
					{
						this.ProcessResponse(wnsNotificationRequest, rgwnrProcessed, settings);
						workingSet.RemoveAt(i);
						continue;
					}
				}
				if (wnsNotificationRequest.WnsReponseTime.TotalMilliseconds > settings.NotificationBatchTimeout)
				{
					wnsNotificationRequest.MarkResponseReceived();
					wnsNotificationRequest.WebRequest.Abort();
					wnsNotificationRequest.Error = true;
					wnsNotificationRequest.WebExceptionStatus = WebExceptionStatus.Timeout;
					if (SPWnsNotifcationMgr.ShouldRetry(wnsNotificationRequest, settings))
					{
						this.AddRequestToRetry(wnsNotificationRequest, settings);
					}
					else
					{
						rgwnrProcessed.Add(wnsNotificationRequest);
					}
					workingSet.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
			this.PostProcessWnsResponses(rgwnrProcessed, settings);
		}

		// Token: 0x0600F5EE RID: 62958 RVA: 0x00602FF0 File Offset: 0x006011F0
		private bool EndSendRequestAsync(SPWnsNotifcationMgr.WnsNotificationRequest wnr, List<SPWnsNotifcationMgr.WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			try
			{
				ULS.SendTraceTag(16819801U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling EndGetRequestStream", new object[] { wnr.AlertId.ToString() });
				using (Stream stream = wnr.WebRequest.EndGetRequestStream(wnr.Result))
				{
					string notificationPayload = this.GetNotificationPayload(wnr);
					byte[] bytes = Encoding.UTF8.GetBytes(notificationPayload);
					stream.Write(bytes, 0, bytes.Length);
					ULS.SendTraceTag(18974744U, ULSCat.msoulscat_WSS_Alerts, SPFarm.CheckFlag(ServerDebugFlags.LogWnsPayload) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose, "EndSendRequestAsync: payload={0}, Reason={1}", new object[]
					{
						notificationPayload,
						wnr.ReasonCode.ToString()
					});
				}
				ULS.SendTraceTag(16819802U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling BeginGetResponse", new object[] { wnr.AlertId.ToString() });
				wnr.Result = wnr.WebRequest.BeginGetResponse(null, null);
				wnr.RequestSendReceiveStatus = SPWnsNotifcationMgr.WnsRequestSendReceiveStatus.GetResponse;
				wnr.RestartWaitTimer();
			}
			catch (WebException ex)
			{
				SPWnsNotifcationMgr.HandleWebException(ex, wnr, settings);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(16819803U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}]Failure sending Wns notification. Exception: {1}", new object[]
				{
					wnr.ToString(),
					ex2.ToString()
				});
				wnr.MarkResponseReceived();
				wnr.Error = true;
			}
			if (wnr.Error)
			{
				if (SPWnsNotifcationMgr.ShouldRetry(wnr, settings))
				{
					if (SPWnsNotifcationMgr.IsAuthRetryError(wnr.Status))
					{
						this.m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
					}
					this.AddRequestToRetry(wnr, settings);
				}
				else
				{
					rgwnrProcessed.Add(wnr);
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600F5EF RID: 62959 RVA: 0x006031F8 File Offset: 0x006013F8
		private string GetNotificationPayload(SPWnsNotifcationMgr.WnsNotificationRequest wnr)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", new object[]
			{
				1,
				wnr.SyncNotificationId ?? string.Empty,
				wnr.CorrelationId.ToString("D"),
				(int)wnr.ReasonCode
			});
		}

		// Token: 0x0600F5F0 RID: 62960 RVA: 0x00603260 File Offset: 0x00601460
		private void ProcessResponse(SPWnsNotifcationMgr.WnsNotificationRequest wnr, List<SPWnsNotifcationMgr.WnsNotificationRequest> rgwnrProcessed, ISPWnsConfigurationSettings settings)
		{
			try
			{
				ULS.SendTraceTag(16819804U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "[WnsNotificationId={0}] Calling EndGetResponse", new object[] { wnr.AlertId.ToString() });
				HttpWebResponse httpWebResponse = wnr.WebRequest.EndGetResponse(wnr.Result) as HttpWebResponse;
				wnr.Status = httpWebResponse.StatusCode;
				httpWebResponse.Close();
				wnr.MarkResponseReceived();
			}
			catch (WebException ex)
			{
				SPWnsNotifcationMgr.HandleWebException(ex, wnr, settings);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(16819805U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "[WnsNotificationId={0}] Failure getting Wns notification response. Exception: {1}", new object[]
				{
					wnr.ToString(),
					ex2.ToString()
				});
				wnr.MarkResponseReceived();
				wnr.Error = true;
			}
			if (wnr.Error && SPWnsNotifcationMgr.ShouldRetry(wnr, settings))
			{
				if (SPWnsNotifcationMgr.IsAuthRetryError(wnr.Status))
				{
					this.m_WnsAuthTokenProvider.ClearAuthorizationToken(wnr.AccessToken);
				}
				this.AddRequestToRetry(wnr, settings);
				return;
			}
			rgwnrProcessed.Add(wnr);
		}

		// Token: 0x0600F5F1 RID: 62961 RVA: 0x00603380 File Offset: 0x00601580
		private WaitHandle[] GetUnsignaledRequests(List<SPWnsNotifcationMgr.WnsNotificationRequest> workingSet, out SPWnsNotifcationMgr.WnsNotificationRequest maxWaitedRequest)
		{
			List<WaitHandle> list = new List<WaitHandle>();
			TimeSpan timeSpan = TimeSpan.MinValue;
			maxWaitedRequest = null;
			for (int i = 0; i < workingSet.Count; i++)
			{
				SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest = workingSet[i];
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
					ULS.SendTraceTag(16819806U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "[WnsNotificationId={0}] - WaitHandle not found. State={1}", new object[]
					{
						wnsNotificationRequest.ToString(),
						wnsNotificationRequest.RequestSendReceiveStatus.ToString()
					});
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600F5F2 RID: 62962 RVA: 0x00603438 File Offset: 0x00601638
		private SPWnsNotifcationMgr.WnsNotificationRequest DequeueNextWnsRequest()
		{
			ConcurrentQueue<SPWnsNotifcationMgr.WnsNotificationRequest> concurrentQueue = null;
			if (!this.m_rgwnrRetry.IsEmpty)
			{
				concurrentQueue = this.m_rgwnrRetry;
			}
			else if (!this.m_rgwnr.IsEmpty)
			{
				concurrentQueue = this.m_rgwnr;
			}
			SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest = null;
			if (concurrentQueue != null)
			{
				lock (this)
				{
					if (concurrentQueue.TryPeek(out wnsNotificationRequest) && wnsNotificationRequest.CanSendToWnsNow && concurrentQueue.TryDequeue(out wnsNotificationRequest))
					{
						return wnsNotificationRequest;
					}
				}
			}
			return null;
		}

		// Token: 0x0600F5F3 RID: 62963 RVA: 0x006034C4 File Offset: 0x006016C4
		private void SleepTillNextWnrReady()
		{
			SPWnsNotifcationMgr.WnsNotificationRequest wnsNotificationRequest = null;
			TimeSpan timeSpan = TimeSpan.Zero;
			if (!this.m_rgwnr.IsEmpty && this.m_rgwnr.TryPeek(out wnsNotificationRequest) && (timeSpan = wnsNotificationRequest.DurationToSendToWns) > TimeSpan.Zero)
			{
				Thread.Sleep(timeSpan.Add(SPWnsNotifcationMgr.TicksToMillisecondsRounddownCorrection));
			}
		}

		// Token: 0x0600F5F4 RID: 62964 RVA: 0x0060351A File Offset: 0x0060171A
		internal static bool ShouldRetry(SPWnsNotifcationMgr.WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
		{
			return (SPWnsNotifcationMgr.IsAuthRetryError(wnr.Status) && wnr.AuthFailureRetryCount < settings.MaxAuthFailureRetries) || (SPWnsNotifcationMgr.IsConnectionRetryError(wnr) && wnr.ConnectionFailureRetryCount < settings.MaxConnectionFailureRetries);
		}

		// Token: 0x0600F5F5 RID: 62965 RVA: 0x00603551 File Offset: 0x00601751
		internal static bool IsAuthRetryError(HttpStatusCode status)
		{
			return status == HttpStatusCode.Unauthorized;
		}

		// Token: 0x0600F5F6 RID: 62966 RVA: 0x0060355C File Offset: 0x0060175C
		internal static bool IsConnectionRetryError(SPWnsNotifcationMgr.WnsNotificationRequest wnr)
		{
			bool flag = false;
			if (wnr.WnsResponseHeaders != null)
			{
				string text = wnr.WnsResponseHeaders["X-Wns-NotificationStatus"];
				flag = wnr.Status == HttpStatusCode.BadRequest && string.Equals(text, "dropped", StringComparison.OrdinalIgnoreCase);
			}
			WebExceptionStatus webExceptionStatus = wnr.WebExceptionStatus;
			return flag || webExceptionStatus == WebExceptionStatus.SendFailure || webExceptionStatus == WebExceptionStatus.ReceiveFailure || webExceptionStatus == WebExceptionStatus.ConnectionClosed || webExceptionStatus == WebExceptionStatus.KeepAliveFailure || webExceptionStatus == WebExceptionStatus.Timeout || webExceptionStatus == WebExceptionStatus.RequestCanceled || webExceptionStatus == WebExceptionStatus.NameResolutionFailure;
		}

		// Token: 0x0600F5F7 RID: 62967 RVA: 0x006035CC File Offset: 0x006017CC
		internal static void HandleWebException(WebException e, SPWnsNotifcationMgr.WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
		{
			wnr.Error = true;
			wnr.WebExceptionStatus = e.Status;
			if (e.Status == WebExceptionStatus.NameResolutionFailure)
			{
				ULS.SendTraceTag(17334883U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Could not resolve address - {0}", new object[] { e.ToString() });
			}
			if (e.InnerException != null)
			{
				SocketException ex = e.InnerException as SocketException;
				if (ex != null && ex.SocketErrorCode == SocketError.TimedOut)
				{
					string text = ((wnr.WebRequest != null) ? wnr.WebRequest.Address.ToString() : wnr.WnsChannel);
					ULS.SendTraceTag(17334912U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Monitorable, "Unable to connect to specified socket - {0}", new object[] { text });
				}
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
					SPWnsNotifcationMgr.HandleChannelThrottledError(httpWebResponse, wnr, settings);
					return;
				}
			}
			else
			{
				wnr.Status = HttpStatusCode.InternalServerError;
				if (SPWnsNotifcationMgr.ShouldRetry(wnr, settings))
				{
					ULS.SendTraceTag(5007110U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "Expected error getting Wns notification response. Status: {0} Wnr: {1}", new object[]
					{
						wnr.Status,
						wnr.ToString()
					});
					return;
				}
				ULS.SendTraceTag(4478720U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Failure sending Wns notification. [Status: {1}] [Wnr: {2}] [WebException: {0}]", new object[]
				{
					e.ToString(),
					wnr.Status,
					wnr.ToString()
				});
			}
		}

		// Token: 0x0600F5F8 RID: 62968 RVA: 0x00603768 File Offset: 0x00601968
		private static void HandleChannelThrottledError(HttpWebResponse resp, SPWnsNotifcationMgr.WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
		{
			string text = resp.Headers["X-WNS-Status"];
			if (string.Equals(text, "channelthrottled", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = resp.Headers["X-WNS-CONTINUE-AFTER"];
				ULS.SendTraceTag(7968390U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Verbose, "ContinueAfterValue Header from Wns. {0}", new object[] { text2 ?? "-1" });
				uint num = settings.DefaultContinueAfterSeconds;
				if (text2 != null && uint.TryParse(text2, out num))
				{
					if (num < settings.MinContinueAfterSeconds || num > settings.MaxContinueAfterSeconds)
					{
						ULS.SendTraceTag(7968391U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "ContinueAfterValue Header from Wns is out of supported range. Resorting to default [Original:{0}][Fallback:{1}]", new object[] { num, settings.DefaultContinueAfterSeconds });
						num = settings.DefaultContinueAfterSeconds;
					}
					wnr.ChannelThrottleTimeout = num;
				}
			}
		}

		// Token: 0x0600F5F9 RID: 62969 RVA: 0x00603840 File Offset: 0x00601A40
		private void AddRequestToRetry(SPWnsNotifcationMgr.WnsNotificationRequest wnr, ISPWnsConfigurationSettings settings)
		{
			if (!SPWnsNotifcationMgr.ShouldRetry(wnr, settings))
			{
				return;
			}
			if (SPWnsNotifcationMgr.IsAuthRetryError(wnr.Status))
			{
				wnr.AuthFailureRetryCount += 1U;
			}
			if (SPWnsNotifcationMgr.IsConnectionRetryError(wnr))
			{
				wnr.ConnectionFailureRetryCount += 1U;
			}
			wnr.Reset();
			this.m_rgwnrRetry.Enqueue(wnr);
			ULS.SendTraceTag(16819807U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Retrying notification request - {0} [RetryCount={1}]", new object[]
			{
				wnr.ToString(),
				wnr.AuthFailureRetryCount + wnr.ConnectionFailureRetryCount
			});
		}

		// Token: 0x0600F5FA RID: 62970 RVA: 0x006038D8 File Offset: 0x00601AD8
		internal static string ConvertChannelTimeoutToString(uint channelTimeout)
		{
			return DateTime.UtcNow.AddSeconds(channelTimeout).ToString("u", CultureInfo.InvariantCulture);
		}

		// Token: 0x0600F5FB RID: 62971 RVA: 0x00603908 File Offset: 0x00601B08
		internal static DateTime ParseChannelTimeoutString(string channelTimeoutStr)
		{
			DateTime dateTime = DateTime.MinValue;
			if (!DateTime.TryParseExact(channelTimeoutStr, "u", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
			{
				dateTime = DateTime.MinValue;
			}
			return dateTime;
		}

		// Token: 0x040098CA RID: 39114
		internal const int WnsAlertDeliveryChannels = 3;

		// Token: 0x040098CB RID: 39115
		internal const string c_strSyncNotificationId = "syncnotificationid";

		// Token: 0x040098CC RID: 39116
		internal const string c_strWnsChannel = "wnschannel";

		// Token: 0x040098CD RID: 39117
		internal const string c_strCreatedUTC = "createdutc";

		// Token: 0x040098CE RID: 39118
		internal const string c_strExpirationUTC = "expirationutc";

		// Token: 0x040098CF RID: 39119
		internal const int c_MaxNotificationIdLength = 128;

		// Token: 0x040098D0 RID: 39120
		internal const int c_InstantNotificationsDelayToSendSeconds = 2;

		// Token: 0x040098D1 RID: 39121
		internal const int c_SleepMilliSecondsForInstantNotificationsDelay = 100;

		// Token: 0x040098D2 RID: 39122
		internal const int c_MaxSubscriptionExpirationHours = 24;

		// Token: 0x040098D3 RID: 39123
		internal const string c_strWebPushAppServerPublicKey = "wpspub";

		// Token: 0x040098D4 RID: 39124
		private const string XWnsStatusHeader = "X-WNS-Status";

		// Token: 0x040098D5 RID: 39125
		private const string XWnsStatusChannelThrottled = "channelthrottled";

		// Token: 0x040098D6 RID: 39126
		private const string XWnsContinueAfterHeader = "X-WNS-CONTINUE-AFTER";

		// Token: 0x040098D7 RID: 39127
		private const string XWnsStatusDropped = "dropped";

		// Token: 0x040098D8 RID: 39128
		private const string XWnsNotificationStatusHeader = "X-Wns-NotificationStatus";

		// Token: 0x040098D9 RID: 39129
		private const int c_notificationPayloadVersion = 1;

		// Token: 0x040098DA RID: 39130
		internal static readonly TimeSpan TicksToMillisecondsRounddownCorrection = TimeSpan.FromMilliseconds(1.0);

		// Token: 0x040098DB RID: 39131
		internal static SPWnsNotifcationMgr.WebPushNotificationValidator s_WebPushNotificationValidator = new SPWnsNotifcationMgr.WebPushNotificationValidator(SPWnsNotifcationMgr.NotifyWebPushChannelWithPublicKeyInternal);

		// Token: 0x040098DC RID: 39132
		private ConcurrentQueue<SPWnsNotifcationMgr.WnsNotificationRequest> m_rgwnr;

		// Token: 0x040098DD RID: 39133
		private ConcurrentQueue<SPWnsNotifcationMgr.WnsNotificationRequest> m_rgwnrRetry;

		// Token: 0x040098DE RID: 39134
		private int m_currentFlushThreadsCount;

		// Token: 0x040098DF RID: 39135
		private ISPWnsConfigurationSettingsProvider m_settingsProvider;

		// Token: 0x040098E0 RID: 39136
		private ISPWnsAuthTokenProvider m_WnsAuthTokenProvider;

		// Token: 0x040098E1 RID: 39137
		private ISPWnsSubscriptionManager m_WnsSubscriptionManager;

		// Token: 0x040098E2 RID: 39138
		private SPWebRequestSender m_webClient;

		// Token: 0x040098E3 RID: 39139
		private WebPushRequestFactory m_webPushRequestFactory;

		// Token: 0x040098E4 RID: 39140
		private WnsAsyncWebRequestTaskHandler m_wnsResponseHandler;

		// Token: 0x040098E5 RID: 39141
		private WnsRequestFactory m_wnsRequestFactory;

		// Token: 0x040098E6 RID: 39142
		private static readonly string[] c_WnsResponseHeadersToLog = new string[] { "X-WNS-Status", "X-Wns-Debug-Trace", "X-Wns-DeviceConnection", "X-Wns-Error-Description", "X-Wns-Msg-ID", "X-Wns-NotificationStatus" };

		// Token: 0x040098E7 RID: 39143
		private static ConcurrentDictionary<Guid, SPWnsNotifcationMgr> s_wnsMgrDict = new ConcurrentDictionary<Guid, SPWnsNotifcationMgr>();

		// Token: 0x040098E8 RID: 39144
		private static Guid KillClearListExpiredChannelsId = new Guid("a203647e-ab06-46ae-b098-037d35aef1cd");

		// Token: 0x040098E9 RID: 39145
		private static Guid WnsCilLoggingKillSwitchId = new Guid("d6ebab94-8ee3-412e-9849-e2bfdbac59ab");

		// Token: 0x040098EA RID: 39146
		private static Guid KillHostNameInCilEventId = new Guid("8fff3252-8fd7-49d7-9aa4-5b403e18f901");

		// Token: 0x02001738 RID: 5944
		// (Invoke) Token: 0x0600F5FF RID: 62975
		internal delegate bool WebPushNotificationValidator(SPWebApplication webapp, string channel, string webPushAppServerPublicKey, out SPWebRequestSendResult taskResult);

		// Token: 0x02001739 RID: 5945
		internal enum WnsRequestSendReceiveStatus
		{
			// Token: 0x040098ED RID: 39149
			NotStarted,
			// Token: 0x040098EE RID: 39150
			GetRequestStream,
			// Token: 0x040098EF RID: 39151
			GetResponse
		}

		// Token: 0x0200173A RID: 5946
		internal class WnsNotificationRequest
		{
			// Token: 0x17004BEA RID: 19434
			// (get) Token: 0x0600F602 RID: 62978 RVA: 0x006039DD File Offset: 0x00601BDD
			// (set) Token: 0x0600F603 RID: 62979 RVA: 0x006039E5 File Offset: 0x00601BE5
			public string SyncNotificationId { get; set; }

			// Token: 0x17004BEB RID: 19435
			// (get) Token: 0x0600F604 RID: 62980 RVA: 0x006039EE File Offset: 0x00601BEE
			// (set) Token: 0x0600F605 RID: 62981 RVA: 0x006039F6 File Offset: 0x00601BF6
			public Guid DatabaseId { get; set; }

			// Token: 0x17004BEC RID: 19436
			// (get) Token: 0x0600F606 RID: 62982 RVA: 0x006039FF File Offset: 0x00601BFF
			// (set) Token: 0x0600F607 RID: 62983 RVA: 0x00603A07 File Offset: 0x00601C07
			public Guid SiteId { get; set; }

			// Token: 0x17004BED RID: 19437
			// (get) Token: 0x0600F608 RID: 62984 RVA: 0x00603A10 File Offset: 0x00601C10
			// (set) Token: 0x0600F609 RID: 62985 RVA: 0x00603A18 File Offset: 0x00601C18
			public Guid WebId { get; set; }

			// Token: 0x17004BEE RID: 19438
			// (get) Token: 0x0600F60A RID: 62986 RVA: 0x00603A21 File Offset: 0x00601C21
			// (set) Token: 0x0600F60B RID: 62987 RVA: 0x00603A29 File Offset: 0x00601C29
			public Guid ListId { get; set; }

			// Token: 0x17004BEF RID: 19439
			// (get) Token: 0x0600F60C RID: 62988 RVA: 0x00603A32 File Offset: 0x00601C32
			// (set) Token: 0x0600F60D RID: 62989 RVA: 0x00603A3A File Offset: 0x00601C3A
			public Guid AlertId { get; set; }

			// Token: 0x17004BF0 RID: 19440
			// (get) Token: 0x0600F60E RID: 62990 RVA: 0x00603A43 File Offset: 0x00601C43
			// (set) Token: 0x0600F60F RID: 62991 RVA: 0x00603A4B File Offset: 0x00601C4B
			public int UserId { get; set; }

			// Token: 0x17004BF1 RID: 19441
			// (get) Token: 0x0600F610 RID: 62992 RVA: 0x00603A54 File Offset: 0x00601C54
			// (set) Token: 0x0600F611 RID: 62993 RVA: 0x00603A5C File Offset: 0x00601C5C
			public DateTime EnqueueTime { get; set; }

			// Token: 0x17004BF2 RID: 19442
			// (get) Token: 0x0600F612 RID: 62994 RVA: 0x00603A65 File Offset: 0x00601C65
			// (set) Token: 0x0600F613 RID: 62995 RVA: 0x00603A6D File Offset: 0x00601C6D
			public int DelayToSendSeconds { get; set; }

			// Token: 0x17004BF3 RID: 19443
			// (get) Token: 0x0600F614 RID: 62996 RVA: 0x00603A76 File Offset: 0x00601C76
			// (set) Token: 0x0600F615 RID: 62997 RVA: 0x00603A7E File Offset: 0x00601C7E
			public DateTime ResponseReceivedTime { get; set; }

			// Token: 0x17004BF4 RID: 19444
			// (get) Token: 0x0600F616 RID: 62998 RVA: 0x00603A87 File Offset: 0x00601C87
			// (set) Token: 0x0600F617 RID: 62999 RVA: 0x00603A8F File Offset: 0x00601C8F
			public string WnsChannel { get; set; }

			// Token: 0x17004BF5 RID: 19445
			// (get) Token: 0x0600F618 RID: 63000 RVA: 0x00603A98 File Offset: 0x00601C98
			// (set) Token: 0x0600F619 RID: 63001 RVA: 0x00603AA0 File Offset: 0x00601CA0
			public HttpWebRequest WebRequest { get; set; }

			// Token: 0x17004BF6 RID: 19446
			// (get) Token: 0x0600F61A RID: 63002 RVA: 0x00603AA9 File Offset: 0x00601CA9
			// (set) Token: 0x0600F61B RID: 63003 RVA: 0x00603AB1 File Offset: 0x00601CB1
			public IAsyncResult Result { get; set; }

			// Token: 0x17004BF7 RID: 19447
			// (get) Token: 0x0600F61C RID: 63004 RVA: 0x00603ABA File Offset: 0x00601CBA
			// (set) Token: 0x0600F61D RID: 63005 RVA: 0x00603AC2 File Offset: 0x00601CC2
			public HttpStatusCode Status { get; set; }

			// Token: 0x17004BF8 RID: 19448
			// (get) Token: 0x0600F61E RID: 63006 RVA: 0x00603ACB File Offset: 0x00601CCB
			// (set) Token: 0x0600F61F RID: 63007 RVA: 0x00603AD3 File Offset: 0x00601CD3
			public WebExceptionStatus WebExceptionStatus { get; set; }

			// Token: 0x17004BF9 RID: 19449
			// (get) Token: 0x0600F620 RID: 63008 RVA: 0x00603ADC File Offset: 0x00601CDC
			// (set) Token: 0x0600F621 RID: 63009 RVA: 0x00603AE4 File Offset: 0x00601CE4
			public NameValueCollection WnsResponseHeaders { get; set; }

			// Token: 0x17004BFA RID: 19450
			// (get) Token: 0x0600F622 RID: 63010 RVA: 0x00603AED File Offset: 0x00601CED
			// (set) Token: 0x0600F623 RID: 63011 RVA: 0x00603AF5 File Offset: 0x00601CF5
			public bool Error { get; set; }

			// Token: 0x17004BFB RID: 19451
			// (get) Token: 0x0600F624 RID: 63012 RVA: 0x00603AFE File Offset: 0x00601CFE
			// (set) Token: 0x0600F625 RID: 63013 RVA: 0x00603B06 File Offset: 0x00601D06
			public uint AuthFailureRetryCount { get; set; }

			// Token: 0x17004BFC RID: 19452
			// (get) Token: 0x0600F626 RID: 63014 RVA: 0x00603B0F File Offset: 0x00601D0F
			// (set) Token: 0x0600F627 RID: 63015 RVA: 0x00603B17 File Offset: 0x00601D17
			public uint ConnectionFailureRetryCount { get; set; }

			// Token: 0x17004BFD RID: 19453
			// (get) Token: 0x0600F628 RID: 63016 RVA: 0x00603B20 File Offset: 0x00601D20
			// (set) Token: 0x0600F629 RID: 63017 RVA: 0x00603B28 File Offset: 0x00601D28
			public uint ChannelThrottleTimeout { get; set; }

			// Token: 0x17004BFE RID: 19454
			// (get) Token: 0x0600F62A RID: 63018 RVA: 0x00603B31 File Offset: 0x00601D31
			// (set) Token: 0x0600F62B RID: 63019 RVA: 0x00603B39 File Offset: 0x00601D39
			public string AccessToken { get; set; }

			// Token: 0x17004BFF RID: 19455
			// (get) Token: 0x0600F62C RID: 63020 RVA: 0x00603B42 File Offset: 0x00601D42
			// (set) Token: 0x0600F62D RID: 63021 RVA: 0x00603B4A File Offset: 0x00601D4A
			public SPWnsNotifcationMgr.WnsRequestSendReceiveStatus RequestSendReceiveStatus { get; set; }

			// Token: 0x17004C00 RID: 19456
			// (get) Token: 0x0600F62E RID: 63022 RVA: 0x00603B53 File Offset: 0x00601D53
			// (set) Token: 0x0600F62F RID: 63023 RVA: 0x00603B5B File Offset: 0x00601D5B
			public Guid CorrelationId { get; set; }

			// Token: 0x17004C01 RID: 19457
			// (get) Token: 0x0600F630 RID: 63024 RVA: 0x00603B64 File Offset: 0x00601D64
			// (set) Token: 0x0600F631 RID: 63025 RVA: 0x00603B6C File Offset: 0x00601D6C
			public WnsReasonCode ReasonCode { get; set; }

			// Token: 0x17004C02 RID: 19458
			// (get) Token: 0x0600F632 RID: 63026 RVA: 0x00603B75 File Offset: 0x00601D75
			public TimeSpan Latency
			{
				get
				{
					return this.ResponseReceivedTime - this.EnqueueTime;
				}
			}

			// Token: 0x17004C03 RID: 19459
			// (get) Token: 0x0600F633 RID: 63027 RVA: 0x00603B88 File Offset: 0x00601D88
			public TimeSpan WnsReponseTime
			{
				get
				{
					if (this.m_requestDurationTimer != null)
					{
						return this.m_requestDurationTimer.Elapsed;
					}
					return TimeSpan.MinValue;
				}
			}

			// Token: 0x17004C04 RID: 19460
			// (get) Token: 0x0600F634 RID: 63028 RVA: 0x00603BA4 File Offset: 0x00601DA4
			public bool CanSendToWnsNow
			{
				get
				{
					return this.DelayToSendSeconds <= 0 || DateTime.UtcNow >= this.EnqueueTime.AddSeconds((double)this.DelayToSendSeconds);
				}
			}

			// Token: 0x17004C05 RID: 19461
			// (get) Token: 0x0600F635 RID: 63029 RVA: 0x00603BDC File Offset: 0x00601DDC
			public TimeSpan DurationToSendToWns
			{
				get
				{
					DateTime dateTime = this.EnqueueTime.AddSeconds((double)this.DelayToSendSeconds);
					return dateTime - DateTime.UtcNow;
				}
			}

			// Token: 0x0600F636 RID: 63030 RVA: 0x00603C0C File Offset: 0x00601E0C
			public override string ToString()
			{
				return string.Format(CultureInfo.InvariantCulture, "[S={0}][L={1}][A={2}][N={3}][R={4}]", new object[]
				{
					this.SiteId.ToString(),
					this.ListId.ToString(),
					this.AlertId.ToString(),
					this.SyncNotificationId ?? string.Empty,
					this.ReasonCode.ToString()
				});
			}

			// Token: 0x0600F637 RID: 63031 RVA: 0x00603C9A File Offset: 0x00601E9A
			public void MarkRequestSent()
			{
				this.m_requestDurationTimer = Stopwatch.StartNew();
			}

			// Token: 0x0600F638 RID: 63032 RVA: 0x00603CA7 File Offset: 0x00601EA7
			public void MarkResponseReceived()
			{
				if (this.m_requestDurationTimer != null)
				{
					this.m_requestDurationTimer.Stop();
				}
				this.ResponseReceivedTime = DateTime.UtcNow;
			}

			// Token: 0x0600F639 RID: 63033 RVA: 0x00603CC7 File Offset: 0x00601EC7
			internal void RestartWaitTimer()
			{
				if (this.m_requestDurationTimer != null)
				{
					this.m_requestDurationTimer.Restart();
				}
			}

			// Token: 0x0600F63A RID: 63034 RVA: 0x00603CDC File Offset: 0x00601EDC
			internal void Reset()
			{
				this.WebRequest = null;
				this.Result = null;
				this.Status = (HttpStatusCode)0;
				this.WebExceptionStatus = WebExceptionStatus.Success;
				this.WnsResponseHeaders = null;
				this.ChannelThrottleTimeout = 0U;
				this.RequestSendReceiveStatus = SPWnsNotifcationMgr.WnsRequestSendReceiveStatus.NotStarted;
				this.Error = false;
			}

			// Token: 0x040098F0 RID: 39152
			private Stopwatch m_requestDurationTimer;
		}
	}
}
