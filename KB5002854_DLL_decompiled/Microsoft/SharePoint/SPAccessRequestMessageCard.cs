using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.QuickActionMessageCard;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint;

internal static class SPAccessRequestMessageCard
{
	internal const string ImagesDir = "images/";

	internal const string SharePointBannerImg = "images/SharePointBanner.png";

	internal const string AccessRequestApprovedImg = "images/SharePointAccessRequestApproved.png";

	internal const string AccessRequestDeclinedImg = "images/SharePointAccessRequestDeclined.png";

	internal static Guid AccessRequestsMessageCardType = new Guid("67AC04EB-BA69-4892-B1D6-AB3D2B3982C0");

	internal static string GetMessageCardJsonStr(string msgText, SPWeb web, string uniqueId, SPUser reqByUser, string objRequestedTitle, string requestedObjectUrl, bool hasProfilePicture)
	{
		MessageCard messageCard = null;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper.GetMessageCardJsonStr", TaggingUtilities.ReserveTag(23963606u), TaggingUtilities.ReserveTag(23963607u), TaggingUtilities.ReserveTag(23963608u), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_MessageCard))
		{
			try
			{
				messageCard = new MessageCard();
				messageCard.CardType = MessageCard.MessageCardType.ActionCard;
				messageCard.Sections = new List<Section>();
				InsertSPLogo(web, messageCard, messageCard.Sections);
				Section section = new Section();
				CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
				section.ActivityTitle = string.Format(accessRequestEmailCulture, "### {0}", new object[1] { SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Action_Required") });
				section.ActivityText = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Have_Pending_Request");
				messageCard.Sections.Add(section);
				reqByUser.TryDecodeLoginNameClaim(out var upn);
				string name = (string.IsNullOrEmpty(reqByUser.Name) ? upn : reqByUser.Name);
				string text = (string.IsNullOrEmpty(reqByUser.Email) ? upn : reqByUser.Email);
				text = (string.IsNullOrEmpty(text) ? string.Empty : $"{text}");
				InsertRequestInfoSections(messageCard, messageCard.Sections, text, name, objRequestedTitle, requestedObjectUrl, msgText, web, hasProfilePicture);
				byte[] data = SPAccessRequests.ConvertToBytes(uniqueId);
				string signature = web.GenerateHash(data, AccessRequestsMessageCardType);
				messageCard.PotentialAction = new List<MessageCardAction>();
				InsertAction(messageCard, uniqueId, signature, web.Url, SPAccessRequestsUtility.StatusToInt.Approve, SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Approve"), hasProfilePicture);
				InsertAction(messageCard, uniqueId, signature, web.Url, SPAccessRequestsUtility.StatusToInt.Denied, SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Decline"), hasProfilePicture);
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				ULS.SendTraceTag(23963609u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.GetMessageCardJsonStr: failed to generate message card. Exception {0}", ex);
			}
		}
		return ConvertToJSON(messageCard);
	}

	internal static MessageCard GetRefreshCard(string requestedObjectTitle, string requestedObjectUrl, string requestedByDisplayname, string requestedByEmail, string requestCreatedTime, string requestStatusUpdateTime, string approvedByDisplayName, string approvedByEmail, string requestConversation, bool isApproved, SPWeb web, bool hasProfilePicture)
	{
		MessageCard messageCard = new MessageCard();
		messageCard.CardType = MessageCard.MessageCardType.RefreshCard;
		messageCard.Text = null;
		messageCard.Sections = new List<Section>();
		InsertSPLogo(web, messageCard, messageCard.Sections);
		Section section = new Section();
		CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
		string activityTitle;
		string activityImage;
		if (isApproved)
		{
			activityTitle = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Approved_By");
			activityImage = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(web) + "images/SharePointAccessRequestApproved.png", allowHashParameter: false);
		}
		else
		{
			activityTitle = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Declined_By");
			activityImage = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(web) + "images/SharePointAccessRequestDeclined.png", allowHashParameter: false);
		}
		section.ActivityImage = activityImage;
		section.ActivityImageStyle = "normal";
		section.ActivityTitle = activityTitle;
		string value = (string.IsNullOrEmpty(approvedByEmail) ? string.Empty : string.Format(accessRequestEmailCulture, "{0}", new object[1] { approvedByEmail }));
		section.ActivityText = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_ApproveDecline_Username_Date", string.Format(accessRequestEmailCulture, string.IsNullOrEmpty(value) ? "{0}{1}" : "[{0}](mailto:{1})", new object[2]
		{
			MessageCardUtil.Encode(approvedByDisplayName),
			MessageCardUtil.Encode(value)
		}), requestStatusUpdateTime);
		messageCard.Sections.Add(section);
		string email = (string.IsNullOrEmpty(requestedByEmail) ? string.Empty : string.Format(accessRequestEmailCulture, "{0}", new object[1] { requestedByEmail }));
		InsertRequestInfoSections(messageCard, messageCard.Sections, email, requestedByDisplayname, requestedObjectTitle, requestedObjectUrl, requestConversation, web, hasProfilePicture);
		return messageCard;
	}

	internal static void InsertSPLogo(SPWeb web, MessageCard messageCard, List<Section> sections)
	{
		Section section = new Section();
		HeroImage heroImage = new HeroImage();
		heroImage.Image = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(web) + "images/SharePointBanner.png", allowHashParameter: false);
		section.HeroImage = heroImage;
		messageCard.Sections.Add(section);
	}

