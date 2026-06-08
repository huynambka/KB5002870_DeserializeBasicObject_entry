using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Interfaces;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.Activities;

internal class ActivityNotificationService
{
	internal const string navigationIdParameter = "nav";

	internal const string notificationExtensibilityParam = "ne";

	private static Guid guidKillSwitchEmitNotifications = new Guid("D45C7C39-7997-4422-9BD8-792D0BC9C912");

	private static IKillSwitch killSwitchEmitNotifications = new DefaultKillSwitch(guidKillSwitchEmitNotifications, "12/08/2016", "ActivitiesEmitNotifications");

	private static readonly Guid SetItemTypeKillSwitchId = new Guid("4366B3D4-E6DC-4F4C-8D53-E7BCB3E2455F");

	private static Guid killSwitchVersionInUrl = new Guid("81A72307-B8DF-4805-BDBC-F5532A75A170");

	private static readonly Guid CommentReplySendParticipantsKillSwitchId = new Guid("28F36F11-5B84-4F69-B4CE-57464166E2F6");

	private static readonly Guid killswitchTenantId = new Guid("81DEBE3D-AA79-43EB-9DB7-6085AF855FB0");

	private static readonly Guid killswitchUrl = new Guid("9ADD8BB6-6988-459B-A372-A286E2C9A03E");

	internal INotificationManager NotificationMgr { get; set; }

	internal IKillSwitch KillSwitchNotifications { get; set; }

	internal INotificationTenantContext TenantContext { get; set; }

	private static void Init(ActivityNotificationService ns)
	{
		ns.NotificationMgr = new DefaultNotificationManager();
		ns.KillSwitchNotifications = killSwitchEmitNotifications;
		ns.TenantContext = new DefaultTenantContext();
	}

	internal ActivityNotificationService()
	{
		Init(this);
	}

