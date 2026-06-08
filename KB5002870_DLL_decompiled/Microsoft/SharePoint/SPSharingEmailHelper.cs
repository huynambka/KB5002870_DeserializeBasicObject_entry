using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using OneDrive.Activity;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint;

internal static class SPSharingEmailHelper
{
	internal enum NotificationType
	{
		Undefined,
		AnonymousNew,
		AnonymousUpdate,
		Share,
		View,
		ExternalPush,
		PeopleSharingLink,
		EmailInvitation
	}

	internal enum ErrorStatus
	{
		Undefined = -1,
		ExpectedFailure,
		UnexpectedFailure
	}

	private class SendSharingMailMessageStateObsolete
	{
		internal readonly IEnumerable<System.Net.Mail.MailMessage> MailMessages;

		internal readonly Guid SiteId;

		internal readonly bool EmailImproSlapiOn;

		internal readonly SPUserToken CurrentUserToken;

		internal readonly SPUserInfo? CurrentUserInfo;

		internal readonly bool UseEwsIfFromCurrentUser;

		internal SendSharingMailMessageStateObsolete(IEnumerable<System.Net.Mail.MailMessage> mailMessages, Guid siteId, bool emailImproSlapiOn, SPContext context, bool useEwsIfFromCurrentUser)
		{
			MailMessages = mailMessages;
			SiteId = siteId;
			EmailImproSlapiOn = emailImproSlapiOn;
			SPUser sPUser = ((context != null && context.Web != null) ? context.Web.CurrentUser : null);
			if (sPUser != null)
			{
				CurrentUserToken = sPUser.UserToken;
				CurrentUserInfo = new SPUserInfo
				{
					LoginName = sPUser.LoginName,
					Name = sPUser.Name,
					Email = sPUser.Email,
					Notes = sPUser.Notes
				};
			}
			else
			{
				CurrentUserToken = null;
				CurrentUserInfo = null;
			}
			UseEwsIfFromCurrentUser = useEwsIfFromCurrentUser;
		}
	}

	private class SendSharingMailMessageState
	{
		internal readonly IEnumerable<MailMessageData> MailMessages;

		internal readonly Guid SiteId;

		internal readonly bool EmailImproSlapiOn;

		internal readonly SPUserToken CurrentUserToken;

		internal readonly SPUserInfo? CurrentUserInfo;

		internal readonly bool UseEwsIfFromCurrentUser;

		internal readonly bool ReplaceFollowWithDelve;

		internal readonly string SenderName;

		internal readonly DelegateControl DelveLinkGeneratorControl;

		internal readonly string MySiteHostUrl;

		internal readonly HttpWebRequest AadHttpWebRequest;

		internal readonly bool IsAadObjectSupportEnabled;

		internal readonly string UserName;

		internal readonly Guid TenantId;

		internal readonly bool AvailabilityCheckOff;

		private List<EmbeddedAttachment> embeddedAttachments;

		internal SendSharingMailMessageState(IEnumerable<MailMessageData> mailMessages, List<EmbeddedAttachment> embeddedAttachments, Guid siteId, bool emailImproSlapiOn, SPContext context, bool useEwsIfFromCurrentUser, bool replaceFollowWithDelve, string senderName, HttpWebRequest aadHttpWebRequest, DelegateControl dc, bool isAadObjectSupportEnabled, string userName, Guid tenantId, bool availabilityCheckOff)
		{
			MailMessages = mailMessages;
			this.embeddedAttachments = embeddedAttachments;
			SiteId = siteId;
			EmailImproSlapiOn = emailImproSlapiOn;
			SPUser sPUser = ((context != null && context.Web != null) ? context.Web.CurrentUser : null);
			if (sPUser != null)
			{
				CurrentUserToken = sPUser.UserToken;
				CurrentUserInfo = new SPUserInfo
				{
					LoginName = sPUser.LoginName,
					Name = sPUser.Name,
					Email = sPUser.Email,
					Notes = sPUser.Notes
				};
			}
			else
			{
				CurrentUserToken = null;
				CurrentUserInfo = null;
			}
			UseEwsIfFromCurrentUser = useEwsIfFromCurrentUser;
			ReplaceFollowWithDelve = replaceFollowWithDelve;
			SenderName = senderName;
			AadHttpWebRequest = aadHttpWebRequest;
			DelveLinkGeneratorControl = dc;
			IsAadObjectSupportEnabled = isAadObjectSupportEnabled;
			UserName = userName;
			TenantId = tenantId;
			AvailabilityCheckOff = availabilityCheckOff;
			MySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
		}
	}

	private class MailMessageData
	{
		internal System.Net.Mail.MailMessage MailMessage;

		internal int FollowLinkLength;

		internal CultureInfo EmailCulture;

		internal bool IsInternalMail;
	}

	private const string InvitationIdPropertyName = "InvitationId";

	private const string AnonymousLinkPropertyName = "AnonymousLinkPropertyName";

	private const string InvitationEMailDomain = "EmailDomain";

	internal const string ItemType = "itemtype";

	internal const string FileButton = "filebutton";

	internal const string FileLink = "filelink";

	internal const string DateShared = "dateshared";

	internal const string Logo = "logo";

	internal const string FooterLogo = "footerlogo";

	internal const string ButtonColor = "buttoncolor";

	internal const string Platform = "platform";

	internal const string Browser = "browser";

	internal const string Timestamp = "timestamp";

	internal const string NotifyType = "notifytype";

	internal const string InviterName = "invitername";

	internal const string InviteeName = "inviteename";

	internal const string InviterEmail = "inviteremail";

	internal const string ItemName = "itemname";

	internal const string InviteeEmail = "inviteeemail";

	internal const string Status = "status";

	internal const string Subject = "subject";

	internal const string OriginalEmail = "originalemail";

	internal const string RemoveLink = "removelink";

	internal const string RemoveAccess = "removeaccess";

	internal const string FromAddress = "no-reply@sharepointonline.com";

	internal const string Alert = "alert";

	internal const string ShowAlert = "showalert";

	internal const string ShowRemoveLink = "showremovelink";

	internal const string AlertStyle = "alertstyle";

	internal const string AlertColor = "alertcolor";

	internal const string TemplateName = "TemplateName";

	internal const string WelcomeMsg = "welcomemsg";

	internal const string InviterMsg = "invitormsg";

	internal const string SignIn = "signin";

	internal const string SignInLink = "signlink";

	internal const string MsftLogo = "msftlogo";

	internal const string WhiteLogo = "whitelogo";

	internal const string BodyMessage = "BodyMessage";

	internal const string ReceipentAddress = "ReceipentAddress";

	internal const string OneNote = "OneNote";

	internal const string Edge = "edge";

	internal const string OwnerNotificationReshare = "OwnerNotificationReshare";

	internal const string OwnerNotificationAccept = "OwnerNotificationAccept";

	internal const string OwnerNotificationAnonymous = "OwnerNotificationAnonymous";

	internal static string SENDER_PICTURE_CONTENT_ID = "SenderPicture";

	internal static string DOCUMENT_PREVIEW_CONTENT_ID = "DocumentPreview";

	internal static string BRANDING_ID = "AdvertisingBranding";

	internal static string SHAREPOINT_LOGO_ID = "SharePointLogo";

	internal static string ANDROID_ICON_ID = "AndroidIcon";

	internal static string IOS_ICON_ID = "iOSIcon";

	internal static string WINDOWS_ICON_ID = "WindowsIcon";

	internal static string FollowSiteQuery = "FollowSite";

	internal static string FollowDocQuery = "FollowDocument";

	internal static string SiteNameQuery = "SiteName";

	internal static string ItemIDQuery = "ItemID";

	internal static string ListIDQuery = "ListID";

	internal static string DocNameQuery = "DocName";

	internal static string ApproveAccessRequestActionQuery = "ApproveAccessRequest";

	internal static string AccessRequestIDQuery = "AccessRequestID";

	internal static readonly Guid CurrentUserTokenNullCheckKillSwitchId = new Guid("33E0576E-D3E3-4E89-814F-C41694D6999E");

	internal static readonly Guid ManagePermissionsKillSwitchId = new Guid("858D56E0-9CDA-4CB4-99E2-7F010EEE8E88");

	private static readonly Guid SendBccEmailsKillSwitchId = new Guid("31A2C555-6FCB-49E4-B188-AA48B007DB3D");

	private static readonly Guid QueueWorkItemWithDiagnosticsStateKillSwitchId = new Guid("E4CA3EAA-96F6-4137-9682-3B58B6944773");

	private static readonly Guid SetOwnerOfSharedItemKillSwitch = new Guid("10d051df-5303-4f0f-80aa-8d8f1124cf9d");

	private static readonly Guid CheckForExternalUsersKillSwitchId = new Guid("FDAB47E6-A5B6-45EC-9FFE-35BC91E54EF7");

	private static readonly Guid reminderEmailInSendInvitation = new Guid("245650BC-FA88-4445-8912-B1E50F5B0BF2");

	private static readonly Guid reminderEmailSupportTaskSendInvitation = new Guid("182C791C-3F5A-463C-BBDE-ED2E7CA3C28E");

	private static readonly Guid reminderEmailInSendPeopleSharingLinkInvitation = new Guid("864080A4-AB34-4DEA-B796-EAF1BE305F9E");

	private static readonly Guid reminderEmailInExternalPushEmailNotification = new Guid("9783C4A2-5266-470A-909A-92DAE219B08F");

	private static readonly Guid RefactorReminderEmailForCodeReuse = new Guid("BEB51528-335F-4F29-A5BC-0B40E7C14FFF");

	private static readonly Guid SendHasProfilePictureInRefreshStatus = new Guid("CF9FC6AC-0BF4-4133-B6E2-4FD2C8E08412");

	internal static Lazy<Dictionary<string, Tuple<string, string, string>>> OwnerNotificationItemDict = new Lazy<Dictionary<string, Tuple<string, string, string>>>(() => new Dictionary<string, Tuple<string, string, string>>
	{
		{
			".pdf",
			new Tuple<string, string, string>("Open", "/images/pdf.png", "#0078d7")
		},
		{
			".jpg",
			new Tuple<string, string, string>("Open in Windows Photo Viewer", "/images/photo.png", "#0078d7")
		},
		{
			".gif",
			new Tuple<string, string, string>("Open in Windows Photo Viewer", "/images/photo.png", "#0078d7")
		},
		{
			".png",
			new Tuple<string, string, string>("Open in Windows Photo Viewer", "/images/photo.png", "#0078d7")
		},
		{
			".dotx",
			new Tuple<string, string, string>("Open in Word", "/images/256_icdotx.png", "#2b579a")
		},
		{
			".doc",
			new Tuple<string, string, string>("Open in Word", "/images/256_icdotx.png", "#2b579a")
		},
		{
			".docx",
			new Tuple<string, string, string>("Open in Word", "/images/256_icdocx.png", "#2b579a")
		},
		{
			".xlsx",
			new Tuple<string, string, string>("Open in Excel", "/images/savexc.png", "#217346")
		},
		{
			".xls",
			new Tuple<string, string, string>("Open in Excel", "/images/savexc.png", "#217346")
		},
		{
			".csv",
			new Tuple<string, string, string>("Open in Excel", "/images/savexc.png", "#217346")
		},
		{
			".pptx",
			new Tuple<string, string, string>("Open in PowerPoint", "/images/256_icpptx.png", "#d24726")
		},
		{
			".ppt",
			new Tuple<string, string, string>("Open in PowerPoint", "/images/256_icpptx.png", "#d24726")
		},
		{
			".ppsx",
			new Tuple<string, string, string>("Open in PowerPoint", "/images/256_icpptx.png", "#d24726")
		},
		{
			".one",
			new Tuple<string, string, string>("Open in OneNote", "/images/256_icone.png", "#5c2d91")
		},
		{
			".txt",
			new Tuple<string, string, string>("Open", "/images/file.png", "#0078d7")
		},
		{
			"default",
			new Tuple<string, string, string>("Open", "/images/file.png", "#0078d7")
		}
	});

