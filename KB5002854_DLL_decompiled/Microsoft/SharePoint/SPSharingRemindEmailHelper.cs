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

namespace Microsoft.SharePoint;

internal static class SPSharingRemindEmailHelper
{
	private static readonly int DefaultDaysToSendReminderEmail = 7;

	private static Guid debugRemindEmailInOneHour = new Guid("24A32AC2-0C01-4CBC-BEBE-7495A00807E9");

	private static Guid onlyInternalUserKillSwitch = new Guid("BA91171A-1584-4331-B421-32287836BB34");

	internal static int DaysToSendReminderEmail
	{
		get
		{
			if (SPRemindSharingEmailJobDefinition.IsRemindSharingEmailDebugFlightEnabled())
			{
				if (SPKillSwitch.IsActivated(debugRemindEmailInOneHour, "03/19/2018", "Debug reminder email in one hour."))
				{
					return 0;
				}
				return 3;
			}
			return DefaultDaysToSendReminderEmail;
		}
	}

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
		string empty = string.Empty;
		empty = SPUtility.GetQueryParameterValue(url, "e");
		if (!string.IsNullOrEmpty(empty))
		{
			ProcessRemindSharingEmailIfNecessary(empty, shareId);
		}
	}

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
		if (!eQueryParameterValue.EndsWith(":origemail") && !eQueryParameterValue.EndsWith(":remindemail"))
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveWorkItemForRemindEmail", TaggingUtilities.ReserveTag(36750172u), TaggingUtilities.ReserveTag(36750173u), TaggingUtilities.ReserveTag(36750174u), SPComponentId.Sharing, SPFeatureId.Sharing_Experiment, SPOperationId.Sharing_Experiment_RemoveWorkItemForRemindEmail);
		try
		{
			if (eQueryParameterValue.EndsWith(":origemail"))
			{
				string clickThroughIdFromQueryParameterValue = GetClickThroughIdFromQueryParameterValue(eQueryParameterValue);
				SPUserEngagement.WriteLog("SharingLinkEmailClicked", new Dictionary<string, object> { 
				{
					"EmailLink",
					"e=" + clickThroughIdFromQueryParameterValue + ":origemail"
				} });
				dictionary.Add("OrigEmailClicked", clickThroughIdFromQueryParameterValue);
				if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Site != null && SPContext.Current.Web.Site.ContentDatabase != null)
				{
					SPWorkItemCollection.DropWorkItemByItemGuid(SPContext.Current.Web.Site.ContentDatabase, SPContext.Current.Web.Site.ID, shareId, SPRemindSharingEmailJobDefinition.SPRemindSharingEmailJobDefinitionWorkItemType, ConvertClickThroughIdToGuid(clickThroughIdFromQueryParameterValue));
					dictionary.Add("Share", shareId);
				}
			}
			else if (eQueryParameterValue.EndsWith(":remindemail"))
			{
				string clickThroughIdFromQueryParameterValue2 = GetClickThroughIdFromQueryParameterValue(eQueryParameterValue);
				dictionary.Add("ReminderEmailClicked", clickThroughIdFromQueryParameterValue2);
				SPUserEngagement.WriteLog("SharingLinkEmailClicked", new Dictionary<string, object> { 
				{
					"EmailLink",
					"e=" + clickThroughIdFromQueryParameterValue2 + ":remindemail"
				} });
			}
			sPReliabilityMonitor.Success(dictionary);
		}
		catch (Exception ex)
		{
			dictionary.Add("Exception", ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36750175u), ex, dictionary);
			throw ex;
		}
	}

	internal static bool IsRemindEmailExperimentEnabled(SPWeb web, SharingLinkInfo sharingLinkInfo, string sharingLinkUrl, List<SPUser> resolvedUsers, List<string> externalEmails, bool skipCheckClickThroughId = false)
	{
		if (sharingLinkInfo != null && (!sharingLinkInfo.ExpirationDateTime.HasValue || sharingLinkInfo.ExpirationDateTime - DateTime.UtcNow > TimeSpan.FromDays(DaysToSendReminderEmail)) && web.WebTemplate == "SPSPERS" && SPRemindSharingEmailJobDefinition.IsRemindSharingEmailTimerJobAATestFlightEnabled() && sharingLinkInfo.LinkKind != SharingLinkKind.Direct && (skipCheckClickThroughId || IsRequiredQueryParameterExist(sharingLinkUrl, "e")) && IsSingleRecipientNonGroup(resolvedUsers, externalEmails))
		{
			bool isExternal = false;
			if (!SPKillSwitch.IsActivated(onlyInternalUserKillSwitch, "04/24/2018", "Only enable this experiment for internal user") && RetrieveUserIdForRemindEmailUserEngagement(resolvedUsers, externalEmails, out var _, out isExternal))
			{
				return !isExternal;
			}
			return true;
		}
		return false;
	}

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

	private static bool IsRequiredQueryParameterExist(string Url, string queryParam)
	{
		NameValueCollection paramsFromUrlString = SPUtility.GetParamsFromUrlString(Url);
		return !string.IsNullOrWhiteSpace(paramsFromUrlString.Get(queryParam));
	}

	internal static bool AddWorkItemForRemindEmail(ActivityEvent activityEvent, List<ActivityIdentity> recipients, SPWeb web, SPListItem listItem, CultureInfo cultureInfo, SharingLinkInfo sharingLinkInfo, string recipientId, bool isExternalUser, string clickThroughId)
	{
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddWorkItemForRemindEmail", TaggingUtilities.ReserveTag(36234397u), TaggingUtilities.ReserveTag(36234398u), TaggingUtilities.ReserveTag(36234399u), SPComponentId.Sharing, SPFeatureId.Sharing_Experiment, SPOperationId.Sharing_Experiment_AddWorkItemForRemindEmail))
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
				ULS.SendTraceTag(36234400u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "web.Site should not be null.");
				return false;
			}
			try
			{
				byte[] rgbBinaryPayload = NotificationManager.PrepareBinaryPayload(activityEvent, recipients, new List<string>(), new List<string>());
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				if (cultureInfo != null)
				{
					dictionary.Add("Accept-Language", cultureInfo.Name);
				}
				dictionary["X-WorkItemQueueUrl"] = SPHttpUtility.UrlPathEncode(web.Url, allowHashParameter: true, encodeUnicodeCharacters: true, rfcCompliant: true);
				MicroServiceWorkItemProperties microServiceWorkItemProperties = new MicroServiceWorkItemProperties("notify", MicroServiceUtilities.RequestType.POST, "api/pushnotifications", dictionary);
				microServiceWorkItemProperties.SiteUrl = web.Site.Url;
				if (web.Site != null && web.Site.SiteSubscription != null)
				{
					microServiceWorkItemProperties.SiteSubscriptionId = web.Site.SiteSubscription.Id;
				}
				Guid guid = Guid.NewGuid();
				ULS.SendTraceTag(36234401u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Adding work item id: {0} to the queue url: {1}.", guid, web.Url);
				Guid empty = Guid.Empty;
				bool flag = false;
				if (listItem.File != null)
				{
					empty = listItem.File.UniqueId;
					flag = false;
				}
				else
				{
					if (listItem.Folder == null)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36762721u), "ListItem is neither file nor folder sharing.");
						ULS.SendTraceTag(36762722u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "AddWorkItemForRemindEmail(): ListItem is neither file nor folder sharing.");
						return false;
					}
					empty = listItem.Folder.UniqueId;
					flag = true;
				}
				microServiceWorkItemProperties.CustomProperties = new Dictionary<string, object>();
				microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyRecipientId, recipientId);
				microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyIsExternal, isExternalUser);
				microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyClickThroughId, clickThroughId);
				microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyMaxWorkItemInDays, DaysToSendReminderEmail + 1);
				microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyShareableObjectUniqueId, empty);
				microServiceWorkItemProperties.CustomProperties.Add(SPRemindSharingEmailJobDefinition.RemindEmailPropertyIsFolder, flag);
				DateTime dateTime = DateTime.UtcNow.AddDays(DaysToSendReminderEmail);
				web.Site.AddWorkItem(guid, dateTime, SPRemindSharingEmailJobDefinition.SPRemindSharingEmailJobDefinitionWorkItemType, Guid.Empty, web.ID, sharingLinkInfo.ShareId, 0, fSetWebId: true, ConvertClickThroughIdToGuid(clickThroughId), Guid.Empty, (web.CurrentUser != null) ? web.CurrentUser.ID : 0, rgbBinaryPayload, MicroServiceWorkItemPropertiesSerializer.Serialize(microServiceWorkItemProperties), Guid.Empty, useExponentialRetryBackOff: true, noAdminCheck: true, SPAddWorkItemFlags.UniqueByItemGuid);
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("Work item id", guid);
				dictionary2.Add("Delivery time", dateTime);
				dictionary2.Add("ClickThrough id", clickThroughId);
				sPReliabilityMonitor.Success(dictionary2);
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36234402u), ex);
				ULS.SendTraceTag(36234403u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "AddWorkItemForRemindEmail() has failed with {0}", ex.ToString());
				return false;
			}
		}
		return true;
	}

	internal static Guid ConvertClickThroughIdToGuid(string clickThroughId)
	{
		if (string.IsNullOrEmpty(clickThroughId))
		{
			throw new ArgumentNullException("clickThroughId");
		}
		if (Guid.TryParse(clickThroughId, out var result))
		{
			return result;
		}
		byte[] array = Encoding.ASCII.GetBytes(clickThroughId);
		if (array.Length > 16)
		{
			ULS.SendTraceTag(36459469u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ConvertClickThroughIdToGuid(): Unable to convert click through ID {0} which is larger that 16 bytes to GUID", clickThroughId);
		}
		Array.Resize(ref array, 16);
		return new Guid(array);
	}

	internal static string GetClickThroughIdFromQueryParameterValue(string eQueryParameterValue)
	{
		if (string.IsNullOrEmpty(eQueryParameterValue))
		{
			return string.Empty;
		}
		string[] array = eQueryParameterValue.Split(':');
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
		if (array.Length == 3)
		{
			return array[1];
		}
		throw new NotSupportedException("The e query parameter value is in not supported format.");
	}

	internal static ShareReminderActivityEvent GetShareReminderActivityEvent(ShareActivityEvent shareEvent, string commentText, string openButtonLink)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		if (shareEvent == null)
		{
			return null;
		}
		ShareReminderActivityEvent val = new ShareReminderActivityEvent();
		((ActivityEvent)val).ActivityId = Guid.NewGuid().ToString();
		((ShareActivityEvent)val).AnonymousLinkCreated = shareEvent.AnonymousLinkCreated;
		((ShareActivityEvent)val).AttachedObjects = shareEvent.AttachedObjects;
		((ActivityEvent)val).CoalescedActivityEvents = ((ActivityEvent)shareEvent).CoalescedActivityEvents;
		((ActivityEvent)val).CommentText = commentText;
		((ActivityEvent)val).CultureName = ((ActivityEvent)shareEvent).CultureName;
		((ShareActivityEvent)val).ItemCount = shareEvent.ItemCount;
		((ShareActivityEvent)val).LinkAccess = shareEvent.LinkAccess;
		((ActivityEvent)val).Object = ((ActivityEvent)shareEvent).Object;
		((ShareActivityEvent)val).OpenButtonLink = openButtonLink;
		((ActivityEvent)val).RequestId = ((ActivityEvent)shareEvent).RequestId;
		((ShareActivityEvent)val).Role = shareEvent.Role;
		((ActivityEvent)val).SendEmail = ((ActivityEvent)shareEvent).SendEmail;
		((ShareActivityEvent)val).Sharees = shareEvent.Sharees;
		((ActivityEvent)val).SystemEmailRecipient = ((ActivityEvent)shareEvent).SystemEmailRecipient;
		((ShareActivityEvent)val).TargetType = shareEvent.TargetType;
		((ShareActivityEvent)val).Thumbnail = shareEvent.Thumbnail;
		((ActivityEvent)val).Timestamp = ((ActivityEvent)shareEvent).Timestamp;
		val.Sharer = ((ActivityEvent)shareEvent).Actor;
		return val;
	}

	internal static void UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(SPWeb web, SPListItem item, SPUser requestor, string emailCustomMessage, SharingLinkInfo sharingLinkInfo, List<string> externalEmails, ref string sharingLink)
	{
		if (web == null)
		{
			ULS.SendTraceTag(36578652u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument web cannot be null.");
			return;
		}
		if (item == null)
		{
			ULS.SendTraceTag(36578653u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument item cannot be null.");
			return;
		}
		if (requestor == null)
		{
			ULS.SendTraceTag(36578654u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument requestor cannot be null.");
			return;
		}
		if (sharingLinkInfo == null)
		{
			ULS.SendTraceTag(36578655u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument sharingLinkInfo cannot be null.");
			return;
		}
		if (string.IsNullOrEmpty(sharingLink))
		{
			ULS.SendTraceTag(36578656u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Argument sharingLink cannot be null or empty.");
			return;
		}
		if (!IsRemindEmailExperimentEnabled(web, sharingLinkInfo, sharingLink, null, externalEmails, skipCheckClickThroughId: true))
		{
			ULS.SendTraceTag(36578657u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). IsRemindEmailExperimentEnabled() returns false.");
			return;
		}
		try
		{
			ShareActivityEvent shareActivityEventInternal = SPSharingEmailHelper.GetShareActivityEventInternal(web, item, sharingLinkInfo.Url, sharingLinkInfo.RequiresPassword);
			SPSharingEmailDataProvider sPSharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, null, externalEmails, null, null, item, emailCustomMessage, CultureInfo.CurrentUICulture, sharingLinkInfo, SPShareByLinkHelper.GenerateClickThroughId());
			sPSharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEventInternal);
			if (UpdateClickthroughQueryParameterIfReminderEmailEnabled(web, sharingLinkInfo, shareActivityEventInternal.OpenButtonLink, null, externalEmails, out var sharingLinkInInitialEmail, out var sharingLinkInReminderEmail, out var eQueryParamValue))
			{
				sharingLink = sharingLinkInInitialEmail;
				AddWorkItemIfReminderEmailEnabled(web, item, sharingLinkInfo, shareActivityEventInternal, sPSharingEmailDataProvider, null, externalEmails, sharingLinkInReminderEmail, eQueryParamValue, CultureInfo.CurrentUICulture);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36578658u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(). Failed to update shairng link for reminder email: {0}", ex.ToString());
		}
	}

	internal static bool UpdateClickthroughQueryParameterIfReminderEmailEnabled(SPWeb web, SharingLinkInfo sharingLinkInfo, string sharingLink, List<SPUser> resolvedUsers, List<string> externalEmails, out string sharingLinkInInitialEmail, out string sharingLinkInReminderEmail, out string eQueryParamValue)
	{
		sharingLinkInInitialEmail = (sharingLinkInReminderEmail = (eQueryParamValue = string.Empty));
		if (web == null)
		{
			ULS.SendTraceTag(36578659u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Argument web cannot be null.");
			return false;
		}
		if (sharingLinkInfo == null)
		{
			ULS.SendTraceTag(36578688u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Argument sharingLinkInfo cannot be null.");
			return false;
		}
		if (string.IsNullOrEmpty(sharingLink))
		{
			ULS.SendTraceTag(36578689u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Argument sharingLink cannot be null.");
			return false;
		}
		if (IsRemindEmailExperimentEnabled(web, sharingLinkInfo, sharingLink, resolvedUsers, externalEmails))
		{
			try
			{
				Uri url = new Uri(sharingLink);
				eQueryParamValue = SPUtility.GetQueryParameterValue(url, "e");
				sharingLinkInInitialEmail = SPUtility.UpdateQueryParameterValue(url, "e", eQueryParamValue + ":origemail").AbsoluteUri;
				sharingLinkInReminderEmail = SPUtility.UpdateQueryParameterValue(url, "e", eQueryParamValue + ":remindemail").AbsoluteUri;
				return true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36578690u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:UpdateClickthroughQueryParameterIfReminderEmailEnabled(). Failed to update shairng link for reminder email: {0}", ex.ToString());
			}
		}
		return false;
	}

	internal static void AddWorkItemIfReminderEmailEnabled(SPWeb web, SPListItem listItem, SharingLinkInfo sharingLinkInfo, ShareActivityEvent shareEvent, SPSharingEmailDataProvider emailDataProvider, List<SPUser> resolvedUsers, List<string> externalEmails, string sharingLinkInReminderEmail, string eQueryParamValue, CultureInfo emailCultureInfo)
	{
		if (web == null)
		{
			ULS.SendTraceTag(36578691u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument web cannot be null.");
		}
		else if (shareEvent == null)
		{
			ULS.SendTraceTag(36578692u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument shareEvent cannot be null.");
		}
		else if (emailDataProvider == null)
		{
			ULS.SendTraceTag(36578693u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument emailDataProvider cannot be null.");
		}
		else if (string.IsNullOrEmpty(eQueryParamValue))
		{
			ULS.SendTraceTag(36578694u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument eQueryParamValue cannot be empty or null.");
		}
		else if (emailCultureInfo == null)
		{
			ULS.SendTraceTag(36578695u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Argument emailCultureInfo cannot be null.");
		}
		else
		{
			if (!IsRemindEmailExperimentEnabled(web, sharingLinkInfo, shareEvent.OpenButtonLink, resolvedUsers, externalEmails))
			{
				return;
			}
			try
			{
				string userId = string.Empty;
				bool isExternal = false;
				if (RetrieveUserIdForRemindEmailUserEngagement(resolvedUsers, externalEmails, out userId, out isExternal) && !string.IsNullOrEmpty(sharingLinkInReminderEmail))
				{
					ShareReminderActivityEvent shareReminderActivityEvent = GetShareReminderActivityEvent(shareEvent, SPResource.GetString(emailCultureInfo, "SharingRemindEmailDefaultMessage", emailDataProvider.SenderFullName, DaysToSendReminderEmail), sharingLinkInReminderEmail);
					if (shareReminderActivityEvent == null)
					{
						throw new Exception("Fail to convert share event to share remind event");
					}
					ULS.SendTraceTag(36578696u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Try adding work item for sending remind email.");
					SPShareByLinkHelper.LogPerfTimeToULS("Start-AddWorkItemForRemindEmail");
					if (!AddWorkItemForRemindEmail((ActivityEvent)(object)shareReminderActivityEvent, emailDataProvider.Recipients, web, listItem, emailCultureInfo, sharingLinkInfo, userId, isExternal, GetClickThroughIdFromQueryParameterValue(eQueryParamValue)))
					{
						ULS.SendTraceTag(36578697u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Failed to add work item for sending remind email.");
					}
					SPShareByLinkHelper.LogPerfTimeToULS("End-AddWorkItemForRemindEmail");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36578698u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingRemindEmailHelper:AddWorkItemIfReminderEmailEnabled(). Failed to add work item for sending reminder email: {0}", ex.ToString());
			}
		}
	}
}