	internal static void InsertRequestInfoSections(MessageCard messageCard, List<Section> sections, string email, string name, string objTitle, string objUrl, string msgText, SPWeb web, bool hasProfilePicture)
	{
		Section section = new Section();
		section.StartGroup = true;
		CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
		if (hasProfilePicture)
		{
			section.ActivityImage = string.Format(CultureInfo.InvariantCulture, "cid:{0}", new object[1] { SPSharingEmailHelper.SENDER_PICTURE_CONTENT_ID });
			section.ActivityImageStyle = "normal";
		}
		section.ActivityTitle = string.Format(accessRequestEmailCulture, string.IsNullOrEmpty(email) ? "{0} {1}{2}" : "{0} [{1}](mailto:{2}) ({2})", new object[3]
		{
			SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Requested_By"),
			MessageCardUtil.Encode(name),
			MessageCardUtil.Encode(email)
		});
		section.ActivityText = (IsRequestForWeb(web, objUrl) ? SPResource.GetString(accessRequestEmailCulture, "AccReqMC_RequestingWebPermission", string.Format(accessRequestEmailCulture, "**{0}**", new object[1] { SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Edit") }), string.Format(accessRequestEmailCulture, "[{0}]({1})", new object[2]
		{
			MessageCardUtil.Encode(objTitle),
			MessageCardUtil.Encode(SPHttpUtility.UrlPathEncode(objUrl, allowHashParameter: false))
		})) : SPResource.GetString(accessRequestEmailCulture, "AccReqMC_RequestingResourcePermission", string.Format(accessRequestEmailCulture, "**{0}**", new object[1] { SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Edit") }), string.Format(accessRequestEmailCulture, "[{0}]({1})", new object[2]
		{
			MessageCardUtil.Encode(objTitle),
			MessageCardUtil.Encode(SPHttpUtility.UrlPathEncode(objUrl, allowHashParameter: false))
		}), string.Format(accessRequestEmailCulture, "[{0}]({1})", new object[2]
		{
			MessageCardUtil.Encode(web.Title),
			MessageCardUtil.Encode(SPHttpUtility.UrlPathEncode(web.Url, allowHashParameter: false))
		})));
		messageCard.Sections.Add(section);
		Section section2 = new Section();
		section2.StartGroup = true;
		section2.ActivityText = msgText;
		messageCard.Sections.Add(section2);
	}

	internal static void InsertAction(MessageCard messageCard, string uniqueId, string signature, string url, SPAccessRequestsUtility.StatusToInt statusToInt, string actionTitle, bool hasProfilePicture)
	{
		SPAccessRequestRefreshStatus sPAccessRequestRefreshStatus = new SPAccessRequestRefreshStatus();
		sPAccessRequestRefreshStatus.SetRefreshStatus(uniqueId, (int)statusToInt, signature, hasProfilePicture);
		SPAccessRequestRefreshStatusBody sPAccessRequestRefreshStatusBody = new SPAccessRequestRefreshStatusBody();
		sPAccessRequestRefreshStatusBody.RefreshStatus = sPAccessRequestRefreshStatus;
		string body = ConvertToJSON(sPAccessRequestRefreshStatusBody);
		messageCard.SetMessageCardActions(actionTitle, url, body);
	}

	internal static string ConvertToJSON(object obj)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		if (obj == null)
		{
			return null;
		}
		JsonSerializerSettings val = new JsonSerializerSettings();
		val.NullValueHandling = (NullValueHandling)1;
		return JsonConvert.SerializeObject(obj, (Formatting)0, val);
	}

	internal static bool IsRequestForWeb(SPWeb web, string objUrl)
	{
		return string.Equals(web.Url.TrimEnd('/'), objUrl.TrimEnd('/'), StringComparison.CurrentCultureIgnoreCase);
	}
}