	internal ActivityEvent GetODActivityEventForCommentNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		CommentActivityEventBase val = null;
		bool? flag = activity.GetOutputProperties(SPActivityType.AddComment)("IsReply") as bool?;
		val = (CommentActivityEventBase)((!flag.HasValue || !flag.Value) ? ((object)new CommentActivityEvent()) : ((object)new CommentReplyActivityEvent()));
		SetCommonODActivityEventProps(val, activity, resource, identity);
		return (ActivityEvent)(object)val;
	}

	internal ActivityEvent GetODActivityEventForCommentOnItemNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Invalid comparison between Unknown and I4
		if (!(resource is ActivityResourceListItem activityResourceListItem))
		{
			return null;
		}
		CommentActivityEventBase val = null;
		if ((bool)activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("IsReply"))
		{
			val = (CommentActivityEventBase)new CommentReplyActivityEvent();
			val.ParentId = activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentParentId") as string;
		}
		else
		{
			val = (CommentActivityEventBase)new CommentActivityEvent();
		}
		SetCommonODActivityEventProps(val, activity, resource, identity);
		val.ContentId = activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentId") as string;
		((ActivityEvent)val).SendEmail = true;
		((ActivityEvent)val).CommentText = activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentText") as string;
		SPListItem item = activityResourceListItem.Item;
		StorageItemType val2 = ActivityNotificationUtils.DeterminStorageItemType(item);
		if ((int)val2 == 7 || (int)val2 == 10)
		{
			ActivityObject obj = ((ActivityEvent)val).Object;
			SharepointItem val3 = (SharepointItem)(object)((obj is SharepointItem) ? obj : null);
			((ActivityObject)val3).ItemType = val2;
			val3.SiteId = resource.SiteId;
			val3.WebId = resource.WebId;
			val3.Title = resource.Title;
			val3.WebTemplate = item.Web.WebTemplate;
			val3.WebTitle = item.Web.Title;
			val3.SiteGroupId = item.Web.Site.GroupId.ToString();
		}
		return (ActivityEvent)(object)val;
	}

	internal ActivityEvent GetODActivityEventForAtMentionNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CommentMentionActivityEvent val = new CommentMentionActivityEvent();
		SetCommonODActivityEventProps((CommentActivityEventBase)(object)val, activity, resource, identity);
		return (ActivityEvent)(object)val;
	}

	private void SetCommonODActivityEventProps(CommentActivityEventBase activityEvent, ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
	{
		((ActivityEvent)activityEvent).ActivityId = activity.ActivityId;
		activityEvent.ContentId = activity.InDocContentId;
		activityEvent.NavigationId = activity.InDocNavigationId;
		((ActivityEvent)activityEvent).Actor = (ActivityIdentity)(object)identity;
		((ActivityEvent)activityEvent).Object = GetActivityObject(resource, activity.InDocNavigationId);
		((ActivityEvent)activityEvent).Timestamp = activity.RecordedTime;
		((ActivityEvent)activityEvent).RequestId = ActivityUtils.GenerateUniqueTelemetryId(resource, activity.ActivityId);
	}

	internal List<ActivityIdentity> GetODActivityRecipientsForAtMentionNotifications(ISPActivity activity)
	{
		OutputProperties outputProperties = activity.GetOutputProperties(SPActivityType.AddAtMention);
		if (!(outputProperties("MentionSPUserMentionees") is List<SPUser> spUser))
		{
			return new List<ActivityIdentity>();
		}
		return ActivityNotificationUtils.ConvertSpUsersToODIdentities(spUser);
	}

	internal List<ActivityIdentity> GetODActivityRecipientsForCommentNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
	{
		if (resource is ActivityResourceListItem activityResourceListItem)
		{
			OutputProperties outputProperties = activity.GetOutputProperties(SPActivityType.AddComment);
			bool? flag = outputProperties("IsReply") as bool?;
			if (flag.HasValue && flag.Value && !SPKillSwitch.IsActivated(CommentReplySendParticipantsKillSwitchId, "03/28/2018", "CommentReplySendParticipantsKillSwitch"))
			{
				if (!(outputProperties("CommentSPUserParticipants") is List<SPUser> spUser))
				{
					return new List<ActivityIdentity>();
				}
				return ActivityNotificationUtils.ConvertSpUsersToODIdentities(spUser);
			}
			return ActivityNotificationUtils.CreateRecentEditorsRecipientsList((AzureAdActivityIdentityBase)(object)identity, activityResourceListItem.Item);
		}
		ULS.SendTraceTag(23873303u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Don't have List item, not able to get recent editors list");
		return new List<ActivityIdentity>();
	}

	internal List<ActivityIdentity> GetODActivityRecipientsForCommentOnItemNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity, out ActivityIdentity itemAuthorIdentity)
	{
		itemAuthorIdentity = null;
		if (resource is ActivityResourceListItem activityResourceListItem)
		{
			return ActivityNotificationUtils.GetRecipientsForCommentsOnItem(activity, (AzureAdActivityIdentityBase)(object)identity, activityResourceListItem.Item, out itemAuthorIdentity);
		}
		ULS.SendTraceTag(24470691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Don't have List item, not able to get recipients list");
		return new List<ActivityIdentity>();
	}

	public void Notify(ISPActivity activity, ActivityResource resource)
	{
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		if (activity == null)
		{
			throw new ArgumentNullException("activity");
		}
		if (resource == null)
		{
			throw new ArgumentNullException("resource");
		}
		List<SPActivityType> list = activity.ActivityTypes.ToList();
		ActivityIdentity val = ActivityNotificationUtils.ODIdentityFromActivityUser(activity.ActorUser);
		SharePointIdentity val2 = (SharePointIdentity)(object)((val is SharePointIdentity) ? val : null);
		if (val2 == null)
		{
			ULS.SendTraceTag(23873304u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Don't have a SharePoint identity for the actor in notifications");
		}
		else if (!SPKillSwitch.IsActivated(killswitchTenantId, "9/8/2017", "Provide TenantId for Actor"))
		{
			((AzureAdActivityIdentityBase)val2).TenantId = TenantContext.GetTenantId();
		}
		Dictionary<ActivityEvent, List<ActivityIdentity>> dictionary = new Dictionary<ActivityEvent, List<ActivityIdentity>>();
		ULS.SendTraceTag(23873305u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Determining Type of Activities to process in current request");
		if (list.Contains(SPActivityType.AddComment))
		{
			ULS.SendTraceTag(23873306u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Processing Comment activity with id {0} in current request", activity.ActivityId);
			ActivityEvent oDActivityEventForCommentNotifications = GetODActivityEventForCommentNotifications(activity, resource, val2);
			List<ActivityIdentity> oDActivityRecipientsForCommentNotifications = GetODActivityRecipientsForCommentNotifications(activity, resource, val2);
			ULS.SendTraceTag(23873307u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing Comment activityId: {0}. Number of recipients: {1}", activity.ActivityId, oDActivityRecipientsForCommentNotifications.Count);
			dictionary.Add(oDActivityEventForCommentNotifications, oDActivityRecipientsForCommentNotifications);
		}
		if (list.Contains(SPActivityType.AddCommentOnItem))
		{
			ActivityEvent oDActivityEventForCommentOnItemNotifications = GetODActivityEventForCommentOnItemNotifications(activity, resource, val2);
			if (oDActivityEventForCommentOnItemNotifications != null)
			{
				ActivityIdentity itemAuthorIdentity;
				List<ActivityIdentity> oDActivityRecipientsForCommentOnItemNotifications = GetODActivityRecipientsForCommentOnItemNotifications(activity, resource, val2, out itemAuthorIdentity);
				oDActivityEventForCommentOnItemNotifications.Object.Creator = itemAuthorIdentity;
				dictionary.Add(oDActivityEventForCommentOnItemNotifications, oDActivityRecipientsForCommentOnItemNotifications);
			}
		}
		if (activity.ActivityTypes.Contains(SPActivityType.AddAtMention))
		{
			ULS.SendTraceTag(23873308u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Processing Mention activity with id {0} in current request", activity.ActivityId);
			ActivityEvent oDActivityEventForAtMentionNotifications = GetODActivityEventForAtMentionNotifications(activity, resource, val2);
			List<ActivityIdentity> oDActivityRecipientsForAtMentionNotifications = GetODActivityRecipientsForAtMentionNotifications(activity);
			ULS.SendTraceTag(23873309u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing Mention activityId: {0}. Number of recipients: {1}", activity.ActivityId, oDActivityRecipientsForAtMentionNotifications.Count);
			dictionary.Add(oDActivityEventForAtMentionNotifications, oDActivityRecipientsForAtMentionNotifications);
		}
		ULS.SendTraceTag(23873310u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Attempting to issue a push notification for activity");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("NotificationServiceWrapper_SendNotification", TaggingUtilities.ReserveTag(23873311u), TaggingUtilities.ReserveTag(23873312u), TaggingUtilities.ReserveTag(23873313u));
		SPWeb web = null;
		if (resource is ActivityResourceListItem activityResourceListItem)
		{
			web = activityResourceListItem.Item.Web;
		}
		foreach (ActivityEvent key in dictionary.Keys)
		{
			List<ActivityIdentity> list2 = dictionary[key];
			if (key != null && list2 != null)
			{
				ULS.SendTraceTag(23873314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to issue a push notification: activityType = {0}; telemetryId = {1}; recipientCount = {2}", ((object)key.ActivityType).ToString(), key.RequestId, list2.Count);
				NotificationMgr.SendPushNotification(key, list2, web);
				sPReliabilityMonitor.Success();
				ULS.SendTraceTag(23873315u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Successfully issued a push notification: activityType = {0}; telemetryId = {1}; recipientCount = {2}", ((object)key.ActivityType).ToString(), key.RequestId, list2.Count);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("id", key.RequestId);
				Dictionary<string, object> properties = dictionary2;
				SPReliabilityMonitorBase.WriteUsageTag(23873344u, "telemetry id being logged", null, default(Guid), properties);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23873345u), "activityEvent or recipients are null.");
				ULS.SendTraceTag(23873346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to create activityEvent or recipients with id{0}", key.RequestId);
			}
		}
	}

	internal static ActivityObject GetActivityObject(ActivityResource resource, string navigationId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		SharepointItem val = new SharepointItem();
		((ActivityObject)val).Name = resource.Name;
		if (!SPKillSwitch.IsActivated(killswitchUrl, "8/1/2017", "Fix Path for Url"))
		{
			((ActivityObject)val).Url = resource.FullPath.DecodedUrl;
		}
		else
		{
			((ActivityObject)val).Url = SPResourcePath.Concat(resource.WebPath, resource.Path).DecodedUrl;
		}
		if (navigationId != null)
		{
			Uri linkingUri = resource.LinkingUri;
			string text;
			if (linkingUri != null)
			{
				text = linkingUri.AbsoluteUri;
			}
			else
			{
				text = resource.GetDirectUrl(encode: true);
				if (text == null)
				{
					text = SPHttpUtility.UrlPathEncode(((ActivityObject)val).Url, allowHashParameter: false);
				}
			}
			val.LinkUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "nav", navigationId);
		}
		if (!SPKillSwitch.IsActivated(killSwitchVersionInUrl, "2/6/2018", "Add notification extensibility containing watermark as URL Parameter for Activity notifications") && resource.BSN.HasValue)
		{
			JObject val2 = new JObject((object)new JProperty("vt", (object)new JObject((object)new JProperty("b", (object)resource.BSN.ToString()))));
			string value = SPBase64UrlEncoder.Encode(((object)val2).ToString());
			val.LinkUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(val.LinkUrl, "ne", value);
			ULS.SendTraceTag(36455519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "URL in NotificationServiceWrapper: " + val.LinkUrl);
		}
		((ActivityObject)val).OfficeType = ActivityNotificationUtils.GetOfficeType(resource.Path.DecodedUrl);
		val.WebUrl = resource.WebPath.DecodedUrl;
		val.UniqueId = resource.UniqueId;
		val.SiteId = resource.SiteId;
		val.WebId = resource.WebId;
		if (!SPKillSwitch.IsActivated(SetItemTypeKillSwitchId, "11/7/2017", "Set item type for activity notifications."))
		{
			((ActivityObject)val).ItemType = ActivityNotificationUtils.GetStorageItemType(resource);
		}
		return (ActivityObject)(object)val;
	}
}
