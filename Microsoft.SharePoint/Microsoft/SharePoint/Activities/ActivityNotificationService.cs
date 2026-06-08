using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Interfaces;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000231 RID: 561
	internal class ActivityNotificationService
	{
		// Token: 0x06001D83 RID: 7555 RVA: 0x001C7610 File Offset: 0x001C5810
		private static void Init(ActivityNotificationService ns)
		{
			ns.NotificationMgr = new DefaultNotificationManager();
			ns.KillSwitchNotifications = ActivityNotificationService.killSwitchEmitNotifications;
			ns.TenantContext = new DefaultTenantContext();
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x001C7633 File Offset: 0x001C5833
		internal ActivityNotificationService()
		{
			ActivityNotificationService.Init(this);
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x001C7641 File Offset: 0x001C5841
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x001C7649 File Offset: 0x001C5849
		internal INotificationManager NotificationMgr { get; set; }

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x001C7652 File Offset: 0x001C5852
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x001C765A File Offset: 0x001C585A
		internal IKillSwitch KillSwitchNotifications { get; set; }

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x001C7663 File Offset: 0x001C5863
		// (set) Token: 0x06001D8A RID: 7562 RVA: 0x001C766B File Offset: 0x001C586B
		internal INotificationTenantContext TenantContext { get; set; }

		// Token: 0x06001D8B RID: 7563 RVA: 0x001C7674 File Offset: 0x001C5874
		internal ActivityEvent GetODActivityEventForCommentNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
		{
			bool? flag = activity.GetOutputProperties(SPActivityType.AddComment)("IsReply") as bool?;
			CommentActivityEventBase commentActivityEventBase;
			if (flag != null && flag.Value)
			{
				commentActivityEventBase = new CommentReplyActivityEvent();
			}
			else
			{
				commentActivityEventBase = new CommentActivityEvent();
			}
			this.SetCommonODActivityEventProps(commentActivityEventBase, activity, resource, identity);
			return commentActivityEventBase;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x001C76CC File Offset: 0x001C58CC
		internal ActivityEvent GetODActivityEventForCommentOnItemNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
		{
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem == null)
			{
				return null;
			}
			bool flag = (bool)activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("IsReply");
			CommentActivityEventBase commentActivityEventBase;
			if (flag)
			{
				commentActivityEventBase = new CommentReplyActivityEvent();
				commentActivityEventBase.ParentId = activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentParentId") as string;
			}
			else
			{
				commentActivityEventBase = new CommentActivityEvent();
			}
			this.SetCommonODActivityEventProps(commentActivityEventBase, activity, resource, identity);
			commentActivityEventBase.ContentId = activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentId") as string;
			commentActivityEventBase.SendEmail = true;
			commentActivityEventBase.CommentText = activity.GetOutputProperties(SPActivityType.AddCommentOnItem)("CommentText") as string;
			SPListItem item = activityResourceListItem.Item;
			StorageItemType storageItemType = ActivityNotificationUtils.DeterminStorageItemType(item);
			if (storageItemType == StorageItemType.Page || storageItemType == StorageItemType.News)
			{
				SharepointItem sharepointItem = commentActivityEventBase.Object as SharepointItem;
				sharepointItem.ItemType = storageItemType;
				sharepointItem.SiteId = resource.SiteId;
				sharepointItem.WebId = resource.WebId;
				sharepointItem.Title = resource.Title;
				sharepointItem.WebTemplate = item.Web.WebTemplate;
				sharepointItem.WebTitle = item.Web.Title;
				sharepointItem.SiteGroupId = item.Web.Site.GroupId.ToString();
			}
			return commentActivityEventBase;
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x001C7820 File Offset: 0x001C5A20
		internal ActivityEvent GetODActivityEventForAtMentionNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
		{
			CommentMentionActivityEvent commentMentionActivityEvent = new CommentMentionActivityEvent();
			this.SetCommonODActivityEventProps(commentMentionActivityEvent, activity, resource, identity);
			return commentMentionActivityEvent;
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x001C7840 File Offset: 0x001C5A40
		private void SetCommonODActivityEventProps(CommentActivityEventBase activityEvent, ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
		{
			activityEvent.ActivityId = activity.ActivityId;
			activityEvent.ContentId = activity.InDocContentId;
			activityEvent.NavigationId = activity.InDocNavigationId;
			activityEvent.Actor = identity;
			activityEvent.Object = ActivityNotificationService.GetActivityObject(resource, activity.InDocNavigationId);
			activityEvent.Timestamp = activity.RecordedTime;
			activityEvent.RequestId = ActivityUtils.GenerateUniqueTelemetryId(resource, activity.ActivityId);
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x001C78B0 File Offset: 0x001C5AB0
		internal List<ActivityIdentity> GetODActivityRecipientsForAtMentionNotifications(ISPActivity activity)
		{
			OutputProperties outputProperties = activity.GetOutputProperties(SPActivityType.AddAtMention);
			List<SPUser> list = outputProperties("MentionSPUserMentionees") as List<SPUser>;
			if (list == null)
			{
				return new List<ActivityIdentity>();
			}
			return ActivityNotificationUtils.ConvertSpUsersToODIdentities(list);
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x001C78E8 File Offset: 0x001C5AE8
		internal List<ActivityIdentity> GetODActivityRecipientsForCommentNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity)
		{
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem == null)
			{
				ULS.SendTraceTag(23873303U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Don't have List item, not able to get recent editors list");
				return new List<ActivityIdentity>();
			}
			OutputProperties outputProperties = activity.GetOutputProperties(SPActivityType.AddComment);
			bool? flag = outputProperties("IsReply") as bool?;
			if (flag == null || !flag.Value || SPKillSwitch.IsActivated(ActivityNotificationService.CommentReplySendParticipantsKillSwitchId, "03/28/2018", "CommentReplySendParticipantsKillSwitch"))
			{
				return ActivityNotificationUtils.CreateRecentEditorsRecipientsList(identity, activityResourceListItem.Item);
			}
			List<SPUser> list = outputProperties("CommentSPUserParticipants") as List<SPUser>;
			if (list == null)
			{
				return new List<ActivityIdentity>();
			}
			return ActivityNotificationUtils.ConvertSpUsersToODIdentities(list);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x001C7990 File Offset: 0x001C5B90
		internal List<ActivityIdentity> GetODActivityRecipientsForCommentOnItemNotifications(ISPActivity activity, ActivityResource resource, SharePointIdentity identity, out ActivityIdentity itemAuthorIdentity)
		{
			itemAuthorIdentity = null;
			ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
			if (activityResourceListItem != null)
			{
				return ActivityNotificationUtils.GetRecipientsForCommentsOnItem(activity, identity, activityResourceListItem.Item, out itemAuthorIdentity);
			}
			ULS.SendTraceTag(24470691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Don't have List item, not able to get recipients list");
			return new List<ActivityIdentity>();
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x001C79D8 File Offset: 0x001C5BD8
		public void Notify(ISPActivity activity, ActivityResource resource)
		{
			if (activity == null)
			{
				throw new ArgumentNullException("activity");
			}
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			List<SPActivityType> list = activity.ActivityTypes.ToList<SPActivityType>();
			ActivityIdentity activityIdentity = ActivityNotificationUtils.ODIdentityFromActivityUser(activity.ActorUser);
			SharePointIdentity sharePointIdentity = activityIdentity as SharePointIdentity;
			if (sharePointIdentity == null)
			{
				ULS.SendTraceTag(23873304U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Don't have a SharePoint identity for the actor in notifications");
			}
			else if (!SPKillSwitch.IsActivated(ActivityNotificationService.killswitchTenantId, "9/8/2017", "Provide TenantId for Actor"))
			{
				sharePointIdentity.TenantId = this.TenantContext.GetTenantId();
			}
			Dictionary<ActivityEvent, List<ActivityIdentity>> dictionary = new Dictionary<ActivityEvent, List<ActivityIdentity>>();
			ULS.SendTraceTag(23873305U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Determining Type of Activities to process in current request");
			if (list.Contains(SPActivityType.AddComment))
			{
				ULS.SendTraceTag(23873306U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Processing Comment activity with id {0} in current request", new object[] { activity.ActivityId });
				ActivityEvent odactivityEventForCommentNotifications = this.GetODActivityEventForCommentNotifications(activity, resource, sharePointIdentity);
				List<ActivityIdentity> odactivityRecipientsForCommentNotifications = this.GetODActivityRecipientsForCommentNotifications(activity, resource, sharePointIdentity);
				ULS.SendTraceTag(23873307U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing Comment activityId: {0}. Number of recipients: {1}", new object[] { activity.ActivityId, odactivityRecipientsForCommentNotifications.Count });
				dictionary.Add(odactivityEventForCommentNotifications, odactivityRecipientsForCommentNotifications);
			}
			if (list.Contains(SPActivityType.AddCommentOnItem))
			{
				ActivityEvent odactivityEventForCommentOnItemNotifications = this.GetODActivityEventForCommentOnItemNotifications(activity, resource, sharePointIdentity);
				if (odactivityEventForCommentOnItemNotifications != null)
				{
					ActivityIdentity activityIdentity2;
					List<ActivityIdentity> odactivityRecipientsForCommentOnItemNotifications = this.GetODActivityRecipientsForCommentOnItemNotifications(activity, resource, sharePointIdentity, out activityIdentity2);
					odactivityEventForCommentOnItemNotifications.Object.Creator = activityIdentity2;
					dictionary.Add(odactivityEventForCommentOnItemNotifications, odactivityRecipientsForCommentOnItemNotifications);
				}
			}
			if (activity.ActivityTypes.Contains(SPActivityType.AddAtMention))
			{
				ULS.SendTraceTag(23873308U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Processing Mention activity with id {0} in current request", new object[] { activity.ActivityId });
				ActivityEvent odactivityEventForAtMentionNotifications = this.GetODActivityEventForAtMentionNotifications(activity, resource, sharePointIdentity);
				List<ActivityIdentity> odactivityRecipientsForAtMentionNotifications = this.GetODActivityRecipientsForAtMentionNotifications(activity);
				ULS.SendTraceTag(23873309U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Processing Mention activityId: {0}. Number of recipients: {1}", new object[] { activity.ActivityId, odactivityRecipientsForAtMentionNotifications.Count });
				dictionary.Add(odactivityEventForAtMentionNotifications, odactivityRecipientsForAtMentionNotifications);
			}
			ULS.SendTraceTag(23873310U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Attempting to issue a push notification for activity");
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("NotificationServiceWrapper_SendNotification", TaggingUtilities.ReserveTag(23873311U), TaggingUtilities.ReserveTag(23873312U), TaggingUtilities.ReserveTag(23873313U), SPLogType.Engagement, null))
			{
				SPWeb spweb = null;
				ActivityResourceListItem activityResourceListItem = resource as ActivityResourceListItem;
				if (activityResourceListItem != null)
				{
					spweb = activityResourceListItem.Item.Web;
				}
				foreach (ActivityEvent activityEvent in dictionary.Keys)
				{
					List<ActivityIdentity> list2 = dictionary[activityEvent];
					if (activityEvent != null && list2 != null)
					{
						ULS.SendTraceTag(23873314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting to issue a push notification: activityType = {0}; telemetryId = {1}; recipientCount = {2}", new object[]
						{
							activityEvent.ActivityType.ToString(),
							activityEvent.RequestId,
							list2.Count
						});
						this.NotificationMgr.SendPushNotification(activityEvent, list2, spweb);
						spreliabilityMonitor.Success(null);
						ULS.SendTraceTag(23873315U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "Successfully issued a push notification: activityType = {0}; telemetryId = {1}; recipientCount = {2}", new object[]
						{
							activityEvent.ActivityType.ToString(),
							activityEvent.RequestId,
							list2.Count
						});
						Dictionary<string, object> dictionary2 = new Dictionary<string, object> { { "id", activityEvent.RequestId } };
						SPReliabilityMonitorBase.WriteUsageTag(23873344U, "telemetry id being logged", null, default(Guid), dictionary2, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23873345U), "activityEvent or recipients are null.", null);
						ULS.SendTraceTag(23873346U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to create activityEvent or recipients with id{0}", new object[] { activityEvent.RequestId });
					}
				}
			}
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x001C7E0C File Offset: 0x001C600C
		internal static ActivityObject GetActivityObject(ActivityResource resource, string navigationId)
		{
			SharepointItem sharepointItem = new SharepointItem();
			sharepointItem.Name = resource.Name;
			if (!SPKillSwitch.IsActivated(ActivityNotificationService.killswitchUrl, "8/1/2017", "Fix Path for Url"))
			{
				sharepointItem.Url = resource.FullPath.DecodedUrl;
			}
			else
			{
				sharepointItem.Url = SPResourcePath.Concat(resource.WebPath, resource.Path).DecodedUrl;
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
					text = resource.GetDirectUrl(true);
					if (text == null)
					{
						text = SPHttpUtility.UrlPathEncode(sharepointItem.Url, false);
					}
				}
				sharepointItem.LinkUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "nav", navigationId);
			}
			if (!SPKillSwitch.IsActivated(ActivityNotificationService.killSwitchVersionInUrl, "2/6/2018", "Add notification extensibility containing watermark as URL Parameter for Activity notifications") && resource.BSN != null)
			{
				JObject jobject = new JObject(new JProperty("vt", new JObject(new JProperty("b", resource.BSN.ToString()))));
				string text2 = SPBase64UrlEncoder.Encode(jobject.ToString());
				sharepointItem.LinkUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(sharepointItem.LinkUrl, "ne", text2);
				ULS.SendTraceTag(36455519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "URL in NotificationServiceWrapper: " + sharepointItem.LinkUrl);
			}
			sharepointItem.OfficeType = ActivityNotificationUtils.GetOfficeType(resource.Path.DecodedUrl);
			sharepointItem.WebUrl = resource.WebPath.DecodedUrl;
			sharepointItem.UniqueId = resource.UniqueId;
			sharepointItem.SiteId = resource.SiteId;
			sharepointItem.WebId = resource.WebId;
			if (!SPKillSwitch.IsActivated(ActivityNotificationService.SetItemTypeKillSwitchId, "11/7/2017", "Set item type for activity notifications."))
			{
				sharepointItem.ItemType = ActivityNotificationUtils.GetStorageItemType(resource);
			}
			return sharepointItem;
		}

		// Token: 0x04001410 RID: 5136
		internal const string navigationIdParameter = "nav";

		// Token: 0x04001411 RID: 5137
		internal const string notificationExtensibilityParam = "ne";

		// Token: 0x04001412 RID: 5138
		private static Guid guidKillSwitchEmitNotifications = new Guid("D45C7C39-7997-4422-9BD8-792D0BC9C912");

		// Token: 0x04001413 RID: 5139
		private static IKillSwitch killSwitchEmitNotifications = new DefaultKillSwitch(ActivityNotificationService.guidKillSwitchEmitNotifications, "12/08/2016", "ActivitiesEmitNotifications");

		// Token: 0x04001414 RID: 5140
		private static readonly Guid SetItemTypeKillSwitchId = new Guid("4366B3D4-E6DC-4F4C-8D53-E7BCB3E2455F");

		// Token: 0x04001415 RID: 5141
		private static Guid killSwitchVersionInUrl = new Guid("81A72307-B8DF-4805-BDBC-F5532A75A170");

		// Token: 0x04001416 RID: 5142
		private static readonly Guid CommentReplySendParticipantsKillSwitchId = new Guid("28F36F11-5B84-4F69-B4CE-57464166E2F6");

		// Token: 0x04001417 RID: 5143
		private static readonly Guid killswitchTenantId = new Guid("81DEBE3D-AA79-43EB-9DB7-6085AF855FB0");

		// Token: 0x04001418 RID: 5144
		private static readonly Guid killswitchUrl = new Guid("9ADD8BB6-6988-459B-A372-A286E2C9A03E");
	}
}
