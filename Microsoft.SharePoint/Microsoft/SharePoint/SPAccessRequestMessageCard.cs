using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.QuickActionMessageCard;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json;

namespace Microsoft.SharePoint
{
	// Token: 0x02001240 RID: 4672
	internal static class SPAccessRequestMessageCard
	{
		// Token: 0x0600B916 RID: 47382 RVA: 0x004B2760 File Offset: 0x004B0960
		internal static string GetMessageCardJsonStr(string msgText, SPWeb web, string uniqueId, SPUser reqByUser, string objRequestedTitle, string requestedObjectUrl, bool hasProfilePicture)
		{
			MessageCard messageCard = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper.GetMessageCardJsonStr", TaggingUtilities.ReserveTag(23963606U), TaggingUtilities.ReserveTag(23963607U), TaggingUtilities.ReserveTag(23963608U), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_MessageCard, SPLogType.Engagement, null))
			{
				try
				{
					messageCard = new MessageCard();
					messageCard.CardType = MessageCard.MessageCardType.ActionCard;
					messageCard.Sections = new List<Section>();
					SPAccessRequestMessageCard.InsertSPLogo(web, messageCard, messageCard.Sections);
					Section section = new Section();
					CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
					section.ActivityTitle = string.Format(accessRequestEmailCulture, "### {0}", new object[] { SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Action_Required", new object[0]) });
					section.ActivityText = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Have_Pending_Request", new object[0]);
					messageCard.Sections.Add(section);
					string text;
					reqByUser.TryDecodeLoginNameClaim(out text);
					string text2;
					if (!string.IsNullOrEmpty(reqByUser.Name))
					{
						text2 = reqByUser.Name;
					}
					else
					{
						text2 = text;
					}
					string text3;
					if (!string.IsNullOrEmpty(reqByUser.Email))
					{
						text3 = reqByUser.Email;
					}
					else
					{
						text3 = text;
					}
					text3 = (string.IsNullOrEmpty(text3) ? string.Empty : string.Format("{0}", text3));
					SPAccessRequestMessageCard.InsertRequestInfoSections(messageCard, messageCard.Sections, text3, text2, objRequestedTitle, requestedObjectUrl, msgText, web, hasProfilePicture);
					byte[] array = SPAccessRequests.ConvertToBytes(uniqueId);
					string text4 = web.GenerateHash(array, SPAccessRequestMessageCard.AccessRequestsMessageCardType);
					messageCard.PotentialAction = new List<MessageCardAction>();
					SPAccessRequestMessageCard.InsertAction(messageCard, uniqueId, text4, web.Url, SPAccessRequestsUtility.StatusToInt.Approve, SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Approve", new object[0]), hasProfilePicture);
					SPAccessRequestMessageCard.InsertAction(messageCard, uniqueId, text4, web.Url, SPAccessRequestsUtility.StatusToInt.Denied, SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Decline", new object[0]), hasProfilePicture);
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(23963609U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.GetMessageCardJsonStr: failed to generate message card. Exception {0}", new object[] { ex });
				}
			}
			return SPAccessRequestMessageCard.ConvertToJSON(messageCard);
		}

		// Token: 0x0600B917 RID: 47383 RVA: 0x004B2998 File Offset: 0x004B0B98
		internal static MessageCard GetRefreshCard(string requestedObjectTitle, string requestedObjectUrl, string requestedByDisplayname, string requestedByEmail, string requestCreatedTime, string requestStatusUpdateTime, string approvedByDisplayName, string approvedByEmail, string requestConversation, bool isApproved, SPWeb web, bool hasProfilePicture)
		{
			MessageCard messageCard = new MessageCard();
			messageCard.CardType = MessageCard.MessageCardType.RefreshCard;
			messageCard.Text = null;
			messageCard.Sections = new List<Section>();
			SPAccessRequestMessageCard.InsertSPLogo(web, messageCard, messageCard.Sections);
			Section section = new Section();
			CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
			string text;
			string text2;
			if (isApproved)
			{
				text = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Approved_By", new object[0]);
				text2 = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(web) + "images/SharePointAccessRequestApproved.png", false);
			}
			else
			{
				text = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Declined_By", new object[0]);
				text2 = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(web) + "images/SharePointAccessRequestDeclined.png", false);
			}
			section.ActivityImage = text2;
			section.ActivityImageStyle = "normal";
			section.ActivityTitle = text;
			string text3 = (string.IsNullOrEmpty(approvedByEmail) ? string.Empty : string.Format(accessRequestEmailCulture, "{0}", new object[] { approvedByEmail }));
			section.ActivityText = SPResource.GetString(accessRequestEmailCulture, "AccReqMC_ApproveDecline_Username_Date", new object[]
			{
				string.Format(accessRequestEmailCulture, string.IsNullOrEmpty(text3) ? "{0}{1}" : "[{0}](mailto:{1})", new object[]
				{
					MessageCardUtil.Encode(approvedByDisplayName),
					MessageCardUtil.Encode(text3)
				}),
				requestStatusUpdateTime
			});
			messageCard.Sections.Add(section);
			string text4 = (string.IsNullOrEmpty(requestedByEmail) ? string.Empty : string.Format(accessRequestEmailCulture, "{0}", new object[] { requestedByEmail }));
			SPAccessRequestMessageCard.InsertRequestInfoSections(messageCard, messageCard.Sections, text4, requestedByDisplayname, requestedObjectTitle, requestedObjectUrl, requestConversation, web, hasProfilePicture);
			return messageCard;
		}

		// Token: 0x0600B918 RID: 47384 RVA: 0x004B2B34 File Offset: 0x004B0D34
		internal static void InsertSPLogo(SPWeb web, MessageCard messageCard, List<Section> sections)
		{
			Section section = new Section();
			section.HeroImage = new HeroImage
			{
				Image = SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(web) + "images/SharePointBanner.png", false)
			};
			messageCard.Sections.Add(section);
		}

		// Token: 0x0600B919 RID: 47385 RVA: 0x004B2B7C File Offset: 0x004B0D7C
		internal static void InsertRequestInfoSections(MessageCard messageCard, List<Section> sections, string email, string name, string objTitle, string objUrl, string msgText, SPWeb web, bool hasProfilePicture)
		{
			Section section = new Section();
			section.StartGroup = true;
			CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
			if (hasProfilePicture)
			{
				section.ActivityImage = string.Format(CultureInfo.InvariantCulture, "cid:{0}", new object[] { SPSharingEmailHelper.SENDER_PICTURE_CONTENT_ID });
				section.ActivityImageStyle = "normal";
			}
			section.ActivityTitle = string.Format(accessRequestEmailCulture, string.IsNullOrEmpty(email) ? "{0} {1}{2}" : "{0} [{1}](mailto:{2}) ({2})", new object[]
			{
				SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Requested_By", new object[0]),
				MessageCardUtil.Encode(name),
				MessageCardUtil.Encode(email)
			});
			section.ActivityText = (SPAccessRequestMessageCard.IsRequestForWeb(web, objUrl) ? SPResource.GetString(accessRequestEmailCulture, "AccReqMC_RequestingWebPermission", new object[]
			{
				string.Format(accessRequestEmailCulture, "**{0}**", new object[] { SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Edit", new object[0]) }),
				string.Format(accessRequestEmailCulture, "[{0}]({1})", new object[]
				{
					MessageCardUtil.Encode(objTitle),
					MessageCardUtil.Encode(SPHttpUtility.UrlPathEncode(objUrl, false))
				})
			}) : SPResource.GetString(accessRequestEmailCulture, "AccReqMC_RequestingResourcePermission", new object[]
			{
				string.Format(accessRequestEmailCulture, "**{0}**", new object[] { SPResource.GetString(accessRequestEmailCulture, "AccReqMC_Edit", new object[0]) }),
				string.Format(accessRequestEmailCulture, "[{0}]({1})", new object[]
				{
					MessageCardUtil.Encode(objTitle),
					MessageCardUtil.Encode(SPHttpUtility.UrlPathEncode(objUrl, false))
				}),
				string.Format(accessRequestEmailCulture, "[{0}]({1})", new object[]
				{
					MessageCardUtil.Encode(web.Title),
					MessageCardUtil.Encode(SPHttpUtility.UrlPathEncode(web.Url, false))
				})
			}));
			messageCard.Sections.Add(section);
			Section section2 = new Section();
			section2.StartGroup = true;
			section2.ActivityText = msgText;
			messageCard.Sections.Add(section2);
		}

		// Token: 0x0600B91A RID: 47386 RVA: 0x004B2D98 File Offset: 0x004B0F98
		internal static void InsertAction(MessageCard messageCard, string uniqueId, string signature, string url, SPAccessRequestsUtility.StatusToInt statusToInt, string actionTitle, bool hasProfilePicture)
		{
			SPAccessRequestRefreshStatus spaccessRequestRefreshStatus = new SPAccessRequestRefreshStatus();
			spaccessRequestRefreshStatus.SetRefreshStatus(uniqueId, (int)statusToInt, signature, hasProfilePicture);
			string text = SPAccessRequestMessageCard.ConvertToJSON(new SPAccessRequestRefreshStatusBody
			{
				RefreshStatus = spaccessRequestRefreshStatus
			});
			messageCard.SetMessageCardActions(actionTitle, url, text);
		}

		// Token: 0x0600B91B RID: 47387 RVA: 0x004B2DD8 File Offset: 0x004B0FD8
		internal static string ConvertToJSON(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			return JsonConvert.SerializeObject(obj, Formatting.None, new JsonSerializerSettings
			{
				NullValueHandling = NullValueHandling.Ignore
			});
		}

		// Token: 0x0600B91C RID: 47388 RVA: 0x004B2E00 File Offset: 0x004B1000
		internal static bool IsRequestForWeb(SPWeb web, string objUrl)
		{
			return string.Equals(web.Url.TrimEnd(new char[] { '/' }), objUrl.TrimEnd(new char[] { '/' }), StringComparison.CurrentCultureIgnoreCase);
		}

		// Token: 0x04006D7D RID: 28029
		internal const string ImagesDir = "images/";

		// Token: 0x04006D7E RID: 28030
		internal const string SharePointBannerImg = "images/SharePointBanner.png";

		// Token: 0x04006D7F RID: 28031
		internal const string AccessRequestApprovedImg = "images/SharePointAccessRequestApproved.png";

		// Token: 0x04006D80 RID: 28032
		internal const string AccessRequestDeclinedImg = "images/SharePointAccessRequestDeclined.png";

		// Token: 0x04006D81 RID: 28033
		internal static Guid AccessRequestsMessageCardType = new Guid("67AC04EB-BA69-4892-B1D6-AB3D2B3982C0");
	}
}
