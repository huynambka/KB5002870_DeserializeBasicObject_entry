using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EDD RID: 7901
	internal static class SPSharingRemindEmailHelper
	{
		// Token: 0x17005ED5 RID: 24277
		// (get) Token: 0x0601395E RID: 80222 RVA: 0x007955BE File Offset: 0x007937BE
		internal static int DaysToSendReminderEmail
		{
			get
			{
				if (!SPRemindSharingEmailJobDefinition.IsRemindSharingEmailDebugFlightEnabled())
				{
					return SPSharingRemindEmailHelper.DefaultDaysToSendReminderEmail;
				}
				if (SPKillSwitch.IsActivated(SPSharingRemindEmailHelper.debugRemindEmailInOneHour, "03/19/2018", "Debug reminder email in one hour."))
				{
					return 0;
				}
				return 3;
			}
		}

		// Token: 0x0601395F RID: 80223 RVA: 0x007955E8 File Offset: 0x007937E8
		internal static void ProcessRemindSharingEmailIfNecessary(Uri url, Guid shareId)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (shareId == Guid.Empty)
			{
				throw new ArgumentNullException("shareId");
			}
			string text = string.Empty;
			text = SPUtility.GetQueryParameterValue(url, "e");
			if (!string.IsNullOrEmpty(text))
			{
				SPSharingRemindEmailHelper.ProcessRemindSharingEmailIfNecessary(text, shareId);
			}
		}

		// Token: 0x06013960 RID: 80224 RVA: 0x00795644 File Offset: 0x00793844
		internal static void ProcessRemindSharingEmailIfNecessary(string eQueryParameterValue, Guid shareId)
		{
			if (string.IsNullOrEmpty(eQueryParameterValue))
			{
				throw new ArgumentNullException("eQueryParameterValue");
			}
			if (shareId == Guid.Empty)
			{
				throw new ArgumentNullException("shareId");
			}
			if (eQueryParameterValue.EndsWith(":origemail") || eQueryParameterValue.EndsWith(":remindemail"))
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveWorkItemForRemindEmail", TaggingUtilities.ReserveTag(36750172U), TaggingUtilities.ReserveTag(36750173U), TaggingUtilities.ReserveTag(36750174U), SPComponentId.Sharing, SPFeatureId.Sharing_Experiment, SPOperationId.Sharing_Experiment_RemoveWorkItemForRemindEmail, SPLogType.Engagement, null))
				{
					try
					{
						if (eQueryParameterValue.EndsWith(":origemail"))
						{
							string clickThroughIdFromQueryParameterValue = SPSharingRemindEmailHelper.GetClickThroughIdFromQueryParameterValue(eQueryParameterValue);
							SPUserEngagement.WriteLog("SharingLinkEmailClicked", new Dictionary<string, object> { 
							{
								"EmailLink",
								"e=" + clickThroughIdFromQueryParameterValue + ":origemail"
							} });
							dictionary.Add("OrigEmailClicked", clickThroughIdFromQueryParameterValue);
							if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Site != null && SPContext.Current.Web.Site.ContentDatabase != null)
							{
								SPWorkItemCollection.DropWorkItemByItemGuid(SPContext.Current.Web.Site.ContentDatabase, SPContext.Current.Web.Site.ID, shareId, SPRemindSharingEmailJobDefinition.SPRemindSharingEmailJobDefinitionWorkItemType, SPSharingRemindEmailHelper.ConvertClickThroughIdToGuid(clickThroughIdFromQueryParameterValue));
								dictionary.Add("Share", shareId);
							}
						}
						else if (eQueryParameterValue.EndsWith(":remindemail"))
						{
							string clickThroughIdFromQueryParameterValue2 = SPSharingRemindEmailHelper.GetClickThroughIdFromQueryParameterValue(eQueryParameterValue);
							dictionary.Add("ReminderEmailClicked", clickThroughIdFromQueryParameterValue2);
							SPUserEngagement.WriteLog("SharingLinkEmailClicked", new Dictionary<string, object> { 
							{
								"EmailLink",
								"e=" + clickThroughIdFromQueryParameterValue2 + ":remindemail"
							} });
						}
						spreliabilityMonitor.Success(dictionary);
					}
					catch (Exception ex)
					{
						dictionary.Add("Exception", ex.ToString());
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36750175U), ex, dictionary);
						throw ex;
					}
				}
			}
		}

		// Token: 0x06013961 RID: 80225 RVA: 0x00795890 File Offset: 0x00793A90
		internal static bool IsRemindEmailExperimentEnabled(SPWeb web, SharingLinkInfo sharingLinkInfo, string sharingLinkUrl, List<SPUser> resolvedUsers, List<string> externalEmails, bool skipCheckClickThroughId = false)
		{
			if (sharingLinkInfo != null && (sharingLinkInfo.ExpirationDateTime == null || sharingLinkInfo.ExpirationDateTime - DateTime.UtcNow > TimeSpan.FromDays((double)SPSharingRemindEmailHelper.DaysToSendReminderEmail)) && web.WebTemplate == "SPSPERS" && SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobAATestFlightEnabled() && sharingLinkInfo.LinkKind != SharingLinkKind.Direct && (skipCheckClickThroughId || SPSharingRemindEmailHelper.IsRequiredQueryParameterExist(sharingLinkUrl, "e")) && SPSharingRemindEmailHelper.IsSingleRecipientNonGroup(resolvedUsers, externalEmails))
			{
				bool flag = false;
				string text;
				return SPKillSwitch.IsActivated(SPSharingRemindEmailHelper.onlyInternalUserKillSwitch, "04/24/2018", "Only enable this experiment for internal user") || !SPSharingRemindEmailHelper.RetrieveUserIdForRemindEmailUserEngagement(resolvedUsers, externalEmails, out text, out flag) || !flag;
			}
			return false;
		}

		// Token: 0x06013962 RID: 80226 RVA: 0x00795980 File Offset: 0x00793B80
		internal static bool RetrieveUserIdForRemindEmailUserEngagement(List<SPUser> resolvedUsers, List<string> externalEmails, out string userId, out bool isExternal)
		{
			userId = string.Empty;
			isExternal = false;
			if (resolvedUsers != null && resolvedUsers.Count == 1)
			{
				isExternal = resolvedUsers[0].IsShareByEmailGuestUser;
				userId = resolvedUsers[0].UserId.NameId;
				return true;
			}
			if (externalEmails != null && externalEmails.Count == 1)
			{
				isExternal = true;
				userId = externalEmails[0];
				return true;
			}
			return false;
		}

		// Token: 0x06013963 RID: 80227 RVA: 0x007959E4 File Offset: 0x00793BE4
		private static bool IsSingleRecipientNonGroup(List<SPUser> resolvedUsers, List<string> externalEmails)
		{
			int num = 0;
			if (resolvedUsers != null)
			{
				num += resolvedUsers.Count;
				if (num == 1 && resolvedUsers[0].IsDomainGroup)
				{
					return false;
				}
			}
			if (externalEmails != null)
			{
				num += externalEmails.Count;
			}
			return num == 1;
		}

		// Token: 0x06013964 RID: 80228 RVA: 0x00795A24 File Offset: 0x00793C24
		private static bool IsRequiredQueryParameterExist(string Url, string queryParam)
		{
			NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(Url);
			return !string.IsNullOrWhiteSpace(paramsFromUrlString.Get(queryParam));
		}

		// Token: 0x06013965 RID: 80229 RVA: 0x00795A48 File Offset: 0x00793C48
		internal static bool AddWorkItemForRemindEmail(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, SPListItem listItem, CultureInfo cultureInfo, SharingLinkInfo sharingLinkInfo, string recipientId, bool isExternalUser, string clickThroughId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddWorkItemForRemindEmail", TaggingUtilities.ReserveTag(36234397U), TaggingUtilities.ReserveTag(36234398U), TaggingUtilities.ReserveTag(36234399U), SPComponentId.Sharing, SPFeatureId.Sharing_Experiment, SPOperationId.Sharing_Experiment_AddWorkItemForRemindEmail, SPLogType.Engagement, null))
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				if (listItem == null)
				{
					throw new ArgumentNullException("listItem");
				}
				if (activityEvent == null)
				{
					throw new ArgumentNullException("activityEvent");
				}
				if (sharingLinkInfo == null)
				{
					throw new ArgumentNullException("sharingLinkInfo");
				}
				if (web.Site == null)
				{
					ULS.SendTraceTag(36234400U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "web.Site should not be null.");
					return false;
				}
				try
				{
					byte[] array = NotificationManager.PrepareBinaryPayload(activityEvent, recipients, new List<string>(), new List<string>());
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					if (cultureInfo != null)
					{
						dictionary.Add("Accept-Language", cultureInfo.Name);
					}
					dictionary["X-WorkItemQueueUrl"] = SPHttpUtility.UrlPathEncode(web.Url, true, true, true);
					MicroServiceWorkItemProperties microServiceWorkItemProperties = new MicroServiceWorkItemProperties("notify", MicroServiceUtilities.RequestType.POST, "api/pushnotifications", dictionary, null);
					microServiceWorkItemProperties.SiteUrl = web.Site.Url;
					if (web.Site != null && web.Site.SiteSubscription != null)
					{
						microServiceWorkItemProperties.SiteSubscriptionId = web.Site.SiteSubscription.Id;
					}
					Guid guid = Guid.NewGuid();
					ULS.SendTraceTag(36234401U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Adding work item id: {0} to the queue url: {1}.", new object[] { guid, web.Url });
					Guid guid2 = Guid.Empty;
					bool flag;
					if (listItem.File != null)
					{
						guid2 = listItem.File.UniqueId;
						flag = false;
					}
					else
					{
						if (listItem.Folder == null)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36762721U), "ListItem is neither file nor folder sharing.", null);
							ULS.SendTraceTag(36762722U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "AddWorkItemForRemindEmail(): ListItem is neither file nor folder sharing.");
							return false;
						}
						guid2 = listItem.Folder.UniqueId;
						flag = true;
					}
					microServiceWorkItemProperties.CustomProperties = new Dictionary<string, object>();
					microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyRecipientId, recipientId);
					microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyIsExternal, isExternalUser);
					microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyClickThroughId, clickThroughId);
					microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyMaxWorkItemInDays, SPSharingRemindEmailHelper.DaysToSendReminderEmail + 1);
					microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyShareableObjectUniqueId, guid2);
					microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyIsFolder, flag);
					DateTime dateTime = DateTime.UtcNow.AddDays((double)SPSharingRemindEmailHelper.DaysToSendReminderEmail);
					web.Site.AddWorkItem(guid, dateTime, SPRemindSharingEmailJobDefinition.SPRemindSharingEmailJobDefinitionWorkItemType, Guid.Empty, new Guid?(web.ID), sharingLinkInfo.ShareId, 0, true, new Guid?(SPSharingRemindEmailHelper.ConvertClickThroughIdToGuid(clickThroughId)), new Guid?(Guid.Empty), (web.CurrentUser != null) ? web.CurrentUser.ID : 0, array, MicroServiceWorkItemPropertiesSerializer.Serialize(microServiceWorkItemProperties), new Guid?(Guid.Empty), true, true, SPAddWorkItemFlags.UniqueByItemGuid);
					spreliabilityMonitor.Success(new Dictionary<string, object>
					{
						{ "Work item id", guid },
						{ "Delivery time", dateTime },
						{ "ClickThrough id", clickThroughId }
					});
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36234402U), ex, null);
					ULS.SendTraceTag(36234403U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "AddWorkItemForRemindEmail() has failed with {0}", new object[] { ex.ToString() });
					return false;
				}
			}
			return true;
		}

		// Token: 0x06013966 RID: 80230 RVA: 0x00795E24 File Offset: 0x00794024
		internal static Guid ConvertClickThroughIdToGuid(string clickThroughId)
		{
			if (string.IsNullOrEmpty(clickThroughId))
			{
				throw new ArgumentNullException("clickThroughId");
			}
			Guid guid;
			if (Guid.TryParse(clickThroughId, out guid))
			{
				return guid;
			}
			byte[] bytes = Encoding.ASCII.GetBytes(clickThroughId);
			if (bytes.Length > 16)
			{
				ULS.SendTraceTag(36459469U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertClickThroughIdToGuid(): Unable to convert click through ID {0} which is larger that 16 bytes to GUID", new object[] { clickThroughId });
			}
			Array.Resize<byte>(ref bytes, 16);
			return new Guid(bytes);
		}

		// Token: 0x06013967 RID: 80231 RVA: 0x00795E94 File Offset: 0x00794094
		internal static string GetClickThroughIdFromQueryParameterValue(string eQueryParameterValue)
		{
			if (string.IsNullOrEmpty(eQueryParameterValue))
			{
				return string.Empty;
			}
			string[] array = eQueryParameterValue.Split(new char[] { ':' });
			if (array.Length == 1)
			{
				return array[0];
			}
			if (array.Length == 2)
			{
				if (array[1] == "origemail" || array[1] == "remindemail")
				{
					return array[0];
				}
				return array[1];
			}
			else
			{
				if (array.Length == 3)
				{
					return array[1];
				}
				throw new NotSupportedException("The e query parameter value is in not supported format.");
			}
		}

		// Token: 0x06013968 RID: 80232 RVA: 0x00795F10 File Offset: 0x00794110
		internal static ShareReminderActivityEvent GetShareReminderActivityEvent(ShareActivityEvent shareEvent, string commentText, string openButtonLink)
		{
			if (shareEvent == null)
			{
				return null;
			}
			return new ShareReminderActivityEvent
			{
				ActivityId = Guid.NewGuid().ToString(),
				AnonymousLinkCreated = shareEvent.AnonymousLinkCreated,
				AttachedObjects = shareEvent.AttachedObjects,
				CoalescedActivityEvents = shareEvent.CoalescedActivityEvents,
				CommentText = commentText,
				CultureName = shareEvent.CultureName,
				ItemCount = shareEvent.ItemCount,
				LinkAccess = shareEvent.LinkAccess,
				Object = shareEvent.Object,
				OpenButtonLink = openButtonLink,
				RequestId = shareEvent.RequestId,
				Role = shareEvent.Role,
				SendEmail = shareEvent.SendEmail,
				Sharees = shareEvent.Sharees,
				SystemEmailRecipient = shareEvent.SystemEmailRecipient,
				TargetType = shareEvent.TargetType,
				Thumbnail = shareEvent.Thumbnail,
				Timestamp = shareEvent.Timestamp,
				Sharer = shareEvent.Actor
			};
		}

		// Token: 0x06013969 RID: 80233 RVA: 0x00796010 File Offset: 0x00794210
		internal static void UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(SPWeb web, SPListItem item, SPUser requestor, string emailCustomMessage, SharingLinkInfo sharingLinkInfo, List<string> externalEmails, ref string sharingLink)
		{
			if (web == null)
			{
				ULS.SendTraceTag(36578652U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument web cannot be null.");
				return;
			}
			if (item == null)
			{
				ULS.SendTraceTag(36578653U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument item cannot be null.");
				return;
			}
			if (requestor == null)
			{
				ULS.SendTraceTag(36578654U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument requestor cannot be null.");
				return;
			}
			if (sharingLinkInfo == null)
			{
				ULS.SendTraceTag(36578655U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument sharingLinkInfo cannot be null.");
				return;
			}
			if (string.IsNullOrEmpty(sharingLink))
			{
				ULS.SendTraceTag(36578656U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument sharingLink cannot be null or empty.");
				return;
			}
			if (!SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, sharingLink, null, externalEmails, true))
			{
				ULS.SendTraceTag(36578657U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). IsRemindEmailExperimentEnabled() returns false.");
				return;
			}
			try
			{
				ShareActivityEvent shareActivityEventInternal = SPSharingEmailHelper.GetShareActivityEventInternal(web, item, sharingLinkInfo.Url, sharingLinkInfo.RequiresPassword);
				SPSharingEmailDataProvider spsharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, null, externalEmails, null, null, item, emailCustomMessage, CultureInfo.CurrentUICulture, sharingLinkInfo, SPShareByLinkHelper.GenerateClickThroughId());
				spsharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEventInternal);
				string text;
				string text2;
				string text3;
				if (SPSharingRemindEmailHelper.UpdateClickthroughQueryParameterIfReminderEmailEnabled(web, sharingLinkInfo, shareActivityEventInternal.OpenButtonLink, null, externalEmails, out text, out text2, out text3))
				{
					sharingLink = text;
					SPSharingRemindEmailHelper.AddWorkItemIfReminderEmailEnabled(web, item, sharingLinkInfo, shareActivityEventInternal, spsharingEmailDataProvider, null, externalEmails, text2, text3, CultureInfo.CurrentUICulture);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36578658U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Failed to update shairng link for reminder email: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0601396A RID: 80234 RVA: 0x00796180 File Offset: 0x00794380
		internal static bool UpdateClickthroughQueryParameterIfReminderEmailEnabled(SPWeb web, SharingLinkInfo sharingLinkInfo, string sharingLink, List<SPUser> resolvedUsers, List<string> externalEmails, out string sharingLinkInInitialEmail, out string sharingLinkInReminderEmail, out string eQueryParamValue)
		{
			string empty;
			eQueryParamValue = (empty = string.Empty);
			string text;
			sharingLinkInReminderEmail = (text = empty);
			sharingLinkInInitialEmail = text;
			if (web == null)
			{
				ULS.SendTraceTag(36578659U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Argument web cannot be null.");
				return false;
			}
			if (sharingLinkInfo == null)
			{
				ULS.SendTraceTag(36578688U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Argument sharingLinkInfo cannot be null.");
				return false;
			}
			if (string.IsNullOrEmpty(sharingLink))
			{
				ULS.SendTraceTag(36578689U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Argument sharingLink cannot be null.");
				return false;
			}
			if (SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, sharingLink, resolvedUsers, externalEmails, false))
			{
				try
				{
					Uri uri = new Uri(sharingLink);
					eQueryParamValue = SPUtility.GetQueryParameterValue(uri, "e");
					sharingLinkInInitialEmail = SPUtility.UpdateQueryParameterValue(uri, "e", eQueryParamValue + ":origemail").AbsoluteUri;
					sharingLinkInReminderEmail = SPUtility.UpdateQueryParameterValue(uri, "e", eQueryParamValue + ":remindemail").AbsoluteUri;
					return true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36578690U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Failed to update shairng link for reminder email: {0}", new object[] { ex.ToString() });
				}
				return false;
			}
			return false;
		}

		// Token: 0x0601396B RID: 80235 RVA: 0x007962A4 File Offset: 0x007944A4
		internal static void AddWorkItemIfReminderEmailEnabled(SPWeb web, SPListItem listItem, SharingLinkInfo sharingLinkInfo, ShareActivityEvent shareEvent, SPSharingEmailDataProvider emailDataProvider, List<SPUser> resolvedUsers, List<string> externalEmails, string sharingLinkInReminderEmail, string eQueryParamValue, CultureInfo emailCultureInfo)
		{
			if (web == null)
			{
				ULS.SendTraceTag(36578691U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument web cannot be null.");
				return;
			}
			if (shareEvent == null)
			{
				ULS.SendTraceTag(36578692U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument shareEvent cannot be null.");
				return;
			}
			if (emailDataProvider == null)
			{
				ULS.SendTraceTag(36578693U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument emailDataProvider cannot be null.");
				return;
			}
			if (string.IsNullOrEmpty(eQueryParamValue))
			{
				ULS.SendTraceTag(36578694U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument eQueryParamValue cannot be empty or null.");
				return;
			}
			if (emailCultureInfo == null)
			{
				ULS.SendTraceTag(36578695U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument emailCultureInfo cannot be null.");
				return;
			}
			if (SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, shareEvent.OpenButtonLink, resolvedUsers, externalEmails, false))
			{
				try
				{
					string empty = string.Empty;
					bool flag = false;
					if (SPSharingRemindEmailHelper.RetrieveUserIdForRemindEmailUserEngagement(resolvedUsers, externalEmails, out empty, out flag) && !string.IsNullOrEmpty(sharingLinkInReminderEmail))
					{
						ShareReminderActivityEvent shareReminderActivityEvent = SPSharingRemindEmailHelper.GetShareReminderActivityEvent(shareEvent, SPResource.GetString(emailCultureInfo, "SharingRemindEmailDefaultMessage", new object[]
						{
							emailDataProvider.SenderFullName,
							SPSharingRemindEmailHelper.DaysToSendReminderEmail
						}), sharingLinkInReminderEmail);
						if (shareReminderActivityEvent == null)
						{
							throw new Exception("Fail to convert share event to share remind event");
						}
						ULS.SendTraceTag(36578696U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Try adding work item for sending remind email.");
						SPShareByLinkHelper.LogPerfTimeToULS("Start-AddWorkItemForRemindEmail");
						if (!SPSharingRemindEmailHelper.AddWorkItemForRemindEmail(shareReminderActivityEvent, emailDataProvider.Recipients, web, listItem, emailCultureInfo, sharingLinkInfo, empty, flag, SPSharingRemindEmailHelper.GetClickThroughIdFromQueryParameterValue(eQueryParamValue)))
						{
							ULS.SendTraceTag(36578697U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Failed to add work item for sending remind email.");
						}
						SPShareByLinkHelper.LogPerfTimeToULS("End-AddWorkItemForRemindEmail");
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36578698U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Failed to add work item for sending reminder email: {0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x0400CC50 RID: 52304
		private static readonly int DefaultDaysToSendReminderEmail = 7;

		// Token: 0x0400CC51 RID: 52305
		private static Guid debugRemindEmailInOneHour = new Guid("24A32AC2-0C01-4CBC-BEBE-7495A00807E9");

		// Token: 0x0400CC52 RID: 52306
		private static Guid onlyInternalUserKillSwitch = new Guid("BA91171A-1584-4331-B421-32287836BB34");
	}
}
