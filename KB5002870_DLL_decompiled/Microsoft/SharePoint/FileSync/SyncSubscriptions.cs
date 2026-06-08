using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileSync;

internal class SyncSubscriptions
{
	internal const string c_strSyncNotificationId = "syncnotificationid";

	internal const string c_strWnsChannel = "wnschannel";

	internal static string GetSubscriptionIdUri(SPList list, string SubscriptionId)
	{
		string strUrl = "_api/SPFileSync/Sync/" + list.ID.ToString("n") + "/Subscription/" + SubscriptionId;
		return list.ParentWeb.Site.MakeFullUrl(strUrl);
	}

	internal static SyncSubscriptionResult Subscribe(SPList list, SyncSubscriptionCreationParameters SyncSubscriptionCreationParams)
	{
		if (list == null || SyncSubscriptionCreationParams == null)
		{
			throw new SyncArgumentNullException();
		}
		if (SyncSubscriptionCreationParams.ScenarioType != SubscriptionScenarioType.SkyDriveFileSync)
		{
			ULS.SendTraceTag(4777284u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: Invalid SyncSubscriptionType: {0}", SyncSubscriptionCreationParams.ScenarioType);
			throw new SyncBadRequestException("Invalid SyncSubscriptionType");
		}
		if (SyncSubscriptionCreationParams.DestinationType != SubscriptionDestinationType.WNS && (!SPWnsConfigurationSettings.UseWebPushFramework || SyncSubscriptionCreationParams.DestinationType != SubscriptionDestinationType.WebPush))
		{
			ULS.SendTraceTag(4777285u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: Invalid SubscriptionDestinationType: {0}", SyncSubscriptionCreationParams.DestinationType);
			throw new SyncBadRequestException("Invalid DestinationType");
		}
		if (SyncSubscriptionCreationParams.ExpirySecs <= 0)
		{
			ULS.SendTraceTag(4777286u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: Invalid ExpirySecs: [{0}]", SyncSubscriptionCreationParams.ExpirySecs);
			throw new SyncBadRequestException("Invalid ExpirySecs");
		}
		if (list.ParentWeb.CurrentUser == null)
		{
			throw new SyncServerException(3035, "Current user cannot be identified");
		}
		SPBasePermissions permissionMask = SPBasePermissions.Open;
		if (!list.DoesUserHavePermissions(permissionMask))
		{
			throw new SyncServerException(3038, "Current user does not have required permissions on the list.");
		}
		if (SyncSubscriptionCreationParams.DestinationType == SubscriptionDestinationType.WebPush)
		{
			SPWebApplication webApplication = list.ParentWeb.Site.WebApplication;
			if (!webApplication.WnsConfigurationSettings.WebPushEnabled)
			{
				ULS.SendTraceTag(24932748u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: WebPush is not enabled");
				throw new SyncServerException(3045, "WebPush is not enabled");
			}
			if (string.IsNullOrEmpty(SyncSubscriptionCreationParams.WebPushAppServerPublicKey))
			{
				ULS.SendTraceTag(24932749u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SyncSubscriptions.Subscribe: WebPushAppServerPublicKey is null or empty.");
				throw new SyncBadRequestException("WebPushAppServerPublicKey is null or empty.");
			}
		}
		Uri channel = new Uri(SyncSubscriptionCreationParams.ChannelUri);
		string text = null;
		DateTime creationTime;
		DateTime expirationTime;
		try
		{
			SPBasePermissions permsAdded = SPBasePermissions.CreateAlerts;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
			{
				text = list.EnsureWnsNotification(channel, SyncSubscriptionCreationParams.SubscriptionId, (uint)Math.Max(1, SyncSubscriptionCreationParams.ExpirySecs / 60 / 60), SyncSubscriptionCreationParams.WebPushAppServerPublicKey, out creationTime, out expirationTime);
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
		string subscriptionIdUri = GetSubscriptionIdUri(list, text);
		SyncSubscriptionResult syncSubscriptionResult = new SyncSubscriptionResult(text, SyncSubscriptionCreationParams.ChannelUri, subscriptionIdUri, SyncSubscriptionCreationParams.ScenarioType, SyncSubscriptionCreationParams.DestinationType, creationTime, expirationTime, SyncSubscriptionCreationParams.ExpirySecs);
		ULS.SendTraceTag(4777288u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.Subscribe: Results SubscriptionId=[{0}], SuscriptionStateTime=[{1}], SuscriptionExpriationTime=[{2}], ChannelUri=[{3}]", syncSubscriptionResult.SubscriptionId, SyncUtils.ToString(creationTime), SyncUtils.ToString(expirationTime), syncSubscriptionResult.ChannelUri);
		return syncSubscriptionResult;
	}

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
		if (!list.GetWnsNotification(SubscriptionId, out var channelUri, out var creationTime, out var expirationTime))
		{
			ULS.SendTraceTag(4777291u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.GetSubscription: Error No Subscription found for SubscriptionId=[{0}]", SubscriptionId);
			throw new SyncResourceNotFoundException("SubscriptionId not found, GetSubscription failed");
		}
		string subscriptionIdUri = GetSubscriptionIdUri(list, SubscriptionId);
		int num = (int)(expirationTime - DateTime.UtcNow).TotalSeconds;
		SyncSubscriptionResult syncSubscriptionResult = new SyncSubscriptionResult(SubscriptionId, channelUri.ToString(), subscriptionIdUri, SubscriptionScenarioType.SkyDriveFileSync, SubscriptionDestinationType.WNS, creationTime, expirationTime, (num >= 0) ? num : 0);
		ULS.SendTraceTag(4777292u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.GetSubscription: Results SubscriptionId=[{0}], SuscriptionStateTime=[{1}], SuscriptionExpriationTime=[{2}], ChannelUri=[{3}]", syncSubscriptionResult.SubscriptionId, SyncUtils.ToString(creationTime), SyncUtils.ToString(expirationTime), syncSubscriptionResult.ChannelUri);
		return syncSubscriptionResult;
	}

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
		SPBasePermissions permsAdded = SPBasePermissions.CreateAlerts;
		bool flag = false;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(permsAdded))
		{
			flag = list.ClearWnsNotification(SubscriptionId, deleteAll);
		}
		if (!flag)
		{
			ULS.SendTraceTag(4777295u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncSubscriptions.UnSubscribe: Failure");
			throw new SyncResourceNotFoundException("Bad SubscriptionId, Unsubscribe failed");
		}
		ULS.SendTraceTag(4777296u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Verbose, "SyncSubscriptions.UnSubscribe: Results =[{0}], SubscriptionId=[{1}],", flag, SubscriptionId);
	}
}
