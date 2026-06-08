using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003455 RID: 13397
	internal class SyncSubscriptions
	{
		// Token: 0x0601F3CD RID: 127949 RVA: 0x00ABED0C File Offset: 0x00ABCF0C
		internal static string GetSubscriptionIdUri(SPList list, string SubscriptionId)
		{
			string text = "_api/SPFileSync/Sync/" + list.ID.ToString("n") + "/Subscription/" + SubscriptionId;
			return list.ParentWeb.Site.MakeFullUrl(text);
		}

		// Token: 0x0601F3CE RID: 127950 RVA: 0x00ABED50 File Offset: 0x00ABCF50
		internal static SyncSubscriptionResult Subscribe(SPList list, SyncSubscriptionCreationParameters SyncSubscriptionCreationParams)
		{
			if (list == null || SyncSubscriptionCreationParams == null)
			{
				throw new SyncArgumentNullException();
			}
			if (SyncSubscriptionCreationParams.ScenarioType != SubscriptionScenarioType.SkyDriveFileSync)
			{
				ULS.SendTraceTag(4777284U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: Invalid SyncSubscriptionType: {0}", new object[] { SyncSubscriptionCreationParams.ScenarioType });
				throw new SyncBadRequestException("Invalid SyncSubscriptionType");
			}
			if (SyncSubscriptionCreationParams.DestinationType != SubscriptionDestinationType.WNS && (!SPWnsConfigurationSettings.UseWebPushFramework || SyncSubscriptionCreationParams.DestinationType != SubscriptionDestinationType.WebPush))
			{
				ULS.SendTraceTag(4777285U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: Invalid SubscriptionDestinationType: {0}", new object[] { SyncSubscriptionCreationParams.DestinationType });
				throw new SyncBadRequestException("Invalid DestinationType");
			}
			if (SyncSubscriptionCreationParams.ExpirySecs <= 0)
			{
				ULS.SendTraceTag(4777286U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: Invalid ExpirySecs: [{0}]", new object[] { SyncSubscriptionCreationParams.ExpirySecs });
				throw new SyncBadRequestException("Invalid ExpirySecs");
			}
			if (list.ParentWeb.CurrentUser == null)
			{
				throw new SyncServerException(3035, "Current user cannot be identified");
			}
			SPBasePermissions spbasePermissions = SPBasePermissions.Open;
			if (!list.DoesUserHavePermissions(spbasePermissions))
			{
				throw new SyncServerException(3038, "Current user does not have required permissions on the list.");
			}
			if (SyncSubscriptionCreationParams.DestinationType == SubscriptionDestinationType.WebPush)
			{
				SPWebApplication webApplication = list.ParentWeb.Site.WebApplication;
				if (!webApplication.WnsConfigurationSettings.WebPushEnabled)
				{
					ULS.SendTraceTag(24932748U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: WebPush is not enabled");
					throw new SyncServerException(3045, "WebPush is not enabled");
				}
				if (string.IsNullOrEmpty(SyncSubscriptionCreationParams.WebPushAppServerPublicKey))
				{
					ULS.SendTraceTag(24932749U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: WebPushAppServerPublicKey is null or empty.");
					throw new SyncBadRequestException("WebPushAppServerPublicKey is null or empty.");
				}
			}
			Uri uri = new Uri(SyncSubscriptionCreationParams.ChannelUri);
			string text = null;
			DateTime dateTime;
			DateTime dateTime2;
			try
			{
				SPBasePermissions spbasePermissions2 = SPBasePermissions.CreateAlerts;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions2))
				{
					text = list.EnsureWnsNotification(uri, SyncSubscriptionCreationParams.SubscriptionId, (uint)Math.Max(1, SyncSubscriptionCreationParams.ExpirySecs / 60 / 60), SyncSubscriptionCreationParams.WebPushAppServerPublicKey, out dateTime, out dateTime2);
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2147024860)
				{
					throw new SyncServerException(3036, ex);
				}
				if (ex.ErrorCode == -2130575127)
				{
					throw new SyncServerException(3044, ex);
				}
				throw;
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new SyncServerException("Missing SubscriptionId");
			}
			string subscriptionIdUri = SyncSubscriptions.GetSubscriptionIdUri(list, text);
			SyncSubscriptionResult syncSubscriptionResult = new SyncSubscriptionResult(text, SyncSubscriptionCreationParams.ChannelUri, subscriptionIdUri, SyncSubscriptionCreationParams.ScenarioType, SyncSubscriptionCreationParams.DestinationType, dateTime, dateTime2, SyncSubscriptionCreationParams.ExpirySecs);
			ULS.SendTraceTag(4777288U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.Subscribe: Results SubscriptionId=[{0}], SuscriptionStateTime=[{1}], SuscriptionExpriationTime=[{2}], ChannelUri=[{3}]", new object[]
			{
				syncSubscriptionResult.SubscriptionId,
				SyncUtils.ToString(dateTime, "O"),
				SyncUtils.ToString(dateTime2, "O"),
				syncSubscriptionResult.ChannelUri
			});
			return syncSubscriptionResult;
		}

		// Token: 0x0601F3CF RID: 127951 RVA: 0x00ABF054 File Offset: 0x00ABD254
		internal static SyncSubscriptionResult GetSubscription(SPList list, string SubscriptionId)
		{
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			if (string.IsNullOrEmpty(SubscriptionId))
			{
				throw new SyncArgumentNullException("SubscriptionId");
			}
			Uri uri;
			DateTime dateTime;
			DateTime dateTime2;
			if (!list.GetWnsNotification(SubscriptionId, out uri, out dateTime, out dateTime2))
			{
				ULS.SendTraceTag(4777291U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.GetSubscription: Error No Subscription found for SubscriptionId=[{0}]", new object[] { SubscriptionId });
				throw new SyncResourceNotFoundException("SubscriptionId not found, GetSubscription failed");
			}
			string subscriptionIdUri = SyncSubscriptions.GetSubscriptionIdUri(list, SubscriptionId);
			int num = (int)(dateTime2 - DateTime.UtcNow).TotalSeconds;
			SyncSubscriptionResult syncSubscriptionResult = new SyncSubscriptionResult(SubscriptionId, uri.ToString(), subscriptionIdUri, SubscriptionScenarioType.SkyDriveFileSync, SubscriptionDestinationType.WNS, dateTime, dateTime2, (num < 0) ? 0 : num);
			ULS.SendTraceTag(4777292U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.GetSubscription: Results SubscriptionId=[{0}], SuscriptionStateTime=[{1}], SuscriptionExpriationTime=[{2}], ChannelUri=[{3}]", new object[]
			{
				syncSubscriptionResult.SubscriptionId,
				SyncUtils.ToString(dateTime, "O"),
				SyncUtils.ToString(dateTime2, "O"),
				syncSubscriptionResult.ChannelUri
			});
			return syncSubscriptionResult;
		}

		// Token: 0x0601F3D0 RID: 127952 RVA: 0x00ABF154 File Offset: 0x00ABD354
		internal static void UnSubscribe(SPList list, string SubscriptionId, bool deleteAll)
		{
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			if (string.IsNullOrEmpty(SubscriptionId))
			{
				throw new SyncArgumentNullException("SubscriptionId");
			}
			if (!list.DoesUserHavePermissions(SPBasePermissions.Open))
			{
				throw new SyncServerException(3038, "Current user does not have required permissions on the list.");
			}
			SPBasePermissions spbasePermissions = SPBasePermissions.CreateAlerts;
			bool flag = false;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(spbasePermissions))
			{
				flag = list.ClearWnsNotification(SubscriptionId, deleteAll);
			}
			if (!flag)
			{
				ULS.SendTraceTag(4777295U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncSubscriptions.UnSubscribe: Failure");
				throw new SyncResourceNotFoundException("Bad SubscriptionId, Unsubscribe failed");
			}
			ULS.SendTraceTag(4777296U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.UnSubscribe: Results =[{0}], SubscriptionId=[{1}],", new object[] { flag, SubscriptionId });
		}

		// Token: 0x04019B15 RID: 105237
		internal const string c_strSyncNotificationId = "syncnotificationid";

		// Token: 0x04019B16 RID: 105238
		internal const string c_strWnsChannel = "wnschannel";
	}
}
