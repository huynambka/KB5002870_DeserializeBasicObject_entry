using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Text;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Email;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Social;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal;

internal static class FeedNotificationUtils
{
	internal static void AddSocialPostNotification(SPWeb web, SPSocialPostCreationData postData)
	{
		if (web == null)
		{
			return;
		}
		SPUser currentUser = web.CurrentUser;
		if (currentUser != null)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
			{
				ULS.SendTraceTag(9237838u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Medium, "FeedNotificationUtils.AddSocialPostNotification: calling AddFeedNotification for the user");
			}
			CommonFeedNotificationUtils.AddFeedNotification(currentUser, web, ActivitiesPrivacyOptions.DiscussionPost, postData);
		}
		else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexLegacyCommunityMentionMonitoring))
		{
			ULS.SendTraceTag(9237839u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Unexpected, "FeedNotificationUtils.AddSocialPostNotification: User not found");
		}
	}

	public static void AddCommunityBestReplyNotification(SPWeb web, SPListItem listItem, SPListItem memberItem)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		if (web == null)
		{
			return;
		}
		SPFieldUserValue val = new SPFieldUserValue(web, ((SPItem)memberItem)[CommunitiesConstants.MemberFieldName] as string);
		if (val == null)
		{
			return;
		}
		SPUser user = val.User;
		if (user != null)
		{
			string securityUrl = null;
			List<SPSocialPostDefinitionDataItem> definitionDataItems = new List<SPSocialPostDefinitionDataItem>();
			definitionDataItems.Add(CommonFeedNotificationUtils.GetDataItemForListItem(web, listItem, out securityUrl, "{Post}"));
			definitionDataItems.Add(CommonFeedNotificationUtils.GetDataItemForSite(web));
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				CommonFeedNotificationUtils.AddFeedNotification(user, web, "Microsoft.SharePoint.Microfeed.CommunityBestReply", ActivitiesPrivacyOptions.DiscussionPost, definitionDataItems.ToArray(), new Uri(securityUrl));
			});
		}
	}

	public static void AddCommunityNewMemberNotification(SPWeb web)
	{
		if (web != null)
		{
			SPUser currentUser = web.CurrentUser;
			if (currentUser != null)
			{
				List<SPSocialPostDefinitionDataItem> list = new List<SPSocialPostDefinitionDataItem>();
				list.Add(CommonFeedNotificationUtils.GetDataItemForSite(web));
				CommonFeedNotificationUtils.AddFeedNotification(currentUser, web, "Microsoft.SharePoint.Microfeed.CommunityNewMember", ActivitiesPrivacyOptions.DiscussionPost, list.ToArray(), new Uri(web.Url));
			}
		}
	}

	public static void AddCommunityLevelChangeNotification(SPWeb web, SPListItem memberItem, int newLevel)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		if (web == null)
		{
			return;
		}
		SPFieldUserValue val = new SPFieldUserValue(web, ((SPItem)memberItem)[CommunitiesConstants.MemberFieldName] as string);
		if (val == null)
		{
			return;
		}
		SPUser user = val.User;
		if (user != null)
		{
			List<SPSocialPostDefinitionDataItem> definitionDataItems = new List<SPSocialPostDefinitionDataItem>();
			definitionDataItems.Add(CommonFeedNotificationUtils.GetDataItemForSite(web));
			definitionDataItems.Add(new SPSocialPostDefinitionDataItem
			{
				ItemType = SPSocialPostDefinitionDataItemType.Text,
				PlaceholderName = "{Level}",
				Text = newLevel.ToString(CultureInfo.InvariantCulture)
			});
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				CommonFeedNotificationUtils.AddFeedNotification(user, web, "Microsoft.SharePoint.Microfeed.CommunityLevelChange", ActivitiesPrivacyOptions.DiscussionPost, definitionDataItems.ToArray(), new Uri(web.Url));
			});
		}
	}

	public static void AddNewBlogNotification(SPWeb web, SPListItem listItem, string newTitle)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		if (web == null)
		{
			return;
		}
		SPUser user = GetAuthor(web, listItem);
		if (user == null)
		{
			return;
		}
		CodeToRunElevated val = null;
		string securityUrl = null;
		List<SPSocialPostDefinitionDataItem> definitionDataItems = new List<SPSocialPostDefinitionDataItem>();
		definitionDataItems.Add(CommonFeedNotificationUtils.GetDataItemForListItem(web, listItem, out securityUrl, "{Blog}", newTitle));
		definitionDataItems.Add(CommonFeedNotificationUtils.GetDataItemForSite(web));
		if (web.CurrentUser != null && !web.CurrentUser.UserToken.CompareUser(user.UserToken))
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					CommonFeedNotificationUtils.AddFeedNotification(user, web, "Microsoft.SharePoint.Microfeed.NewBlogPost", ActivitiesPrivacyOptions.BlogPost, definitionDataItems.ToArray(), new Uri(securityUrl));
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		else
		{
			CommonFeedNotificationUtils.AddFeedNotification(user, web, "Microsoft.SharePoint.Microfeed.NewBlogPost", ActivitiesPrivacyOptions.BlogPost, definitionDataItems.ToArray(), new Uri(securityUrl));
		}
	}

	private static bool ShouldSendReplyNotification(SPWeb communityWeb, SPListItem reply, SPUser topicAuthor)
	{
		bool flag = true;
		string value = string.Empty;
		if (((SPItem)reply).Fields.Contains(SPBuiltInFieldId.EmailSender))
		{
			value = reply[SPBuiltInFieldId.EmailSender] as string;
		}
		flag &= string.IsNullOrEmpty(value);
		SPUser author = GetAuthor(communityWeb, reply);
		return flag & (topicAuthor != null && author != null && !topicAuthor.UserToken.CompareUser(author.UserToken));
	}

	public static bool SendEmailNotificationOnReply(SPWeb communityWeb, SPListItem topic, SPListItem reply)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		bool flag = false;
		try
		{
			SPUser author = GetAuthor(communityWeb, topic);
			if (ShouldSendReplyNotification(communityWeb, reply, author))
			{
				UserProfile userProfile = CommonFeedNotificationUtils.GetUserProfile(communityWeb, author);
				if (userProfile != null && (userProfile.EmailOptin & 0x40) == 0)
				{
					UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(CommonFeedNotificationUtils.GetServiceContext(communityWeb));
					string mySitePortalUrl = proxy.GetMySitePortalUrl(ServerApplication.CurrentUrlZone, userProfile.PartitionID);
					SPSite val = new SPSite(mySitePortalUrl);
					try
					{
						MailMessage mailMessage = null;
						try
						{
							string mySiteEmailSenderName = proxy.GetMySiteEmailSenderName(userProfile.PartitionID);
							mailMessage = CreateReplyNotificationMailMessage(val.RootWeb, mySiteEmailSenderName, communityWeb, author, topic, reply, mySitePortalUrl);
							using SPSmtpClient smtpClient = new SPSmtpClient(communityWeb.Site);
							flag = SPMailMessageHelper.TrySendMailMessage(smtpClient, mailMessage);
							if (!flag)
							{
								ULS.SendTraceTag(1950362u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedNotificationUtils.SendEmailNotificationOnReply: Failed to send email to {0}", mailMessage.To.ToString());
							}
						}
						finally
						{
							if (mailMessage != null)
							{
								SPMailMessageHelper.DisposeAttachmentStreams(mailMessage);
								mailMessage.Dispose();
							}
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1950363u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.High, "FeedNotificationUtils.SendEmailNotificationOnReply(): exception while sending email notification: {0}", ex.ToString());
		}
		return flag;
	}

	private static MailMessage CreateReplyNotificationMailMessage(SPWeb mySiteHostRootWeb, string mySiteEmailSenderName, SPWeb communityWeb, SPUser topicAuthor, SPListItem topic, SPListItem reply, string mySiteHostUrl)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		string email = topicAuthor.Email;
		SPMonitoredScope val = new SPMonitoredScope("CreateReplyNotificationMailMessage (recipient: " + email + ")");
		try
		{
			CultureInfo emailCultureForRecipient = SPMailMessageHelper.GetEmailCultureForRecipient(communityWeb, email);
			SPUser author = GetAuthor(communityWeb, reply);
			UserProfile userProfile = CommonFeedNotificationUtils.GetUserProfile(communityWeb, author);
			string personalUrl = string.Empty;
			if (userProfile != null)
			{
				personalUrl = userProfile.PersonalUrl.ToString();
			}
			string text = topic[SPBuiltInFieldId.Title].ToString();
			string topicUrl = SPUrlUtility.CombineUrl(communityWeb.Url, topic.Url);
			SPListItem itemById = communityWeb.SiteUserInfoList.GetItemById(((SPMember)author).ID);
			if (itemById != null)
			{
				string text2 = (string)itemById[SPBuiltInFieldId.Title];
				List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
				string subject = string.Format(emailCultureForRecipient, StringResourceManager.GetStringWithCultureInfo((LocStringId)8311, emailCultureForRecipient), new object[2] { text2, text });
				StringBuilder stringBuilder = new StringBuilder();
				AppendTitleHtml(stringBuilder, emailCultureForRecipient, topicUrl, text, text2);
				AppendEmailDescription(stringBuilder, emailCultureForRecipient, text2, list, itemById, reply, personalUrl);
				AppendDiscussionLinkHtml(stringBuilder, emailCultureForRecipient, topicUrl);
				AppendEmailFooter(stringBuilder, emailCultureForRecipient, mySiteHostUrl);
				MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(mySiteHostRootWeb, author.Email, ((SPPrincipal)author).Name, useSenderAddressAsFromAddress: false, email, emailCultureForRecipient, subject, string.Empty, stringBuilder.ToString(), string.Empty, list);
				if (UserProfileGlobal.TryCreateMailAddress(mySiteEmailSenderName, out var mailAddress))
				{
					socialNotificationMailMessage.From = mailAddress;
				}
				return socialNotificationMailMessage;
			}
			ULS.SendTraceTag(1950364u, ULSCat.msoulscat_SPS_Communities, ULSTraceLevel.Monitorable, "FeedNotificationUtils.CreateReplyNotificationMailMessage: UserInfoListItem is null");
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void AppendEmailDescription(StringBuilder descriptionBuilder, CultureInfo emailCulture, string replyAuthorPreferredName, List<EmbeddedAttachment> embeddedImages, SPListItem userInfoListItem, SPListItem reply, string personalUrl)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		descriptionBuilder.AppendFormat(emailCulture, "<div style=\"font-size: {0}; font-family: {1}; color: #3b3b3b; margin-bottom: 16px;\">", new object[2]
		{
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_DefaultFontSize", emailCulture),
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_DefaultFontFamily", emailCulture).Replace('"', '\'')
		});
		descriptionBuilder.AppendFormat(emailCulture, "<table border=\"0\" cellspacing=\"0\" cellpadding=\"4\" dir=\"{0}\">", new object[1] { SPResource.GetString(emailCulture, "DirectionDirValue", new object[0]) });
		descriptionBuilder.Append("<tr>");
		descriptionBuilder.AppendFormat(emailCulture, "<td align=\"{0}\" valign=\"top\" width=\"0\">", new object[1] { SPResource.GetString(emailCulture, "AlignLeft", new object[0]) });
		string text = (string)userInfoListItem[SPBuiltInFieldId.Picture];
		string text2 = "ReplyAuthorPicture";
		Stream stream = null;
		if (!string.IsNullOrEmpty(text))
		{
			SPFieldUrlValue val = new SPFieldUrlValue(text);
			stream = SPMailMessageHelper.AddImageAttachmentFromContentDatabase(val.Url, text2, embeddedImages);
		}
		else
		{
			stream = SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("person.gif", text2, embeddedImages);
		}
		if (stream != null)
		{
			descriptionBuilder.AppendFormat(emailCulture, "<img src=\"cid:{0}\" width=\"48\" />", new object[1] { text2 });
		}
		descriptionBuilder.AppendFormat(emailCulture, "</td><td align=\"{0}\" valign=\"top\">", new object[1] { SPResource.GetString(emailCulture, "AlignLeft", new object[0]) });
		descriptionBuilder.Append("<div>");
		descriptionBuilder.AppendFormat(emailCulture, "<a href=\"{0}\">", new object[1] { personalUrl });
		descriptionBuilder.Append(SPHttpUtility.HtmlEncode(replyAuthorPreferredName));
		descriptionBuilder.Append("</a>");
		descriptionBuilder.Append("</div>");
		descriptionBuilder.Append("<div>");
		descriptionBuilder.Append(reply[SPBuiltInFieldId.Body].ToString());
		descriptionBuilder.Append("</div>");
		descriptionBuilder.Append("</td></tr>");
		descriptionBuilder.Append("</table>");
		descriptionBuilder.Append("</div>");
	}

	private static void AppendTitleHtml(StringBuilder htmlBuilder, CultureInfo emailCulture, string topicUrl, string topicTitle, string replyAuthorPreferredName)
	{
		htmlBuilder.AppendFormat(emailCulture, "<div style=\"font-size: {0}; font-family: {1}; color: #3b3b3b; margin-bottom: 16px;\">", new object[2]
		{
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_DefaultFontSize", emailCulture),
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_DefaultFontFamily", emailCulture).Replace('"', '\'')
		});
		string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2] { topicUrl, topicTitle });
		htmlBuilder.AppendFormat(emailCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8311, emailCulture)), new object[2] { replyAuthorPreferredName, text });
		htmlBuilder.Append("</div>");
	}

	private static void AppendDiscussionLinkHtml(StringBuilder htmlBuilder, CultureInfo emailCulture, string topicUrl)
	{
		htmlBuilder.AppendFormat(emailCulture, "<div style=\"font-size: {0}; font-family: {1}; color: #3b3b3b; margin-bottom: 24px;\">", new object[2]
		{
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_ThreadLinkFontSize", emailCulture),
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_ThreadLinkFontFamily", emailCulture).Replace('"', '\'')
		});
		htmlBuilder.AppendFormat(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2]
		{
			topicUrl,
			SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo((LocStringId)8313, emailCulture))
		});
		htmlBuilder.Append("</div>");
	}

	private static void AppendEmailFooter(StringBuilder htmlBuilder, CultureInfo emailCulture, string mySiteHostUrl)
	{
		htmlBuilder.AppendFormat(emailCulture, "<div style=\"font-size: {0}; font-family: {1}; background-color: #ddd; padding: 4px;\">", new object[2]
		{
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_FooterFontSize", emailCulture),
			StringResourceManager.GetStringWithCultureInfo("Email_MicroFeed_FooterFontFamily", emailCulture).Replace('"', '\'')
		});
		string text = mySiteHostUrl + "/" + SPUtility.ContextLayoutsFolder + "/EditProfile.aspx?emailpref=1";
		htmlBuilder.AppendFormat(emailCulture, SPHttpUtility.HtmlEncode(StringResourceManager.GetStringWithCultureInfo("Email_AddColleague_FooterV15", emailCulture)), new object[2]
		{
			string.Format(emailCulture, "<a href=\"{0}\">", new object[1] { text }),
			"</a>"
		});
		htmlBuilder.Append("</div>");
	}

	public static SPUser GetAuthor(SPWeb web, SPListItem item)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		SPUser result = null;
		string text = item[SPBuiltInFieldId.Author].ToString();
		if (!string.IsNullOrEmpty(text))
		{
			SPFieldUserValue val = new SPFieldUserValue(web, text);
			if (val != null && val.User != null)
			{
				result = val.User;
			}
		}
		return result;
	}

	public static void AddEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, Type receiverType, SPEventReceiverType type, int sequenceNumber, SPEventReceiverSynchronization synchronization)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!HasEventReceiver(eventReceivers, receiverType.FullName, type))
		{
			SPEventReceiverDefinition val = eventReceivers.Add();
			val.Name = receiverType.FullName;
			val.Type = type;
			val.Assembly = receiverType.Assembly.FullName;
			val.Class = receiverType.FullName;
			val.SequenceNumber = sequenceNumber;
			val.Synchronization = synchronization;
			val.Update();
		}
	}

	private static bool HasEventReceiver(SPEventReceiverDefinitionCollection eventReceivers, string name, SPEventReceiverType type)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		for (int i = 0; i < ((SPBaseCollection)eventReceivers).Count; i = checked(i + 1))
		{
			if (eventReceivers[i].Name == name && eventReceivers[i].Type == type)
			{
				result = true;
			}
		}
		return result;
	}
}