	internal static Lazy<Dictionary<string, string>> platformDict = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>
	{
		{ "Windows NT 10.0", "Windows 10" },
		{ "Windows NT 6.3", "Windows 8.1" },
		{ "Windows NT 6.2", "Windows 8" },
		{ "Windows NT 6.1", "Windows 7" },
		{ "Windows NT 6.0", "Windows Vista" },
		{ "Windows NT 5.2", "Windows 2003" },
		{ "Windows NT 5.1", "Windows XP" },
		{ "Windows NT 5.0", "Windows 2000" },
		{ "compatible", "Windows 8.1" },
		{ "X11", "Linux" },
		{ "iPhone", "IPhone" },
		{ "iPad", "IPad" },
		{ "Macintosh", "Macintosh" },
		{ "edge", "Microsoft Edge" }
	});

	internal static string DirectUrlEmailQS = "e";

	internal static string DirectUrlEmailQS_Web = "1";

	internal static string DirectUrlEmailQS_DocLib = "2";

	internal static string DirectUrlEmailQS_List = "3";

	internal static string DirectUrlEmailQS_Document = "4";

	internal static string DirectUrlEmailQS_Folder = "5";

	internal static string DirectUrlEmailQS_ListItem = "6";

	private static readonly Guid SharePointUpsellKillswitch = new Guid("32363E33-F081-40AF-AE6C-3557E5E201F0");

	private static readonly Guid SendRequiresPasswordPropertyKillSwitchId = new Guid("19BE16D1-966D-4EA7-AF22-6A34822DABC1");

	private static Guid CheckOutboundMailUseClassicEmailTemplatesKillSwitch = new Guid("C345646B-43E7-4639-9531-FB257A12B957");

	private static Guid SuppportShortUrlInEmailSharing = new Guid("40A4B97A-374E-45E6-AD2E-E3C82887E809");

	internal static Dictionary<string, string> GetNotificationDict(SPUser requestor, SPListItem invitation, RequestedObjectInfo objectInfo, string invitationUrl)
	{
		try
		{
			if (requestor.Name == null || requestor.Email == null)
			{
				ULS.SendTraceTag(23094212u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:GetNotificationDict:: requestor name or email is null.");
				return null;
			}
			if (invitation[SPAccessRequestsUtility.FieldIds.RequestedFor] == null)
			{
				ULS.SendTraceTag(23094213u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:GetNotificationDict:: requestor for invitation is null.");
				return null;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("invitername", requestor.Name);
			dictionary.Add("inviteremail", requestor.Email);
			dictionary.Add("inviteeemail", (string)invitation[SPAccessRequestsUtility.FieldIds.RequestedFor]);
			dictionary.Add("itemname", objectInfo.ListItem.Name);
			dictionary.Add("removelink", (!string.IsNullOrEmpty(invitationUrl)) ? invitationUrl.Replace("acceptinvite.aspx", "RevokeInvite.aspx") : string.Empty);
			dictionary.Add("removeaccess", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess"));
			dictionary.Add("notifytype", NotificationType.Share.ToString());
			dictionary.Add("filelink", SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(invitation[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string));
			dictionary.Add("itemtype", (objectInfo.ListItem.Folder != null) ? "Folder" : ((objectInfo.ListItem.File != null) ? "File" : string.Empty));
			dictionary.Add("dateshared", (objectInfo.ListItem.Folder != null) ? objectInfo.ListItem.Folder.TimeLastModified.ToString("d") : ((objectInfo.ListItem.File != null) ? objectInfo.ListItem.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty));
			Dictionary<string, string> dictionary2 = dictionary;
			if (dictionary2["itemtype"].Equals("Folder"))
			{
				dictionary2["OneNote"] = (IsOneNoteFile(objectInfo.ListItem) ? ".one" : "0");
			}
			return dictionary2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23094215u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:GetNotificationDict:: enexpected failuree with thrown exception '{0}'.", ex.ToString());
			return null;
		}
	}

	internal static void ItemOwnerNotificationLogo(SPWeb web, Dictionary<string, string> notifyDict)
	{
		if (notifyDict["itemtype"].Equals("File"))
		{
			KeyValuePair<string, Tuple<string, string, string>> keyValuePair = OwnerNotificationItemDict.Value.FirstOrDefault((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals(Path.GetExtension(notifyDict["itemname"]), StringComparison.OrdinalIgnoreCase));
			if (keyValuePair.Key == null)
			{
				keyValuePair = OwnerNotificationItemDict.Value.First((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals("default"));
			}
			notifyDict.Add("filebutton", keyValuePair.Value.Item1);
			notifyDict.Add("logo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web)) + keyValuePair.Value.Item2);
			notifyDict.Add("buttoncolor", keyValuePair.Value.Item3);
		}
		else if (notifyDict.ContainsKey("OneNote") && notifyDict["OneNote"].Equals(".one"))
		{
			KeyValuePair<string, Tuple<string, string, string>> keyValuePair = OwnerNotificationItemDict.Value.FirstOrDefault((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals(".one", StringComparison.OrdinalIgnoreCase));
			notifyDict.Add("filebutton", keyValuePair.Value.Item1);
			notifyDict.Add("logo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web)) + keyValuePair.Value.Item2);
			notifyDict.Add("buttoncolor", keyValuePair.Value.Item3);
		}
		else
		{
			notifyDict.Add("logo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/folder.png"));
			notifyDict.Add("filebutton", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationOneDriveLocation"));
			KeyValuePair<string, Tuple<string, string, string>> keyValuePair = OwnerNotificationItemDict.Value.First((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals("default"));
			notifyDict.Add("buttoncolor", keyValuePair.Value.Item3);
		}
		notifyDict.Add("footerlogo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/microsoft.onedrive.png"));
	}

	internal static void UpdateTemplateNotification(Dictionary<string, string> notifyDict)
	{
		string empty = string.Empty;
		string text = notifyDict["TemplateName"];
		ULS.SendTraceTag(22095776u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.UpdateTemplateNotification:: sending notification email with current UI culture: {0}. The current thread culture is {1}: ", "SPSharingEmailHelper.UpdateTemplateNotification:: sending notification email For template {0} with current UI culture: {1}. The current thread culture is {2}: ", text, CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture), Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture));
		if (!File.Exists(text))
		{
			ULS.SendTraceTag(18437765u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "OwnerMessageBodyNotification: owner email template could not be found: '{0}'", text);
			notifyDict["BodyMessage"] = string.Empty;
			return;
		}
		string[] array = File.ReadAllLines(text);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(string.Join(Environment.NewLine, array));
		string text2 = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(22095777u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper.UpdateTemplateNotification:: body message for template used is {0}.", text2);
		}
		foreach (string key in notifyDict.Keys)
		{
			string match = "[" + key + "]";
			IEnumerable<string> source = from c in array
				where c.IndexOf(match) != -1
				select (c);
			if (!source.Any())
			{
				continue;
			}
			List<string> list = source.ToList();
			foreach (string item in list)
			{
				empty = item.Replace(match, GetDictValue(notifyDict, key));
				stringBuilder.Replace(item, empty);
				array = stringBuilder.ToString().Split(Environment.NewLine.ToCharArray()).ToArray();
			}
		}
		notifyDict["BodyMessage"] = stringBuilder.ToString();
	}

	internal static void ItemOwnerNotificationMetadata(Dictionary<string, string> notifyDict)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		notifyDict.Add("browser", current.Request.Browser.Browser);
		notifyDict.Add("timestamp", current.Timestamp.ToString("f"));
		string userAgent = current.Request.UserAgent;
		string text = string.Empty;
		if (!string.IsNullOrEmpty(userAgent))
		{
			int num = userAgent.IndexOf('(') + 1;
			int num2 = userAgent.IndexOf(';');
			if (num2 > num)
			{
				string key = userAgent.Substring(num, num2 - num);
				text = GetDictValue(platformDict.Value, key);
			}
			if (!string.IsNullOrEmpty(text))
			{
				notifyDict.Add("platform", string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem"), new object[1] { text }));
			}
			else
			{
				num2 = userAgent.IndexOf(')');
				if (num2 > num)
				{
					string[] array = userAgent.Substring(num, num2 - num).Split(';');
					if (array[0].Equals("linux", StringComparison.OrdinalIgnoreCase))
					{
						text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem"), new object[1] { array[2] });
						notifyDict.Add("platform", text);
					}
					else if (array[0].Equals("mobile", StringComparison.OrdinalIgnoreCase))
					{
						text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem"), new object[1] { array[1] });
						notifyDict.Add("platform", text);
					}
				}
			}
			if (userAgent.IndexOf("edge", StringComparison.OrdinalIgnoreCase) > 0)
			{
				notifyDict["browser"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem"), new object[1] { GetDictValue(platformDict.Value, "edge") });
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			notifyDict.Add("platform", string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem"), new object[1] { HttpContext.Current.Request.Browser.Platform }));
		}
	}

	internal static string GetSiteOwnerEmail(SPWeb web)
	{
		string text = string.Empty;
		if (web == null)
		{
			ULS.SendTraceTag(18916639u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.GetSiteOwnerEmail: web is null");
			return text;
		}
		try
		{
			SPUser owner = web.Site.GetOwner(bNoAdminCheck: true);
			if (owner == null)
			{
				ULS.SendTraceTag(22398980u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.GetSiteOwnerEmail has null site owner user.");
				return text;
			}
			text = owner.Email;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(18916640u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.GetSiteOwnerEmail has null or empty site owneremail. Falling back on emailwithfallback");
				text = web.Site.Owner.EmailWithFallback;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18916641u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.GetSiteOwnerEmail: {0}", ex.ToString());
		}
		return text;
	}

	internal static void OwnerNotificationMessageHeader(Dictionary<string, string> infoDict)
	{
		new StringBuilder();
		infoDict["showalert"] = "display:none";
		infoDict["alert"] = string.Empty;
		infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLink"), new object[1] { GetDictValue(infoDict, "removelink") });
		Enum.TryParse<NotificationType>(infoDict["notifytype"], out var result);
		switch (result)
		{
		case NotificationType.PeopleSharingLink:
		{
			string format = SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationPeople");
			infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, format, new object[3]
			{
				GetDictValue(infoDict, "invitername"),
				GetDictValue(infoDict, "inviteremail"),
				GetDictValue(infoDict, "itemname")
			});
			infoDict["subject"] = infoDict["status"];
			infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLinkPeople"), new object[1] { GetDictValue(infoDict, "removelink") });
			break;
		}
		case NotificationType.AnonymousNew:
			infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationAnonymousNew"), new object[3]
			{
				GetDictValue(infoDict, "invitername"),
				GetDictValue(infoDict, "inviteremail"),
				GetDictValue(infoDict, "itemname")
			});
			infoDict["subject"] = infoDict["status"];
			infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLinkAnonymous"), new object[1] { GetDictValue(infoDict, "removelink") });
			break;
		case NotificationType.AnonymousUpdate:
			infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationAnonymousUpdate"), new object[3]
			{
				GetDictValue(infoDict, "invitername"),
				GetDictValue(infoDict, "inviteremail"),
				GetDictValue(infoDict, "itemname")
			});
			infoDict["subject"] = infoDict["status"];
			infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLinkAnonymous"), new object[1] { GetDictValue(infoDict, "removelink") });
			break;
		case NotificationType.Share:
			infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationShared"), GetDictValue(infoDict, "invitername"), GetDictValue(infoDict, "inviteremail"), GetDictValue(infoDict, "itemname"), GetDictValue(infoDict, "inviteeemail"));
			infoDict["subject"] = infoDict["status"];
			break;
		case NotificationType.View:
			if (infoDict.ContainsKey("originalemail") && !string.IsNullOrEmpty(infoDict["originalemail"]) && !infoDict["inviteeemail"].Equals(infoDict["originalemail"], StringComparison.OrdinalIgnoreCase))
			{
				infoDict["showalert"] = "display:block";
				infoDict["alertstyle"] = "color: #333333; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; font-size: 14px; font-weight: normal; padding-bottom: 6px; padding-top: 6px;";
				infoDict["alertcolor"] = "#fff7e5";
				infoDict["alert"] = string.Format(SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationOriginallyShared") + "<span style='color:black'> {0} </span> " + SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationOn") + " {1}", infoDict["originalemail"], GetDictValue(infoDict, "dateshared"));
			}
			infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationView"), new object[3]
			{
				GetDictValue(infoDict, "inviteename"),
				GetDictValue(infoDict, "inviteeemail"),
				GetDictValue(infoDict, "itemname")
			});
			infoDict["subject"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationViewed"), new object[2]
			{
				GetDictValue(infoDict, "inviteeemail"),
				GetDictValue(infoDict, "itemname")
			});
			break;
		case NotificationType.ExternalPush:
			break;
		}
	}

	internal static string GetDictValue(Dictionary<string, string> infoVal, string key)
	{
		if (!infoVal.TryGetValue(key, out var value))
		{
			return string.Empty;
		}
		return value;
	}

	internal static bool SendRequestorNotification(SPCachedItemEventProperties eventProperties, string objRequestedTitle, SPUser reqByUser, SPUser reqForUser, string message, bool isMessageUpdate, int status)
	{
		ULS.SendTraceTag(7094549u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendRequestorNotification: Start");
		try
		{
			SPWeb web = eventProperties.Web;
			if (web == null || reqByUser == null || reqForUser == null)
			{
				return false;
			}
			SPListItem listItem = eventProperties.ListItem;
			SPObjectType requestedType = SPAccessRequestsUtility.DetermineSPObjectTypeRequested(listItem);
			bool isRequestOnBehalfMode = reqByUser.ID != reqForUser.ID;
			string text = reqForUser.Name;
			if (string.IsNullOrEmpty(text))
			{
				text = reqForUser.LoginName;
			}
			string strSubject = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_EmailSubjectToRequestor", objRequestedTitle);
			string bodyForEmailToRequestor = GetBodyForEmailToRequestor(listItem, requestedType, web, isMessageUpdate, status);
			if (!isMessageUpdate)
			{
				message = GetRequestorStatusChangeMessage(objRequestedTitle, text, isRequestOnBehalfMode, status);
			}
			return SendAccessRequestsEmail(eventProperties, null, message, reqByUser, null, strSubject, bodyForEmailToRequestor);
		}
		catch (SPException exception)
		{
			LogException("SendRequestorNotification", exception);
			return false;
		}
	}

	internal static bool SendSiteOwnerNotification(SPCachedItemEventProperties eventProperties, string objRequestedTitle, SPUser reqByUser, SPUser reqForUser, string message)
	{
		ULS.SendTraceTag(7094550u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendSiteOwnerNotification: Start");
		try
		{
			SPWeb web = eventProperties.Web;
			if (web == null || reqByUser == null || reqForUser == null)
			{
				return false;
			}
			string text = string.Empty;
			string[] array = null;
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
			if (SPContext.Current != null)
			{
				Guid groupId = web.Site.GroupId;
				if (!flag)
				{
					if (groupId != Guid.Empty)
					{
						array = TryGetGroupAdminMailAddresses(groupId.ToString(), web);
						if (array == null)
						{
							return false;
						}
					}
					else
					{
						text = web.GetRequestAccessEmail();
					}
				}
				else if (groupId != Guid.Empty && web.UseAccessRequestDefault)
				{
					array = TryGetGroupAdminMailAddresses(groupId.ToString(), web);
					if (array == null)
					{
						return false;
					}
				}
				else
				{
					text = web.GetRequestAccessEmail();
				}
			}
			else
			{
				text = web.GetRequestAccessEmail();
			}
			if (flag && web.UseAccessRequestDefault && web.Site.GroupId == Guid.Empty)
			{
				if (web.WebTemplateId == 21)
				{
					if (web.Site != null && web.Site.Owner != null && !string.IsNullOrEmpty(web.Site.Owner.Email))
					{
						text = web.Site.Owner.Email;
					}
				}
				else if (web.AssociatedOwnerGroup != null)
				{
					array = TryGetOwnersAddresses(web.AssociatedOwnerGroup);
				}
				else
				{
					text = web.Site.Owner.Email;
				}
			}
			else
			{
				string b = SPResource.GetString(CultureInfo.CurrentUICulture, "SomeoneExampleCom");
				string text2 = null;
				string text3 = "someone@example.com";
				if (web.LanguageCulture != null)
				{
					text2 = SPResource.GetString(web.LanguageCulture, "SomeoneExampleCom");
				}
				if (array == null && (string.Equals(text, b, StringComparison.OrdinalIgnoreCase) || (text2 != null && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase)) || (text3 != null && string.Equals(text, text3, StringComparison.OrdinalIgnoreCase))))
				{
					if (web.Site != null && web.Site.Owner != null && !string.IsNullOrEmpty(web.Site.Owner.Email))
					{
						text = web.Site.Owner.Email;
					}
					if (string.Equals(text, b, StringComparison.OrdinalIgnoreCase) || (text2 != null && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase)) || (text3 != null && string.Equals(text, text3, StringComparison.OrdinalIgnoreCase)))
					{
						ULS.SendTraceTag(7094551u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to send access request email, neither the specified access request email address nor the site collection owner have a valid email address. Address must be something other than 'someone@example.com'.");
						return false;
					}
				}
			}
			string text4 = reqByUser.Name;
			if (string.IsNullOrEmpty(text4))
			{
				text4 = reqByUser.LoginName;
			}
			string text5 = reqForUser.Name;
			if (string.IsNullOrEmpty(text5))
			{
				text5 = reqForUser.LoginName;
			}
			string empty = string.Empty;
			bool flag2 = reqByUser.ID != reqForUser.ID;
			empty = ((!flag2) ? GetSharingEmailSubjectForAccessRequest(objRequestedTitle, text4, web) : GetSharingEmailSubjectForAccessRequestOnBehalf(text4, objRequestedTitle, text5, web));
			string empty2 = string.Empty;
			SPListItem listItem = eventProperties.ListItem;
			int valueAsInt = 0;
			bool flag3 = SPAccessRequestsUtility.TryParseValueAsInt(listItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out valueAsInt);
			string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string);
			string messageCardstr = null;
			if (SPContext.Current != null && flag3)
			{
				string accReqID = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestId];
				empty2 = GetBodyForOneClickApprovalEmailToSiteOwner(web, accReqID, urlFromFieldUrlValueString);
				if (!flag2 && !CultureInfo.CurrentCulture.TextInfo.IsRightToLeft && !CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableAccessRequestMessageCard))
				{
					if (SPAccessRequestsUtility.TryGetFileName(web, listItem, urlFromFieldUrlValueString, out var fileName))
					{
						objRequestedTitle = fileName;
					}
					bool hasProfilePicture = false;
					if (!SPKillSwitch.IsActivated(SendHasProfilePictureInRefreshStatus, "04/11/2018", "Send hasprofilepicture in refresh status to help render profile picture in message card"))
					{
						hasProfilePicture = HasProfilePicture(reqByUser, web, eventProperties);
					}
					messageCardstr = SPAccessRequestMessageCard.GetMessageCardJsonStr(message, web, listItem.UniqueId.ToString(), reqByUser, objRequestedTitle, urlFromFieldUrlValueString, hasProfilePicture);
				}
			}
			else
			{
				empty2 = GetBodyForEmailToSiteOwner(web, urlFromFieldUrlValueString);
			}
			if (array == null)
			{
				return SendAccessRequestsEmail(eventProperties, reqByUser, message, null, text, empty, empty2, messageCardstr);
			}
			bool flag4 = false;
			string[] array2 = array;
			foreach (string recipientEmailAddress in array2)
			{
				try
				{
					flag4 |= SendAccessRequestsEmail(eventProperties, reqByUser, message, null, recipientEmailAddress, empty, empty2, messageCardstr);
				}
				catch (FormatException ex)
				{
					ULS.SendTraceTag(8185812u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, $"FormatException thrown sending access request email to one owner out of many: {ex.ToString()}");
				}
			}
			return flag4;
		}
		catch (SPException exception)
		{
			LogException("SendSiteOwnerNotification", exception);
			return false;
		}
	}

	private static bool HasProfilePicture(SPUser reqByUser, SPWeb web, SPCachedItemEventProperties eventProperties)
	{
		string senderFullName = string.Empty;
		string senderPictureUrl = string.Empty;
		if (reqByUser != null)
		{
			GetSenderInfo(eventProperties.SenderInfo, web, reqByUser, out senderFullName, out senderPictureUrl);
		}
		List<EmbeddedAttachment> embeddedAttachments = new List<EmbeddedAttachment>();
		return SPMailMessageHelper.AddImageAttachmentFromContentDatabase(senderPictureUrl, SENDER_PICTURE_CONTENT_ID, embeddedAttachments) != null;
	}

	private static string[] TryGetOwnersAddresses(SPGroup group)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper.TryGetOwnersAddresses", TaggingUtilities.ReserveTag(35456200u), TaggingUtilities.ReserveTag(35456201u), TaggingUtilities.ReserveTag(35456202u), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_TryGetOwnersAddresses);
		List<string> list = new List<string>();
		try
		{
			foreach (SPUser user in group.Users)
			{
				if (SPUtility.IsValidEmailAddress(user.Email))
				{
					list.Add(user.Email);
				}
				else
				{
					ULS.SendTraceTag(35456203u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryGetOwnersAddresses:Invalid email address found for user: " + user);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
		}
		return list.ToArray();
	}

	private static string[] TryGetGroupAdminMailAddresses(string groupIdStr, SPWeb web)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetGroupMailForSiteOwnerNotification", TaggingUtilities.ReserveTag(8185813u), TaggingUtilities.ReserveTag(8185814u), TaggingUtilities.ReserveTag(8185815u));
		try
		{
			if (Guid.TryParse(groupIdStr, out var result))
			{
				string[] groupAdminEmails = FederatedDirectoryUtilities.GetGroupAdminEmails(result, web);
				if (groupAdminEmails.Length == 0)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8185816u), "No group admin emails were returned at all");
					return null;
				}
				sPReliabilityMonitor.Success();
				return groupAdminEmails;
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8185817u), "GroupId was not a valid Guid");
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8185818u), ex);
		}
		return null;
	}

	private static string GetSharingEmailSubjectForAccessRequestOnBehalf(string reqByDisplayName, string objRequestedTitle, string reqForUserDisplayName, SPWeb web)
	{
		CultureInfo accessRequestEmailCulture = GetAccessRequestEmailCulture(web);
		return SPResource.GetString(accessRequestEmailCulture, "AccReqOnBehalf_EmailSubjectToOwner", reqByDisplayName, objRequestedTitle, reqForUserDisplayName);
	}

	internal static bool TryGetInvitationLink(SPCachedItemEventProperties properties, out Uri invitationLink)
	{
		bool flag = false;
		invitationLink = null;
		try
		{
			if (properties == null)
			{
				ULS.SendTraceTag(7094552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: parameters properties is null.");
				return false;
			}
			SPListItem listItem = properties.ListItem;
			SPWeb web = properties.Web;
			return TryGetInvitationLink(web, listItem, out invitationLink);
		}
		catch (SPException exception)
		{
			LogException("TryGetInvitationLink", exception);
			return false;
		}
	}

	internal static bool TryGetInvitationLink(SPWeb web, SPListItem item, out Uri invitationLink)
	{
		bool result = false;
		invitationLink = null;
		try
		{
			if (web == null)
			{
				ULS.SendTraceTag(7094553u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: parameter web is null.");
				return false;
			}
			if (item == null)
			{
				ULS.SendTraceTag(7094554u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: parameter item is null.");
				return false;
			}
			RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(item, web);
			if (requestedObjectInfo.Site == null)
			{
				ULS.SendTraceTag(7094555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: Could not get site object.");
			}
			else if (!requestedObjectInfo.Site.ShareByEmailEnabled)
			{
				ULS.SendTraceTag(7094556u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryGetInvitationLink: ShareByEmail is disabled.");
			}
			else
			{
				string text = (string)item[SPAccessRequestsUtility.FieldIds.RequestId];
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(7094557u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: Invitation id is empty.");
				}
				else
				{
					invitationLink = SPAccessRequestsUtility.GetInvitationLink(web, requestedObjectInfo.List, requestedObjectInfo.ListItem, text);
					if (null == invitationLink)
					{
						ULS.SendTraceTag(7094558u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: Could not get invitation link.");
					}
					else
					{
						result = true;
					}
				}
			}
		}
		catch (SPException exception)
		{
			LogException("TryGetInvitationLink", exception);
			result = false;
		}
		return result;
	}

	private static string GetInvitationId(SPCachedItemEventProperties properties)
	{
		string result = string.Empty;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenExtendedInvitationIdLogging))
		{
			try
			{
				result = (string)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestId];
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18163097u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to obtain invitationId for SP reliability logging. '{0}'", ex.Message);
			}
		}
		return result;
	}

	private static SPReliabilityMonitor GetInvitationReliabilityMonitor(string invitationId, out Dictionary<string, object> props)
	{
		props = null;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenExternalSharingFunnelOffer))
		{
			uint startTag = TaggingUtilities.ReserveTag(9179419u);
			uint successTag = TaggingUtilities.ReserveTag(9179420u);
			uint unexpectedFailureTag = TaggingUtilities.ReserveTag(9179421u);
			props = new Dictionary<string, object>();
			props.Add("InvitationId", invitationId);
			return new SPReliabilityMonitor("AuthZenExternalSharingFunnelOffer", startTag, successTag, unexpectedFailureTag, SPLogType.Engagement, props);
		}
		return null;
	}

	internal static bool SendInvitation(SPCachedItemEventProperties properties, bool isMessageUpdate, out ErrorStatus errorStatus)
	{
		Dictionary<string, object> props = null;
		errorStatus = ErrorStatus.Undefined;
		bool flag = false;
		SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		SPReliabilityMonitor sPReliabilityMonitor = null;
		try
		{
			string invitationId = GetInvitationId(properties);
			sPReliabilityMonitor = (string.IsNullOrEmpty(properties.AnonymousLink) ? GetInvitationReliabilityMonitor(invitationId, out props) : GetInvitationReliabilityMonitor("ExternalAnonymousShare", out props));
			using (sPReliabilityMonitor)
			{
				bool flag2 = false;
				bool flag3 = false;
				Dictionary<string, string> dictionary = null;
				SPListItem listItem = properties.ListItem;
				SPWeb web = properties.Web;
				ISendInvitationMail invitationMailSender = SendInvitationMailProvider.InvitationMailSender;
				if (invitationMailSender == null)
				{
					flag3 = true;
				}
				else if (!string.IsNullOrEmpty(properties.AnonymousLink))
				{
					invitationMailSender.CurrentWeb = web;
					if (!SPKillSwitch.IsActivated(reminderEmailInSendInvitation, "03/19/2018", "Reminder email works in SendInvitation function") && properties.CanSendReminderIfEnabled)
					{
						string sharingLink = properties.AnonymousLink;
						SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(web, listItem, properties.RequestedBy, string.Empty, properties.SharingLinkInfo, new List<string> { properties.RequestedForEmail }, ref sharingLink);
						properties.AnonymousLink = sharingLink;
					}
					flag = invitationMailSender.SendAnonymousItemSharingMail(properties.RequestedBy.Name, properties.RequestedBy.Email, properties.RequestedForEmail, string.Empty, properties.ListItem.Name, properties.AnonymousLink, string.Empty, out errorCode);
				}
				else
				{
					RequestedObjectInfo objectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(listItem, web);
					if (objectInfo.Site != null && objectInfo.Site.ShareByEmailEnabled)
					{
						SPUser user = null;
						int userId = (int)listItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
						if (SPAccessRequestsUtility.TryGetSiteSPUserFromId(web, userId, out user))
						{
							string name = user.Name;
							string email = user.Email;
							string text = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedFor];
							string emailCustomMessageFromItem = SPAccessRequestsOperationHandler.GetEmailCustomMessageFromItem(properties);
							string text2 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
							string invitationId2 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestId];
							Uri invitationLink = SPAccessRequestsUtility.GetInvitationLink(web, objectInfo.List, objectInfo.ListItem, invitationId2);
							string text3 = ((invitationLink != null) ? invitationLink.AbsoluteUri : null);
							if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OwnerNotificationEmail))
							{
								if (web.WebTemplate == "SPSPERS" && user.LoginName != null && !user.LoginName.Equals(web.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
								{
									if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(objectInfo.ListItem))
									{
										string propertyValue = null;
										SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
										SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "OwnerNotificationReshare", out propertyValue);
										if (propertyValue != null && !Convert.ToBoolean(propertyValue))
										{
											ULS.SendTraceTag(18974151u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The reshare owner notification is not enabled on at tenant settings");
										}
										else
										{
											flag2 = true;
											ULS.SendTraceTag(19427859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The Email Owner Notification will be trigerred");
											dictionary = GetNotificationDict(user, listItem, objectInfo, text3);
											if (dictionary == null)
											{
												ULS.SendTraceTag(23094216u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The Email Owner Notification has failures in getting the needed values, we will not trigger owner notification.");
											}
										}
									}
									else
									{
										ULS.SendTraceTag(24127053u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The Email Owner Notification will not be trigerred because the item is a onenote section group");
									}
								}
							}
							else
							{
								ULS.SendTraceTag(18437766u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper: Flight OwnerNotificationEmail is not enabled");
							}
							ULS.SendTraceTag(7094559u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Getting invitation email provider to send an invitation to '{0}'", text);
							if (invitationMailSender != null)
							{
								invitationMailSender.CurrentWeb = web;
								if (objectInfo.ListItem != null)
								{
									AnonymousLinkType anonymousLinkType;
									SharingLinkInfo sharingLinkInfo;
									string sharingLink2 = SPAccessRequestsUtility.GetSharingLinkFromInvitation(properties, objectInfo.SecurableObject, out anonymousLinkType, out sharingLinkInfo);
									if (!string.IsNullOrEmpty(sharingLink2))
									{
										if (!SPKillSwitch.IsActivated(reminderEmailInSendInvitation, "03/19/2018", "Reminder email works in SendInvitation function") && properties.CanSendReminderIfEnabled)
										{
											SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(web, listItem, user, emailCustomMessageFromItem, sharingLinkInfo, new List<string> { text }, ref sharingLink2);
										}
										flag = invitationMailSender.SendAnonymousItemSharingMail(name, email, text, emailCustomMessageFromItem, text2, sharingLink2, text3, out errorCode);
									}
									else
									{
										if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalMicroServiceNotification))
										{
											ULS.SendTraceTag(25481504u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendInvitation:Sending item invitations via microsservice for external users.");
											flag = ExternalPushEmailNotification(web, objectInfo.ListItem, new List<string> { text }, NotificationType.EmailInvitation, user, emailCustomMessageFromItem, text3);
										}
										else
										{
											flag = invitationMailSender.SendAuthenticatedItemSharingMail(name, email, text, emailCustomMessageFromItem, text2, text3, out errorCode);
										}
										if (flag2)
										{
											if (string.IsNullOrEmpty(GetSiteOwnerEmail(web)))
											{
												LogException("SendInvitation-NotifyOwnerForExternalUser", new SPException("site owner email is not set"));
											}
											else
											{
												NotifyOwnerForExternalSharing(web, dictionary);
											}
										}
									}
								}
								else
								{
									flag = invitationMailSender.SendSiteSharingMail(name, email, text, emailCustomMessageFromItem, text2, text3, out errorCode);
								}
							}
							else
							{
								ULS.SendTraceTag(7094560u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sending invitations is not supported in this configuration");
								flag3 = true;
							}
						}
						else
						{
							sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(9179423u), "Could not find user.", props);
						}
					}
					else
					{
						ULS.SendTraceTag(7094561u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Target resource is in a site where share-by-email is not enabled.  Invitation email will not be sent.");
						sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(9179424u), "Shared by Email is not enabled.", props);
					}
				}
				if (sPReliabilityMonitor != null && flag)
				{
					if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenExtendedInvitationIdLogging))
					{
						props = new Dictionary<string, object>();
						if (!string.IsNullOrEmpty(properties.AnonymousLink))
						{
							props.Add("AnonymousLinkPropertyName", properties.AnonymousLink);
							props.Add("InvitationId", string.Empty);
							if (properties.RequestedBy != null && !string.IsNullOrEmpty(properties.RequestedBy.Email))
							{
								MailAddress mailAddress = new MailAddress(properties.RequestedBy.Email);
								props.Add("EmailDomain", mailAddress.Host);
							}
							else
							{
								props.Add("EmailDomain", "InvitationSentButEmailFieldBlank_Anonymous");
							}
						}
						else
						{
							props.Add("InvitationId", (string)listItem[SPAccessRequestsUtility.FieldIds.RequestId]);
							string text4 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedFor];
							if (!string.IsNullOrEmpty(text4))
							{
								MailAddress mailAddress2 = new MailAddress(text4);
								props.Add("EmailDomain", mailAddress2.Host);
							}
							else
							{
								props.Add("EmailDomain", "InvitationSentButEmailFieldBlank");
							}
						}
					}
					sPReliabilityMonitor.Success(props);
				}
				if (flag3)
				{
					ULS.SendTraceTag(20977242u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sending invitations is not supported in this configuration");
					string message = "Failed to send an invitation email";
					sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(9179422u), message, props);
					throw new InvalidOperationException(message);
				}
				if (!flag && errorCode != SPSmtpClient.EmailStatusCode.Undefined)
				{
					switch (errorCode)
					{
					case SPSmtpClient.EmailStatusCode.UnknownFailure:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21305222u), new Exception("SPSharingEmailHelper: send invitation failed with unknown failure. Failure is with error code " + errorCode), props);
						errorStatus = ErrorStatus.UnexpectedFailure;
						break;
					case SPSmtpClient.EmailStatusCode.NullEmailMessage:
					case SPSmtpClient.EmailStatusCode.NoRecipient:
					case SPSmtpClient.EmailStatusCode.OutboundSmtp:
					case SPSmtpClient.EmailStatusCode.MailboxNameNotAllowed:
					case SPSmtpClient.EmailStatusCode.ServiceNotAvailable:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21305223u), new Exception($"SPSharingEmailHelper: send invitation failed with error code {errorCode.ToString()} and this is classified as unexpected failure."), props);
						errorStatus = ErrorStatus.UnexpectedFailure;
						break;
					default:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20514014u), "SPSharingEmailHelper: send invitation failed with expected failure. Failure is with error code " + errorCode);
						errorStatus = ErrorStatus.ExpectedFailure;
						break;
					}
				}
				return flag;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21763613u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitation: Exception in sending invitation: {0}", ex.ToString());
			if (sPReliabilityMonitor != null)
			{
				if (flag)
				{
					sPReliabilityMonitor.Success();
					errorStatus = ErrorStatus.ExpectedFailure;
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(ex, props);
					errorStatus = ErrorStatus.UnexpectedFailure;
				}
			}
			return flag;
		}
	}

	internal static void TaskSendInvitation(TaskCachedProperties properties)
	{
		SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		_ = properties.InvitationId;
		SPSite taskSite = null;
		SPWeb taskWeb = null;
		bool isInvitationSent = false;
		bool notifyOwner = false;
		Guid guid = ULS.CorrelationGet();
		ULS.CorrelationStart(guid);
		new Dictionary<string, string>();
		ItemOwnerNotificationMetadata(properties.TemplateDict);
		properties.TemplateDict.Add("TemplateName", SPUtility.GetVersionedGenericSetupPath("Template\\layouts\\" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\OwnerNotificationEmail.htm", 15));
		Task.Run(delegate
		{
			try
			{
				ISendInvitationMail invitationMailSender = SendInvitationMailProvider.InvitationMailSender;
				if (invitationMailSender == null)
				{
					ULS.SendTraceTag(25261531u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation: invitationMailSender is null");
				}
				else
				{
					taskSite = new SPSite(properties.SiteId);
					if (taskSite == null)
					{
						ULS.SendTraceTag(25261532u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation: site is null.");
					}
					else
					{
						taskWeb = taskSite.OpenWeb(properties.WebId);
						invitationMailSender.CurrentWeb = taskWeb;
						SPListItem itemById = taskWeb.Lists[properties.ListId].GetItemById(properties.ListItemId);
						if (itemById == null)
						{
							ULS.SendTraceTag(25261533u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation: listitem is null.");
						}
						else if (!string.IsNullOrEmpty(properties.AnonymousLink))
						{
							isInvitationSent = invitationMailSender.SendAnonymousItemSharingMail(properties.RequestedByName, properties.RequestedByEmail, properties.RequestedForEmail, string.Empty, itemById.Name, properties.AnonymousLink, string.Empty, out errorCode);
						}
						else
						{
							RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(itemById, taskWeb);
							if (requestedObjectInfo.Site != null && requestedObjectInfo.Site.ShareByEmailEnabled)
							{
								SPUser user = null;
								int reqByUserId = properties.ReqByUserId;
								if (SPAccessRequestsUtility.TryGetSiteSPUserFromId(taskWeb, reqByUserId, out user))
								{
									string name = user.Name;
									string email = user.Email;
									string requestedForEmail = properties.RequestedForEmail;
									string extendedWelcomeEmailBody = properties.ExtendedWelcomeEmailBody;
									string text = itemById[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle] as string;
									string invitationId = itemById[SPAccessRequestsUtility.FieldIds.RequestId] as string;
									Uri invitationLink = SPAccessRequestsUtility.GetInvitationLink(taskWeb, requestedObjectInfo.List, requestedObjectInfo.ListItem, invitationId);
									string text2 = ((invitationLink != null) ? invitationLink.AbsoluteUri : null);
									invitationMailSender.CurrentWeb = taskWeb;
									if (requestedObjectInfo.ListItem != null)
									{
										AnonymousLinkType anonymousLinkType;
										SharingLinkInfo sharingLinkInfo;
										string sharingLink = SPAccessRequestsUtility.GetSharingLinkFromInvitation(itemById, requestedObjectInfo.SecurableObject, out anonymousLinkType, out sharingLinkInfo);
										if (!string.IsNullOrEmpty(sharingLink))
										{
											if (!SPKillSwitch.IsActivated(reminderEmailSupportTaskSendInvitation, "03/19/2018", "Reminder email works in TaskSendInvitation function") && properties.CanSendReminderIfEnabled)
											{
												SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(taskWeb, itemById, user, extendedWelcomeEmailBody, sharingLinkInfo, new List<string> { requestedForEmail }, ref sharingLink);
											}
											isInvitationSent = invitationMailSender.SendAnonymousItemSharingMail(name, email, requestedForEmail, extendedWelcomeEmailBody, text, sharingLink, text2, out errorCode);
										}
										else
										{
											isInvitationSent = invitationMailSender.SendAuthenticatedItemSharingMail(name, email, requestedForEmail, extendedWelcomeEmailBody, text, text2, out errorCode);
											notifyOwner = true;
										}
									}
									else
									{
										isInvitationSent = invitationMailSender.SendSiteSharingMail(name, email, requestedForEmail, extendedWelcomeEmailBody, text, text2, out errorCode);
									}
									if (!isInvitationSent && errorCode != SPSmtpClient.EmailStatusCode.Undefined)
									{
										ULS.SendTraceTag(25261534u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation:Failed to send email invitation for invitee email: '{0}'. Error code is: '{1}'.", requestedForEmail, errorCode.ToString());
									}
									else
									{
										ULS.SendTraceTag(25261535u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::TaskSendInvitation:Invitation sent successfully to invitee email address: '{0}'.", requestedForEmail);
										if (notifyOwner && taskWeb.WebTemplate == "SPSPERS" && user.LoginName != null && !user.LoginName.Equals(taskWeb.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
										{
											if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(requestedObjectInfo.ListItem))
											{
												SPInvitationCreationResult item = new SPInvitationCreationResult(succeeded: true, requestedForEmail)
												{
													InvitationLink = invitationLink
												};
												List<SPInvitationCreationResult> invitations = new List<SPInvitationCreationResult> { item };
												ULS.SendTraceTag(25261536u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::TaskOwnerNotification will be called.");
												TaskOwnerNotification(taskWeb, requestedObjectInfo.List, requestedObjectInfo.ListItem, invitations, taskWeb.CurrentUser, properties.TemplateDict);
											}
											else
											{
												ULS.SendTraceTag(25809951u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::TaskOwnerNotification not sending owner notification for class notebook section group.");
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25261537u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation:Failure in sending invitation. Exception thrown is: '{0}'.", ex.ToString());
			}
			finally
			{
				if (taskWeb != null)
				{
					taskWeb.Dispose();
				}
				if (taskSite != null)
				{
					taskSite.Dispose();
				}
				ULS.CorrelationEnd();
			}
		});
	}

	internal static bool SendPeopleSharingLinkInvitation(SPWeb web, SPListItem item, Uri peopleSharingLink, SPUser requestor, string inviteeEmail, string messageBody, SharingLinkInfo sharingLinkInfo, bool canSendReminderIfEnabled)
	{
		bool flag = false;
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SendPeopleSharingLinkInvitation", TaggingUtilities.ReserveTag(23978883u), TaggingUtilities.ReserveTag(23978884u), TaggingUtilities.ReserveTag(23978885u), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPeopleSharingLinkInvitation))
		{
			try
			{
				ISendInvitationMail invitationMailSender = SendInvitationMailProvider.InvitationMailSender;
				SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
				if (invitationMailSender == null)
				{
					ULS.SendTraceTag(23978886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:SendPeopleSharingLinkInvitation: Sending invitations is not supported in this configuration");
					string message = "Failed to send an invitation email";
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23978887u), message);
					throw new InvalidOperationException(message);
				}
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalMicroServiceNotification))
				{
					ULS.SendTraceTag(25481505u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendPeopleSharingLinkInvitation:Sending sharing link invitation via microsservice for external users.");
					flag = ExternalPushEmailNotification(web, item, new List<string> { inviteeEmail }, NotificationType.EmailInvitation, requestor, messageBody, peopleSharingLink.AbsoluteUri, sharingLinkInfo, canSendReminderIfEnabled);
				}
				else
				{
					invitationMailSender.CurrentWeb = web;
					string name = requestor.Name;
					string email = requestor.Email;
					string displayName = item.DisplayName;
					string sharingLink = peopleSharingLink.AbsoluteUri;
					if (!SPKillSwitch.IsActivated(reminderEmailInSendPeopleSharingLinkInvitation, "03/19/2018", "Reminder email works in SendPeopleSharingLinkInvitation function") && canSendReminderIfEnabled)
					{
						SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(web, item, requestor, messageBody, sharingLinkInfo, new List<string> { inviteeEmail }, ref sharingLink);
					}
					flag = invitationMailSender.SendAuthenticatedItemSharingMail(name, email, inviteeEmail, messageBody, displayName, sharingLink, out errorCode);
				}
				if (!flag && errorCode != SPSmtpClient.EmailStatusCode.Undefined)
				{
					switch (errorCode)
					{
					case SPSmtpClient.EmailStatusCode.UnknownFailure:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23978888u), new Exception("SPSharingEmailHelper:SendPeopleSharingLinkInvitation failed with unknown failure."));
						break;
					case SPSmtpClient.EmailStatusCode.NullEmailMessage:
					case SPSmtpClient.EmailStatusCode.NoRecipient:
					case SPSmtpClient.EmailStatusCode.OutboundSmtp:
					case SPSmtpClient.EmailStatusCode.NonSetReceipentAddress:
					case SPSmtpClient.EmailStatusCode.MailboxNameNotAllowed:
					case SPSmtpClient.EmailStatusCode.ServiceNotAvailable:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23978889u), $"SPSharingEmailHelper:SendPeopleSharingLinkInvitation failed with error code {errorCode.ToString()} and this is classified as unexpected failure.");
						break;
					default:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23978890u), "SPSharingEmailHelper:SendPeopleSharingLinkInvitation send invitation failed with expected failure. Failure is with error code:" + errorCode);
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23978891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper:SendPeopleSharingLinkInvitation Error in sending invitation with exception {0}", ex.ToString());
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
		}
		return flag;
	}

	internal static void NotifyOwnerForPeopleSharingLink(SPWeb web, SPListItem item, SPUser requestor)
	{
		if (web == null)
		{
			ULS.SendTraceTag(24514960u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: Web is null, owner notifcation will not be triggered");
			return;
		}
		if (item == null)
		{
			ULS.SendTraceTag(24514961u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: Item is null, owner notifcation will not be triggered");
			return;
		}
		if (requestor == null)
		{
			ULS.SendTraceTag(24514962u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: Requestor is null, owner notifcation will not be triggered");
			return;
		}
		ULS.SendTraceTag(24514963u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: The Email Owner Notification will be triggered");
		string value = string.Empty;
		if (item.ParentList != null)
		{
			value = (SPKillSwitch.IsActivated(ManagePermissionsKillSwitchId, "2/15/2018", "Remove access link goes to manage permissions pane") ? web.Site.MakeFullUrl(SPHttpUtility.UrlPathEncode(item.ParentList.DefaultViewUrl, allowHashParameter: false) + "?sharingDialogForListItemId=" + item.ID) : web.Site.MakeFullUrl(string.Concat(SPHttpUtility.UrlPathEncode(item.ParentList.DefaultViewUrl, allowHashParameter: false), "?managePermissionsForListItemId=", item.UniqueId, "&p=true")));
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("invitername", requestor.Name);
		dictionary.Add("inviteremail", requestor.Email);
		dictionary.Add("inviteeemail", "PeopleSharingLink");
		dictionary.Add("itemname", item.Name);
		dictionary.Add("removelink", value);
		dictionary.Add("removeaccess", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess"));
		dictionary.Add("notifytype", NotificationType.PeopleSharingLink.ToString());
		dictionary.Add("filelink", SPObjectSharingInformation.GetDirectUrl(item, bEncode: true));
		dictionary.Add("itemtype", (item.Folder != null) ? "Folder" : ((item.File != null) ? "File" : string.Empty));
		dictionary.Add("dateshared", (item.Folder != null) ? item.Folder.TimeLastModified.ToString("d") : ((item.File != null) ? item.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty));
		Dictionary<string, string> dictionary2 = dictionary;
		if (dictionary2["itemtype"].Equals("Folder"))
		{
			dictionary2["OneNote"] = (IsOneNoteFile(item) ? ".one" : "0");
		}
		NotifyOwnerForExternalSharing(web, dictionary2);
	}

	internal static void NotifyOwnerForExternalSharing(SPWeb web, Dictionary<string, string> notifyDict)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("NotifyOwnerForExternalSharing", TaggingUtilities.ReserveTag(21763614u), TaggingUtilities.ReserveTag(21763615u), TaggingUtilities.ReserveTag(21763616u));
		try
		{
			if (notifyDict == null)
			{
				ULS.SendTraceTag(23094217u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::NotifyOwnerForExternalSharing: notifydict is null.");
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23094218u), "Unexpected Empty Notification Dictionary");
				return;
			}
			ULS.SendTraceTag(18666767u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-NotifyOwnerForExternalSharing: Sending Email to Invitee Email address {0} has started.", notifyDict["inviteeemail"]);
			ItemOwnerNotificationLogo(web, notifyDict);
			ItemOwnerNotificationMetadata(notifyDict);
			OwnerNotificationMessageHeader(notifyDict);
			string strSubdir = "Template\\layouts\\" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\OwnerNotificationEmail.htm";
			notifyDict.Add("TemplateName", SPUtility.GetVersionedGenericSetupPath(strSubdir, 15));
			notifyDict.Add("ReceipentAddress", GetSiteOwnerEmail(web));
			UpdateTemplateNotification(notifyDict);
			SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			bool flag = SendNotificationForTemplate(web, notifyDict, out errorCode);
			if (sPReliabilityMonitor != null)
			{
				if (!flag && errorCode != SPSmtpClient.EmailStatusCode.Undefined)
				{
					switch (errorCode)
					{
					case SPSmtpClient.EmailStatusCode.UnknownFailure:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21763617u), new Exception("SPSharingEmailHelper:NotifyOwnerForExternalSharing failed with unknown failure. Failure is with error code " + errorCode));
						break;
					case SPSmtpClient.EmailStatusCode.NullEmailMessage:
					case SPSmtpClient.EmailStatusCode.NoRecipient:
					case SPSmtpClient.EmailStatusCode.OutboundSmtp:
					case SPSmtpClient.EmailStatusCode.NonSetReceipentAddress:
					case SPSmtpClient.EmailStatusCode.MailboxNameNotAllowed:
					case SPSmtpClient.EmailStatusCode.ServiceNotAvailable:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21763618u), $"SPSharingEmailHelper:NotifyOwnerForExternalSharing failed with error code {errorCode.ToString()} and this is classified as unexpected failure.");
						break;
					default:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763619u), "SPSharingEmailHelper:NotifyOwnerForExternalSharing send invitation failed with expected failure. Failure is with error code:" + errorCode);
						break;
					}
				}
				else
				{
					sPReliabilityMonitor.Success();
				}
			}
			else
			{
				ULS.SendTraceTag(21763648u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper:NotifyOwnerForExternalSharing exiting with returned value of {0} and errorcode of {1},", flag, errorCode.ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21763649u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper:NotifyOwnerForExternalSharing Error in owner notification with exception {0}", ex.ToString());
			sPReliabilityMonitor?.UnexpectedFailure(ex);
		}
	}

	internal static bool ExternalPushEmailNotification(SPWeb web, SPListItem sharedItem, List<string> inviteeEmailList, NotificationType notifyType, SPUser requester, string customMessage = null, string peopleSharingLink = null, SharingLinkInfo sharingLinkInfo = null, bool canSendReminderIfEnabled = false)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		List<string> list = null;
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
		SPReliabilityMonitor sPReliabilityMonitor = ((!flag) ? new SPReliabilityMonitor("ExternalPushEmailNotification", TaggingUtilities.ReserveTag(22880322u), TaggingUtilities.ReserveTag(22880323u), TaggingUtilities.ReserveTag(22880324u)) : new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25266392u), TaggingUtilities.ReserveTag(25266393u), TaggingUtilities.ReserveTag(25266394u), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_PushOwnerNotification));
		using (sPReliabilityMonitor)
		{
			try
			{
				List<ActivityIdentity> recipients = new List<ActivityIdentity>();
				SharePointIdentity val = new SharePointIdentity();
				((AzureAdActivityIdentityBase)val).Email = requester.Email;
				((ActivityIdentity)val).FriendlyName = requester.Name;
				((AzureAdUserActivityIdentity)val).UserType = (UserType)((requester.IsShareByEmailGuestUser | requester.IsShareByLinkGuestUser) ? 1 : 0);
				val.IsAnonymous = requester.IsShareByLinkGuestUser;
				((AzureAdActivityIdentityBase)val).ObjectId = string.Empty;
				((AzureAdActivityIdentityBase)val).TenantUrl = string.Empty;
				((AzureAdUserActivityIdentity)val).UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(requester.LoginName);
				SharePointIdentity sharer = val;
				ShareActivityEvent shareActivityEvent = GetShareActivityEvent(web, sharedItem, peopleSharingLink, sharingLinkInfo.RequiresPassword, sharer);
				switch (notifyType)
				{
				case NotificationType.AnonymousNew:
				case NotificationType.AnonymousUpdate:
					shareActivityEvent.AnonymousLinkCreated = true;
					((ActivityEvent)shareActivityEvent).SendEmail = false;
					break;
				case NotificationType.ExternalPush:
					((ActivityEvent)shareActivityEvent).SendEmail = false;
					shareActivityEvent.AnonymousLinkCreated = false;
					inviteeEmailList.ForEach(delegate(string c)
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Expected O, but got Unknown
						List<ActivityIdentity> list2 = recipients;
						EmailIdentity val2 = new EmailIdentity();
						val2.Email = c;
						list2.Add((ActivityIdentity)(object)val2);
					});
					break;
				case NotificationType.EmailInvitation:
				{
					((ActivityEvent)shareActivityEvent).SendEmail = true;
					shareActivityEvent.AnonymousLinkCreated = false;
					inviteeEmailList.ForEach(delegate(string c)
					{
						//IL_0006: Unknown result type (might be due to invalid IL or missing references)
						//IL_000c: Expected O, but got Unknown
						List<ActivityIdentity> list2 = recipients;
						EmailIdentity val2 = new EmailIdentity();
						val2.Email = c;
						list2.Add((ActivityIdentity)(object)val2);
					});
					string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
					if (bccListForEmailSharing != null && bccListForEmailSharing.Length > 0)
					{
						list = bccListForEmailSharing.ToList();
						ULS.SendTraceTag(25481506u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::ExternalPushEmailNotification: BCC users.");
					}
					string clickThroughId = null;
					if (!SPKillSwitch.IsActivated(reminderEmailInExternalPushEmailNotification, "03/19/2018", "Reminder email works in ExternalPushEmailNotification function") && SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, peopleSharingLink, null, inviteeEmailList, skipCheckClickThroughId: true) && canSendReminderIfEnabled)
					{
						clickThroughId = SPShareByLinkHelper.GenerateClickThroughId();
					}
					SPSharingEmailDataProvider sPSharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, null, inviteeEmailList, null, list, sharedItem, customMessage, CultureInfo.CurrentUICulture, null, peopleSharingLink, clickThroughId);
					sPSharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEvent);
					if (!SPKillSwitch.IsActivated(reminderEmailInExternalPushEmailNotification, "03/19/2018", "Reminder email works in ExternalPushEmailNotification function") && canSendReminderIfEnabled && SPSharingRemindEmailHelper.UpdateClickthroughQueryParameterIfReminderEmailEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, null, inviteeEmailList, out var sharingLinkInInitialEmail, out var sharingLinkInReminderEmail, out var eQueryParamValue))
					{
						shareActivityEvent.OpenButtonLink = sharingLinkInInitialEmail;
						SPSharingRemindEmailHelper.AddWorkItemIfReminderEmailEnabled(web, sharedItem, sharingLinkInfo, shareActivityEvent, sPSharingEmailDataProvider, null, inviteeEmailList, sharingLinkInReminderEmail, eQueryParamValue, CultureInfo.CurrentUICulture);
					}
					break;
				}
				default:
					ULS.SendTraceTag(22880325u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::ExternalPushEmailNotification: no push activity needs to be created.");
					sPReliabilityMonitor.Success();
					return false;
				}
				if (flag)
				{
					bool flag2 = NotificationManager.SendPushNotificationWithBackgroundRequest((ActivityEvent)(object)shareActivityEvent, recipients, web, CultureInfo.CurrentUICulture, null, null, list);
					if (flag2)
					{
						sPReliabilityMonitor.Success();
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266395u), "SPSharingEmailHelper:ExternalPushEmailNotification failed: SendPushNotificationWithBackgroundRequest returned false.");
					}
					return flag2;
				}
				string text = NotificationManager.SendPushNotification((ActivityEvent)(object)shareActivityEvent, recipients, web, null, list);
				if (text != null)
				{
					sPReliabilityMonitor.Success();
					return true;
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22880326u), "SPSharingEmailHelper:ExternalPushEmailNotification failed with unexpected failure of result null.");
				return false;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22880327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:ExternalPushEmailNotification. Error in push owner notification with exception {0}.", ex.ToString());
				sPReliabilityMonitor.UnexpectedFailure(ex);
				return false;
			}
		}
	}

	internal static void TaskOwnerNotification(SPWeb web, SPList list, SPListItem item, List<SPInvitationCreationResult> invitations, SPUser requestor, Dictionary<string, string> notifyDict)
	{
		try
		{
			string siteOwnerEmail = GetSiteOwnerEmail(web);
			if (string.IsNullOrEmpty(siteOwnerEmail))
			{
				ULS.SendTraceTag(24958087u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::PushEmailOwnerNotification: recipient email address is empty.");
				return;
			}
			notifyDict.Add("invitername", requestor.Name);
			notifyDict.Add("inviteremail", requestor.Email);
			notifyDict.Add("itemname", item.Name);
			notifyDict.Add("removeaccess", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess"));
			notifyDict.Add("notifytype", NotificationType.Share.ToString());
			notifyDict.Add("itemtype", (item.Folder != null) ? "Folder" : ((item.File != null) ? "File" : string.Empty));
			notifyDict.Add("dateshared", (item.Folder != null) ? item.Folder.TimeLastModified.ToString("d") : ((item.File != null) ? item.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty));
			ItemOwnerNotificationLogo(web, notifyDict);
			ItemOwnerNotificationMetadata(notifyDict);
			notifyDict.Add("ReceipentAddress", siteOwnerEmail);
			UpdateTemplateNotification(notifyDict);
			CultureInfo recipientCulture;
			try
			{
				recipientCulture = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, web.CurrentUser);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24958088u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendNotificationForTemplate: error in getting bestmatch cuture for user '{0}'. Exception thrown is '{1}'.", web.CurrentUser.Name, ex.ToString());
				recipientCulture = CultureInfo.CurrentUICulture;
			}
			ULS.CorrelationGet();
			int outboundMailCodePage = web.Site.WebApplication.OutboundMailCodePage;
			try
			{
				foreach (SPInvitationCreationResult invitation in invitations)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					notifyDict["inviteeemail"] = invitation.Email;
					string text = invitation.InvitationLink.ToString();
					dictionary["removelink"] = ((!string.IsNullOrEmpty(text)) ? text.Replace("acceptinvite.aspx", "RevokeInvite.aspx") : string.Empty);
					notifyDict["removelink"] = dictionary["removelink"];
					OwnerNotificationMessageHeader(notifyDict);
					dictionary["status"] = GetDictValue(notifyDict, "status");
					dictionary["subject"] = GetDictValue(notifyDict, "subject");
					dictionary["showalert"] = GetDictValue(notifyDict, "showalert");
					dictionary["alertstyle"] = GetDictValue(notifyDict, "alertstyle");
					dictionary["alertcolor"] = GetDictValue(notifyDict, "alertcolor");
					dictionary["alert"] = GetDictValue(notifyDict, "alert");
					dictionary["showremovelink"] = GetDictValue(notifyDict, "showremovelink");
					dictionary["filelink"] = item["ows_EncodedAbsUrl"].ToString();
					string[] array = new string[1] { notifyDict["BodyMessage"] };
					string empty = string.Empty;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(string.Join(Environment.NewLine, array));
					foreach (string key in dictionary.Keys)
					{
						string match = "[" + key + "]";
						IEnumerable<string> source = from c in array
							where c.IndexOf(match) != -1
							select (c);
						if (!source.Any())
						{
							continue;
						}
						List<string> list2 = source.ToList();
						foreach (string item2 in list2)
						{
							empty = item2.Replace(match, GetDictValue(dictionary, key));
							stringBuilder.Replace(item2, empty);
							array = stringBuilder.ToString().Split(Environment.NewLine.ToCharArray());
						}
					}
					System.Net.Mail.MailMessage mailMessage = null;
					mailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(outboundMailCodePage, "no-reply@sharepointonline.com", null, useSenderAddressAsFromAddress: true, notifyDict["ReceipentAddress"], recipientCulture, notifyDict["subject"], string.Empty, string.Empty, stringBuilder.ToString(), new List<EmbeddedAttachment>());
					if (mailMessage != null)
					{
						SPMailMessageHelper.TrySendMailMessage(web.Site, mailMessage);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(25261538u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper::TaskOwnerNotification:: error in async sending email '{0}'.", ex2.ToString());
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(24958091u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskOwnerNotification: unexpected failure with thrown exception '{0}'.", ex3.ToString());
		}
	}

	internal static bool SendNotificationForTemplate(SPWeb web, Dictionary<string, string> notifyDict, out SPSmtpClient.EmailStatusCode errorCode, string[] bccList = null, string[] ccList = null)
	{
		bool result = false;
		errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		try
		{
			if (string.IsNullOrEmpty(notifyDict["ReceipentAddress"]))
			{
				ULS.SendTraceTag(20824718u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: recipient email address is empty.");
				errorCode = SPSmtpClient.EmailStatusCode.NonSetReceipentAddress;
				return result;
			}
			if (string.IsNullOrEmpty(notifyDict["inviteeemail"]) || notifyDict["BodyMessage"] == null)
			{
				if (string.IsNullOrEmpty(notifyDict["BodyMessage"]))
				{
					ULS.SendTraceTag(19678364u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: body message for email template is empty");
				}
				else
				{
					ULS.SendTraceTag(19678365u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: invitee email for email template is empty : InviteeEmail '{0}'", notifyDict["inviteeemail"]);
				}
				return result;
			}
			new StringBuilder();
			CultureInfo cultureInfo = null;
			try
			{
				cultureInfo = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, web.CurrentUser);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23094219u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendNotificationForTemplate: error in getting bestmatch cuture for user '{0}'. Exception thrown is '{1}'.", web.CurrentUser.Name, ex.ToString());
				cultureInfo = CultureInfo.CurrentUICulture;
			}
			ULS.SendTraceTag(22095778u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendNotificationForTemplate email culture in mailmessage is {0}.", cultureInfo.LCID.ToString(CultureInfo.InvariantCulture));
			System.Net.Mail.MailMessage mailMessage = null;
			mailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, "no-reply@sharepointonline.com", null, useSenderAddressAsFromAddress: true, notifyDict["ReceipentAddress"], cultureInfo, notifyDict["subject"], string.Empty, string.Empty, notifyDict["BodyMessage"], new List<EmbeddedAttachment>());
			if (mailMessage != null)
			{
				if (ccList != null && ccList.Length > 0)
				{
					foreach (string address in ccList)
					{
						mailMessage.CC.Add(new MailAddress(address));
					}
				}
				if (bccList != null && bccList.Length > 0)
				{
					foreach (string text in bccList)
					{
						try
						{
							mailMessage.Bcc.Add(new MailAddress(text));
						}
						catch (FormatException ex2)
						{
							ULS.SendTraceTag(21763650u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: An invalid character was found in the BCC mail header {0} with exception {1}", text, ex2.ToString());
						}
					}
				}
				List<MailMessageData> list = new List<MailMessageData>();
				MailMessageData mailMessageData = new MailMessageData();
				mailMessageData.MailMessage = mailMessage;
				list.Add(mailMessageData);
				bool useEwsIfFromCurrentUser = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
				result = SendSharingMailMessageCore(list, web.Site, emailImproSlapiOn: false, isUserWorkItem: false, isUserWorkItemSlapiOn: false, out errorCode, null, null, useEwsIfFromCurrentUser);
				ULS.SendTraceTag(19678366u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendNotificationForTemplate: email to Invitee Email {0} is successfully sent.", notifyDict["inviteeemail"]);
			}
			else
			{
				ULS.SendTraceTag(19678367u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: mailMessage object is null for Invitee Email {0}", notifyDict["inviteeemail"]);
			}
		}
		catch (Exception exception)
		{
			LogException("SendNotificationForTemplate", exception);
		}
		return result;
	}

	internal static string GetMessageBody(SPListItem listitem)
	{
		string text;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExtendedWelcomeEmailBody))
		{
			try
			{
				text = listitem[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] as string;
			}
			catch (ArgumentException ex)
			{
				ULS.SendExceptionTag(7094562u, ULSCat.msoulscat_WSS_General, ex, "Exception getting the value of the ExtendedWelcomeEmailBody.");
				text = null;
			}
			if (string.IsNullOrEmpty(text))
			{
				text = listitem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody] as string;
				ULS.ShipAssertTag(7094563u, ULSCat.msoulscat_WSS_General, text != null && text.Length < 255, "ExtendedWelcomeBodyField: For some reason we could not get any text out of the ExtendedWelcomeEmailBody field.  We have fallen back to getting the text out of the WelcomeEmailBody field but this field is limited to just {0} chars.  The text we got out of this field is exactly {1} chars.  This means that it is likly that we had to trim the full text to get it to fit into the WelcomeEmailBody field which is is of type SPFieldType.Text.  \nIf an OCE ever gets this message because a customer has noticed there welcomeEmailBody text has been clipped here are a few things you should check out: \n \t1) Check to make sure that the ExtendedWelcomeEmailBody flight is on. \n\t2) Check to see if the AccessRequest list has the field ExtendedWelcomeEmailBody field. \n\t3) Check to see that the ExtendedWelcomeEmailBody field is of type SPFieldType.Note. \n", 255.ToString(CultureInfo.InvariantCulture), (text != null) ? text.Length.ToString(CultureInfo.InvariantCulture) : "NaN");
			}
		}
		else
		{
			text = (string)listitem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody];
		}
		return text;
	}

	internal static bool UpgradeAccessRequestList(SPList accReqList, string fieldInternalName)
	{
		try
		{
			SPField fieldByInternalName = accReqList.Fields.GetFieldByInternalName(fieldInternalName, bThrowException: false);
			if (fieldByInternalName == null)
			{
				accReqList.Fields.Add(fieldInternalName, SPFieldType.Boolean, bRequired: false);
				accReqList.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18666838u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper: Upgrade Access Request List failure {0}", ex.ToString());
			return false;
		}
		return true;
	}

	internal static void SendResourceIsAvailableNotification(SPWeb web, SPSecurableObject objRequested, SharingLinkInfo sharingLinkInfo, string customMessage, SPUser sender, bool ccSender, List<SPUser> resolvedUserList, List<string> externalEmailAddressList, string clickThroughId = null)
	{
		using (new SPMonitoredScope("SendSharingEmailThroughNotificationServiceWithSharingLinkInfo", TraceSeverity.Medium, new SPSqlQueryCounter(), new SPSqlQueryTimer()))
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(CheckOutboundMailUseClassicEmailTemplatesKillSwitch, "03/19/2018", "Check for legacy email flag."))
			{
				using (new SPMonitoredScope("CheckOutboundMailUseClassicEmailTemplates", TraceSeverity.Medium, new SPSqlQueryCounter(), new SPSqlQueryTimer()))
				{
					SPWebApplication webApplication = web.Site.WebApplication;
					flag = webApplication.SharingEmailUseSharePoint2016Templates.HasValue && webApplication.SharingEmailUseSharePoint2016Templates.Value;
				}
			}
			SPListItem sPListItem = objRequested as SPListItem;
			if (!flag && sPListItem != null && sPListItem.ParentList is SPDocumentLibrary)
			{
				SendShareNotificationToUsers(web, sPListItem, resolvedUserList, externalEmailAddressList, customMessage, sharingLinkInfo, clickThroughId);
				return;
			}
			ULS.SendTraceTag(24241187u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Use the old pipe line to send sharing emails since the shared object is not a list item.");
			string anonymousUrl = ((sharingLinkInfo != null && sharingLinkInfo.AllowsAnonymousAccess) ? sharingLinkInfo.Url : null);
			string resourceLinkToUse = ((sharingLinkInfo != null && !sharingLinkInfo.AllowsAnonymousAccess) ? sharingLinkInfo.Url : null);
			bool isPasswordProtected = sharingLinkInfo?.RequiresPassword ?? false;
			SendResourceIsAvailableNotification(web, objRequested, customMessage, resolvedUserList, externalEmailAddressList, anonymousUrl, sender, ccSender, null, resourceLinkToUse, includeFollowLink: true, isPasswordProtected);
		}
	}

	internal static void SendResourceIsAvailableNotification(SPWeb web, SPSecurableObject objRequested, string customMessage, List<SPUser> userList, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, bool ccSender, CachedSenderInformation senderInfo = null, string resourceLinkToUse = null, bool includeFollowLink = true, bool isPasswordProtected = false)
	{
		bool flag = false;
		if (!SPKillSwitch.IsActivated(CheckOutboundMailUseClassicEmailTemplatesKillSwitch, "03/19/2018", "Check for legacy email flag."))
		{
			using (new SPMonitoredScope("CheckOutboundMailUseClassicEmailTemplates", TraceSeverity.Medium, new SPSqlQueryCounter(), new SPSqlQueryTimer()))
			{
				SPWebApplication webApplication = web.Site.WebApplication;
				flag = webApplication.SharingEmailUseSharePoint2016Templates.HasValue && webApplication.SharingEmailUseSharePoint2016Templates.Value;
			}
		}
		if (!flag && SPUtility.IsFlightActive(ExpFeatureId.ImproveInternalSharingEmailV2))
		{
			using (new SPMonitoredScope("SendSharingEmailThroughNotificationService", TraceSeverity.Medium, new SPSqlQueryCounter(), new SPSqlQueryTimer()))
			{
				if (objRequested is SPListItem sPListItem && sPListItem.ParentList is SPDocumentLibrary)
				{
					SendShareNotificationToUsers(web, sPListItem, userList, externalEmailAddressList, customMessage, anonymousUrl, resourceLinkToUse, isPasswordProtected);
					return;
				}
				ULS.SendTraceTag(20324685u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Use the old pipe line to send sharing emails since the shared object is not a list item.");
			}
		}
		if (SPUtility.IsFlightActive(ExpFeatureId.DelveAadObjectSupport))
		{
			SendResourceIsAvailableNotificationInternal(web, objRequested, customMessage, userList, externalEmailAddressList, anonymousUrl, sender, ccSender, senderInfo, resourceLinkToUse, includeFollowLink);
		}
		else
		{
			SendResourceIsAvailableNotificationObsolete(web, objRequested, customMessage, userList, externalEmailAddressList, anonymousUrl, sender, ccSender, senderInfo, resourceLinkToUse, includeFollowLink);
		}
		if (SPUtility.IsFlightActive(ExpFeatureId.SharingPushNotifications))
		{
			string redeemableUrl = GetRedeemableUrl(anonymousUrl, resourceLinkToUse);
			SendSharePushNotificationToUsers(web, objRequested, userList, redeemableUrl, isPasswordProtected);
		}
	}

	internal static void SendResourceIsAvailableNotificationObsolete(SPWeb web, SPSecurableObject objRequested, string customMessage, List<SPUser> userList, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, bool ccSender, CachedSenderInformation senderInfo = null, string resourceLinkToUse = null, bool includeFollowLink = true)
	{
		if ((userList == null || userList.Count == 0) && (externalEmailAddressList == null || externalEmailAddressList.Count == 0))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(7094592u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: No recipients found, userList{0}, externalEmailAddressList{1}", (userList == null) ? "=[[null]]" : ".Count=0", (externalEmailAddressList == null) ? "=[[null]]" : ".Count=0");
			}
			return;
		}
		if (externalEmailAddressList != null && externalEmailAddressList.Count > 0)
		{
			ULS.SendTraceTag(8777875u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: externalEmailAddressList contains emails");
		}
		using (new SPMonitoredScope("SPSharingEmailHelper.SendResourceIsAvailableNotification"))
		{
			if (sender == null)
			{
				sender = web.CurrentUser;
			}
			if (objRequested is SPListItem item)
			{
				if (sender != null)
				{
					SPSharingGeneratedAlerts.AddAlert(sender, item);
				}
				SPSharingGeneratedAlerts.AddAlert(userList, item);
			}
			GetSenderInfo(senderInfo, web, sender, out var senderFullName, out var _);
			GetNotificationMessageComponentsObsolete(web, objRequested, sender, out var itemTitle, out var itemDirectLinkText, out var directUrl, out var followUrl, out var delveUrl, out var _, out var sharingDefaultMessageResource, out var sharingDirectLinkResource, out var sharingFollowLinkResource, out var sharingDelveLinkResource, out var isSiteShare);
			if (!includeFollowLink)
			{
				followUrl = null;
			}
			List<EmbeddedAttachment> embeddedAttachments = new List<EmbeddedAttachment>();
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
			{
				SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("sharingemaillogo.png", BRANDING_ID, embeddedAttachments);
			}
			Stream stream = null;
			Stream stream2 = null;
			bool displaySenderPicture = stream2 != null;
			bool displayPreviewImage = stream != null;
			string sharingEmailSidebarHtml = GetSharingEmailSidebarHtml(displaySenderPicture);
			Dictionary<CultureInfo, string> subjectDict = new Dictionary<CultureInfo, string>();
			Dictionary<CultureInfo, string> descriptionHtmlDict = new Dictionary<CultureInfo, string>();
			Dictionary<CultureInfo, string> customMessageHtmlDict = new Dictionary<CultureInfo, string>();
			List<System.Net.Mail.MailMessage> mailMessages = new List<System.Net.Mail.MailMessage>();
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPGroups_SharingEmailImprovements);
			bool emailImproSlapiOn = false;
			if (flag && userList != null && userList.Count > 0)
			{
				ULS.SendTraceTag(7094593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification(): Start email send with new behavior of 1 email for all internal users and CC sender.");
				SPReliabilityMonitorBase.WriteStartTag(7094594u, "Sharing Email Improvements");
				emailImproSlapiOn = true;
			}
			bool flag2 = !string.IsNullOrWhiteSpace(resourceLinkToUse);
			GetInternalMailToSendObsolete(web, customMessage, userList, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, flag2 ? resourceLinkToUse : directUrl, followUrl, delveUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, sharingDelveLinkResource, isSiteShare, embeddedAttachments, displayPreviewImage, sharingEmailSidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, mailMessages, currentUICulture, flag, ccSender);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPUser user in userList)
				{
					stringBuilder.Append(user.Email + ";");
				}
				ULS.SendTraceTag(7094595u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: userList email addresses after GetInternalMailToSend(): {0}", (stringBuilder.Length == 0) ? "[[No Value]]" : stringBuilder.ToString());
			}
			GetExternalMailToSendObsolete(web, customMessage, externalEmailAddressList, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, flag2 ? resourceLinkToUse : directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, isSiteShare, embeddedAttachments, displayPreviewImage, sharingEmailSidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, mailMessages, currentUICulture);
			ULS.SendTraceTag(7094596u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: MailTo External Users email addresses after GetExternalMailToSend(): {0}", (externalEmailAddressList == null || externalEmailAddressList.Count == 0) ? "[[No Value]]" : string.Join(";", externalEmailAddressList.ToArray()));
			bool useEwsIfFromCurrentUser = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
			SendSharingMailMessageObsolete(mailMessages, web, emailImproSlapiOn, useEwsIfFromCurrentUser);
		}
	}

	internal static void SendResourceIsAvailableNotificationInternal(SPWeb web, SPSecurableObject objRequested, string customMessage, List<SPUser> userList, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, bool ccSender, CachedSenderInformation senderInfo = null, string resourceLinkToUse = null, bool includeFollowLink = true)
	{
		if ((userList == null || userList.Count == 0) && (externalEmailAddressList == null || externalEmailAddressList.Count == 0))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(8777876u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: No recipients found, userList{0}, externalEmailAddressList{1}", (userList == null) ? "=[[null]]" : ".Count=0", (externalEmailAddressList == null) ? "=[[null]]" : ".Count=0");
			}
			return;
		}
		if (externalEmailAddressList != null && externalEmailAddressList.Count > 0)
		{
			ULS.SendTraceTag(8777877u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: externalEmailAddressList contains emails");
		}
		using (new SPMonitoredScope("SPSharingEmailHelper.SendResourceIsAvailableNotification"))
		{
			if (sender == null)
			{
				sender = web.CurrentUser;
			}
			if (objRequested is SPListItem item)
			{
				if (sender != null)
				{
					SPSharingGeneratedAlerts.AddAlert(sender, item);
				}
				SPSharingGeneratedAlerts.AddAlert(userList, item);
			}
			GetSenderInfo(senderInfo, web, sender, out var senderFullName, out var _);
			GetNotificationMessageComponents(web, objRequested, out var itemTitle, out var itemDirectLinkText, out var directUrl, out var followUrl, out var _, out var sharingDefaultMessageResource, out var sharingDirectLinkResource, out var sharingFollowLinkResource, out var isSiteShare, out var useFollowOrDelveFooter, resourceLinkToUse);
			if (!includeFollowLink)
			{
				followUrl = null;
			}
			List<EmbeddedAttachment> embeddedAttachments = new List<EmbeddedAttachment>();
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
			{
				if (SPKillSwitch.IsActivated(SharePointUpsellKillswitch, "03/29/2017", "GenerateSharePointUpsell"))
				{
					SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("sharingemaillogo.png", BRANDING_ID, embeddedAttachments);
				}
				else
				{
					SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("SharePointLogoIcon.png", SHAREPOINT_LOGO_ID, embeddedAttachments);
					SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("androidicon.png", ANDROID_ICON_ID, embeddedAttachments);
					SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("iosicon.png", IOS_ICON_ID, embeddedAttachments);
					SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("windowsicon.png", WINDOWS_ICON_ID, embeddedAttachments);
				}
			}
			Stream stream = null;
			Stream stream2 = null;
			bool displaySenderPicture = stream2 != null;
			bool displayPreviewImage = stream != null;
			string sharingEmailSidebarHtml = GetSharingEmailSidebarHtml(displaySenderPicture);
			Dictionary<CultureInfo, string> subjectDict = new Dictionary<CultureInfo, string>();
			Dictionary<CultureInfo, string> descriptionHtmlDict = new Dictionary<CultureInfo, string>();
			Dictionary<CultureInfo, string> customMessageHtmlDict = new Dictionary<CultureInfo, string>();
			List<MailMessageData> mailMessages = new List<MailMessageData>();
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPGroups_SharingEmailImprovements);
			bool emailImproSlapiOn = false;
			if (flag && userList != null && userList.Count > 0)
			{
				ULS.SendTraceTag(8777878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification(): Start email send with new behavior of 1 email for all internal users and CC sender.");
				SPReliabilityMonitorBase.WriteStartTag(8777879u, "Sharing Email Improvements");
				emailImproSlapiOn = true;
			}
			GetInternalMailToSend(web, customMessage, userList, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, isSiteShare, embeddedAttachments, displayPreviewImage, sharingEmailSidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, mailMessages, currentUICulture, flag, ccSender);
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (SPUser user in userList)
				{
					stringBuilder.Append(user.Email + ";");
				}
				ULS.SendTraceTag(8777880u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: userList email addresses after GetInternalMailToSend(): {0}", (stringBuilder.Length == 0) ? "[[No Value]]" : stringBuilder.ToString());
			}
			GetExternalMailToSend(web, customMessage, externalEmailAddressList, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, isSiteShare, embeddedAttachments, displayPreviewImage, sharingEmailSidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, mailMessages, currentUICulture, ccSender);
			ULS.SendTraceTag(8777881u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: MailTo External Users email addresses after GetExternalMailToSend(): {0}", (externalEmailAddressList == null || externalEmailAddressList.Count == 0) ? "[[No Value]]" : string.Join(";", externalEmailAddressList.ToArray()));
			bool useEwsIfFromCurrentUser = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
			SendSharingMailMessage(mailMessages, embeddedAttachments, web, emailImproSlapiOn, useEwsIfFromCurrentUser, useFollowOrDelveFooter, sender.Name);
		}
	}

	internal static bool AccessRequestEmailImprovementsEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestEmailImprovements);
		}
		return false;
	}

	internal static void SendSharerAccessRequestListEmailObsolete(SPSecurableObject objRequested, SPWeb web, SPUser requester, List<string> userDisplayNames)
	{
		List<EmbeddedAttachment> embeddedAttachments = new List<EmbeddedAttachment>();
		GetNotificationMessageComponentsObsolete(web, objRequested, requester, out var itemTitle, out var itemDirectLinkText, out var directUrl, out var _, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
		CultureInfo bestMatchCultureInfoForUser = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, requester);
		string recipientAddress = ((requester != null) ? requester.Email : string.Empty);
		string subject = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailSubject", itemTitle);
		StringBuilder stringBuilder = new StringBuilder();
		string urlAttributeToEncode = SPHttpUtility.UrlPathEncode(directUrl, allowHashParameter: false);
		string text = string.Format(CultureInfo.InvariantCulture, "<a href =\"{0}\">{1}</a>", new object[2]
		{
			SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode),
			itemDirectLinkText
		});
		stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody1", text));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(string.Join("<br/>", userDisplayNames.ToArray()));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody2", text));
		System.Net.Mail.MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, string.Empty, string.Empty, useSenderAddressAsFromAddress: true, recipientAddress, bestMatchCultureInfoForUser, subject, string.Empty, string.Empty, stringBuilder.ToString(), embeddedAttachments);
		if (socialNotificationMailMessage != null)
		{
			List<System.Net.Mail.MailMessage> list = new List<System.Net.Mail.MailMessage>();
			list.Add(socialNotificationMailMessage);
			SendSharingMailMessageObsolete(list, web, emailImproSlapiOn: false);
		}
		else
		{
			ULS.SendTraceTag(7094597u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharerAccessRequestListEmail: The mailMessage object is null.");
		}
	}

	internal static void SendSharerAccessRequestListEmail(SPSecurableObject objRequested, SPWeb web, SPUser requester, List<string> userDisplayNames)
	{
		List<EmbeddedAttachment> embeddedAttachments = new List<EmbeddedAttachment>();
		GetNotificationMessageComponents(web, objRequested, out var itemTitle, out var itemDirectLinkText, out var directUrl, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
		CultureInfo bestMatchCultureInfoForUser = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, requester);
		string recipientAddress = ((requester != null) ? requester.Email : string.Empty);
		string subject = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailSubject", itemTitle);
		StringBuilder stringBuilder = new StringBuilder();
		string urlAttributeToEncode = directUrl;
		string text = string.Format(CultureInfo.InvariantCulture, "<a href =\"{0}\">{1}</a>", new object[2]
		{
			SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode),
			itemDirectLinkText
		});
		stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody1", text));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(string.Join("<br/>", userDisplayNames.ToArray()));
		stringBuilder.Append("<br/><br/>");
		stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody2", text));
		System.Net.Mail.MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, string.Empty, string.Empty, useSenderAddressAsFromAddress: true, recipientAddress, bestMatchCultureInfoForUser, subject, string.Empty, string.Empty, stringBuilder.ToString(), embeddedAttachments);
		if (socialNotificationMailMessage != null)
		{
			List<MailMessageData> list = new List<MailMessageData>();
			MailMessageData mailMessageData = new MailMessageData();
			mailMessageData.MailMessage = socialNotificationMailMessage;
			list.Add(mailMessageData);
			SendSharingMailMessage(list, embeddedAttachments, web, emailImproSlapiOn: false);
		}
		else
		{
			ULS.SendTraceTag(8777882u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharerAccessRequestListEmail: The mailMessage object is null.");
		}
	}

	private static void SendSharingMailMessageObsolete(IEnumerable<System.Net.Mail.MailMessage> mailMessages, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false)
	{
		if (mailMessages != null && web != null)
		{
			if (IsSharingEmailSendAsyncEnabled())
			{
				SendSharingMailMessageAsyncObsolete(mailMessages, web, emailImproSlapiOn, useEwsIfFromCurrentUser);
			}
			else
			{
				SendSharingMailMessageCoreObsolete(mailMessages, web.Site, emailImproSlapiOn, isUserWorkItem: false, isUserWorkItemSlapiOn: false, null, null, useEwsIfFromCurrentUser);
			}
			return;
		}
		if (emailImproSlapiOn)
		{
			SPReliabilityMonitorBase.WriteFailureTag(7927298u, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.");
		}
		ULS.SendTraceTag(7222690u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.  mailMessages == null: {0}; web == null: {1}", mailMessages == null, web == null);
	}

	private static void SendSharingMailMessage(IEnumerable<MailMessageData> mailMessages, List<EmbeddedAttachment> embeddedAttachments, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false, bool useFollowOrDelveFooter = false, string senderName = "")
	{
		if (mailMessages != null && web != null)
		{
			if (IsSharingEmailSendAsyncEnabled())
			{
				SendSharingMailMessageAsync(mailMessages, embeddedAttachments, web, emailImproSlapiOn, useEwsIfFromCurrentUser, useFollowOrDelveFooter, senderName);
			}
			else
			{
				SendSharingMailMessageCore(mailMessages, web.Site, emailImproSlapiOn, isUserWorkItem: false, isUserWorkItemSlapiOn: false, null, null, useEwsIfFromCurrentUser);
			}
			return;
		}
		if (emailImproSlapiOn)
		{
			SPReliabilityMonitorBase.WriteFailureTag(8777883u, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.");
		}
		ULS.SendTraceTag(8777884u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.  mailMessages == null: {0}; web == null: {1}", mailMessages == null, web == null);
	}

	private static bool IsSharingEmailSendAsyncEnabled()
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingEmailSendAsync);
		if (flag)
		{
			ULS.SendTraceTag(7222691u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper.IsSharingEmailSendAsyncEnabled: Returning true - the SharingEmailSendAsync flight is enabled.");
		}
		return flag;
	}

	private static void SendSharingMailMessageAsyncObsolete(IEnumerable<System.Net.Mail.MailMessage> mailMessages, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false)
	{
		bool flag;
		if (web.CurrentUser == null)
		{
			flag = false;
			ULS.SendTraceTag(7222720u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Current user is null, so unable to create a work item to send the notification.  Will send synchronously.");
		}
		else
		{
			SendSharingMailMessageStateObsolete state = new SendSharingMailMessageStateObsolete(mailMessages, web.Site.ID, emailImproSlapiOn, SPContext.Current, useEwsIfFromCurrentUser);
			flag = ((!SPKillSwitch.IsActivated(QueueWorkItemWithDiagnosticsStateKillSwitchId, "10/26/2017", "Queue SendMail WorkItem With DiagnosticsState")) ? SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState(SPThreadPool.QueueUserWorkItemWithCurrentContext, SendSharingMailMessageWorkItemObsolete, state, web.CurrentUser.UserToken) : SPThreadPool.QueueUserWorkItemWithCurrentContext(SendSharingMailMessageWorkItemObsolete, state, web.CurrentUser.UserToken));
			if (!flag)
			{
				ULS.SendTraceTag(7222721u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Unable to queue a work item to send the notification.  Will send synchronously.");
			}
			else
			{
				bool seiSuccessLogged = false;
				foreach (System.Net.Mail.MailMessage mailMessage in mailMessages)
				{
					LogSuccessMonitoringObsolete(emailImproSlapiOn, isUserWorkItem: false, isUserWorkItemSlapiOn: false, ref seiSuccessLogged, mailMessage);
				}
			}
		}
		if (!flag)
		{
			SendSharingMailMessageCoreObsolete(mailMessages, web.Site, emailImproSlapiOn, isUserWorkItem: false, isUserWorkItemSlapiOn: false, null, null, useEwsIfFromCurrentUser);
		}
	}

	private static void SendSharingMailMessageAsync(IEnumerable<MailMessageData> mailMessages, List<EmbeddedAttachment> embeddedAttachments, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false, bool useFollowOrDelveFooter = false, string senderName = "")
	{
		bool replaceFollowWithDelve = false;
		bool availabilityCheckOff = false;
		bool flag;
		if (web.CurrentUser == null)
		{
			flag = false;
			ULS.SendTraceTag(8777885u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Current user is null, so unable to create a work item to send the notification.  Will send synchronously.");
		}
		else
		{
			HttpWebRequest aadHttpWebRequest = null;
			string userName = string.Empty;
			Guid tenantId = Guid.Empty;
			DelegateControl delegateControl = new DelegateControl();
			if (useFollowOrDelveFooter)
			{
				try
				{
					delegateControl.ControlId = "SharingEmailDelveLinkGeneratorControl";
					delegateControl.CreateChildControlsInternal();
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("MainThreadCall", true);
					delegateControl.CallFormInitForChildren(dictionary);
					replaceFollowWithDelve = (bool)dictionary["FlightAndTenantCheckOn"];
					userName = (string)dictionary["UserName"];
					aadHttpWebRequest = (HttpWebRequest)dictionary["AadHttpWebRequest"];
					tenantId = (Guid)dictionary["CurrentTenantId"];
					availabilityCheckOff = (bool)dictionary["AvailabilityCheckOff"];
				}
				catch (Exception ex)
				{
					replaceFollowWithDelve = false;
					ULS.SendTraceTag(8777886u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception using Delve Link delegate control in main thread: {0}", ex);
				}
			}
			bool isAadObjectSupportEnabled = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport);
			SendSharingMailMessageState state = new SendSharingMailMessageState(mailMessages, embeddedAttachments, web.Site.ID, emailImproSlapiOn, SPContext.Current, useEwsIfFromCurrentUser, replaceFollowWithDelve, senderName, aadHttpWebRequest, delegateControl, isAadObjectSupportEnabled, userName, tenantId, availabilityCheckOff);
			flag = ((!SPKillSwitch.IsActivated(QueueWorkItemWithDiagnosticsStateKillSwitchId, "10/26/2017", "Queue SendMail WorkItem With DiagnosticsState")) ? SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState(SPThreadPool.QueueUserWorkItemWithCurrentContext, SendSharingMailMessageWorkItem, state, web.CurrentUser.UserToken) : SPThreadPool.QueueUserWorkItemWithCurrentContext(SendSharingMailMessageWorkItem, state, web.CurrentUser.UserToken));
			if (!flag)
			{
				ULS.SendTraceTag(8777887u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Unable to queue a work item to send the notification.  Will send synchronously.");
			}
			else
			{
				bool seiSuccessLogged = false;
				foreach (MailMessageData mailMessage2 in mailMessages)
				{
					System.Net.Mail.MailMessage mailMessage = mailMessage2.MailMessage;
					LogSuccessMonitoring(emailImproSlapiOn, isUserWorkItem: false, isUserWorkItemSlapiOn: false, ref seiSuccessLogged, mailMessage);
				}
			}
		}
		if (!flag)
		{
			SendSharingMailMessageCore(mailMessages, web.Site, emailImproSlapiOn, isUserWorkItem: false, isUserWorkItemSlapiOn: false, null, null, useEwsIfFromCurrentUser);
		}
	}

	private static void SendSharingMailMessageWorkItemObsolete(object state)
	{
		bool flag = false;
		try
		{
			SendSharingMailMessageStateObsolete sendSharingMailMessageStateObsolete = (SendSharingMailMessageStateObsolete)state;
			flag = sendSharingMailMessageStateObsolete.EmailImproSlapiOn;
			SPReliabilityMonitorBase.WriteStartTag(8733002u, "Sharing Email Improvements Work Item");
			using SPSite site = new SPSite(sendSharingMailMessageStateObsolete.SiteId);
			SendSharingMailMessageCoreObsolete(sendSharingMailMessageStateObsolete.MailMessages, site, flag, isUserWorkItem: true, isUserWorkItemSlapiOn: true, sendSharingMailMessageStateObsolete.CurrentUserToken, sendSharingMailMessageStateObsolete.CurrentUserInfo, sendSharingMailMessageStateObsolete.UseEwsIfFromCurrentUser);
		}
		catch (Exception ex)
		{
			string text = "SPSharingEmailHelper::SendSharingMailMessageWorkItem: Failed sending the sharing mails during the work item.  Will not retry.";
			ULS.SendExceptionTag(7222722u, ULSCat.msoulscat_WSS_General, ex, text);
			SPReliabilityMonitorBase.WriteFailureTag(8733003u, text);
			throw;
		}
	}

	private static void SendSharingMailMessageWorkItem(object state)
	{
		bool flag = false;
		try
		{
			SendSharingMailMessageState sendSharingMailMessageState = (SendSharingMailMessageState)state;
			flag = sendSharingMailMessageState.EmailImproSlapiOn;
			SPReliabilityMonitorBase.WriteStartTag(8777888u, "Sharing Email Improvements Work Item");
			bool isAadObjectSupportEnabled = sendSharingMailMessageState.IsAadObjectSupportEnabled;
			if (sendSharingMailMessageState.ReplaceFollowWithDelve && sendSharingMailMessageState.AadHttpWebRequest != null && sendSharingMailMessageState.DelveLinkGeneratorControl != null && (isAadObjectSupportEnabled || OfficeGraphUtil.IsDocumentSharingEnabledWithDelveLink))
			{
				using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-Total", TraceSeverity.Medium))
				{
					string mySiteHostUrl = sendSharingMailMessageState.MySiteHostUrl;
					Guid sharingClickTrackingGuid = Guid.NewGuid();
					if (!string.IsNullOrWhiteSpace(mySiteHostUrl))
					{
						string mySiteLayoutUrl = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUtility.ContextLayoutsFolder);
						string text = GenerateMyDelveUrl(mySiteLayoutUrl, sharingClickTrackingGuid, sendSharingMailMessageState.AadHttpWebRequest, sendSharingMailMessageState.DelveLinkGeneratorControl, isAadObjectSupportEnabled, sendSharingMailMessageState.UserName, sendSharingMailMessageState.TenantId, sendSharingMailMessageState.AvailabilityCheckOff);
						if (!string.IsNullOrEmpty(text))
						{
							string sharingDelveLinkResource = "SharingLinkRelatedDelveUser";
							foreach (MailMessageData mailMessage2 in sendSharingMailMessageState.MailMessages)
							{
								if (!mailMessage2.IsInternalMail || mailMessage2.FollowLinkLength <= 0)
								{
									continue;
								}
								System.Net.Mail.MailMessage mailMessage = mailMessage2.MailMessage;
								List<AlternateView> list = new List<AlternateView>();
								if (mailMessage.AlternateViews.Count <= 0)
								{
									continue;
								}
								foreach (AlternateView alternateView2 in mailMessage.AlternateViews)
								{
									Stream contentStream = alternateView2.ContentStream;
									byte[] array = new byte[contentStream.Length];
									Encoding encoding = Encoding.GetEncoding(alternateView2.ContentType.CharSet);
									string text2 = encoding.GetString(array, 0, contentStream.Read(array, 0, array.Length));
									int num = text2.IndexOf("<div id=\"Follow\"", StringComparison.OrdinalIgnoreCase);
									if (num > -1)
									{
										string text3 = text2.Substring(0, num);
										string text4 = text2.Substring(num + mailMessage2.FollowLinkLength);
										string delveLinkHtml = GetDelveLinkHtml(text, sendSharingMailMessageState.SenderName, sharingDelveLinkResource, mailMessage2.EmailCulture);
										string content = text3 + delveLinkHtml + text4;
										AlternateView alternateView = AlternateView.CreateAlternateViewFromString(content, encoding, alternateView2.ContentType.MediaType);
										foreach (LinkedResource linkedResource in alternateView2.LinkedResources)
										{
											alternateView.LinkedResources.Add(linkedResource);
										}
										list.Add(alternateView);
									}
									else
									{
										ULS.SendTraceTag(8777889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document with delve footer failed, Follow div not found");
									}
								}
								if (list.Count <= 0)
								{
									continue;
								}
								mailMessage.AlternateViews.Clear();
								foreach (AlternateView item in list)
								{
									mailMessage.AlternateViews.Add(item);
								}
							}
							ULS.SendTraceTag(7094618u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with delve document footer : {0}", sharingClickTrackingGuid.ToString());
						}
						else
						{
							ULS.SendTraceTag(9057179u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document with delve footer failed due to not being able to determine delveUrl : {0}", sharingClickTrackingGuid.ToString());
						}
					}
					else
					{
						ULS.SendTraceTag(7094619u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document with delve footer failed due to not being able to determine mySiteHostUrl : {0}", sharingClickTrackingGuid.ToString());
						SPReliabilityMonitorBase.WriteFailureTag(7094620u, "Sharing a document with delve footer failed due to not being able to determine mySiteHostUrl");
					}
				}
			}
			using SPSite site = new SPSite(sendSharingMailMessageState.SiteId);
			SendSharingMailMessageCore(sendSharingMailMessageState.MailMessages, site, flag, isUserWorkItem: true, isUserWorkItemSlapiOn: true, sendSharingMailMessageState.CurrentUserToken, sendSharingMailMessageState.CurrentUserInfo, sendSharingMailMessageState.UseEwsIfFromCurrentUser);
		}
		catch (Exception ex)
		{
			string text5 = "SPSharingEmailHelper::SendSharingMailMessageWorkItem: Failed sending the sharing mails during the work item.  Will not retry.";
			ULS.SendExceptionTag(8777890u, ULSCat.msoulscat_WSS_General, ex, text5);
			SPReliabilityMonitorBase.WriteFailureTag(8777891u, text5);
			throw;
		}
	}

	private static void SendSharingMailMessageCoreObsolete(IEnumerable<System.Net.Mail.MailMessage> mailMessages, SPSite site, bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false)
	{
		SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		if (mailMessages != null && site != null)
		{
			using (SPSmtpClient smtpClient = new SPSmtpClient(site))
			{
				bool seiSuccessLogged = false;
				foreach (System.Net.Mail.MailMessage mailMessage in mailMessages)
				{
					ULS.SendTraceTag(7094598u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper.SendSharingMailMessageCore: Sending email to {0}", mailMessage.To.ToString());
					if (!SPMailMessageHelper.TrySendMailMessage(smtpClient, mailMessage, out errorCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser))
					{
						ULS.SendTraceTag(7094599u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email to {0}", mailMessage.To.ToString());
						if (!isUserWorkItem && emailImproSlapiOn)
						{
							SPReliabilityMonitorBase.WriteFailureTag(7927299u, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.");
						}
						else if (isUserWorkItem && isUserWorkItemSlapiOn)
						{
							SPReliabilityMonitorBase.WriteFailureTag(8733004u, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.");
						}
					}
					else if (!isUserWorkItem || isUserWorkItemSlapiOn)
					{
						LogSuccessMonitoringObsolete(emailImproSlapiOn, isUserWorkItem, isUserWorkItemSlapiOn, ref seiSuccessLogged, mailMessage);
					}
				}
				return;
			}
		}
		if (!isUserWorkItem && emailImproSlapiOn)
		{
			SPReliabilityMonitorBase.WriteFailureTag(7927300u, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.");
		}
		else if (isUserWorkItem && isUserWorkItemSlapiOn)
		{
			SPReliabilityMonitorBase.WriteFailureTag(8733005u, "SPSharingEmailHelper.SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.");
		}
		ULS.SendTraceTag(7222723u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.  mailMessages == null: {0}; site == null: {1}", mailMessages == null, site == null);
	}

	private static bool SendSharingMailMessageCore(IEnumerable<MailMessageData> mailMessages, SPSite site, bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false)
	{
		SPSmtpClient.EmailStatusCode errorCode;
		return SendSharingMailMessageCore(mailMessages, site, emailImproSlapiOn, isUserWorkItem, isUserWorkItemSlapiOn, out errorCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser);
	}

	private static bool SendSharingMailMessageCore(IEnumerable<MailMessageData> mailMessages, SPSite site, bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, out SPSmtpClient.EmailStatusCode errorCode, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false)
	{
		bool result = false;
		errorCode = SPSmtpClient.EmailStatusCode.Undefined;
		if (mailMessages != null && site != null)
		{
			using SPSmtpClient smtpClient = new SPSmtpClient(site);
			bool seiSuccessLogged = false;
			foreach (MailMessageData mailMessage2 in mailMessages)
			{
				System.Net.Mail.MailMessage mailMessage = mailMessage2.MailMessage;
				ULS.SendTraceTag(8777920u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper.SendSharingMailMessageCore: Sending email to {0}", mailMessage.To.ToString());
				string loginFromCurrentUserToken = string.Empty;
				if (!SPKillSwitch.IsActivated(CurrentUserTokenNullCheckKillSwitchId, "12-20-2016", "CurrentUserTokenNullCheckKillSwitch") && currentUserToken != null)
				{
					ULS.SendTraceTag(21067036u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendSharingMailMessageCore: Will call TrySendMailMessage with userloginName populated with ClaimsUserLoginName");
					loginFromCurrentUserToken = currentUserToken.GetClaimsUserLoginName();
				}
				if (!SPMailMessageHelper.TrySendMailMessage(smtpClient, mailMessage, out errorCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser, doNotSaveCopy: false, loginFromCurrentUserToken))
				{
					ULS.SendTraceTag(8777921u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email to {0}", mailMessage.To.ToString());
					if (!isUserWorkItem && emailImproSlapiOn)
					{
						SPReliabilityMonitorBase.WriteFailureTag(8777922u, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.");
					}
					else if (isUserWorkItem && isUserWorkItemSlapiOn)
					{
						SPReliabilityMonitorBase.WriteFailureTag(8777923u, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.");
					}
				}
				else
				{
					result = true;
					if (!isUserWorkItem || isUserWorkItemSlapiOn)
					{
						LogSuccessMonitoring(emailImproSlapiOn, isUserWorkItem, isUserWorkItemSlapiOn, ref seiSuccessLogged, mailMessage);
					}
				}
			}
		}
		else
		{
			if (!isUserWorkItem && emailImproSlapiOn)
			{
				SPReliabilityMonitorBase.WriteFailureTag(8777924u, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.");
			}
			else if (isUserWorkItem && isUserWorkItemSlapiOn)
			{
				SPReliabilityMonitorBase.WriteFailureTag(8777925u, "SPSharingEmailHelper.SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.");
			}
			ULS.SendTraceTag(8777926u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.  mailMessages == null: {0}; site == null: {1}", mailMessages == null, site == null);
		}
		return result;
	}

	internal static bool SendToAEmail(System.Net.Mail.MailMessage message, out SPSmtpClient.EmailStatusCode errorCode, SPWeb web)
	{
		bool flag = false;
		List<MailMessageData> list = new List<MailMessageData>();
		MailMessageData mailMessageData = new MailMessageData();
		mailMessageData.MailMessage = message;
		list.Add(mailMessageData);
		bool useEwsIfFromCurrentUser = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
		return SendSharingMailMessageCore(list, web.Site, emailImproSlapiOn: false, isUserWorkItem: false, isUserWorkItemSlapiOn: false, out errorCode, null, null, useEwsIfFromCurrentUser);
	}

	private static void LogSuccessMonitoringObsolete(bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, ref bool seiSuccessLogged, System.Net.Mail.MailMessage mailMessage)
	{
		if (emailImproSlapiOn && mailMessage.CC.Count == 1)
		{
			if (!seiSuccessLogged)
			{
				if (isUserWorkItem)
				{
					if (isUserWorkItemSlapiOn)
					{
						ULS.SendTraceTag(8733006u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
						SPReliabilityMonitorBase.WriteSuccessTag(8733007u, "Sharing Email Improvements Work Item");
					}
				}
				else
				{
					ULS.SendTraceTag(7094600u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
					SPReliabilityMonitorBase.WriteSuccessTag(7094601u, "Sharing Email Improvements");
				}
				seiSuccessLogged = true;
			}
			else if (isUserWorkItem)
			{
				if (isUserWorkItemSlapiOn)
				{
					SPReliabilityMonitorBase.WriteFailureTag(8733008u, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email during the work item");
					ULS.SendTraceTag(8733009u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", (mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(), (mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString());
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteFailureTag(7927301u, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email");
				ULS.SendTraceTag(7094602u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", (mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(), (mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString());
			}
		}
		else if (isUserWorkItem)
		{
			if (isUserWorkItemSlapiOn)
			{
				ULS.SendTraceTag(8733010u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
			}
		}
		else
		{
			ULS.SendTraceTag(7094603u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
		}
	}

	private static void LogSuccessMonitoring(bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, ref bool seiSuccessLogged, System.Net.Mail.MailMessage mailMessage)
	{
		if (emailImproSlapiOn && mailMessage.CC.Count == 1)
		{
			if (!seiSuccessLogged)
			{
				if (isUserWorkItem)
				{
					if (isUserWorkItemSlapiOn)
					{
						ULS.SendTraceTag(9057180u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
						SPReliabilityMonitorBase.WriteSuccessTag(9057181u, "Sharing Email Improvements Work Item");
					}
				}
				else
				{
					ULS.SendTraceTag(9057182u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
					SPReliabilityMonitorBase.WriteSuccessTag(9057183u, "Sharing Email Improvements");
				}
				seiSuccessLogged = true;
			}
			else if (isUserWorkItem)
			{
				if (isUserWorkItemSlapiOn)
				{
					SPReliabilityMonitorBase.WriteFailureTag(9057184u, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email during the work item");
					ULS.SendTraceTag(9057185u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", (mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(), (mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString());
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteFailureTag(9057186u, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email");
				ULS.SendTraceTag(9057187u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", (mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(), (mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString());
			}
		}
		else if (isUserWorkItem)
		{
			if (isUserWorkItemSlapiOn)
			{
				ULS.SendTraceTag(9057216u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
			}
		}
		else
		{
			ULS.SendTraceTag(9057217u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
		}
	}

	private static void GetExternalMailToSendObsolete(SPWeb web, string customMessage, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<System.Net.Mail.MailMessage> mailMessages, CultureInfo defaultWebCulture)
	{
		if (externalEmailAddressList == null)
		{
			return;
		}
		foreach (string externalEmailAddress in externalEmailAddressList)
		{
			if (SPUtility.IsValidEmailAddress(externalEmailAddress))
			{
				System.Net.Mail.MailMessage mailMessage = ConstructLocalizedMailMessageObsolete(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, null, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, null, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, externalEmailAddress, defaultWebCulture, isSiteShare);
				if (mailMessage != null)
				{
					mailMessages.Add(mailMessage);
				}
			}
		}
	}

	private static void GetExternalMailToSend(SPWeb web, string customMessage, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<MailMessageData> mailMessages, CultureInfo defaultWebCulture, bool ccSender)
	{
		if (externalEmailAddressList == null)
		{
			return;
		}
		foreach (string externalEmailAddress in externalEmailAddressList)
		{
			if (!SPUtility.IsValidEmailAddress(externalEmailAddress))
			{
				continue;
			}
			int followLinkLength;
			System.Net.Mail.MailMessage mailMessage = ConstructLocalizedMailMessage(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, externalEmailAddress, defaultWebCulture, isSiteShare, out followLinkLength);
			if (mailMessage != null)
			{
				if (!string.IsNullOrWhiteSpace(sender.Email) && ccSender)
				{
					mailMessage.CC.Add(sender.Email);
					ULS.SendTraceTag(22061829u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::GetExternalMailToSend(): CC is enabled. Sharing with external users with the sender login name is {0}.", sender.LoginName);
				}
				MailMessageData mailMessageData = new MailMessageData();
				mailMessageData.MailMessage = mailMessage;
				mailMessageData.IsInternalMail = false;
				mailMessages.Add(mailMessageData);
			}
		}
	}

	private static string PiiName(SPUser mailToUser)
	{
		if (!string.IsNullOrEmpty(mailToUser.Name))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}@domain.com", new object[1] { mailToUser.Name.Replace(" ", "_") });
		}
		return "[[No Value]]";
	}

	private static void GetInternalMailToSendObsolete(SPWeb web, string customMessage, List<SPUser> userList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string delveUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, string sharingDelveLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<System.Net.Mail.MailMessage> mailMessages, CultureInfo defaultWebCulture, bool emailImproFeatureOn, bool ccSender)
	{
		if (userList == null)
		{
			return;
		}
		System.Net.Mail.MailMessage mailMessage = null;
		foreach (SPUser user in userList)
		{
			string text = user.Email;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(7094604u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper::GetInternalMailToSend(): user email was unusable - falling back to other properties.");
				text = user.EmailWithFallback;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium) && (user.Name == null || (!user.Name.Equals(SPResource.GetString("AllUsersExceptExternalClaimValue")) && !user.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue")) && !user.Name.Contains(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { "" }).TrimEnd(')')) && !user.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue_15")))))
				{
					ULS.SendTraceTag(7094605u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}' has no valid email address.", user.ID, user.LoginName, PiiName(user));
				}
				continue;
			}
			if (SPUnifiedGroup.IsUnifiedGroup(user) && (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl)))
			{
				ULS.SendTraceTag(7094606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}') represents a Unified Group. Skipping sending mail to this principal.", user.ID, user.LoginName, PiiName(user));
				continue;
			}
			if (!SPUtility.IsValidEmailAddress(text))
			{
				ULS.SendTraceTag(19510343u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): The SPUser.Email property doesn't have a valid e-mail address. User ID='{0}' (with User loginname='{1}', name='{2}', email='{3}'", user.ID, user.LoginName, PiiName(user), text);
				continue;
			}
			ULS.SendTraceTag(7094607u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::GetInternalMailToSend(): Found user email '{0}'", string.IsNullOrEmpty(text) ? "[[No Value]]" : text);
			CultureInfo emailCulture = defaultWebCulture;
			if (!emailImproFeatureOn)
			{
				emailCulture = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, user);
			}
			if (mailMessage == null)
			{
				mailMessage = ConstructLocalizedMailMessageObsolete(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, delveUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, sharingDelveLinkResource, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, text, emailCulture, isSiteShare);
				if (!emailImproFeatureOn && mailMessage != null)
				{
					mailMessages.Add(mailMessage);
					mailMessage = null;
				}
			}
			else
			{
				mailMessage.To.Add(text);
			}
		}
		if (emailImproFeatureOn && mailMessage != null)
		{
			if (!string.IsNullOrWhiteSpace(sender.Email) && ccSender)
			{
				mailMessage.CC.Add(sender.Email);
			}
			mailMessages.Add(mailMessage);
		}
	}

	private static void GetInternalMailToSend(SPWeb web, string customMessage, List<SPUser> userList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<MailMessageData> mailMessages, CultureInfo defaultWebCulture, bool emailImproFeatureOn, bool ccSender)
	{
		if (userList == null)
		{
			return;
		}
		System.Net.Mail.MailMessage mailMessage = null;
		int followLinkLength = 0;
		foreach (SPUser user in userList)
		{
			string text = user.Email;
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(8777927u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper::GetInternalMailToSend(): user email was unusable - falling back to other properties.");
				text = user.EmailWithFallback;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium) && (user.Name == null || (!user.Name.Equals(SPResource.GetString("AllUsersExceptExternalClaimValue")) && !user.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue")) && !user.Name.Contains(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue"), new object[1] { "" }).TrimEnd(')')) && !user.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue_15")))))
				{
					ULS.SendTraceTag(8777928u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}' has no valid email address.", user.ID, user.LoginName, PiiName(user));
				}
				continue;
			}
			if (SPUnifiedGroup.IsUnifiedGroup(user) && (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl)))
			{
				ULS.SendTraceTag(8777929u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}') represents a Unified Group. Skipping sending mail to this principal.", user.ID, user.LoginName, PiiName(user));
				continue;
			}
			if (!SPUtility.IsValidEmailAddress(text))
			{
				ULS.SendTraceTag(19510344u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): The SPUser.Email property doesn't have a valid e-mail address. User ID='{0}' (with User loginname='{1}', name='{2}', email='{3}'", user.ID, user.LoginName, PiiName(user), text);
				continue;
			}
			ULS.SendTraceTag(8777930u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::GetInternalMailToSend(): Found user email '{0}'", string.IsNullOrEmpty(text) ? "[[No Value]]" : text);
			CultureInfo emailCulture = defaultWebCulture;
			if (!emailImproFeatureOn)
			{
				emailCulture = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, user);
			}
			if (mailMessage == null)
			{
				mailMessage = ConstructLocalizedMailMessage(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, text, emailCulture, isSiteShare, out followLinkLength);
				if (!emailImproFeatureOn && mailMessage != null)
				{
					MailMessageData mailMessageData = new MailMessageData();
					mailMessageData.MailMessage = mailMessage;
					mailMessageData.EmailCulture = emailCulture;
					mailMessageData.IsInternalMail = true;
					mailMessageData.FollowLinkLength = followLinkLength;
					mailMessages.Add(mailMessageData);
					mailMessage = null;
				}
			}
			else
			{
				mailMessage.To.Add(text);
			}
		}
		if (emailImproFeatureOn && mailMessage != null)
		{
			if (!string.IsNullOrWhiteSpace(sender.Email) && ccSender)
			{
				mailMessage.CC.Add(sender.Email);
			}
			MailMessageData mailMessageData2 = new MailMessageData();
			mailMessageData2.MailMessage = mailMessage;
			mailMessageData2.EmailCulture = defaultWebCulture;
			mailMessageData2.IsInternalMail = true;
			mailMessageData2.FollowLinkLength = followLinkLength;
			mailMessages.Add(mailMessageData2);
		}
	}

	private static System.Net.Mail.MailMessage ConstructLocalizedMailMessageObsolete(SPWeb web, string customMessage, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string delveUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, string sharingDelveLinkResource, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, string mailToEmailAddress, CultureInfo emailCulture, bool isSiteShare)
	{
		string text;
		string text2;
		string text3;
		if (!subjectDict.ContainsKey(emailCulture))
		{
			text = GetSharingEmailDescriptionHtmlObsolete(emailCulture, displayPreviewImage, directUrl, followUrl, anonymousUrl, delveUrl, sharingDirectLinkResource, sharingFollowLinkResource, itemDirectLinkText, sharingDelveLinkResource, sender.Name);
			text2 = GetSharingEmailCustomMessageHtml(emailCulture, customMessage, sharingDefaultMessageResource, senderFullName);
			text3 = GetSharingEmailSubject(emailCulture, senderFullName, itemTitle, isSiteShare);
			subjectDict.Add(emailCulture, text3);
			descriptionHtmlDict.Add(emailCulture, text);
			customMessageHtmlDict.Add(emailCulture, text2);
		}
		else
		{
			text3 = subjectDict[emailCulture];
			text = descriptionHtmlDict[emailCulture];
			text2 = customMessageHtmlDict[emailCulture];
		}
		return SPMailMessageHelper.GetSocialNotificationMailMessage(web, sender.Email, sender.Name, useSenderAddressAsFromAddress: true, mailToEmailAddress, emailCulture, text3, sidebarHtml, text, text2, embeddedAttachments);
	}

	private static System.Net.Mail.MailMessage ConstructLocalizedMailMessage(SPWeb web, string customMessage, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, string mailToEmailAddress, CultureInfo emailCulture, bool isSiteShare, out int followLinkLength)
	{
		followLinkLength = 0;
		string text;
		string text2;
		string text3;
		if (!subjectDict.ContainsKey(emailCulture))
		{
			text = GetSharingEmailDescriptionHtml(emailCulture, displayPreviewImage, directUrl, followUrl, anonymousUrl, sharingDirectLinkResource, sharingFollowLinkResource, itemDirectLinkText, out followLinkLength);
			text2 = GetSharingEmailCustomMessageHtml(emailCulture, customMessage, sharingDefaultMessageResource, senderFullName);
			text3 = GetSharingEmailSubject(emailCulture, senderFullName, itemTitle, isSiteShare);
			subjectDict.Add(emailCulture, text3);
			descriptionHtmlDict.Add(emailCulture, text);
			customMessageHtmlDict.Add(emailCulture, text2);
		}
		else
		{
			text3 = subjectDict[emailCulture];
			text = descriptionHtmlDict[emailCulture];
			text2 = customMessageHtmlDict[emailCulture];
		}
		return SPMailMessageHelper.GetSocialNotificationMailMessage(web, sender.Email, sender.Name, useSenderAddressAsFromAddress: true, mailToEmailAddress, emailCulture, text3, sidebarHtml, text, text2, embeddedAttachments);
	}

	private static bool IsUseEwsForAccessRequestsEmailEnabled()
	{
		bool flag = false;
		if (SPContext.Current != null)
		{
			flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseEwsForAccessRequestsEmail);
		}
		else
		{
			VariantConfigurationSnapshot globalSnapshot = VariantConfiguration.GetGlobalSnapshot();
			if (globalSnapshot != null)
			{
				IExpFeatureToggle expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.UseEwsForAccessRequestsEmail, new KeyValuePair<string, string>[0]);
				if (expFeature != null)
				{
					flag = expFeature.Enabled;
				}
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(7475873u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper.IsUseEwsForAccessRequestsEmail: Returning true - the UseEwsForAccessRequestsEmail flight is enabled.");
		}
		return flag;
	}

	internal static bool SendAccessRequestsEmail(SPCachedItemEventProperties eventProperties, SPUser sender, string message, SPUser recipient, string recipientEmailAddress, string strSubject, string body, string messageCardstr = null)
	{
		ULS.SendTraceTag(7094608u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: Start");
		SPWeb web = eventProperties.Web;
		CultureInfo bestMatchCultureInfoForUser = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, recipient);
		StringBuilder stringBuilder = new StringBuilder();
		AppendResourceLinkHtml(bestMatchCultureInfoForUser, body, stringBuilder);
		List<EmbeddedAttachment> embeddedAttachments = new List<EmbeddedAttachment>();
		string senderFullName = string.Empty;
		string senderPictureUrl = string.Empty;
		if (sender != null)
		{
			GetSenderInfo(eventProperties.SenderInfo, web, sender, out senderFullName, out senderPictureUrl);
		}
		else
		{
			senderFullName = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_EmailOwnerDefaultName");
			eventProperties.CacheSenderInfo(senderFullName, null);
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("recipient.Email: " + ((recipient == null) ? "recipient is null" : ("<name>" + recipient.Email + "</name>")));
		stringBuilder2.Append(", recipientEmailAddress: <name>" + recipientEmailAddress + "</name>");
		stringBuilder2.Append(", sender.Email: " + ((sender == null) ? "sender is null" : ("<name>" + sender.Email + "</name>")));
		stringBuilder2.Append(", senderName: <name>" + senderFullName + "</name>");
		stringBuilder2.Append(", emailCulture: " + bestMatchCultureInfoForUser.Name);
		stringBuilder2.Append(", subject: <name>" + strSubject + "</name>");
		ULS.SendTraceTag(7094609u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: {0}", stringBuilder2.ToString());
		using (Stream stream = SPMailMessageHelper.AddImageAttachmentFromContentDatabase(senderPictureUrl, SENDER_PICTURE_CONTENT_ID, embeddedAttachments))
		{
			string sidebarHtml = string.Empty;
			if (stream != null)
			{
				sidebarHtml = GetSharingEmailSidebarHtml(displaySenderPicture: true);
			}
			string sharingEmailCustomMessageHtml = GetSharingEmailCustomMessageHtml(bestMatchCultureInfoForUser, message, string.Empty, senderFullName, !string.IsNullOrWhiteSpace(messageCardstr));
			string senderAddress = ((sender != null) ? sender.Email : string.Empty);
			System.Net.Mail.MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, senderAddress, senderFullName, useSenderAddressAsFromAddress: true, (recipient == null) ? recipientEmailAddress : recipient.Email, bestMatchCultureInfoForUser, strSubject, sidebarHtml, stringBuilder.ToString(), sharingEmailCustomMessageHtml, embeddedAttachments, messageCardstr);
			if (socialNotificationMailMessage != null)
			{
				bool useEwsIfFromCurrentUser = false;
				bool doNotSaveCopy = false;
				SPUserToken currentUserToken = null;
				SPUserInfo? currentUserInfo = null;
				if (sender != null && sender.UserToken != null && IsUseEwsForAccessRequestsEmailEnabled())
				{
					currentUserToken = sender.UserToken;
					currentUserInfo = new SPUserInfo
					{
						LoginName = sender.LoginName,
						Name = sender.Name,
						Email = sender.Email,
						Notes = sender.Notes
					};
					doNotSaveCopy = true;
					useEwsIfFromCurrentUser = true;
				}
				ULS.SendTraceTag(7094610u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: Attempting to send email to '{0}'", socialNotificationMailMessage.To.ToString());
				using SPSmtpClient smtpClient = new SPSmtpClient(web.Site);
				SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
				ULS.SendTraceTag(7094611u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper.SendAccessRequestsEmail: Sending email to '{0}'", socialNotificationMailMessage.To.ToString());
				if (!SPMailMessageHelper.TrySendMailMessage(smtpClient, socialNotificationMailMessage, out errorCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser, doNotSaveCopy))
				{
					ULS.SendTraceTag(7094612u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper.SendAccessRequestsEmail: Failed to send email to '{0}'", socialNotificationMailMessage.To.ToString());
					return false;
				}
			}
			else
			{
				ULS.SendTraceTag(7094613u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: mailMessage is null");
			}
		}
		return true;
	}

	internal static bool ReturnInvitationLinkFeatureEnabled()
	{
		bool flag = false;
		VariantConfigurationSnapshot variantConfigurationSnapshot = null;
		IExpFeatureToggle expFeatureToggle = null;
		try
		{
			if ((variantConfigurationSnapshot = VariantConfiguration.GetGlobalSnapshot()) == null)
			{
				ULS.SendTraceTag(7094614u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Couldn't get snapshot for global context.");
			}
			else if ((expFeatureToggle = variantConfigurationSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.GuestReturnInvitationLink, new KeyValuePair<string, string>[0])) == null)
			{
				ULS.SendTraceTag(7094615u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Couldn't get feature toggle. FeatureID: '{0}'", ExpFeatureId.GuestReturnInvitationLink);
			}
			else
			{
				flag = expFeatureToggle.Enabled;
				ULS.SendTraceTag(7094616u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Got feature toggle. Toggle: '{0}'", flag);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7094617u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception getting variant configuration snapshot. Exception: '{0}'.", ex);
			flag = false;
		}
		return flag;
	}

	internal static void GetDelveLinkHtmlObsolete(string delveUrl, string senderName, string sharingDelveLinkResource, CultureInfo emailCulture, StringBuilder descriptionBuilder)
	{
		if (!string.IsNullOrEmpty(delveUrl) && !string.IsNullOrEmpty(sharingDelveLinkResource))
		{
			descriptionBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
			string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				SPHttpUtility.UrlPathEncode(delveUrl, allowHashParameter: true, encodeUnicodeCharacters: false),
				senderName
			});
			descriptionBuilder.Append(SPResource.GetString(emailCulture, sharingDelveLinkResource, text));
			descriptionBuilder.Append("</div>");
		}
	}

	internal static string GetDelveLinkHtml(string delveUrl, string senderName, string sharingDelveLinkResource, CultureInfo emailCulture)
	{
		if (!string.IsNullOrEmpty(delveUrl) && !string.IsNullOrEmpty(sharingDelveLinkResource))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
			string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				SPHttpUtility.UrlPathEncode(delveUrl, allowHashParameter: true, encodeUnicodeCharacters: false),
				senderName
			});
			stringBuilder.Append(SPResource.GetString(emailCulture, sharingDelveLinkResource, text));
			stringBuilder.Append("</div>");
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	private static void GetSenderInfo(CachedSenderInformation senderInfo, SPWeb web, SPUser user, out string senderFullName, out string senderPictureUrl)
	{
		if (senderInfo != null && senderInfo.SenderInfoCached)
		{
			senderFullName = senderInfo.SenderFullName;
			senderPictureUrl = senderInfo.SenderPictureUrl;
			return;
		}
		if (web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
		{
			GetSenderInfoCore(web, user, out senderFullName, out senderPictureUrl);
		}
		else
		{
			string senderFullNameAsSytem = null;
			string senderPictureUrlAsSystem = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using SPSite sPSite = new SPSite(web.Site.ID);
				using SPWeb web2 = sPSite.OpenWeb(web.ID);
				GetSenderInfoCore(web2, user, out senderFullNameAsSytem, out senderPictureUrlAsSystem);
			});
			senderFullName = senderFullNameAsSytem;
			senderPictureUrl = senderPictureUrlAsSystem;
		}
		senderInfo?.CacheSenderInfo(senderFullName, senderPictureUrl);
	}

	private static void GetSenderInfoCore(SPWeb web, SPUser user, out string senderFullName, out string senderPictureUrl)
	{
		senderFullName = string.Empty;
		senderPictureUrl = string.Empty;
		SPListItem itemById = web.SiteUserInfoList.GetItemById(user.ID);
		SPObjectSharingInformation.GetUserInfoDetails(user, itemById, out senderFullName, out senderPictureUrl, out var _, out var _, out var _, out var _, out var _);
	}

	private static void GetNotificationMessageComponentsObsolete(SPWeb web, SPSecurableObject objRequested, SPUser senderUser, out string itemTitle, out string itemDirectLinkText, out string directUrl, out string followUrl, out string delveUrl, out string previewUrl, out string sharingDefaultMessageResource, out string sharingDirectLinkResource, out string sharingFollowLinkResource, out string sharingDelveLinkResource, out bool isSiteShare)
	{
		itemTitle = string.Empty;
		itemDirectLinkText = string.Empty;
		directUrl = string.Empty;
		followUrl = string.Empty;
		delveUrl = string.Empty;
		previewUrl = string.Empty;
		sharingDefaultMessageResource = string.Empty;
		sharingDirectLinkResource = string.Empty;
		sharingFollowLinkResource = string.Empty;
		sharingDelveLinkResource = string.Empty;
		isSiteShare = false;
		SPWeb sPWeb = ((objRequested != null) ? (objRequested as SPWeb) : web);
		SPList sPList = objRequested as SPList;
		SPListItem sPListItem = objRequested as SPListItem;
		if (sPWeb != null)
		{
			itemTitle = sPWeb.Title;
			itemDirectLinkText = sPWeb.Title;
			directUrl = sPWeb.Url;
			sharingDefaultMessageResource = "SharingDefaultMessageSite";
			sharingDirectLinkResource = "SharingLinkDirect";
			isSiteShare = true;
			if (SPUtility.IsEmailFollowLinkEnabled(sPWeb))
			{
				sharingFollowLinkResource = "SharingLinkFollowSiteContent";
				followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, FollowSiteQuery, "1");
				followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SiteNameQuery, itemDirectLinkText);
			}
		}
		else if (sPList != null)
		{
			Uri directUrl2 = null;
			SPAccessRequestsUtility.GetListTitleAndUri(web, sPList, out itemTitle, out itemDirectLinkText, out directUrl2);
			directUrl = ((directUrl2 != null) ? SPHttpUtility.UrlPathDecode(directUrl2.AbsoluteUri, allowHashParameter: true) : null);
			sharingDirectLinkResource = "SharingLinkDirect";
			if (sPList.BaseType == SPBaseType.DocumentLibrary)
			{
				sharingDefaultMessageResource = "SharingDefaultMessageDocumentLibrary";
			}
			else
			{
				sharingDefaultMessageResource = "SharingDefaultMessageList";
			}
		}
		else
		{
			if (sPListItem == null)
			{
				return;
			}
			if (sPListItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
			{
				Uri directUrl3 = null;
				Uri previewUrl2 = null;
				SPAccessRequestsUtility.GetItemTitleAndUri(web, sPListItem, out itemTitle, out itemDirectLinkText, out directUrl3, out previewUrl2);
				directUrl = ((directUrl3 != null) ? SPHttpUtility.UrlPathDecode(directUrl3.AbsoluteUri, allowHashParameter: true) : null);
				previewUrl = ((previewUrl2 != null) ? SPHttpUtility.UrlPathDecode(previewUrl2.AbsoluteUri, allowHashParameter: true) : null);
				if (sPListItem.Folder != null)
				{
					sharingDefaultMessageResource = "SharingDefaultMessageFolder";
					sharingDirectLinkResource = "SharingLinkDirect";
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
					{
						sharingFollowLinkResource = "SharingLinkAddToOneDrive";
						string mySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
						if (!string.IsNullOrWhiteSpace(mySiteHostUrl))
						{
							followUrl = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUtility.ContextLayoutsFolder);
							followUrl = SPUrlUtility.CombineUrl(followUrl, "mysite.aspx");
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MySiteRedirect", "AllDocuments");
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountSiteId", sPListItem.ParentList.ParentWeb.Site.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountWebId", sPListItem.ParentList.ParentWeb.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemUniqueId", sPListItem.UniqueId);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemTitle", itemDirectLinkText);
						}
					}
					return;
				}
				sharingDefaultMessageResource = "SharingDefaultMessageDocument";
				sharingDirectLinkResource = "SharingLinkDocumentDirect";
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport) || OfficeGraphUtil.IsDocumentSharingEnabledWithDelveLink)
				{
					using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-Total", TraceSeverity.Medium))
					{
						string mySiteHostUrl2 = MySiteUtility.GetMySiteHostUrl();
						Guid sharingClickTrackingGuid = Guid.NewGuid();
						if (!string.IsNullOrWhiteSpace(mySiteHostUrl2))
						{
							string mySiteLayoutUrl = SPUrlUtility.CombineUrl(mySiteHostUrl2, SPUtility.ContextLayoutsFolder);
							delveUrl = GenerateMyDelveUrlObsolete(mySiteLayoutUrl, senderUser.SipAddress, sharingClickTrackingGuid);
							sharingDelveLinkResource = "SharingLinkRelatedDelveUser";
							ULS.SendTraceTag(8777931u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with delve document footer : {0}", sharingClickTrackingGuid.ToString());
						}
						else
						{
							ULS.SendTraceTag(8777932u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document delve document footer failed due to not being able to determine mySiteHostUrl : {0}", sharingClickTrackingGuid.ToString());
							SPReliabilityMonitorBase.WriteFailureTag(8777933u, "Sharing a document delve document footer failed due to not being able to determine mySiteHostUrl");
						}
					}
				}
				if (string.IsNullOrEmpty(delveUrl) && SPUtility.IsEmailFollowLinkEnabled(sPListItem.ParentList.ParentWeb))
				{
					sharingFollowLinkResource = "SharingLinkFollowDocContent";
					followUrl = sPListItem.ParentList.ParentWeb.Site.MakeFullUrl(sPListItem.ParentList.DefaultViewUrl);
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, FollowDocQuery, "1");
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, ItemIDQuery, sPListItem.ID);
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, ListIDQuery, sPListItem.ParentList.ID);
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, DocNameQuery, itemDirectLinkText);
					ULS.SendTraceTag(7094621u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with follow document footer");
				}
			}
			else
			{
				itemTitle = sPListItem.Title;
				itemDirectLinkText = sPListItem.Title;
				Uri listItemUri = GetListItemUri(web, sPListItem);
				directUrl = ((listItemUri != null) ? SPHttpUtility.UrlPathDecode(listItemUri.AbsoluteUri, allowHashParameter: true) : null);
				sharingDefaultMessageResource = "SharingDefaultMessageListItem";
				sharingDirectLinkResource = "SharingLinkDirect";
			}
		}
	}

	private static void GetNotificationMessageComponents(SPWeb web, SPSecurableObject objRequested, out string itemTitle, out string itemDirectLinkText, out string directUrl, out string followUrl, out string previewUrl, out string sharingDefaultMessageResource, out string sharingDirectLinkResource, out string sharingFollowLinkResource, out bool isSiteShare, out bool useFollowOrDelveFooter, string resourceLinkToUse = null)
	{
		GetNotificationMessageComponents(web, objRequested, SPSharingEmailTemplateVersion.V1, out itemTitle, out itemDirectLinkText, out directUrl, out followUrl, out previewUrl, out sharingDefaultMessageResource, out sharingDirectLinkResource, out sharingFollowLinkResource, out isSiteShare, out useFollowOrDelveFooter, resourceLinkToUse);
	}

	internal static void GetNotificationMessageComponents(SPWeb web, SPSecurableObject objRequested, SPSharingEmailTemplateVersion emailTemplateVersion, out string itemTitle, out string itemDirectLinkText, out string directUrl, out string followUrl, out string previewUrl, out string sharingDefaultMessageResource, out string sharingDirectLinkResource, out string sharingFollowLinkResource, out bool isSiteShare, out bool useFollowOrDelveFooter, string resourceLinkToUse = null, string clickThroughId = null)
	{
		bool flag = !string.IsNullOrWhiteSpace(resourceLinkToUse);
		bool flag2 = !string.IsNullOrWhiteSpace(clickThroughId);
		itemTitle = string.Empty;
		itemDirectLinkText = string.Empty;
		directUrl = string.Empty;
		followUrl = string.Empty;
		previewUrl = string.Empty;
		sharingDefaultMessageResource = string.Empty;
		sharingDirectLinkResource = string.Empty;
		sharingFollowLinkResource = string.Empty;
		isSiteShare = false;
		useFollowOrDelveFooter = false;
		SPWeb sPWeb = ((objRequested != null) ? (objRequested as SPWeb) : web);
		SPList sPList = objRequested as SPList;
		SPListItem sPListItem = objRequested as SPListItem;
		string text = (flag2 ? clickThroughId : Guid.NewGuid().ToString("N"));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DirectUrlEmailQS:Guid", text);
		dictionary.Add("DirectUrlEmailQS:TemplateVersion", emailTemplateVersion);
		dictionary.Add("DirectUrlEmailQS:ResourceLink", flag.ToString());
		if (sPWeb != null)
		{
			itemTitle = sPWeb.Title;
			itemDirectLinkText = sPWeb.Title;
			directUrl = (flag ? resourceLinkToUse : SPHttpUtility.UrlPathEncode(sPWeb.Url, allowHashParameter: true, encodeUnicodeCharacters: false));
			sharingDefaultMessageResource = "SharingDefaultMessageSite";
			sharingDirectLinkResource = "SharingLinkDirect";
			isSiteShare = true;
			if (SPUtility.IsEmailFollowLinkEnabled(sPWeb))
			{
				sharingFollowLinkResource = "SharingLinkFollowSiteContent";
				followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, FollowSiteQuery, "1");
				followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SiteNameQuery, itemDirectLinkText);
			}
			directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, DirectUrlEmailQS, DirectUrlEmailQS_Web + ":" + text);
			dictionary.Add("DirectUrlEmailQS:Web", sPWeb.ID);
			SPReliabilityMonitorBase.WriteUsageTag(17889353u, "DirectUrlEmailQS:Web", null, default(Guid), dictionary);
		}
		else if (sPList != null)
		{
			Uri directUrl2 = null;
			SPAccessRequestsUtility.GetListTitleAndUri(web, sPList, out itemTitle, out itemDirectLinkText, out directUrl2);
			directUrl = ((directUrl2 != null) ? directUrl2.AbsoluteUri : null);
			if (flag)
			{
				directUrl = resourceLinkToUse;
			}
			sharingDirectLinkResource = "SharingLinkDirect";
			if (sPList.BaseType == SPBaseType.DocumentLibrary)
			{
				sharingDefaultMessageResource = "SharingDefaultMessageDocumentLibrary";
				directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, DirectUrlEmailQS, DirectUrlEmailQS_DocLib + ":" + text);
				dictionary.Add("DirectUrlEmailQS:DocLib", sPList.ID);
				SPReliabilityMonitorBase.WriteUsageTag(17889354u, "DirectUrlEmailQS:DocLib", null, default(Guid), dictionary);
			}
			else
			{
				sharingDefaultMessageResource = "SharingDefaultMessageList";
				directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, DirectUrlEmailQS, DirectUrlEmailQS_List + ":" + text);
				dictionary.Add("DirectUrlEmailQS:List", sPList.ID);
				SPReliabilityMonitorBase.WriteUsageTag(17889355u, "DirectUrlEmailQS:List", null, default(Guid), dictionary);
			}
		}
		else
		{
			if (sPListItem == null)
			{
				return;
			}
			if (sPListItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
			{
				Uri directUrl3 = null;
				Uri previewUrl2 = null;
				SPAccessRequestsUtility.GetItemTitleAndUri(web, sPListItem, out itemTitle, out itemDirectLinkText, out directUrl3, out previewUrl2);
				directUrl = ((directUrl3 != null) ? directUrl3.AbsoluteUri : null);
				directUrl = ConvertUrlFormatIfNecessary(directUrl, sPListItem, encode: true);
				previewUrl = ((previewUrl2 != null) ? previewUrl2.AbsoluteUri : null);
				if (flag)
				{
					directUrl = resourceLinkToUse;
				}
				if (sPListItem.Folder != null)
				{
					sharingDefaultMessageResource = "SharingDefaultMessageFolder";
					sharingDirectLinkResource = "SharingLinkDirect";
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
					{
						sharingFollowLinkResource = "SharingLinkAddToOneDrive";
						string mySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
						if (!string.IsNullOrWhiteSpace(mySiteHostUrl))
						{
							followUrl = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUtility.ContextLayoutsFolder);
							followUrl = SPUrlUtility.CombineUrl(followUrl, "mysite.aspx");
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MySiteRedirect", "AllDocuments");
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountSiteId", sPListItem.ParentList.ParentWeb.Site.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountWebId", sPListItem.ParentList.ParentWeb.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemUniqueId", sPListItem.UniqueId);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemTitle", itemDirectLinkText);
							followUrl = SPHttpUtility.UrlPathEncode(followUrl, allowHashParameter: true, encodeUnicodeCharacters: false);
						}
					}
					directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, DirectUrlEmailQS, DirectUrlEmailQS_Folder + ":" + text);
					dictionary.Add("DirectUrlEmailQS:Folder", sPListItem.Folder.UniqueId);
					SPReliabilityMonitorBase.WriteUsageTag(17889356u, "DirectUrlEmailQS:Folder", null, default(Guid), dictionary);
				}
				else
				{
					if (!flag && SPSharingUtility.ShouldUseDownloadUrl(sPListItem))
					{
						directUrl = sPListItem.DownloadUrl.AbsoluteUri;
					}
					sharingDefaultMessageResource = "SharingDefaultMessageDocument";
					sharingDirectLinkResource = "SharingLinkDocumentDirect";
					useFollowOrDelveFooter = true;
					if (SPUtility.IsEmailFollowLinkEnabled(sPListItem.ParentList.ParentWeb))
					{
						sharingFollowLinkResource = "SharingLinkFollowDocContent";
						followUrl = sPListItem.ParentList.ParentWeb.Site.MakeFullUrl(sPListItem.ParentList.DefaultViewUrl);
						followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, FollowDocQuery, "1");
						followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, ItemIDQuery, sPListItem.ID);
						followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, ListIDQuery, sPListItem.ParentList.ID);
						followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, DocNameQuery, itemDirectLinkText);
						followUrl = SPHttpUtility.UrlPathEncode(followUrl, allowHashParameter: true, encodeUnicodeCharacters: false);
						ULS.SendTraceTag(8777934u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with follow/Delve document footer");
					}
					directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, DirectUrlEmailQS, DirectUrlEmailQS_Document + ":" + text);
					dictionary.Add("DirectUrlEmailQS:Document", sPListItem.File.UniqueId);
					SPReliabilityMonitorBase.WriteUsageTag(17889357u, "DirectUrlEmailQS:Document", null, default(Guid), dictionary);
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(sPListItem.Title))
				{
					itemTitle = sPListItem.Title;
					itemDirectLinkText = sPListItem.Title;
				}
				else
				{
					itemTitle = sPListItem.Url;
					itemDirectLinkText = sPListItem.Url;
				}
				if (flag)
				{
					directUrl = resourceLinkToUse;
				}
				else
				{
					Uri listItemUri = GetListItemUri(web, sPListItem);
					directUrl = ((listItemUri != null) ? listItemUri.AbsoluteUri : null);
				}
				sharingDefaultMessageResource = "SharingDefaultMessageListItem";
				sharingDirectLinkResource = "SharingLinkDirect";
				directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, DirectUrlEmailQS, DirectUrlEmailQS_ListItem + ":" + text);
				dictionary.Add("DirectUrlEmailQS:ListItem", sPListItem.UniqueId);
				SPReliabilityMonitorBase.WriteUsageTag(17889358u, "DirectUrlEmailQS:ListItem", null, default(Guid), dictionary);
			}
		}
	}

	internal static string GenerateMyDelveUrlObsolete(string mySiteLayoutUrl, string email, Guid sharingClickTrackingGuid)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper-GenerateMyDelveUrl", TaggingUtilities.ReserveTag(8261794u), TaggingUtilities.ReserveTag(8261795u), TaggingUtilities.ReserveTag(8261824u));
		string text = SPUrlUtility.CombineUrl(mySiteLayoutUrl, "me.aspx");
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport))
		{
			try
			{
				using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-AadParameter", TraceSeverity.Medium))
				{
					string result = GenerateAadBasedDelveUrlObsolete(text, sharingClickTrackingGuid);
					sPReliabilityMonitor.Success();
					return result;
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261825u), ex);
				return "";
			}
		}
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "p", email);
		sPReliabilityMonitor.Success();
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "origin", sharingClickTrackingGuid.ToString());
	}

	internal static string GenerateMyDelveUrl(string mySiteLayoutUrl, Guid sharingClickTrackingGuid, HttpWebRequest aadHttpWebRequest, DelegateControl dc, bool isAadObjectSupportEnabled, string userName, Guid tenantId, bool availabilityCheckOff = false)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper-GenerateMyDelveUrl", TaggingUtilities.ReserveTag(8777935u), TaggingUtilities.ReserveTag(8777936u), TaggingUtilities.ReserveTag(8777937u));
		string text = SPUrlUtility.CombineUrl(mySiteLayoutUrl, "me.aspx");
		if (isAadObjectSupportEnabled)
		{
			try
			{
				using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-AadParameter", TraceSeverity.Medium))
				{
					string result = GenerateAadBasedDelveUrl(text, sharingClickTrackingGuid, aadHttpWebRequest, dc, userName, tenantId, availabilityCheckOff);
					sPReliabilityMonitor.Success();
					return result;
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777938u), ex);
				return "";
			}
		}
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "p", userName);
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "v", "work");
		sPReliabilityMonitor.Success();
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "origin", sharingClickTrackingGuid.ToString());
	}

	private static string GenerateAadBasedDelveUrlObsolete(string delvePageUrl, Guid sharingClickTrackingGuid)
	{
		DelegateControl delegateControl = new DelegateControl();
		delegateControl.ControlId = "SharingEmailDelveLinkGeneratorControl";
		ULS.SendTraceTag(8261826u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper - Calling SharingEmailDelveLinkGenerator delegate control");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DelvePageUrl", delvePageUrl);
		dictionary.Add("TrackingGuid", sharingClickTrackingGuid);
		delegateControl.CreateChildControlsInternal();
		delegateControl.CallFormInitForChildren(dictionary);
		return (string)dictionary["ResultUrl"];
	}

	private static string GenerateAadBasedDelveUrl(string delvePageUrl, Guid sharingClickTrackingGuid, HttpWebRequest aadHttpWebRequest, DelegateControl dc, string userName, Guid tenantId, bool availabilityCheckOff)
	{
		ULS.SendTraceTag(8777939u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper - Calling SharingEmailDelveLinkGenerator delegate control");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DelvePageUrl", delvePageUrl);
		dictionary.Add("TrackingGuid", sharingClickTrackingGuid);
		dictionary.Add("AadHttpWebRequest", aadHttpWebRequest);
		dictionary.Add("UserName", userName);
		dictionary.Add("CurrentTenantId", tenantId);
		dictionary.Add("AvailabilityCheckOff", availabilityCheckOff);
		dc.CallFormInitForChildren(dictionary);
		dc.Dispose();
		return (string)dictionary["ResultUrl"];
	}

	internal static Uri GetListItemUri(SPWeb web, SPListItem item)
	{
		SPAccessRequestsUtility.GetListItemTitleAndUri(web, item, out var _, out var _, out var directUrl, out var _);
		return directUrl;
	}

	internal static ShareActivityEvent GetShareActivityEventInternal(SPWeb web, SPListItem sharedItem, string redeemableUrl, bool isPasswordProtected)
	{
		return GetShareActivityEvent(web, sharedItem, redeemableUrl, isPasswordProtected);
	}

	private static string GetSharingEmailSubjectForAccessRequest(string objRequestedTitle, string reqByDisplayName, SPWeb web)
	{
		CultureInfo accessRequestEmailCulture = GetAccessRequestEmailCulture(web);
		return SPResource.GetString(accessRequestEmailCulture, "AccReq_EmailSubjectToOwner", reqByDisplayName, objRequestedTitle);
	}

	private static string GetSharingEmailSubject(CultureInfo emailCulture, string senderFullName, string itemTitle, bool isSiteShare)
	{
		if (!isSiteShare)
		{
			return SPResource.GetString(emailCulture, "SharingSubjectDocument", senderFullName, itemTitle);
		}
		return SPResource.GetString(emailCulture, "SharingSubjectSite", senderFullName, itemTitle);
	}

	private static string GetSharingEmailSidebarHtml(bool displaySenderPicture)
	{
		string result = string.Empty;
		if (displaySenderPicture)
		{
			result = string.Format(CultureInfo.InvariantCulture, "<img src=\"cid:{0}\" width=\"96\" />", new object[1] { SENDER_PICTURE_CONTENT_ID });
		}
		return result;
	}

	private static string GetSharingEmailDescriptionHtmlObsolete(CultureInfo emailCulture, bool displayPreviewImage, string directUrl, string followUrl, string anonymousUrl, string delveUrl, string sharingDirectLinkResource, string sharingFollowLinkResource, string itemDirectLinkText, string sharingDelveLinkResource, string senderName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" dir=\"{0}\"><tr><td align=\"{1}\" valign=\"top\">", SPResource.GetString(emailCulture, "DirectionDirValue"), SPResource.GetString(emailCulture, "AlignLeft"));
		if (displayPreviewImage)
		{
			stringBuilder.Append("<div style=\"margin-right: 16px;\">");
			stringBuilder.AppendFormat("<img src=\"cid:{0}\" width=\"144\" style=\"box-shadow: 0px 0px 6px #7f7f7f;\" />", DOCUMENT_PREVIEW_CONTENT_ID);
			stringBuilder.Append("</div>");
			stringBuilder.AppendFormat("</td><td align=\"{0}\" valign=\"top\">", SPResource.GetString(emailCulture, "AlignLeft"));
		}
		if (!string.IsNullOrEmpty(anonymousUrl))
		{
			stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + "; margin-bottom: 22px\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
			string text = SPHttpUtility.UrlPathEncode(anonymousUrl, allowHashParameter: true, encodeUnicodeCharacters: false);
			stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkDocumentAnonymous", text));
			stringBuilder.Append("</div>");
		}
		else
		{
			string text2 = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				SPHttpUtility.UrlPathEncode(directUrl, allowHashParameter: false),
				SPHttpUtility.HtmlEncode(itemDirectLinkText)
			});
			AppendResourceLinkHtml(emailCulture, SPResource.GetString(emailCulture, sharingDirectLinkResource, text2), stringBuilder);
			stringBuilder.Append("</div>");
			if (!string.IsNullOrEmpty(anonymousUrl))
			{
				stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + "; margin-bottom: 22px\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
				string text3 = SPHttpUtility.UrlPathEncode(anonymousUrl, allowHashParameter: true, encodeUnicodeCharacters: false);
				stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkDocumentAnonymous", text3));
				stringBuilder.Append("</div>");
			}
			if (!string.IsNullOrEmpty(followUrl))
			{
				stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
				string text4 = string.Format(emailCulture, "<a href=\"{0}\">", new object[1] { SPHttpUtility.UrlPathEncode(followUrl, allowHashParameter: true, encodeUnicodeCharacters: false) });
				stringBuilder.Append(SPResource.GetString(emailCulture, sharingFollowLinkResource, text4, "</a>"));
				stringBuilder.Append("</div>");
			}
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
		{
			stringBuilder.Append("<hr style=\"width:100%;size:2;color:\"" + SPMailMessageHelper.DefaultTextColor + "\" />");
			stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
			string text5 = SPHttpUtility.UrlPathEncode("https://app.adjust.com/7di2ta_rzdzb9_7jl10a", allowHashParameter: true, encodeUnicodeCharacters: false);
			string text6 = string.Format(emailCulture, "<a href=\"{0}\">", new object[1] { text5 });
			string text7 = SPHttpUtility.HtmlEncode(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisementAltText"));
			string text8 = string.Format(emailCulture, "<a href=\"{0}\"><img src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[3] { text5, BRANDING_ID, text7 });
			stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisement", text6, "</a>", text8));
			stringBuilder.Append("</div>");
		}
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebOneDriveEmailSharing))
		{
			GetDelveLinkHtmlObsolete(delveUrl, senderName, sharingDelveLinkResource, emailCulture, stringBuilder);
		}
		stringBuilder.Append("</td></tr></table>");
		return stringBuilder.ToString();
	}

	private static string GenerateSharePointUpsell(CultureInfo emailCulture)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<hr style=\"width:100%;size:2;color:#B9B9B9;margin-top: 40px;margin-bottom: 6px;\" />");
		string text = string.Format("<span style=\"font-size: 16px; font-family: {0}; color: {1};\" >", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''), SPMailMessageHelper.DefaultTextColor);
		stringBuilder.Append("<table style=\"width:100%;\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\"><tr>");
		string text2 = "https://aka.ms/getspmobile";
		string text3 = "https://aka.ms/getspandroid";
		string text4 = "https://aka.ms/getspios";
		string text5 = "https://aka.ms/getspwindows";
		string text6 = (emailCulture.TextInfo.IsRightToLeft ? "margin-left" : "margin-right");
		string text7 = (emailCulture.TextInfo.IsRightToLeft ? "padding-left" : "padding-right");
		string text8 = (emailCulture.TextInfo.IsRightToLeft ? "right" : "left");
		string text9 = (emailCulture.TextInfo.IsRightToLeft ? "left" : "right");
		string text10 = string.Format(emailCulture, "<td width=\"31\" align=\"{3}\"><div style=\"{2}: 12px;\"><img width=\"31\" height=\"30\" style=\"vertical-align:middle;\" src=\"cid:{0}\" alt=\"{1}\"/></div></td>", SHAREPOINT_LOGO_ID, SPResource.GetString(emailCulture, "SharePointLogoAltText"), text6, text8);
		string text11 = string.Format(emailCulture, "<td align=\"{3}\" style=\"{2}: 15px;\">{0}<a href=\"{1}\">", text, text2, text7, text8);
		string text12 = string.Format(emailCulture, "</a></span></td>");
		string text13 = string.Format(emailCulture, "<a href=\"{0}\"><img width=\"20\" height=\"22\" style=\"vertical-align:middle\" src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[3]
		{
			text3,
			ANDROID_ICON_ID,
			SPResource.GetString(emailCulture, "AndroidIconAltText")
		});
		string text14 = string.Format(emailCulture, "<a href=\"{0}\"><img width=\"21\" height=\"27\" style=\"vertical-align:middle\" src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[3]
		{
			text4,
			IOS_ICON_ID,
			SPResource.GetString(emailCulture, "iOSIconAltText")
		});
		string text15 = string.Format(emailCulture, "<a href=\"{0}\"><img width=\"19\" height=\"22\" style=\"vertical-align:middle\" src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[3]
		{
			text5,
			WINDOWS_ICON_ID,
			SPResource.GetString(emailCulture, "WindowsIconAltText")
		});
		string text16 = string.Format(emailCulture, "<td align=\"{4}\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\"><tr><td><div style=\"{3}: 30px;\">{0}</div></td><td><div style=\"{3}: 30px;\">{1}</div></td><td>{2}</td></tr></table></td>", text13, text14, text15, text6, text9);
		stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkForSharePointNativeAppAdvertisement", text10, text11, text12, text16));
		stringBuilder.Append("</tr></table>");
		return stringBuilder.ToString();
	}

	private static string GetSharingEmailDescriptionHtml(CultureInfo emailCulture, bool displayPreviewImage, string directUrl, string followUrl, string anonymousUrl, string sharingDirectLinkResource, string sharingFollowLinkResource, string itemDirectLinkText, out int followLinkLength)
	{
		followLinkLength = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("<table style=\"width:100%;\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" dir=\"{0}\"><tr><td align=\"{1}\" valign=\"top\">", SPResource.GetString(emailCulture, "DirectionDirValue"), SPResource.GetString(emailCulture, "AlignLeft"));
		if (displayPreviewImage)
		{
			stringBuilder.Append("<div style=\"margin-right: 16px;\">");
			stringBuilder.AppendFormat("<img src=\"cid:{0}\" width=\"144\" style=\"box-shadow: 0px 0px 6px #7f7f7f;\" />", DOCUMENT_PREVIEW_CONTENT_ID);
			stringBuilder.Append("</div>");
			stringBuilder.AppendFormat("</td><td align=\"{0}\" valign=\"top\">", SPResource.GetString(emailCulture, "AlignLeft"));
		}
		if (!string.IsNullOrEmpty(anonymousUrl))
		{
			string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				anonymousUrl,
				SPHttpUtility.HtmlEncode(itemDirectLinkText)
			});
			AppendResourceLinkHtml(emailCulture, SPResource.GetString(emailCulture, sharingDirectLinkResource, text), stringBuilder);
		}
		else
		{
			string text2 = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[2]
			{
				directUrl,
				SPHttpUtility.HtmlEncode(itemDirectLinkText)
			});
			AppendResourceLinkHtml(emailCulture, SPResource.GetString(emailCulture, sharingDirectLinkResource, text2), stringBuilder);
			if (!string.IsNullOrEmpty(followUrl))
			{
				int length = stringBuilder.Length;
				stringBuilder.AppendFormat("<div id=\"Follow\" style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
				string text3 = string.Format(emailCulture, "<a href=\"{0}\">", new object[1] { followUrl });
				stringBuilder.Append(SPResource.GetString(emailCulture, sharingFollowLinkResource, text3, "</a>"));
				stringBuilder.Append("</div>");
				followLinkLength = stringBuilder.Length - length;
			}
		}
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
		{
			if (SPKillSwitch.IsActivated(SharePointUpsellKillswitch, "03/29/2017", "GenerateSharePointUpsell"))
			{
				stringBuilder.Append("<hr style=\"width:100%;size:2;color:\"" + SPMailMessageHelper.DefaultTextColor + "\" />");
				stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize"), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''));
				string text4 = null;
				text4 = SPHttpUtility.UrlPathEncode("https://go.microsoft.com/fwlink/?linkid=829262", allowHashParameter: true, encodeUnicodeCharacters: false);
				string text5 = string.Format(emailCulture, "<a href=\"{0}\">", new object[1] { text4 });
				string text6 = SPHttpUtility.HtmlEncode(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisementAltText"));
				string text7 = string.Format(emailCulture, "<a href=\"{0}\"><img src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[3] { text4, BRANDING_ID, text6 });
				stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisement", text5, "</a>", text7));
				stringBuilder.Append("</div>");
			}
			else
			{
				stringBuilder.Append(GenerateSharePointUpsell(emailCulture));
			}
		}
		stringBuilder.Append("</td></tr></table>");
		return stringBuilder.ToString();
	}

	private static void AppendResourceLinkHtml(CultureInfo emailCulture, string linkToStyle, StringBuilder descriptionBuilder)
	{
		string format = "<div style=\"margin-bottom: 8px; font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">";
		descriptionBuilder.AppendFormat(format, SPResource.GetString(emailCulture, "SharingLinkDirectFontSize"), SPResource.GetString(emailCulture, "SharingLinkDirectFontFamily").Replace('"', '\''));
		descriptionBuilder.Append(linkToStyle);
		descriptionBuilder.Append("</div>");
	}

	private static string GetSharingEmailCustomMessageHtml(CultureInfo emailCulture, string customMessage, string sharingDefaultMessageResource, string senderFullName, bool forceHtmlEncode = false)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(customMessage))
		{
			text = ((!forceHtmlEncode) ? SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(customMessage.Trim(), allowHtmlTags: false) : SPHttpUtility.HtmlEncode(customMessage.Trim()));
		}
		if (string.IsNullOrEmpty(text))
		{
			text = SPHttpUtility.HtmlEncode(SPResource.GetString(emailCulture, sharingDefaultMessageResource, senderFullName));
		}
		return text;
	}

	private static string GetBodyForEmailToRequestor(SPListItem request, SPObjectType requestedType, SPWeb web, bool isMessageUpdate, int status)
	{
		string empty = string.Empty;
		if (isMessageUpdate)
		{
			string urlToPendingRequestsPage = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PersonalViewOfPermissions);
			return empty + GetHyperLinkForEmail(urlToPendingRequestsPage, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_PromptForRequestorResponse"));
		}
		if (status == 1)
		{
			string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(request[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string);
			string text = "AccReq_VisitSiteMessage";
			return empty + GetHyperLinkForEmail(urlFromFieldUrlValueString, SPResource.GetString(CultureInfo.CurrentUICulture, requestedType switch
			{
				SPObjectType.Item => "AccReq_VisitItemMessage", 
				SPObjectType.Web => "AccReq_VisitSiteMessage", 
				SPObjectType.List => "AccReq_VisitListMessage", 
				_ => "AccReq_VisitSiteMessage", 
			}));
		}
		string urlToPendingRequestsPage2 = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PersonalViewOfPermissions);
		return empty + GetHyperLinkForEmail(urlToPendingRequestsPage2, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_RequestAgainMessage"));
	}

	private static string GetBodyForEmailToSiteOwner(SPWeb web, string requestedObjectUrl)
	{
		string empty = string.Empty;
		string urlToPendingRequestsPage = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
		CultureInfo accessRequestEmailCulture = GetAccessRequestEmailCulture(web);
		empty += GetHyperLinkForEmail(urlToPendingRequestsPage, SPResource.GetString(accessRequestEmailCulture, "AccReq_PromptForOwnerResponse"));
		empty += GetBodyForRequestedObjectUrl(accessRequestEmailCulture, requestedObjectUrl);
		if (SPAccessRequestsUtility.ShouldDisplayMembersCanShareAttractUI(web))
		{
			empty += GetBodyForMembersCanShareAttractUI(web);
		}
		return empty;
	}

	private static string GetBodyForOneClickApprovalEmailToSiteOwner(SPWeb web, string accReqID, string requestedObjectUrl)
	{
		string empty = string.Empty;
		string urlToPendingRequestsPage = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
		string strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(urlToPendingRequestsPage, ApproveAccessRequestActionQuery, "true");
		string strUrl2 = SPUtilityInternal.AppendQueryStringParameterToUrl(urlToPendingRequestsPage, ApproveAccessRequestActionQuery, "false");
		if (string.IsNullOrEmpty(accReqID))
		{
			strUrl = urlToPendingRequestsPage;
			strUrl2 = urlToPendingRequestsPage;
		}
		else
		{
			strUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl, AccessRequestIDQuery, accReqID);
			strUrl2 = SPUtilityInternal.AppendQueryStringParameterToUrl(strUrl2, AccessRequestIDQuery, accReqID);
		}
		CultureInfo accessRequestEmailCulture = GetAccessRequestEmailCulture(web);
		empty += string.Format(CultureInfo.InvariantCulture, SPResource.GetString(accessRequestEmailCulture, "AccReq_AccOrDenyEmailBodyLink"), "<a href =\"" + SPHttpUtility.UrlPathEncode(strUrl, allowHashParameter: true) + "\">", "</a>", "<a href =\"" + SPHttpUtility.UrlPathEncode(strUrl2, allowHashParameter: true) + "\">", "</a>");
		empty += GetBodyForRequestedObjectUrl(accessRequestEmailCulture, requestedObjectUrl);
		if (SPAccessRequestsUtility.ShouldDisplayMembersCanShareAttractUI(web))
		{
			empty += GetBodyForMembersCanShareAttractUI(web);
		}
		return empty;
	}

	private static string GetBodyForRequestedObjectUrl(CultureInfo culture, string requestedObjectUrl)
	{
		if (string.IsNullOrEmpty(requestedObjectUrl))
		{
			ULS.SendTraceTag(18212609u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Resource URL is null or empty");
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string text = SPHttpUtility.UrlPathEncode(requestedObjectUrl, allowHashParameter: false);
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<div style=\"font-family: {0}; font-size: {1}; margin-top: 14px\">", new object[2]
		{
			SPResource.GetString(culture, "SharingEmailBodyFontFamily").Replace('"', '\''),
			SPResource.GetString(culture, "SharingEmailDescriptionFontSize")
		});
		string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{0}</a>", new object[1] { text });
		stringBuilder.Append(SPResource.GetString(culture, "AccReq_ResourceUrlInEmail", text2));
		stringBuilder.Append("</div>");
		return stringBuilder.ToString();
	}

	private static string GetBodyForMembersCanShareAttractUI(SPWeb web)
	{
		string empty = string.Empty;
		string serverRelativeUrl = web.ServerRelativeUrl;
		serverRelativeUrl = SPUrlUtility.CombineUrl(serverRelativeUrl, SPUtility.GetLayoutsFolder(web));
		serverRelativeUrl = SPUrlUtility.CombineUrl(serverRelativeUrl, "setrqacc.aspx?type=web");
		serverRelativeUrl = SPUtility.GetFullUrl(web.Site, serverRelativeUrl);
		empty += string.Format(CultureInfo.InvariantCulture, "<div style=\"font-size: {0}; font-family: {1}; color: {2}; margin-top: 16px\">", new object[3]
		{
			SPResource.GetString(CultureInfo.CurrentUICulture, "SharingLinkAnonymousFontSize"),
			SPResource.GetString(CultureInfo.CurrentUICulture, "SharingLinkAnonymousFontFamily").Replace('"', '\''),
			SPMailMessageHelper.DefaultTextColor
		});
		empty += string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_AdvertiseMembersCanShare"), new object[2]
		{
			"<a href =\"" + SPHttpUtility.UrlPathEncode(serverRelativeUrl, allowHashParameter: true) + "\">",
			"</a>"
		});
		return empty + "</div>";
	}

	private static string GetRequestorStatusChangeMessage(string objRequestedTitle, string reqForDisplayName, bool isRequestOnBehalfMode, int status)
	{
		string empty = string.Empty;
		if (status == 1)
		{
			if (isRequestOnBehalfMode)
			{
				return string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqOnBehalf_MessageToRequestorOnApproval"), new object[2] { reqForDisplayName, objRequestedTitle });
			}
			return SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_MessageToRequestorOnApproval", objRequestedTitle);
		}
		if (isRequestOnBehalfMode)
		{
			return SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqOnBehalf_MessageToRequestorOnDenial", objRequestedTitle);
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_MessageToRequestorOnDenial", objRequestedTitle);
	}

	private static string GetHyperLinkForEmail(string fullUrl, string hyperlinkTitle)
	{
		return "<a href = \"" + SPHttpUtility.UrlPathEncode(fullUrl, allowHashParameter: true) + "\">" + hyperlinkTitle + "</a>";
	}

	private static void AppendMessageLine(StringBuilder message, string line)
	{
		message.Append(line);
		message.Append("<br />");
	}

	private static void LogException(string method, Exception exception)
	{
		ULS.SendTraceTag(7094622u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper." + method + ": " + exception.ToString());
	}

	private static void SendSharePushNotificationToUsers(SPWeb web, SPSecurableObject sharedObject, List<SPUser> resolvedUsers, string redeemableUrl, bool isPasswordProtected)
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
		SPReliabilityMonitor sPReliabilityMonitor = ((!flag) ? new SPReliabilityMonitor("SendSharePushNotificationToUsers", TaggingUtilities.ReserveTag(18358471u), TaggingUtilities.ReserveTag(18358472u), TaggingUtilities.ReserveTag(18358473u)) : new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25249172u), TaggingUtilities.ReserveTag(25249173u), TaggingUtilities.ReserveTag(25249174u), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest));
		using (sPReliabilityMonitor)
		{
			try
			{
				if (web == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358474u), "Web is null.");
					return;
				}
				if (web.CurrentUser == null || web.CurrentUser.LoginName == null)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358475u), "Current user is null on the web.");
					return;
				}
				if (resolvedUsers == null || resolvedUsers.Count == 0)
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358476u), "No users or users array is null.");
					return;
				}
				if (!(sharedObject is SPListItem sharedItem))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19399435u), "Shared item is not of type SPListItem.");
					return;
				}
				ShareActivityEvent shareActivityEvent = GetShareActivityEvent(web, sharedItem, redeemableUrl, isPasswordProtected);
				List<ActivityIdentity> recipients = SpUserListToActivityIdentityList(resolvedUsers);
				if (flag)
				{
					ULS.SendTraceTag(25249175u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Call to SendPushNotificationWithBackgroundRequest");
					if (!NotificationManager.SendPushNotificationWithBackgroundRequest((ActivityEvent)(object)shareActivityEvent, recipients, web, CultureInfo.CurrentUICulture))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266396u), "Unexpected failure: SendPushNotificationWithBackgroundRequest returned false.");
					}
				}
				else
				{
					NotificationManager.SendPushNotification((ActivityEvent)(object)shareActivityEvent, recipients, web);
				}
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
			sPReliabilityMonitor.Success();
		}
	}

	private static ShareActivityEvent GetShareActivityEvent(SPWeb web, SPListItem sharedItem, string redeemableUrl, bool isPasswordProtected, SharePointIdentity sharer = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		//IL_0443: Unknown result type (might be due to invalid IL or missing references)
		string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify");
		ShareActivityEvent val = new ShareActivityEvent();
		if (sharer == null)
		{
			bool flag = web.CurrentUser.IsShareByEmailGuestUser | web.CurrentUser.IsShareByLinkGuestUser;
			SharePointIdentity val2 = new SharePointIdentity();
			((AzureAdActivityIdentityBase)val2).Email = string.Empty;
			((ActivityIdentity)val2).FriendlyName = web.CurrentUser.Name;
			((AzureAdUserActivityIdentity)val2).UserType = (UserType)(flag ? 1 : 0);
			val2.IsAnonymous = web.CurrentUser.IsShareByLinkGuestUser;
			((AzureAdActivityIdentityBase)val2).ObjectId = string.Empty;
			((AzureAdActivityIdentityBase)val2).TenantUrl = string.Empty;
			((AzureAdUserActivityIdentity)val2).UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(web.CurrentUser.LoginName);
			sharer = val2;
		}
		((AzureAdActivityIdentityBase)sharer).TenantId = microserviceSharePointTenantId;
		((ActivityEvent)val).Actor = (ActivityIdentity)(object)sharer;
		ActivityIdentity owner = null;
		if (!SPKillSwitch.IsActivated(SetOwnerOfSharedItemKillSwitch, "12/10/2017", "SOX_RichSharing_SetOwnerOfSharedItem"))
		{
			if (web.WebTemplate == "SPSPERS")
			{
				SharePointIdentity val3 = new SharePointIdentity();
				((AzureAdActivityIdentityBase)val3).Email = GetSiteOwnerEmail(web);
				((ActivityIdentity)val3).FriendlyName = web.Site.Owner.Name;
				((AzureAdUserActivityIdentity)val3).UserType = (UserType)0;
				val3.IsAnonymous = false;
				((AzureAdActivityIdentityBase)val3).ObjectId = string.Empty;
				((AzureAdActivityIdentityBase)val3).TenantId = microserviceSharePointTenantId;
				((AzureAdActivityIdentityBase)val3).TenantUrl = string.Empty;
				((AzureAdUserActivityIdentity)val3).UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(web.Site.Owner.LoginName);
				owner = (ActivityIdentity)(object)val3;
			}
			else
			{
				object obj = sharedItem[SPBuiltInFieldId.Author];
				if (obj != null)
				{
					SPUser user = new SPFieldUserValue(web, obj.ToString()).User;
					SharePointIdentity val4 = new SharePointIdentity();
					((AzureAdActivityIdentityBase)val4).Email = user.Email;
					((ActivityIdentity)val4).FriendlyName = user.Name;
					((AzureAdUserActivityIdentity)val4).UserType = (UserType)0;
					val4.IsAnonymous = false;
					((AzureAdActivityIdentityBase)val4).ObjectId = string.Empty;
					((AzureAdActivityIdentityBase)val4).TenantId = microserviceSharePointTenantId;
					((AzureAdActivityIdentityBase)val4).TenantUrl = string.Empty;
					((AzureAdUserActivityIdentity)val4).UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(user.LoginName);
					owner = (ActivityIdentity)(object)val4;
				}
			}
		}
		else if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushOwnerNotification) && web.WebTemplate == "SPSPERS")
		{
			SharePointIdentity val5 = new SharePointIdentity();
			((AzureAdActivityIdentityBase)val5).Email = GetSiteOwnerEmail(web);
			((ActivityIdentity)val5).FriendlyName = web.Site.Owner.Name;
			((AzureAdUserActivityIdentity)val5).UserType = (UserType)0;
			val5.IsAnonymous = false;
			((AzureAdActivityIdentityBase)val5).ObjectId = string.Empty;
			((AzureAdActivityIdentityBase)val5).TenantId = microserviceSharePointTenantId;
			((AzureAdActivityIdentityBase)val5).TenantUrl = string.Empty;
			((AzureAdUserActivityIdentity)val5).UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(web.Site.Owner.LoginName);
			owner = (ActivityIdentity)(object)val5;
		}
		string fileType = sharedItem.GetValue("File_x0020_Type", bThrowException: false) as string;
		TargetObjectType targetType = (TargetObjectType)0;
		StorageItemType itemType = (StorageItemType)0;
		OfficeItemType officeType = (OfficeItemType)0;
		if (sharedItem.Folder != null)
		{
			if (!IsOneNoteFile(sharedItem))
			{
				targetType = (TargetObjectType)4;
				itemType = (StorageItemType)2;
			}
			else
			{
				targetType = (TargetObjectType)1;
				itemType = (StorageItemType)3;
				officeType = (OfficeItemType)4;
			}
		}
		else if (sharedItem.File != null)
		{
			targetType = (TargetObjectType)1;
			itemType = (StorageItemType)3;
			officeType = NotificationServiceUtils.GetDocumentOfficeType(fileType);
		}
		SharepointItem val6 = new SharepointItem();
		((ActivityObject)val6).ItemType = itemType;
		((ActivityObject)val6).OfficeType = officeType;
		((ActivityObject)val6).Name = sharedItem.Name;
		((ActivityObject)val6).Owner = owner;
		val6.TenantName = string.Empty;
		((ActivityObject)val6).Url = sharedItem.GetValue("EncodedAbsUrl").ToString();
		val6.LinkUrl = redeemableUrl;
		val6.WebUrl = sharedItem.Web.Url;
		val6.UniqueId = sharedItem.UniqueId;
		if (SPKillSwitch.IsActivated(SendRequiresPasswordPropertyKillSwitchId, "3/19/2018", "Send isPasswordProtected property to microservice"))
		{
			val6.IsPasswordProtectedLink = isPasswordProtected;
		}
		if (!SPKillSwitch.IsActivated(NotificationServiceUtils.SendVroomUrlToNotificationServiceKillswitch, "03/28/2017", "Send item VroomUrl to notification service") && sharedItem.Web != null && sharedItem.Web.Site != null && sharedItem.ParentList != null)
		{
			val6.VroomUrl = FileServiceHelper.GenerateFileAccessUrl(sharedItem.Web.Site.ServerUrl, sharedItem.Web.Site.ID, sharedItem.Web.ID, sharedItem.ParentList.ID, sharedItem.UniqueId);
		}
		val6.SiteId = sharedItem.Web.Site.ID;
		val6.WebId = sharedItem.Web.ID;
		((ActivityEvent)val).Object = (ActivityObject)(object)val6;
		val.TargetType = targetType;
		val.ItemCount = 1;
		((ActivityEvent)val).Timestamp = DateTime.UtcNow;
		((ActivityEvent)val).ActivityId = Guid.NewGuid().ToString();
		return val;
	}

	internal static List<ActivityIdentity> SpUserListToActivityIdentityList(List<SPUser> resolvedUsers)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		List<ActivityIdentity> list = new List<ActivityIdentity>();
		foreach (SPUser resolvedUser in resolvedUsers)
		{
			string userPrincipalName = SPUtility.EnsureDecodedUserLoginName(resolvedUser.LoginName);
			bool flag = resolvedUser.IsShareByEmailGuestUser | resolvedUser.IsShareByLinkGuestUser;
			SharePointIdentity val = new SharePointIdentity();
			((AzureAdActivityIdentityBase)val).Email = ((resolvedUser.Email == null) ? string.Empty : resolvedUser.Email);
			((ActivityIdentity)val).FriendlyName = resolvedUser.Name;
			((AzureAdUserActivityIdentity)val).UserType = (UserType)(flag ? 1 : 0);
			val.IsAnonymous = resolvedUser.IsShareByLinkGuestUser;
			((AzureAdActivityIdentityBase)val).ObjectId = string.Empty;
			((AzureAdActivityIdentityBase)val).TenantId = string.Empty;
			((AzureAdActivityIdentityBase)val).TenantUrl = string.Empty;
			((AzureAdUserActivityIdentity)val).UserPrincipalName = userPrincipalName;
			list.Add((ActivityIdentity)(object)val);
		}
		return list;
	}

	internal static bool IsOneNoteFile(SPListItem sharedItem)
	{
		if (sharedItem.GetValue("HTML_x0020_File_x0020_Type", bThrowException: false) is string text && text.StartsWith("Onenote", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private static void SendShareNotificationToUsers(SPWeb web, SPListItem sharedItem, List<SPUser> resolvedUsers, List<string> externalEmails, string customMessage, string anonymousRedeemableUrl, string cslOrAnonymousRedeemableUrl, bool isPasswordProtected)
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
		SPReliabilityMonitor sPReliabilityMonitor = ((!flag) ? new SPReliabilityMonitor("SendShareNotificationToUsers", TaggingUtilities.ReserveTag(20324686u), TaggingUtilities.ReserveTag(20324687u), TaggingUtilities.ReserveTag(20324688u)) : new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25249176u), TaggingUtilities.ReserveTag(25249177u), TaggingUtilities.ReserveTag(25249178u), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest));
		using (sPReliabilityMonitor)
		{
			try
			{
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				string redeemableUrl = GetRedeemableUrl(anonymousRedeemableUrl, cslOrAnonymousRedeemableUrl);
				ShareActivityEvent shareActivityEvent = GetShareActivityEvent(web, sharedItem, redeemableUrl, isPasswordProtected: false);
				List<string> bccEmailList = null;
				if (!SPKillSwitch.IsActivated(SendBccEmailsKillSwitchId, "11-06-2017", "Add Bcc list to sharing notification killswitch") && (SPKillSwitch.IsActivated(CheckForExternalUsersKillSwitchId, "2/1/2018", "Only send bcc list if external users are present") || (externalEmails != null && externalEmails.Count > 0) || resolvedUsers.Any((SPUser user) => user.IsEmailAuthenticationGuestUser || user.IsShareByEmailGuestUser)))
				{
					string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
					if (bccListForEmailSharing != null && bccListForEmailSharing.Length != 0)
					{
						bccEmailList = bccListForEmailSharing.ToList();
					}
				}
				SPSharingEmailDataProvider sPSharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, resolvedUsers, externalEmails, null, bccEmailList, sharedItem, customMessage, currentUICulture, anonymousRedeemableUrl, cslOrAnonymousRedeemableUrl);
				sPSharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEvent);
				if (flag)
				{
					ULS.SendTraceTag(25249179u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Call to SendPushNotificationWithBackgroundRequest");
					if (!NotificationManager.SendPushNotificationWithBackgroundRequest((ActivityEvent)(object)shareActivityEvent, sPSharingEmailDataProvider.Recipients, web, currentUICulture, null, null, sPSharingEmailDataProvider.BccRecipients))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266397u), "Unexpected failure: SendPushNotificationWithBackgroundRequest returned false.");
					}
				}
				else
				{
					NotificationManager.SendPushNotification((ActivityEvent)(object)shareActivityEvent, sPSharingEmailDataProvider.Recipients, web, currentUICulture, null, null, sPSharingEmailDataProvider.BccRecipients);
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
				ULS.SendTraceTag(20324689u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to send sharing email and notification to users. Error: {0}", ex);
			}
		}
	}

	private static void SendShareNotificationToUsers(SPWeb web, SPListItem sharedItem, List<SPUser> resolvedUsers, List<string> externalEmails, string customMessage, SharingLinkInfo sharingLinkInfo, string clickThroughId)
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
		SPReliabilityMonitor sPReliabilityMonitor = ((!flag) ? new SPReliabilityMonitor("SendShareNotificationToUsers", TaggingUtilities.ReserveTag(24241216u), TaggingUtilities.ReserveTag(24241217u), TaggingUtilities.ReserveTag(24241218u)) : new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25249180u), TaggingUtilities.ReserveTag(25249181u), TaggingUtilities.ReserveTag(25249182u), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest));
		using (sPReliabilityMonitor)
		{
			try
			{
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				string sharingLinkInReminderEmail = string.Empty;
				string eQueryParamValue = string.Empty;
				bool isPasswordProtected = sharingLinkInfo?.RequiresPassword ?? false;
				ShareActivityEvent shareActivityEvent = GetShareActivityEvent(web, sharedItem, sharingLinkInfo?.Url, isPasswordProtected);
				List<string> bccEmailList = null;
				if (!SPKillSwitch.IsActivated(SendBccEmailsKillSwitchId, "11-06-2017", "Add Bcc list to sharing notification killswitch") && (SPKillSwitch.IsActivated(CheckForExternalUsersKillSwitchId, "2/1/2018", "Only send bcc list if external users are present") || (externalEmails != null && externalEmails.Count > 0) || resolvedUsers.Any((SPUser user) => user.IsEmailAuthenticationGuestUser || user.IsShareByEmailGuestUser)))
				{
					string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
					if (bccListForEmailSharing != null && bccListForEmailSharing.Length != 0)
					{
						bccEmailList = bccListForEmailSharing.ToList();
					}
				}
				SPSharingEmailDataProvider sPSharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, resolvedUsers, externalEmails, null, bccEmailList, sharedItem, customMessage, currentUICulture, sharingLinkInfo, clickThroughId);
				sPSharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEvent);
				if (!SPKillSwitch.IsActivated(RefactorReminderEmailForCodeReuse, "03/19/2018", "Refactor reminder email for code reuse"))
				{
					string sharingLinkInInitialEmail = string.Empty;
					if (SPSharingRemindEmailHelper.UpdateClickthroughQueryParameterIfReminderEmailEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, resolvedUsers, externalEmails, out sharingLinkInInitialEmail, out sharingLinkInReminderEmail, out eQueryParamValue))
					{
						shareActivityEvent.OpenButtonLink = sharingLinkInInitialEmail;
					}
				}
				else if (SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, resolvedUsers, externalEmails))
				{
					try
					{
						Uri url = new Uri(shareActivityEvent.OpenButtonLink);
						eQueryParamValue = SPUtility.GetQueryParameterValue(url, "e");
						shareActivityEvent.OpenButtonLink = SPUtility.UpdateQueryParameterValue(url, "e", eQueryParamValue + ":origemail").AbsoluteUri;
						sharingLinkInReminderEmail = SPUtility.UpdateQueryParameterValue(url, "e", eQueryParamValue + ":remindemail").AbsoluteUri;
					}
					catch (Exception ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36234393u), ex.ToString());
					}
				}
				if (flag)
				{
					ULS.SendTraceTag(25249183u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Call to SendPushNotificationWithBackgroundRequest");
					if (!NotificationManager.SendPushNotificationWithBackgroundRequest((ActivityEvent)(object)shareActivityEvent, sPSharingEmailDataProvider.Recipients, web, currentUICulture, null, null, sPSharingEmailDataProvider.BccRecipients))
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266398u), "Unexpected failure: SendPushNotificationWithBackgroundRequest returned false.");
					}
				}
				else
				{
					NotificationManager.SendPushNotification((ActivityEvent)(object)shareActivityEvent, sPSharingEmailDataProvider.Recipients, web, currentUICulture, null, null, sPSharingEmailDataProvider.BccRecipients);
				}
				if (!SPKillSwitch.IsActivated(RefactorReminderEmailForCodeReuse, "03/19/2018", "Refactor reminder email for code reuse"))
				{
					SPSharingRemindEmailHelper.AddWorkItemIfReminderEmailEnabled(web, sharedItem, sharingLinkInfo, shareActivityEvent, sPSharingEmailDataProvider, resolvedUsers, externalEmails, sharingLinkInReminderEmail, eQueryParamValue, currentUICulture);
				}
				else if (SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, resolvedUsers, externalEmails))
				{
					try
					{
						string userId = string.Empty;
						bool isExternal = false;
						if (SPSharingRemindEmailHelper.RetrieveUserIdForRemindEmailUserEngagement(resolvedUsers, externalEmails, out userId, out isExternal) && sharingLinkInReminderEmail != string.Empty)
						{
							ShareReminderActivityEvent shareReminderActivityEvent = SPSharingRemindEmailHelper.GetShareReminderActivityEvent(shareActivityEvent, SPResource.GetString(currentUICulture, "SharingRemindEmailDefaultMessage", sPSharingEmailDataProvider.SenderFullName, SPSharingRemindEmailHelper.DaysToSendReminderEmail), sharingLinkInReminderEmail);
							if (shareReminderActivityEvent == null)
							{
								throw new Exception("Fail to convert share event to share remind event");
							}
							ULS.SendTraceTag(36234394u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Try adding work item for sending remind email.");
							SPShareByLinkHelper.LogPerfTimeToULS("Start-AddWorkItemForRemindEmail");
							if (!SPSharingRemindEmailHelper.AddWorkItemForRemindEmail((ActivityEvent)(object)shareReminderActivityEvent, sPSharingEmailDataProvider.Recipients, web, sharedItem, currentUICulture, sharingLinkInfo, userId, isExternal, SPSharingRemindEmailHelper.GetClickThroughIdFromQueryParameterValue(eQueryParamValue)))
							{
								ULS.SendTraceTag(36234395u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to add work item for sending remind email.");
							}
							SPShareByLinkHelper.LogPerfTimeToULS("End-AddWorkItemForRemindEmail");
						}
					}
					catch (Exception ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36234396u), ex2.ToString());
					}
				}
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex3)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex3);
				ULS.SendTraceTag(24241219u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to send sharing email and notification to users. Error: {0}", ex3);
			}
		}
	}

	private static string GetRedeemableUrl(string anonymousRedeemableUrl, string CslOrAnonymousRedeemableUrl)
	{
		if (string.IsNullOrWhiteSpace(anonymousRedeemableUrl))
		{
			return CslOrAnonymousRedeemableUrl;
		}
		return anonymousRedeemableUrl;
	}

	private static string ConvertUrlFormatIfNecessary(string directUrl, SPListItem itemRequested, bool encode)
	{
		if (!SPKillSwitch.IsActivated(SuppportShortUrlInEmailSharing, "11/17/2017", "Support short Url for direct link in email sharing"))
		{
			SPFileUrlType fileUrlType = SPFile.GetFileUrlType(directUrl);
			if (fileUrlType == SPFileUrlType.Canonical || fileUrlType == SPFileUrlType.Linking || fileUrlType == SPFileUrlType.Linking2)
			{
				directUrl = ((!encode) ? UrlConvertHelper.ConvertSharingLinkUrlFormat(new Uri(directUrl), itemRequested).ToString() : UrlConvertHelper.ConvertSharingLinkUrlFormat(new Uri(directUrl), itemRequested).AbsoluteUri);
			}
		}
		return directUrl;
	}

	internal static CultureInfo GetAccessRequestEmailCulture(SPWeb web)
	{
		CultureInfo result = CultureInfo.CurrentUICulture;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteLanguageAccessRequestEmail) && web != null)
		{
			result = web.LanguageCulture;
		}
		return result;
	}
}
