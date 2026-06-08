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

namespace Microsoft.SharePoint
{
	// Token: 0x02001EBC RID: 7868
	internal static class SPSharingEmailHelper
	{
		// Token: 0x0601377B RID: 79739 RVA: 0x0077FC40 File Offset: 0x0077DE40
		internal static Dictionary<string, string> GetNotificationDict(SPUser requestor, SPListItem invitation, RequestedObjectInfo objectInfo, string invitationUrl)
		{
			Dictionary<string, string> dictionary;
			try
			{
				if (requestor.Name == null || requestor.Email == null)
				{
					ULS.SendTraceTag(23094212U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:GetNotificationDict:: requestor name or email is null.");
					dictionary = null;
				}
				else if (invitation[SPAccessRequestsUtility.FieldIds.RequestedFor] == null)
				{
					ULS.SendTraceTag(23094213U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:GetNotificationDict:: requestor for invitation is null.");
					dictionary = null;
				}
				else
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>
					{
						{ "invitername", requestor.Name },
						{ "inviteremail", requestor.Email },
						{
							"inviteeemail",
							(string)invitation[SPAccessRequestsUtility.FieldIds.RequestedFor]
						},
						{
							"itemname",
							objectInfo.ListItem.Name
						},
						{
							"removelink",
							(!string.IsNullOrEmpty(invitationUrl)) ? invitationUrl.Replace("acceptinvite.aspx", "RevokeInvite.aspx") : string.Empty
						},
						{
							"removeaccess",
							SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess", new object[0])
						},
						{
							"notifytype",
							SPSharingEmailHelper.NotificationType.Share.ToString()
						},
						{
							"filelink",
							SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(invitation[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string)
						},
						{
							"itemtype",
							(objectInfo.ListItem.Folder != null) ? "Folder" : ((objectInfo.ListItem.File != null) ? "File" : string.Empty)
						},
						{
							"dateshared",
							(objectInfo.ListItem.Folder != null) ? objectInfo.ListItem.Folder.TimeLastModified.ToString("d") : ((objectInfo.ListItem.File != null) ? objectInfo.ListItem.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty)
						}
					};
					if (dictionary2["itemtype"].Equals("Folder"))
					{
						dictionary2["OneNote"] = (SPSharingEmailHelper.IsOneNoteFile(objectInfo.ListItem) ? ".one" : "0");
					}
					dictionary = dictionary2;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23094215U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:GetNotificationDict:: enexpected failuree with thrown exception '{0}'.", new object[] { ex.ToString() });
				dictionary = null;
			}
			return dictionary;
		}

		// Token: 0x0601377C RID: 79740 RVA: 0x0077FF1C File Offset: 0x0077E11C
		internal static void ItemOwnerNotificationLogo(SPWeb web, Dictionary<string, string> notifyDict)
		{
			if (notifyDict["itemtype"].Equals("File"))
			{
				KeyValuePair<string, Tuple<string, string, string>> keyValuePair = SPSharingEmailHelper.OwnerNotificationItemDict.Value.FirstOrDefault<KeyValuePair<string, Tuple<string, string, string>>>((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals(Path.GetExtension(notifyDict["itemname"]), StringComparison.OrdinalIgnoreCase));
				if (keyValuePair.Key == null)
				{
					keyValuePair = SPSharingEmailHelper.OwnerNotificationItemDict.Value.First<KeyValuePair<string, Tuple<string, string, string>>>((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals("default"));
				}
				notifyDict.Add("filebutton", keyValuePair.Value.Item1);
				notifyDict.Add("logo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web)) + keyValuePair.Value.Item2);
				notifyDict.Add("buttoncolor", keyValuePair.Value.Item3);
			}
			else if (notifyDict.ContainsKey("OneNote") && notifyDict["OneNote"].Equals(".one"))
			{
				KeyValuePair<string, Tuple<string, string, string>> keyValuePair = SPSharingEmailHelper.OwnerNotificationItemDict.Value.FirstOrDefault<KeyValuePair<string, Tuple<string, string, string>>>((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals(".one", StringComparison.OrdinalIgnoreCase));
				notifyDict.Add("filebutton", keyValuePair.Value.Item1);
				notifyDict.Add("logo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web)) + keyValuePair.Value.Item2);
				notifyDict.Add("buttoncolor", keyValuePair.Value.Item3);
			}
			else
			{
				notifyDict.Add("logo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/folder.png"));
				notifyDict.Add("filebutton", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationOneDriveLocation", new object[0]));
				KeyValuePair<string, Tuple<string, string, string>> keyValuePair = SPSharingEmailHelper.OwnerNotificationItemDict.Value.First<KeyValuePair<string, Tuple<string, string, string>>>((KeyValuePair<string, Tuple<string, string, string>> c) => c.Key.Equals("default"));
				notifyDict.Add("buttoncolor", keyValuePair.Value.Item3);
			}
			notifyDict.Add("footerlogo", web.Site.MakeFullUrl(SPUtility.GetLayoutsFolder(web) + "/images/microsoft.onedrive.png"));
		}

		// Token: 0x0601377D RID: 79741 RVA: 0x007801D0 File Offset: 0x0077E3D0
		internal static void UpdateTemplateNotification(Dictionary<string, string> notifyDict)
		{
			string text = string.Empty;
			string text2 = notifyDict["TemplateName"];
			ULS.SendTraceTag(22095776U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.UpdateTemplateNotification:: sending notification email with current UI culture: {0}. The current thread culture is {1}: ", new object[]
			{
				"SPSharingEmailHelper.UpdateTemplateNotification:: sending notification email For template {0} with current UI culture: {1}. The current thread culture is {2}: ",
				text2,
				CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
				Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture)
			});
			if (!File.Exists(text2))
			{
				ULS.SendTraceTag(18437765U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "OwnerMessageBodyNotification: owner email template could not be found: '{0}'", new object[] { text2 });
				notifyDict["BodyMessage"] = string.Empty;
				return;
			}
			string[] array = File.ReadAllLines(text2);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Join(Environment.NewLine, array));
			string text3 = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text3))
			{
				ULS.SendTraceTag(22095777U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper.UpdateTemplateNotification:: body message for template used is {0}.", new object[] { text3 });
			}
			foreach (string text4 in notifyDict.Keys)
			{
				string match = "[" + text4 + "]";
				IEnumerable<string> enumerable = from c in array
					where c.IndexOf(match) != -1
					select (c);
				if (enumerable.Any<string>())
				{
					List<string> list = enumerable.ToList<string>();
					foreach (string text5 in list)
					{
						text = text5.Replace(match, SPSharingEmailHelper.GetDictValue(notifyDict, text4));
						stringBuilder.Replace(text5, text);
						array = stringBuilder.ToString().Split(Environment.NewLine.ToCharArray()).ToArray<string>();
					}
				}
			}
			notifyDict["BodyMessage"] = stringBuilder.ToString();
		}

		// Token: 0x0601377E RID: 79742 RVA: 0x00780424 File Offset: 0x0077E624
		internal static void ItemOwnerNotificationMetadata(Dictionary<string, string> notifyDict)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				notifyDict.Add("browser", httpContext.Request.Browser.Browser);
				notifyDict.Add("timestamp", httpContext.Timestamp.ToString("f"));
				string userAgent = httpContext.Request.UserAgent;
				string text = string.Empty;
				if (!string.IsNullOrEmpty(userAgent))
				{
					int num = userAgent.IndexOf('(') + 1;
					int num2 = userAgent.IndexOf(';');
					if (num2 > num)
					{
						string text2 = userAgent.Substring(num, num2 - num);
						text = SPSharingEmailHelper.GetDictValue(SPSharingEmailHelper.platformDict.Value, text2);
					}
					if (!string.IsNullOrEmpty(text))
					{
						notifyDict.Add("platform", string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem", new object[0]), new object[] { text }));
					}
					else
					{
						num2 = userAgent.IndexOf(')');
						if (num2 > num)
						{
							string[] array = userAgent.Substring(num, num2 - num).Split(new char[] { ';' });
							if (array[0].Equals("linux", StringComparison.OrdinalIgnoreCase))
							{
								text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem", new object[0]), new object[] { array[2] });
								notifyDict.Add("platform", text);
							}
							else if (array[0].Equals("mobile", StringComparison.OrdinalIgnoreCase))
							{
								text = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem", new object[0]), new object[] { array[1] });
								notifyDict.Add("platform", text);
							}
						}
					}
					if (userAgent.IndexOf("edge", StringComparison.OrdinalIgnoreCase) > 0)
					{
						notifyDict["browser"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem", new object[0]), new object[] { SPSharingEmailHelper.GetDictValue(SPSharingEmailHelper.platformDict.Value, "edge") });
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					notifyDict.Add("platform", string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OperatingSystem", new object[0]), new object[] { HttpContext.Current.Request.Browser.Platform }));
				}
			}
		}

		// Token: 0x0601377F RID: 79743 RVA: 0x00780698 File Offset: 0x0077E898
		internal static string GetSiteOwnerEmail(SPWeb web)
		{
			string text = string.Empty;
			if (web == null)
			{
				ULS.SendTraceTag(18916639U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.GetSiteOwnerEmail: web is null");
				return text;
			}
			try
			{
				SPUser owner = web.Site.GetOwner(true);
				if (owner == null)
				{
					ULS.SendTraceTag(22398980U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.GetSiteOwnerEmail has null site owner user.");
					return text;
				}
				text = owner.Email;
				if (string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(18916640U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.GetSiteOwnerEmail has null or empty site owneremail. Falling back on emailwithfallback");
					text = web.Site.Owner.EmailWithFallback;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18916641U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.GetSiteOwnerEmail: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x06013780 RID: 79744 RVA: 0x00780768 File Offset: 0x0077E968
		internal static void OwnerNotificationMessageHeader(Dictionary<string, string> infoDict)
		{
			new StringBuilder();
			infoDict["showalert"] = "display:none";
			infoDict["alert"] = string.Empty;
			infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLink", new object[0]), new object[] { SPSharingEmailHelper.GetDictValue(infoDict, "removelink") });
			SPSharingEmailHelper.NotificationType notificationType;
			Enum.TryParse<SPSharingEmailHelper.NotificationType>(infoDict["notifytype"], out notificationType);
			switch (notificationType)
			{
			case SPSharingEmailHelper.NotificationType.AnonymousNew:
				infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationAnonymousNew", new object[0]), new object[]
				{
					SPSharingEmailHelper.GetDictValue(infoDict, "invitername"),
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteremail"),
					SPSharingEmailHelper.GetDictValue(infoDict, "itemname")
				});
				infoDict["subject"] = infoDict["status"];
				infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLinkAnonymous", new object[0]), new object[] { SPSharingEmailHelper.GetDictValue(infoDict, "removelink") });
				return;
			case SPSharingEmailHelper.NotificationType.AnonymousUpdate:
				infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationAnonymousUpdate", new object[0]), new object[]
				{
					SPSharingEmailHelper.GetDictValue(infoDict, "invitername"),
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteremail"),
					SPSharingEmailHelper.GetDictValue(infoDict, "itemname")
				});
				infoDict["subject"] = infoDict["status"];
				infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLinkAnonymous", new object[0]), new object[] { SPSharingEmailHelper.GetDictValue(infoDict, "removelink") });
				return;
			case SPSharingEmailHelper.NotificationType.Share:
				infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationShared", new object[0]), new object[]
				{
					SPSharingEmailHelper.GetDictValue(infoDict, "invitername"),
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteremail"),
					SPSharingEmailHelper.GetDictValue(infoDict, "itemname"),
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteeemail")
				});
				infoDict["subject"] = infoDict["status"];
				return;
			case SPSharingEmailHelper.NotificationType.View:
				if (infoDict.ContainsKey("originalemail") && !string.IsNullOrEmpty(infoDict["originalemail"]) && !infoDict["inviteeemail"].Equals(infoDict["originalemail"], StringComparison.OrdinalIgnoreCase))
				{
					infoDict["showalert"] = "display:block";
					infoDict["alertstyle"] = "color: #333333; font-family: 'Segoe UI', Tahoma, Arial, sans-serif; font-size: 14px; font-weight: normal; padding-bottom: 6px; padding-top: 6px;";
					infoDict["alertcolor"] = "#fff7e5";
					infoDict["alert"] = string.Format(SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationOriginallyShared", new object[0]) + "<span style='color:black'> {0} </span> " + SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationOn", new object[0]) + " {1}", infoDict["originalemail"], SPSharingEmailHelper.GetDictValue(infoDict, "dateshared"));
				}
				infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationView", new object[0]), new object[]
				{
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteename"),
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteeemail"),
					SPSharingEmailHelper.GetDictValue(infoDict, "itemname")
				});
				infoDict["subject"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationViewed", new object[0]), new object[]
				{
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteeemail"),
					SPSharingEmailHelper.GetDictValue(infoDict, "itemname")
				});
				break;
			case SPSharingEmailHelper.NotificationType.ExternalPush:
				break;
			case SPSharingEmailHelper.NotificationType.PeopleSharingLink:
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationPeople", new object[0]);
				infoDict["status"] = string.Format(CultureInfo.CurrentUICulture, @string, new object[]
				{
					SPSharingEmailHelper.GetDictValue(infoDict, "invitername"),
					SPSharingEmailHelper.GetDictValue(infoDict, "inviteremail"),
					SPSharingEmailHelper.GetDictValue(infoDict, "itemname")
				});
				infoDict["subject"] = infoDict["status"];
				infoDict["showremovelink"] = string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveLinkPeople", new object[0]), new object[] { SPSharingEmailHelper.GetDictValue(infoDict, "removelink") });
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06013781 RID: 79745 RVA: 0x00780C54 File Offset: 0x0077EE54
		internal static string GetDictValue(Dictionary<string, string> infoVal, string key)
		{
			string empty;
			if (!infoVal.TryGetValue(key, out empty))
			{
				empty = string.Empty;
			}
			return empty;
		}

		// Token: 0x06013782 RID: 79746 RVA: 0x00780C74 File Offset: 0x0077EE74
		internal static bool SendRequestorNotification(SPCachedItemEventProperties eventProperties, string objRequestedTitle, SPUser reqByUser, SPUser reqForUser, string message, bool isMessageUpdate, int status)
		{
			ULS.SendTraceTag(7094549U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendRequestorNotification: Start");
			bool flag;
			try
			{
				SPWeb web = eventProperties.Web;
				if (web == null || reqByUser == null || reqForUser == null)
				{
					flag = false;
				}
				else
				{
					SPListItem listItem = eventProperties.ListItem;
					SPObjectType spobjectType = SPAccessRequestsUtility.DetermineSPObjectTypeRequested(listItem);
					bool flag2 = reqByUser.ID != reqForUser.ID;
					string text = reqForUser.Name;
					if (string.IsNullOrEmpty(text))
					{
						text = reqForUser.LoginName;
					}
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_EmailSubjectToRequestor", new object[] { objRequestedTitle });
					string bodyForEmailToRequestor = SPSharingEmailHelper.GetBodyForEmailToRequestor(listItem, spobjectType, web, isMessageUpdate, status);
					if (!isMessageUpdate)
					{
						message = SPSharingEmailHelper.GetRequestorStatusChangeMessage(objRequestedTitle, text, flag2, status);
					}
					flag = SPSharingEmailHelper.SendAccessRequestsEmail(eventProperties, null, message, reqByUser, null, @string, bodyForEmailToRequestor, null);
				}
			}
			catch (SPException ex)
			{
				SPSharingEmailHelper.LogException("SendRequestorNotification", ex);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06013783 RID: 79747 RVA: 0x00780D60 File Offset: 0x0077EF60
		internal static bool SendSiteOwnerNotification(SPCachedItemEventProperties eventProperties, string objRequestedTitle, SPUser reqByUser, SPUser reqForUser, string message)
		{
			ULS.SendTraceTag(7094550U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendSiteOwnerNotification: Start");
			bool flag;
			try
			{
				SPWeb web = eventProperties.Web;
				if (web == null || reqByUser == null || reqForUser == null)
				{
					flag = false;
				}
				else
				{
					string text = string.Empty;
					string[] array = null;
					bool flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestSettings);
					if (SPContext.Current != null)
					{
						Guid groupId = web.Site.GroupId;
						if (!flag2)
						{
							if (groupId != Guid.Empty)
							{
								array = SPSharingEmailHelper.TryGetGroupAdminMailAddresses(groupId.ToString(), web);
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
							array = SPSharingEmailHelper.TryGetGroupAdminMailAddresses(groupId.ToString(), web);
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
					if (flag2 && web.UseAccessRequestDefault && web.Site.GroupId == Guid.Empty)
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
							array = SPSharingEmailHelper.TryGetOwnersAddresses(web.AssociatedOwnerGroup);
						}
						else
						{
							text = web.Site.Owner.Email;
						}
					}
					else
					{
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "SomeoneExampleCom", new object[0]);
						string text2 = null;
						string text3 = "someone@example.com";
						if (web.LanguageCulture != null)
						{
							text2 = SPResource.GetString(web.LanguageCulture, "SomeoneExampleCom", new object[0]);
						}
						if (array == null && (string.Equals(text, @string, StringComparison.OrdinalIgnoreCase) || (text2 != null && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase)) || (text3 != null && string.Equals(text, text3, StringComparison.OrdinalIgnoreCase))))
						{
							if (web.Site != null && web.Site.Owner != null && !string.IsNullOrEmpty(web.Site.Owner.Email))
							{
								text = web.Site.Owner.Email;
							}
							if (string.Equals(text, @string, StringComparison.OrdinalIgnoreCase) || (text2 != null && string.Equals(text, text2, StringComparison.OrdinalIgnoreCase)) || (text3 != null && string.Equals(text, text3, StringComparison.OrdinalIgnoreCase)))
							{
								ULS.SendTraceTag(7094551U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Failed to send access request email, neither the specified access request email address nor the site collection owner have a valid email address. Address must be something other than 'someone@example.com'.");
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
					string text6 = string.Empty;
					bool flag3 = reqByUser.ID != reqForUser.ID;
					if (flag3)
					{
						text6 = SPSharingEmailHelper.GetSharingEmailSubjectForAccessRequestOnBehalf(text4, objRequestedTitle, text5, web);
					}
					else
					{
						text6 = SPSharingEmailHelper.GetSharingEmailSubjectForAccessRequest(objRequestedTitle, text4, web);
					}
					string text7 = string.Empty;
					SPListItem listItem = eventProperties.ListItem;
					int num = 0;
					bool flag4 = SPAccessRequestsUtility.TryParseValueAsInt(listItem[SPAccessRequestsUtility.FieldIds.PermissionLevelRequested], out num);
					string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string);
					string text8 = null;
					if (SPContext.Current != null && flag4)
					{
						string text9 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestId];
						text7 = SPSharingEmailHelper.GetBodyForOneClickApprovalEmailToSiteOwner(web, text9, urlFromFieldUrlValueString);
						if (!flag3 && !CultureInfo.CurrentCulture.TextInfo.IsRightToLeft && !CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableAccessRequestMessageCard))
						{
							string text10;
							if (SPAccessRequestsUtility.TryGetFileName(web, listItem, urlFromFieldUrlValueString, out text10))
							{
								objRequestedTitle = text10;
							}
							bool flag5 = false;
							if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.SendHasProfilePictureInRefreshStatus, "04/11/2018", "Send hasprofilepicture in refresh status to help render profile picture in message card"))
							{
								flag5 = SPSharingEmailHelper.HasProfilePicture(reqByUser, web, eventProperties);
							}
							text8 = SPAccessRequestMessageCard.GetMessageCardJsonStr(message, web, listItem.UniqueId.ToString(), reqByUser, objRequestedTitle, urlFromFieldUrlValueString, flag5);
						}
					}
					else
					{
						text7 = SPSharingEmailHelper.GetBodyForEmailToSiteOwner(web, urlFromFieldUrlValueString);
					}
					if (array == null)
					{
						flag = SPSharingEmailHelper.SendAccessRequestsEmail(eventProperties, reqByUser, message, null, text, text6, text7, text8);
					}
					else
					{
						bool flag6 = false;
						foreach (string text11 in array)
						{
							try
							{
								flag6 |= SPSharingEmailHelper.SendAccessRequestsEmail(eventProperties, reqByUser, message, null, text11, text6, text7, text8);
							}
							catch (FormatException ex)
							{
								ULS.SendTraceTag(8185812U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("FormatException thrown sending access request email to one owner out of many: {0}", ex.ToString()));
							}
						}
						flag = flag6;
					}
				}
			}
			catch (SPException ex2)
			{
				SPSharingEmailHelper.LogException("SendSiteOwnerNotification", ex2);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06013784 RID: 79748 RVA: 0x00781244 File Offset: 0x0077F444
		private static bool HasProfilePicture(SPUser reqByUser, SPWeb web, SPCachedItemEventProperties eventProperties)
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (reqByUser != null)
			{
				SPSharingEmailHelper.GetSenderInfo(eventProperties.SenderInfo, web, reqByUser, out empty, out empty2);
			}
			List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
			return SPMailMessageHelper.AddImageAttachmentFromContentDatabase(empty2, SPSharingEmailHelper.SENDER_PICTURE_CONTENT_ID, list) != null;
		}

		// Token: 0x06013785 RID: 79749 RVA: 0x0078128C File Offset: 0x0077F48C
		private static string[] TryGetOwnersAddresses(SPGroup group)
		{
			string[] array;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper.TryGetOwnersAddresses", TaggingUtilities.ReserveTag(35456200U), TaggingUtilities.ReserveTag(35456201U), TaggingUtilities.ReserveTag(35456202U), SPComponentId.Sharing, SPFeatureId.Sharing_AccessRequest, SPOperationId.Sharing_AccessRequest_TryGetOwnersAddresses, SPLogType.Engagement, null))
			{
				List<string> list = new List<string>();
				try
				{
					foreach (object obj in group.Users)
					{
						SPUser spuser = (SPUser)obj;
						if (SPUtility.IsValidEmailAddress(spuser.Email))
						{
							list.Add(spuser.Email);
						}
						else
						{
							ULS.SendTraceTag(35456203U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryGetOwnersAddresses:Invalid email address found for user: " + spuser);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
				array = list.ToArray();
			}
			return array;
		}

		// Token: 0x06013786 RID: 79750 RVA: 0x007813A8 File Offset: 0x0077F5A8
		private static string[] TryGetGroupAdminMailAddresses(string groupIdStr, SPWeb web)
		{
			string[] array;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetGroupMailForSiteOwnerNotification", TaggingUtilities.ReserveTag(8185813U), TaggingUtilities.ReserveTag(8185814U), TaggingUtilities.ReserveTag(8185815U), SPLogType.Engagement, null))
			{
				try
				{
					Guid guid;
					if (Guid.TryParse(groupIdStr, out guid))
					{
						string[] groupAdminEmails = FederatedDirectoryUtilities.GetGroupAdminEmails(guid, web);
						if (groupAdminEmails.Length == 0)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8185816U), "No group admin emails were returned at all", null);
							return null;
						}
						spreliabilityMonitor.Success(null);
						return groupAdminEmails;
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8185817U), "GroupId was not a valid Guid", null);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8185818U), ex, null);
				}
				array = null;
			}
			return array;
		}

		// Token: 0x06013787 RID: 79751 RVA: 0x00781478 File Offset: 0x0077F678
		private static string GetSharingEmailSubjectForAccessRequestOnBehalf(string reqByDisplayName, string objRequestedTitle, string reqForUserDisplayName, SPWeb web)
		{
			CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
			return SPResource.GetString(accessRequestEmailCulture, "AccReqOnBehalf_EmailSubjectToOwner", new object[] { reqByDisplayName, objRequestedTitle, reqForUserDisplayName });
		}

		// Token: 0x06013788 RID: 79752 RVA: 0x007814AC File Offset: 0x0077F6AC
		internal static bool TryGetInvitationLink(SPCachedItemEventProperties properties, out Uri invitationLink)
		{
			bool flag = false;
			invitationLink = null;
			try
			{
				if (properties == null)
				{
					ULS.SendTraceTag(7094552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: parameters properties is null.");
					return false;
				}
				SPListItem listItem = properties.ListItem;
				SPWeb web = properties.Web;
				return SPSharingEmailHelper.TryGetInvitationLink(web, listItem, out invitationLink);
			}
			catch (SPException ex)
			{
				SPSharingEmailHelper.LogException("TryGetInvitationLink", ex);
				flag = false;
			}
			return flag;
		}

		// Token: 0x06013789 RID: 79753 RVA: 0x0078151C File Offset: 0x0077F71C
		internal static bool TryGetInvitationLink(SPWeb web, SPListItem item, out Uri invitationLink)
		{
			bool flag = false;
			invitationLink = null;
			try
			{
				if (web == null)
				{
					ULS.SendTraceTag(7094553U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: parameter web is null.");
					return false;
				}
				if (item == null)
				{
					ULS.SendTraceTag(7094554U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: parameter item is null.");
					return false;
				}
				RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(item, web, false);
				if (requestedObjectInfo.Site == null)
				{
					ULS.SendTraceTag(7094555U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: Could not get site object.");
				}
				else if (!requestedObjectInfo.Site.ShareByEmailEnabled)
				{
					ULS.SendTraceTag(7094556U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TryGetInvitationLink: ShareByEmail is disabled.");
				}
				else
				{
					string text = (string)item[SPAccessRequestsUtility.FieldIds.RequestId];
					if (string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(7094557U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: Invitation id is empty.");
					}
					else
					{
						invitationLink = SPAccessRequestsUtility.GetInvitationLink(web, requestedObjectInfo.List, requestedObjectInfo.ListItem, text);
						if (null == invitationLink)
						{
							ULS.SendTraceTag(7094558U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TryGetInvitationLink: Could not get invitation link.");
						}
						else
						{
							flag = true;
						}
					}
				}
			}
			catch (SPException ex)
			{
				SPSharingEmailHelper.LogException("TryGetInvitationLink", ex);
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601378A RID: 79754 RVA: 0x00781664 File Offset: 0x0077F864
		private static string GetInvitationId(SPCachedItemEventProperties properties)
		{
			string text = string.Empty;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenExtendedInvitationIdLogging))
			{
				try
				{
					text = (string)properties.ListItem[SPAccessRequestsUtility.FieldIds.RequestId];
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18163097U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to obtain invitationId for SP reliability logging. '{0}'", new object[] { ex.Message });
				}
			}
			return text;
		}

		// Token: 0x0601378B RID: 79755 RVA: 0x007816D8 File Offset: 0x0077F8D8
		private static SPReliabilityMonitor GetInvitationReliabilityMonitor(string invitationId, out Dictionary<string, object> props)
		{
			props = null;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenExternalSharingFunnelOffer))
			{
				uint num = TaggingUtilities.ReserveTag(9179419U);
				uint num2 = TaggingUtilities.ReserveTag(9179420U);
				uint num3 = TaggingUtilities.ReserveTag(9179421U);
				props = new Dictionary<string, object>();
				props.Add("InvitationId", invitationId);
				return new SPReliabilityMonitor("AuthZenExternalSharingFunnelOffer", num, num2, num3, SPLogType.Engagement, props);
			}
			return null;
		}

		// Token: 0x0601378C RID: 79756 RVA: 0x00781740 File Offset: 0x0077F940
		internal static bool SendInvitation(SPCachedItemEventProperties properties, bool isMessageUpdate, out SPSharingEmailHelper.ErrorStatus errorStatus)
		{
			Dictionary<string, object> dictionary = null;
			errorStatus = SPSharingEmailHelper.ErrorStatus.Undefined;
			bool flag = false;
			SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
			SPReliabilityMonitor spreliabilityMonitor = null;
			bool flag4;
			try
			{
				string invitationId = SPSharingEmailHelper.GetInvitationId(properties);
				if (!string.IsNullOrEmpty(properties.AnonymousLink))
				{
					spreliabilityMonitor = SPSharingEmailHelper.GetInvitationReliabilityMonitor("ExternalAnonymousShare", out dictionary);
				}
				else
				{
					spreliabilityMonitor = SPSharingEmailHelper.GetInvitationReliabilityMonitor(invitationId, out dictionary);
				}
				using (spreliabilityMonitor)
				{
					bool flag2 = false;
					bool flag3 = false;
					Dictionary<string, string> dictionary2 = null;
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
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.reminderEmailInSendInvitation, "03/19/2018", "Reminder email works in SendInvitation function") && properties.CanSendReminderIfEnabled)
						{
							string anonymousLink = properties.AnonymousLink;
							SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(web, listItem, properties.RequestedBy, string.Empty, properties.SharingLinkInfo, new List<string> { properties.RequestedForEmail }, ref anonymousLink);
							properties.AnonymousLink = anonymousLink;
						}
						flag = invitationMailSender.SendAnonymousItemSharingMail(properties.RequestedBy.Name, properties.RequestedBy.Email, properties.RequestedForEmail, string.Empty, properties.ListItem.Name, properties.AnonymousLink, string.Empty, out emailStatusCode);
					}
					else
					{
						RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(listItem, web, false);
						if (requestedObjectInfo.Site != null && requestedObjectInfo.Site.ShareByEmailEnabled)
						{
							SPUser spuser = null;
							int num = (int)listItem[SPAccessRequestsUtility.FieldIds.RequestedByUserId];
							if (SPAccessRequestsUtility.TryGetSiteSPUserFromId(web, num, out spuser))
							{
								string name = spuser.Name;
								string email = spuser.Email;
								string text = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedFor];
								string emailCustomMessageFromItem = SPAccessRequestsOperationHandler.GetEmailCustomMessageFromItem(properties);
								string text2 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle];
								string text3 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestId];
								Uri invitationLink = SPAccessRequestsUtility.GetInvitationLink(web, requestedObjectInfo.List, requestedObjectInfo.ListItem, text3);
								string text4 = ((invitationLink != null) ? invitationLink.AbsoluteUri : null);
								if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OwnerNotificationEmail))
								{
									if (web.WebTemplate == "SPSPERS" && spuser.LoginName != null && !spuser.LoginName.Equals(web.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
									{
										if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(requestedObjectInfo.ListItem))
										{
											string text5 = null;
											SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
											SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(siteSubscription, "OwnerNotificationReshare", out text5);
											if (text5 != null && !Convert.ToBoolean(text5))
											{
												ULS.SendTraceTag(18974151U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The reshare owner notification is not enabled on at tenant settings");
											}
											else
											{
												flag2 = true;
												ULS.SendTraceTag(19427859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The Email Owner Notification will be trigerred");
												dictionary2 = SPSharingEmailHelper.GetNotificationDict(spuser, listItem, requestedObjectInfo, text4);
												if (dictionary2 == null)
												{
													ULS.SendTraceTag(23094216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The Email Owner Notification has failures in getting the needed values, we will not trigger owner notification.");
												}
											}
										}
										else
										{
											ULS.SendTraceTag(24127053U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendInvitation-EmailOwnerNotification: The Email Owner Notification will not be trigerred because the item is a onenote section group");
										}
									}
								}
								else
								{
									ULS.SendTraceTag(18437766U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper: Flight OwnerNotificationEmail is not enabled");
								}
								ULS.SendTraceTag(7094559U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Getting invitation email provider to send an invitation to '{0}'", new object[] { text });
								if (invitationMailSender != null)
								{
									invitationMailSender.CurrentWeb = web;
									if (requestedObjectInfo.ListItem != null)
									{
										AnonymousLinkType anonymousLinkType;
										SharingLinkInfo sharingLinkInfo;
										string sharingLinkFromInvitation = SPAccessRequestsUtility.GetSharingLinkFromInvitation(properties, requestedObjectInfo.SecurableObject, out anonymousLinkType, out sharingLinkInfo);
										if (!string.IsNullOrEmpty(sharingLinkFromInvitation))
										{
											if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.reminderEmailInSendInvitation, "03/19/2018", "Reminder email works in SendInvitation function") && properties.CanSendReminderIfEnabled)
											{
												SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(web, listItem, spuser, emailCustomMessageFromItem, sharingLinkInfo, new List<string> { text }, ref sharingLinkFromInvitation);
											}
											flag = invitationMailSender.SendAnonymousItemSharingMail(name, email, text, emailCustomMessageFromItem, text2, sharingLinkFromInvitation, text4, out emailStatusCode);
										}
										else
										{
											if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalMicroServiceNotification))
											{
												ULS.SendTraceTag(25481504U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendInvitation:Sending item invitations via microsservice for external users.");
												flag = SPSharingEmailHelper.ExternalPushEmailNotification(web, requestedObjectInfo.ListItem, new List<string> { text }, SPSharingEmailHelper.NotificationType.EmailInvitation, spuser, emailCustomMessageFromItem, text4, null, false);
											}
											else
											{
												flag = invitationMailSender.SendAuthenticatedItemSharingMail(name, email, text, emailCustomMessageFromItem, text2, text4, out emailStatusCode);
											}
											if (flag2)
											{
												if (string.IsNullOrEmpty(SPSharingEmailHelper.GetSiteOwnerEmail(web)))
												{
													SPSharingEmailHelper.LogException("SendInvitation-NotifyOwnerForExternalUser", new SPException("site owner email is not set"));
												}
												else
												{
													SPSharingEmailHelper.NotifyOwnerForExternalSharing(web, dictionary2);
												}
											}
										}
									}
									else
									{
										flag = invitationMailSender.SendSiteSharingMail(name, email, text, emailCustomMessageFromItem, text2, text4, out emailStatusCode);
									}
								}
								else
								{
									ULS.SendTraceTag(7094560U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sending invitations is not supported in this configuration");
									flag3 = true;
								}
							}
							else if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9179423U), "Could not find user.", dictionary);
							}
						}
						else
						{
							ULS.SendTraceTag(7094561U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Target resource is in a site where share-by-email is not enabled.  Invitation email will not be sent.");
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9179424U), "Shared by Email is not enabled.", dictionary);
							}
						}
					}
					if (spreliabilityMonitor != null && flag)
					{
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenExtendedInvitationIdLogging))
						{
							dictionary = new Dictionary<string, object>();
							if (!string.IsNullOrEmpty(properties.AnonymousLink))
							{
								dictionary.Add("AnonymousLinkPropertyName", properties.AnonymousLink);
								dictionary.Add("InvitationId", string.Empty);
								if (properties.RequestedBy != null && !string.IsNullOrEmpty(properties.RequestedBy.Email))
								{
									MailAddress mailAddress = new MailAddress(properties.RequestedBy.Email);
									dictionary.Add("EmailDomain", mailAddress.Host);
								}
								else
								{
									dictionary.Add("EmailDomain", "InvitationSentButEmailFieldBlank_Anonymous");
								}
							}
							else
							{
								dictionary.Add("InvitationId", (string)listItem[SPAccessRequestsUtility.FieldIds.RequestId]);
								string text6 = (string)listItem[SPAccessRequestsUtility.FieldIds.RequestedFor];
								if (!string.IsNullOrEmpty(text6))
								{
									MailAddress mailAddress2 = new MailAddress(text6);
									dictionary.Add("EmailDomain", mailAddress2.Host);
								}
								else
								{
									dictionary.Add("EmailDomain", "InvitationSentButEmailFieldBlank");
								}
							}
						}
						spreliabilityMonitor.Success(dictionary);
					}
					if (flag3)
					{
						ULS.SendTraceTag(20977242U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sending invitations is not supported in this configuration");
						string text7 = "Failed to send an invitation email";
						if (spreliabilityMonitor != null)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(9179422U), text7, dictionary);
						}
						throw new InvalidOperationException(text7);
					}
					if (!flag && emailStatusCode != SPSmtpClient.EmailStatusCode.Undefined)
					{
						SPSmtpClient.EmailStatusCode emailStatusCode2 = emailStatusCode;
						switch (emailStatusCode2)
						{
						case SPSmtpClient.EmailStatusCode.UnknownFailure:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21305222U), new Exception("SPSharingEmailHelper: send invitation failed with unknown failure. Failure is with error code " + emailStatusCode.ToString()), dictionary);
							errorStatus = SPSharingEmailHelper.ErrorStatus.UnexpectedFailure;
							goto IL_0713;
						case SPSmtpClient.EmailStatusCode.Undefined:
						case (SPSmtpClient.EmailStatusCode)0:
							goto IL_06EA;
						case SPSmtpClient.EmailStatusCode.NullEmailMessage:
						case SPSmtpClient.EmailStatusCode.NoRecipient:
						case SPSmtpClient.EmailStatusCode.OutboundSmtp:
							break;
						default:
							if (emailStatusCode2 != SPSmtpClient.EmailStatusCode.MailboxNameNotAllowed && emailStatusCode2 != SPSmtpClient.EmailStatusCode.ServiceNotAvailable)
							{
								goto IL_06EA;
							}
							break;
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21305223U), new Exception(string.Format("SPSharingEmailHelper: send invitation failed with error code {0} and this is classified as unexpected failure.", emailStatusCode.ToString())), dictionary);
						errorStatus = SPSharingEmailHelper.ErrorStatus.UnexpectedFailure;
						goto IL_0713;
						IL_06EA:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20514014U), "SPSharingEmailHelper: send invitation failed with expected failure. Failure is with error code " + emailStatusCode.ToString(), null);
						errorStatus = SPSharingEmailHelper.ErrorStatus.ExpectedFailure;
					}
					IL_0713:
					flag4 = flag;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21763613U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendInvitation: Exception in sending invitation: {0}", new object[] { ex.ToString() });
				if (spreliabilityMonitor != null)
				{
					if (flag)
					{
						spreliabilityMonitor.Success(null);
						errorStatus = SPSharingEmailHelper.ErrorStatus.ExpectedFailure;
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(ex, dictionary);
						errorStatus = SPSharingEmailHelper.ErrorStatus.UnexpectedFailure;
					}
				}
				flag4 = flag;
			}
			return flag4;
		}

		// Token: 0x0601378D RID: 79757 RVA: 0x007823E4 File Offset: 0x007805E4
		internal static void TaskSendInvitation(TaskCachedProperties properties)
		{
			SPSmtpClient.EmailStatusCode errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			string invitationId = properties.InvitationId;
			SPSite taskSite = null;
			SPWeb taskWeb = null;
			bool isInvitationSent = false;
			bool notifyOwner = false;
			Guid guid = ULS.CorrelationGet();
			ULS.CorrelationStart(guid);
			new Dictionary<string, string>();
			SPSharingEmailHelper.ItemOwnerNotificationMetadata(properties.TemplateDict);
			properties.TemplateDict.Add("TemplateName", SPUtility.GetVersionedGenericSetupPath("Template\\layouts\\" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\OwnerNotificationEmail.htm", 15));
			Task.Run(delegate
			{
				try
				{
					ISendInvitationMail invitationMailSender = SendInvitationMailProvider.InvitationMailSender;
					if (invitationMailSender == null)
					{
						ULS.SendTraceTag(25261531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation: invitationMailSender is null");
					}
					else
					{
						taskSite = new SPSite(properties.SiteId);
						if (taskSite == null)
						{
							ULS.SendTraceTag(25261532U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation: site is null.");
						}
						else
						{
							taskWeb = taskSite.OpenWeb(properties.WebId);
							invitationMailSender.CurrentWeb = taskWeb;
							SPListItem itemById = taskWeb.Lists[properties.ListId].GetItemById(properties.ListItemId);
							if (itemById == null)
							{
								ULS.SendTraceTag(25261533U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation: listitem is null.");
							}
							else if (!string.IsNullOrEmpty(properties.AnonymousLink))
							{
								isInvitationSent = invitationMailSender.SendAnonymousItemSharingMail(properties.RequestedByName, properties.RequestedByEmail, properties.RequestedForEmail, string.Empty, itemById.Name, properties.AnonymousLink, string.Empty, out errorCode);
							}
							else
							{
								RequestedObjectInfo requestedObjectInfo = SPAccessRequestsOperationHandler.FindUniquelyPermissionedObjectRequested(itemById, taskWeb, false);
								if (requestedObjectInfo.Site != null && requestedObjectInfo.Site.ShareByEmailEnabled)
								{
									SPUser spuser = null;
									int reqByUserId = properties.ReqByUserId;
									if (SPAccessRequestsUtility.TryGetSiteSPUserFromId(taskWeb, reqByUserId, out spuser))
									{
										string name = spuser.Name;
										string email = spuser.Email;
										string requestedForEmail = properties.RequestedForEmail;
										string extendedWelcomeEmailBody = properties.ExtendedWelcomeEmailBody;
										string text = itemById[SPAccessRequestsUtility.FieldIds.RequestedObjectTitle] as string;
										string text2 = itemById[SPAccessRequestsUtility.FieldIds.RequestId] as string;
										Uri invitationLink = SPAccessRequestsUtility.GetInvitationLink(taskWeb, requestedObjectInfo.List, requestedObjectInfo.ListItem, text2);
										string text3 = ((invitationLink != null) ? invitationLink.AbsoluteUri : null);
										invitationMailSender.CurrentWeb = taskWeb;
										if (requestedObjectInfo.ListItem != null)
										{
											AnonymousLinkType anonymousLinkType;
											SharingLinkInfo sharingLinkInfo;
											string sharingLinkFromInvitation = SPAccessRequestsUtility.GetSharingLinkFromInvitation(itemById, requestedObjectInfo.SecurableObject, out anonymousLinkType, out sharingLinkInfo);
											if (!string.IsNullOrEmpty(sharingLinkFromInvitation))
											{
												if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.reminderEmailSupportTaskSendInvitation, "03/19/2018", "Reminder email works in TaskSendInvitation function") && properties.CanSendReminderIfEnabled)
												{
													SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(taskWeb, itemById, spuser, extendedWelcomeEmailBody, sharingLinkInfo, new List<string> { requestedForEmail }, ref sharingLinkFromInvitation);
												}
												isInvitationSent = invitationMailSender.SendAnonymousItemSharingMail(name, email, requestedForEmail, extendedWelcomeEmailBody, text, sharingLinkFromInvitation, text3, out errorCode);
											}
											else
											{
												isInvitationSent = invitationMailSender.SendAuthenticatedItemSharingMail(name, email, requestedForEmail, extendedWelcomeEmailBody, text, text3, out errorCode);
												notifyOwner = true;
											}
										}
										else
										{
											isInvitationSent = invitationMailSender.SendSiteSharingMail(name, email, requestedForEmail, extendedWelcomeEmailBody, text, text3, out errorCode);
										}
										if (!isInvitationSent && errorCode != SPSmtpClient.EmailStatusCode.Undefined)
										{
											ULS.SendTraceTag(25261534U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation:Failed to send email invitation for invitee email: '{0}'. Error code is: '{1}'.", new object[]
											{
												requestedForEmail,
												errorCode.ToString()
											});
										}
										else
										{
											ULS.SendTraceTag(25261535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::TaskSendInvitation:Invitation sent successfully to invitee email address: '{0}'.", new object[] { requestedForEmail });
											if (notifyOwner && taskWeb.WebTemplate == "SPSPERS" && spuser.LoginName != null && !spuser.LoginName.Equals(taskWeb.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
											{
												if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(requestedObjectInfo.ListItem))
												{
													SPInvitationCreationResult spinvitationCreationResult = new SPInvitationCreationResult(true, requestedForEmail);
													spinvitationCreationResult.InvitationLink = invitationLink;
													List<SPInvitationCreationResult> list = new List<SPInvitationCreationResult> { spinvitationCreationResult };
													ULS.SendTraceTag(25261536U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::TaskOwnerNotification will be called.");
													SPSharingEmailHelper.TaskOwnerNotification(taskWeb, requestedObjectInfo.List, requestedObjectInfo.ListItem, list, taskWeb.CurrentUser, properties.TemplateDict);
												}
												else
												{
													ULS.SendTraceTag(25809951U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::TaskOwnerNotification not sending owner notification for class notebook section group.");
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
					ULS.SendTraceTag(25261537U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskSendInvitation:Failure in sending invitation. Exception thrown is: '{0}'.", new object[] { ex.ToString() });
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

		// Token: 0x0601378E RID: 79758 RVA: 0x007824A4 File Offset: 0x007806A4
		internal static bool SendPeopleSharingLinkInvitation(SPWeb web, SPListItem item, Uri peopleSharingLink, SPUser requestor, string inviteeEmail, string messageBody, SharingLinkInfo sharingLinkInfo, bool canSendReminderIfEnabled)
		{
			bool flag = false;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SendPeopleSharingLinkInvitation", TaggingUtilities.ReserveTag(23978883U), TaggingUtilities.ReserveTag(23978884U), TaggingUtilities.ReserveTag(23978885U), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPeopleSharingLinkInvitation, SPLogType.Engagement, null))
			{
				try
				{
					ISendInvitationMail invitationMailSender = SendInvitationMailProvider.InvitationMailSender;
					SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
					if (invitationMailSender == null)
					{
						ULS.SendTraceTag(23978886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:SendPeopleSharingLinkInvitation: Sending invitations is not supported in this configuration");
						string text = "Failed to send an invitation email";
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23978887U), text, null);
						throw new InvalidOperationException(text);
					}
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalMicroServiceNotification))
					{
						ULS.SendTraceTag(25481505U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendPeopleSharingLinkInvitation:Sending sharing link invitation via microsservice for external users.");
						flag = SPSharingEmailHelper.ExternalPushEmailNotification(web, item, new List<string> { inviteeEmail }, SPSharingEmailHelper.NotificationType.EmailInvitation, requestor, messageBody, peopleSharingLink.AbsoluteUri, sharingLinkInfo, canSendReminderIfEnabled);
					}
					else
					{
						invitationMailSender.CurrentWeb = web;
						string name = requestor.Name;
						string email = requestor.Email;
						string displayName = item.DisplayName;
						string absoluteUri = peopleSharingLink.AbsoluteUri;
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.reminderEmailInSendPeopleSharingLinkInvitation, "03/19/2018", "Reminder email works in SendPeopleSharingLinkInvitation function") && canSendReminderIfEnabled)
						{
							SPSharingRemindEmailHelper.UpdateSharingLinkUrlAndAddWorkItemIfReminderEmailEnabled(web, item, requestor, messageBody, sharingLinkInfo, new List<string> { inviteeEmail }, ref absoluteUri);
						}
						flag = invitationMailSender.SendAuthenticatedItemSharingMail(name, email, inviteeEmail, messageBody, displayName, absoluteUri, out emailStatusCode);
					}
					if (!flag && emailStatusCode != SPSmtpClient.EmailStatusCode.Undefined)
					{
						SPSmtpClient.EmailStatusCode emailStatusCode2 = emailStatusCode;
						switch (emailStatusCode2)
						{
						case SPSmtpClient.EmailStatusCode.UnknownFailure:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23978888U), new Exception("SPSharingEmailHelper:SendPeopleSharingLinkInvitation failed with unknown failure."), null);
							goto IL_020E;
						case SPSmtpClient.EmailStatusCode.Undefined:
						case (SPSmtpClient.EmailStatusCode)0:
							goto IL_01DF;
						case SPSmtpClient.EmailStatusCode.NullEmailMessage:
						case SPSmtpClient.EmailStatusCode.NoRecipient:
						case SPSmtpClient.EmailStatusCode.OutboundSmtp:
						case SPSmtpClient.EmailStatusCode.NonSetReceipentAddress:
							break;
						default:
							if (emailStatusCode2 != SPSmtpClient.EmailStatusCode.MailboxNameNotAllowed && emailStatusCode2 != SPSmtpClient.EmailStatusCode.ServiceNotAvailable)
							{
								goto IL_01DF;
							}
							break;
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23978889U), string.Format("SPSharingEmailHelper:SendPeopleSharingLinkInvitation failed with error code {0} and this is classified as unexpected failure.", emailStatusCode.ToString()), null);
						goto IL_020E;
						IL_01DF:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23978890U), "SPSharingEmailHelper:SendPeopleSharingLinkInvitation send invitation failed with expected failure. Failure is with error code:" + emailStatusCode.ToString(), null);
					}
					else
					{
						spreliabilityMonitor.Success(null);
					}
					IL_020E:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23978891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper:SendPeopleSharingLinkInvitation Error in sending invitation with exception {0}", new object[] { ex.ToString() });
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
			}
			return flag;
		}

		// Token: 0x0601378F RID: 79759 RVA: 0x0078273C File Offset: 0x0078093C
		internal static void NotifyOwnerForPeopleSharingLink(SPWeb web, SPListItem item, SPUser requestor)
		{
			if (web == null)
			{
				ULS.SendTraceTag(24514960U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: Web is null, owner notifcation will not be triggered");
				return;
			}
			if (item == null)
			{
				ULS.SendTraceTag(24514961U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: Item is null, owner notifcation will not be triggered");
				return;
			}
			if (requestor == null)
			{
				ULS.SendTraceTag(24514962U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: Requestor is null, owner notifcation will not be triggered");
				return;
			}
			ULS.SendTraceTag(24514963U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-NotifyOwnerForPeopleSharingLink: The Email Owner Notification will be triggered");
			string text = string.Empty;
			if (item.ParentList != null)
			{
				if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.ManagePermissionsKillSwitchId, "2/15/2018", "Remove access link goes to manage permissions pane"))
				{
					text = web.Site.MakeFullUrl(string.Concat(new object[]
					{
						SPHttpUtility.UrlPathEncode(item.ParentList.DefaultViewUrl, false),
						"?managePermissionsForListItemId=",
						item.UniqueId,
						"&p=true"
					}));
				}
				else
				{
					text = web.Site.MakeFullUrl(SPHttpUtility.UrlPathEncode(item.ParentList.DefaultViewUrl, false) + "?sharingDialogForListItemId=" + item.ID);
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "invitername", requestor.Name },
				{ "inviteremail", requestor.Email },
				{ "inviteeemail", "PeopleSharingLink" },
				{ "itemname", item.Name },
				{ "removelink", text },
				{
					"removeaccess",
					SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess", new object[0])
				},
				{
					"notifytype",
					SPSharingEmailHelper.NotificationType.PeopleSharingLink.ToString()
				},
				{
					"filelink",
					SPObjectSharingInformation.GetDirectUrl(item, true)
				},
				{
					"itemtype",
					(item.Folder != null) ? "Folder" : ((item.File != null) ? "File" : string.Empty)
				},
				{
					"dateshared",
					(item.Folder != null) ? item.Folder.TimeLastModified.ToString("d") : ((item.File != null) ? item.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty)
				}
			};
			if (dictionary["itemtype"].Equals("Folder"))
			{
				dictionary["OneNote"] = (SPSharingEmailHelper.IsOneNoteFile(item) ? ".one" : "0");
			}
			SPSharingEmailHelper.NotifyOwnerForExternalSharing(web, dictionary);
		}

		// Token: 0x06013790 RID: 79760 RVA: 0x007829B4 File Offset: 0x00780BB4
		internal static void NotifyOwnerForExternalSharing(SPWeb web, Dictionary<string, string> notifyDict)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("NotifyOwnerForExternalSharing", TaggingUtilities.ReserveTag(21763614U), TaggingUtilities.ReserveTag(21763615U), TaggingUtilities.ReserveTag(21763616U), SPLogType.Engagement, null))
			{
				try
				{
					if (notifyDict == null)
					{
						ULS.SendTraceTag(23094217U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::NotifyOwnerForExternalSharing: notifydict is null.");
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23094218U), "Unexpected Empty Notification Dictionary", null);
					}
					else
					{
						ULS.SendTraceTag(18666767U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-NotifyOwnerForExternalSharing: Sending Email to Invitee Email address {0} has started.", new object[] { notifyDict["inviteeemail"] });
						SPSharingEmailHelper.ItemOwnerNotificationLogo(web, notifyDict);
						SPSharingEmailHelper.ItemOwnerNotificationMetadata(notifyDict);
						SPSharingEmailHelper.OwnerNotificationMessageHeader(notifyDict);
						string text = "Template\\layouts\\" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "\\OwnerNotificationEmail.htm";
						notifyDict.Add("TemplateName", SPUtility.GetVersionedGenericSetupPath(text, 15));
						notifyDict.Add("ReceipentAddress", SPSharingEmailHelper.GetSiteOwnerEmail(web));
						SPSharingEmailHelper.UpdateTemplateNotification(notifyDict);
						SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
						bool flag = SPSharingEmailHelper.SendNotificationForTemplate(web, notifyDict, out emailStatusCode, null, null);
						if (spreliabilityMonitor != null)
						{
							if (!flag && emailStatusCode != SPSmtpClient.EmailStatusCode.Undefined)
							{
								SPSmtpClient.EmailStatusCode emailStatusCode2 = emailStatusCode;
								switch (emailStatusCode2)
								{
								case SPSmtpClient.EmailStatusCode.UnknownFailure:
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21763617U), new Exception("SPSharingEmailHelper:NotifyOwnerForExternalSharing failed with unknown failure. Failure is with error code " + emailStatusCode.ToString()), null);
									goto IL_020D;
								case SPSmtpClient.EmailStatusCode.Undefined:
								case (SPSmtpClient.EmailStatusCode)0:
									goto IL_01A3;
								case SPSmtpClient.EmailStatusCode.NullEmailMessage:
								case SPSmtpClient.EmailStatusCode.NoRecipient:
								case SPSmtpClient.EmailStatusCode.OutboundSmtp:
								case SPSmtpClient.EmailStatusCode.NonSetReceipentAddress:
									break;
								default:
									if (emailStatusCode2 != SPSmtpClient.EmailStatusCode.MailboxNameNotAllowed && emailStatusCode2 != SPSmtpClient.EmailStatusCode.ServiceNotAvailable)
									{
										goto IL_01A3;
									}
									break;
								}
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21763618U), string.Format("SPSharingEmailHelper:NotifyOwnerForExternalSharing failed with error code {0} and this is classified as unexpected failure.", emailStatusCode.ToString()), null);
								goto IL_020D;
								IL_01A3:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21763619U), "SPSharingEmailHelper:NotifyOwnerForExternalSharing send invitation failed with expected failure. Failure is with error code:" + emailStatusCode.ToString(), null);
							}
							else
							{
								spreliabilityMonitor.Success(null);
							}
						}
						else
						{
							ULS.SendTraceTag(21763648U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper:NotifyOwnerForExternalSharing exiting with returned value of {0} and errorcode of {1},", new object[]
							{
								flag,
								emailStatusCode.ToString()
							});
						}
						IL_020D:;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21763649U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper:NotifyOwnerForExternalSharing Error in owner notification with exception {0}", new object[] { ex.ToString() });
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.UnexpectedFailure(ex, null);
					}
				}
			}
		}

		// Token: 0x06013791 RID: 79761 RVA: 0x00782CA4 File Offset: 0x00780EA4
		internal static bool ExternalPushEmailNotification(SPWeb web, SPListItem sharedItem, List<string> inviteeEmailList, SPSharingEmailHelper.NotificationType notifyType, SPUser requester, string customMessage = null, string peopleSharingLink = null, SharingLinkInfo sharingLinkInfo = null, bool canSendReminderIfEnabled = false)
		{
			List<string> list = null;
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
			SPReliabilityMonitor spreliabilityMonitor;
			if (flag)
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25266392U), TaggingUtilities.ReserveTag(25266393U), TaggingUtilities.ReserveTag(25266394U), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_PushOwnerNotification, SPLogType.Engagement, null);
			}
			else
			{
				spreliabilityMonitor = new SPReliabilityMonitor("ExternalPushEmailNotification", TaggingUtilities.ReserveTag(22880322U), TaggingUtilities.ReserveTag(22880323U), TaggingUtilities.ReserveTag(22880324U), SPLogType.Engagement, null);
			}
			bool flag3;
			using (spreliabilityMonitor)
			{
				try
				{
					List<ActivityIdentity> recipients = new List<ActivityIdentity>();
					SharePointIdentity sharePointIdentity = new SharePointIdentity
					{
						Email = requester.Email,
						FriendlyName = requester.Name,
						UserType = ((requester.IsShareByEmailGuestUser | requester.IsShareByLinkGuestUser) ? UserType.Guest : UserType.Member),
						IsAnonymous = requester.IsShareByLinkGuestUser,
						ObjectId = string.Empty,
						TenantUrl = string.Empty,
						UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(requester.LoginName)
					};
					ShareActivityEvent shareActivityEvent = SPSharingEmailHelper.GetShareActivityEvent(web, sharedItem, peopleSharingLink, sharingLinkInfo.RequiresPassword, sharePointIdentity);
					switch (notifyType)
					{
					case SPSharingEmailHelper.NotificationType.AnonymousNew:
					case SPSharingEmailHelper.NotificationType.AnonymousUpdate:
						shareActivityEvent.AnonymousLinkCreated = true;
						shareActivityEvent.SendEmail = false;
						goto IL_02DC;
					case SPSharingEmailHelper.NotificationType.ExternalPush:
						shareActivityEvent.SendEmail = false;
						shareActivityEvent.AnonymousLinkCreated = false;
						inviteeEmailList.ForEach(delegate(string c)
						{
							recipients.Add(new EmailIdentity
							{
								Email = c
							});
						});
						goto IL_02DC;
					case SPSharingEmailHelper.NotificationType.EmailInvitation:
					{
						shareActivityEvent.SendEmail = true;
						shareActivityEvent.AnonymousLinkCreated = false;
						inviteeEmailList.ForEach(delegate(string c)
						{
							recipients.Add(new EmailIdentity
							{
								Email = c
							});
						});
						string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
						if (bccListForEmailSharing != null && bccListForEmailSharing.Length > 0)
						{
							list = bccListForEmailSharing.ToList<string>();
							ULS.SendTraceTag(25481506U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::ExternalPushEmailNotification: BCC users.");
						}
						string text = null;
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.reminderEmailInExternalPushEmailNotification, "03/19/2018", "Reminder email works in ExternalPushEmailNotification function") && SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, peopleSharingLink, null, inviteeEmailList, true) && canSendReminderIfEnabled)
						{
							text = SPShareByLinkHelper.GenerateClickThroughId();
						}
						SPSharingEmailDataProvider spsharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, null, inviteeEmailList, null, list, sharedItem, customMessage, CultureInfo.CurrentUICulture, null, peopleSharingLink, text);
						spsharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEvent);
						string text2;
						string text3;
						string text4;
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.reminderEmailInExternalPushEmailNotification, "03/19/2018", "Reminder email works in ExternalPushEmailNotification function") && canSendReminderIfEnabled && SPSharingRemindEmailHelper.UpdateClickthroughQueryParameterIfReminderEmailEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, null, inviteeEmailList, out text2, out text3, out text4))
						{
							shareActivityEvent.OpenButtonLink = text2;
							SPSharingRemindEmailHelper.AddWorkItemIfReminderEmailEnabled(web, sharedItem, sharingLinkInfo, shareActivityEvent, spsharingEmailDataProvider, null, inviteeEmailList, text3, text4, CultureInfo.CurrentUICulture);
							goto IL_02DC;
						}
						goto IL_02DC;
					}
					}
					ULS.SendTraceTag(22880325U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::ExternalPushEmailNotification: no push activity needs to be created.");
					spreliabilityMonitor.Success(null);
					return false;
					IL_02DC:
					if (flag)
					{
						bool flag2 = NotificationManager.SendPushNotificationWithBackgroundRequest(shareActivityEvent, recipients, web, CultureInfo.CurrentUICulture, null, null, list);
						if (flag2)
						{
							spreliabilityMonitor.Success(null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266395U), "SPSharingEmailHelper:ExternalPushEmailNotification failed: SendPushNotificationWithBackgroundRequest returned false.", null);
						}
						flag3 = flag2;
					}
					else
					{
						string text5 = NotificationManager.SendPushNotification(shareActivityEvent, recipients, web, null, list);
						if (text5 != null)
						{
							spreliabilityMonitor.Success(null);
							flag3 = true;
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22880326U), "SPSharingEmailHelper:ExternalPushEmailNotification failed with unexpected failure of result null.", null);
							flag3 = false;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22880327U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper:ExternalPushEmailNotification. Error in push owner notification with exception {0}.", new object[] { ex.ToString() });
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					flag3 = false;
				}
			}
			return flag3;
		}

		// Token: 0x06013792 RID: 79762 RVA: 0x007830B0 File Offset: 0x007812B0
		internal static void TaskOwnerNotification(SPWeb web, SPList list, SPListItem item, List<SPInvitationCreationResult> invitations, SPUser requestor, Dictionary<string, string> notifyDict)
		{
			try
			{
				string siteOwnerEmail = SPSharingEmailHelper.GetSiteOwnerEmail(web);
				if (string.IsNullOrEmpty(siteOwnerEmail))
				{
					ULS.SendTraceTag(24958087U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::PushEmailOwnerNotification: recipient email address is empty.");
				}
				else
				{
					notifyDict.Add("invitername", requestor.Name);
					notifyDict.Add("inviteremail", requestor.Email);
					notifyDict.Add("itemname", item.Name);
					notifyDict.Add("removeaccess", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess", new object[0]));
					notifyDict.Add("notifytype", SPSharingEmailHelper.NotificationType.Share.ToString());
					notifyDict.Add("itemtype", (item.Folder != null) ? "Folder" : ((item.File != null) ? "File" : string.Empty));
					notifyDict.Add("dateshared", (item.Folder != null) ? item.Folder.TimeLastModified.ToString("d") : ((item.File != null) ? item.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty));
					SPSharingEmailHelper.ItemOwnerNotificationLogo(web, notifyDict);
					SPSharingEmailHelper.ItemOwnerNotificationMetadata(notifyDict);
					notifyDict.Add("ReceipentAddress", siteOwnerEmail);
					SPSharingEmailHelper.UpdateTemplateNotification(notifyDict);
					CultureInfo cultureInfo;
					try
					{
						cultureInfo = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, web.CurrentUser);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24958088U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendNotificationForTemplate: error in getting bestmatch cuture for user '{0}'. Exception thrown is '{1}'.", new object[]
						{
							web.CurrentUser.Name,
							ex.ToString()
						});
						cultureInfo = CultureInfo.CurrentUICulture;
					}
					ULS.CorrelationGet();
					int outboundMailCodePage = web.Site.WebApplication.OutboundMailCodePage;
					try
					{
						foreach (SPInvitationCreationResult spinvitationCreationResult in invitations)
						{
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							notifyDict["inviteeemail"] = spinvitationCreationResult.Email;
							string text = spinvitationCreationResult.InvitationLink.ToString();
							dictionary["removelink"] = ((!string.IsNullOrEmpty(text)) ? text.Replace("acceptinvite.aspx", "RevokeInvite.aspx") : string.Empty);
							notifyDict["removelink"] = dictionary["removelink"];
							SPSharingEmailHelper.OwnerNotificationMessageHeader(notifyDict);
							dictionary["status"] = SPSharingEmailHelper.GetDictValue(notifyDict, "status");
							dictionary["subject"] = SPSharingEmailHelper.GetDictValue(notifyDict, "subject");
							dictionary["showalert"] = SPSharingEmailHelper.GetDictValue(notifyDict, "showalert");
							dictionary["alertstyle"] = SPSharingEmailHelper.GetDictValue(notifyDict, "alertstyle");
							dictionary["alertcolor"] = SPSharingEmailHelper.GetDictValue(notifyDict, "alertcolor");
							dictionary["alert"] = SPSharingEmailHelper.GetDictValue(notifyDict, "alert");
							dictionary["showremovelink"] = SPSharingEmailHelper.GetDictValue(notifyDict, "showremovelink");
							dictionary["filelink"] = item["ows_EncodedAbsUrl"].ToString();
							string[] array = new string[] { notifyDict["BodyMessage"] };
							string text2 = string.Empty;
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.Append(string.Join(Environment.NewLine, array));
							foreach (string text3 in dictionary.Keys)
							{
								string match = "[" + text3 + "]";
								IEnumerable<string> enumerable = from c in array
									where c.IndexOf(match) != -1
									select (c);
								if (enumerable.Any<string>())
								{
									List<string> list2 = enumerable.ToList<string>();
									foreach (string text4 in list2)
									{
										text2 = text4.Replace(match, SPSharingEmailHelper.GetDictValue(dictionary, text3));
										stringBuilder.Replace(text4, text2);
										array = stringBuilder.ToString().Split(Environment.NewLine.ToCharArray());
									}
								}
							}
							MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(outboundMailCodePage, "no-reply@sharepointonline.com", null, true, notifyDict["ReceipentAddress"], cultureInfo, notifyDict["subject"], string.Empty, string.Empty, stringBuilder.ToString(), new List<EmbeddedAttachment>(), null);
							if (socialNotificationMailMessage != null)
							{
								SPMailMessageHelper.TrySendMailMessage(web.Site, socialNotificationMailMessage);
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(25261538U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper::TaskOwnerNotification:: error in async sending email '{0}'.", new object[] { ex2.ToString() });
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(24958091U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::TaskOwnerNotification: unexpected failure with thrown exception '{0}'.", new object[] { ex3.ToString() });
			}
		}

		// Token: 0x06013793 RID: 79763 RVA: 0x00783668 File Offset: 0x00781868
		internal static bool SendNotificationForTemplate(SPWeb web, Dictionary<string, string> notifyDict, out SPSmtpClient.EmailStatusCode errorCode, string[] bccList = null, string[] ccList = null)
		{
			bool flag = false;
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			try
			{
				if (string.IsNullOrEmpty(notifyDict["ReceipentAddress"]))
				{
					ULS.SendTraceTag(20824718U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: recipient email address is empty.");
					errorCode = SPSmtpClient.EmailStatusCode.NonSetReceipentAddress;
					return flag;
				}
				if (string.IsNullOrEmpty(notifyDict["inviteeemail"]) || notifyDict["BodyMessage"] == null)
				{
					if (string.IsNullOrEmpty(notifyDict["BodyMessage"]))
					{
						ULS.SendTraceTag(19678364U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: body message for email template is empty");
					}
					else
					{
						ULS.SendTraceTag(19678365U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: invitee email for email template is empty : InviteeEmail '{0}'", new object[] { notifyDict["inviteeemail"] });
					}
					return flag;
				}
				new StringBuilder();
				CultureInfo cultureInfo = null;
				try
				{
					cultureInfo = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, web.CurrentUser);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23094219U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendNotificationForTemplate: error in getting bestmatch cuture for user '{0}'. Exception thrown is '{1}'.", new object[]
					{
						web.CurrentUser.Name,
						ex.ToString()
					});
					cultureInfo = CultureInfo.CurrentUICulture;
				}
				ULS.SendTraceTag(22095778U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendNotificationForTemplate email culture in mailmessage is {0}.", new object[] { cultureInfo.LCID.ToString(CultureInfo.InvariantCulture) });
				MailMessage mailMessage = null;
				mailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, "no-reply@sharepointonline.com", null, true, notifyDict["ReceipentAddress"], cultureInfo, notifyDict["subject"], string.Empty, string.Empty, notifyDict["BodyMessage"], new List<EmbeddedAttachment>(), null);
				if (mailMessage != null)
				{
					if (ccList != null && ccList.Length > 0)
					{
						foreach (string text in ccList)
						{
							mailMessage.CC.Add(new MailAddress(text));
						}
					}
					if (bccList != null && bccList.Length > 0)
					{
						foreach (string text2 in bccList)
						{
							try
							{
								mailMessage.Bcc.Add(new MailAddress(text2));
							}
							catch (FormatException ex2)
							{
								ULS.SendTraceTag(21763650U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: An invalid character was found in the BCC mail header {0} with exception {1}", new object[]
								{
									text2,
									ex2.ToString()
								});
							}
						}
					}
					List<SPSharingEmailHelper.MailMessageData> list = new List<SPSharingEmailHelper.MailMessageData>();
					list.Add(new SPSharingEmailHelper.MailMessageData
					{
						MailMessage = mailMessage
					});
					bool flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
					flag = SPSharingEmailHelper.SendSharingMailMessageCore(list, web.Site, false, false, false, out errorCode, null, null, flag2);
					ULS.SendTraceTag(19678366U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper-SendNotificationForTemplate: email to Invitee Email {0} is successfully sent.", new object[] { notifyDict["inviteeemail"] });
				}
				else
				{
					ULS.SendTraceTag(19678367U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SendNotificationForTemplate: mailMessage object is null for Invitee Email {0}", new object[] { notifyDict["inviteeemail"] });
				}
			}
			catch (Exception ex3)
			{
				SPSharingEmailHelper.LogException("SendNotificationForTemplate", ex3);
			}
			return flag;
		}

		// Token: 0x06013794 RID: 79764 RVA: 0x007839DC File Offset: 0x00781BDC
		internal static string GetMessageBody(SPListItem listitem)
		{
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExtendedWelcomeEmailBody);
			string text;
			if (flag)
			{
				try
				{
					text = listitem[SPAccessRequestsUtility.FieldIds.ExtendedWelcomeEmailBody] as string;
				}
				catch (ArgumentException ex)
				{
					ULS.SendExceptionTag(7094562U, ULSCat.msoulscat_WSS_General, ex, "Exception getting the value of the ExtendedWelcomeEmailBody.", new object[0]);
					text = null;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = listitem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody] as string;
					ULS.ShipAssertTag(7094563U, ULSCat.msoulscat_WSS_General, text != null && text.Length < 255, "ExtendedWelcomeBodyField: For some reason we could not get any text out of the ExtendedWelcomeEmailBody field.  We have fallen back to getting the text out of the WelcomeEmailBody field but this field is limited to just {0} chars.  The text we got out of this field is exactly {1} chars.  This means that it is likly that we had to trim the full text to get it to fit into the WelcomeEmailBody field which is is of type SPFieldType.Text.  \nIf an OCE ever gets this message because a customer has noticed there welcomeEmailBody text has been clipped here are a few things you should check out: \n \t1) Check to make sure that the ExtendedWelcomeEmailBody flight is on. \n\t2) Check to see if the AccessRequest list has the field ExtendedWelcomeEmailBody field. \n\t3) Check to see that the ExtendedWelcomeEmailBody field is of type SPFieldType.Note. \n", new object[]
					{
						255.ToString(CultureInfo.InvariantCulture),
						(text != null) ? text.Length.ToString(CultureInfo.InvariantCulture) : "NaN"
					});
				}
			}
			else
			{
				text = (string)listitem[SPAccessRequestsUtility.FieldIds.WelcomeEmailBody];
			}
			return text;
		}

		// Token: 0x06013795 RID: 79765 RVA: 0x00783AD8 File Offset: 0x00781CD8
		internal static bool UpgradeAccessRequestList(SPList accReqList, string fieldInternalName)
		{
			try
			{
				if (accReqList.Fields.GetFieldByInternalName(fieldInternalName, false) == null)
				{
					accReqList.Fields.Add(fieldInternalName, SPFieldType.Boolean, false);
					accReqList.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18666838U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper: Upgrade Access Request List failure {0}", new object[] { ex.ToString() });
				return false;
			}
			return true;
		}

		// Token: 0x06013796 RID: 79766 RVA: 0x00783B4C File Offset: 0x00781D4C
		internal static void SendResourceIsAvailableNotification(SPWeb web, SPSecurableObject objRequested, SharingLinkInfo sharingLinkInfo, string customMessage, SPUser sender, bool ccSender, List<SPUser> resolvedUserList, List<string> externalEmailAddressList, string clickThroughId = null)
		{
			using (new SPMonitoredScope("SendSharingEmailThroughNotificationServiceWithSharingLinkInfo", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPSqlQueryTimer()
			}))
			{
				bool flag = false;
				if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.CheckOutboundMailUseClassicEmailTemplatesKillSwitch, "03/19/2018", "Check for legacy email flag."))
				{
					using (new SPMonitoredScope("CheckOutboundMailUseClassicEmailTemplates", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPSqlQueryTimer()
					}))
					{
						SPWebApplication webApplication = web.Site.WebApplication;
						flag = webApplication.SharingEmailUseSharePoint2016Templates != null && webApplication.SharingEmailUseSharePoint2016Templates.Value;
					}
				}
				SPListItem splistItem = objRequested as SPListItem;
				if (!flag && splistItem != null && splistItem.ParentList is SPDocumentLibrary)
				{
					SPSharingEmailHelper.SendShareNotificationToUsers(web, splistItem, resolvedUserList, externalEmailAddressList, customMessage, sharingLinkInfo, clickThroughId);
				}
				else
				{
					ULS.SendTraceTag(24241187U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Use the old pipe line to send sharing emails since the shared object is not a list item.");
					string text = ((sharingLinkInfo != null && sharingLinkInfo.AllowsAnonymousAccess) ? sharingLinkInfo.Url : null);
					string text2 = ((sharingLinkInfo != null && !sharingLinkInfo.AllowsAnonymousAccess) ? sharingLinkInfo.Url : null);
					bool flag2 = sharingLinkInfo != null && sharingLinkInfo.RequiresPassword;
					SPSharingEmailHelper.SendResourceIsAvailableNotification(web, objRequested, customMessage, resolvedUserList, externalEmailAddressList, text, sender, ccSender, null, text2, true, flag2);
				}
			}
		}

		// Token: 0x06013797 RID: 79767 RVA: 0x00783CD8 File Offset: 0x00781ED8
		internal static void SendResourceIsAvailableNotification(SPWeb web, SPSecurableObject objRequested, string customMessage, List<SPUser> userList, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, bool ccSender, CachedSenderInformation senderInfo = null, string resourceLinkToUse = null, bool includeFollowLink = true, bool isPasswordProtected = false)
		{
			bool flag = false;
			if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.CheckOutboundMailUseClassicEmailTemplatesKillSwitch, "03/19/2018", "Check for legacy email flag."))
			{
				using (new SPMonitoredScope("CheckOutboundMailUseClassicEmailTemplates", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPSqlQueryTimer()
				}))
				{
					SPWebApplication webApplication = web.Site.WebApplication;
					flag = webApplication.SharingEmailUseSharePoint2016Templates != null && webApplication.SharingEmailUseSharePoint2016Templates.Value;
				}
			}
			if (!flag && SPUtility.IsFlightActive(ExpFeatureId.ImproveInternalSharingEmailV2))
			{
				using (new SPMonitoredScope("SendSharingEmailThroughNotificationService", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPSqlQueryTimer()
				}))
				{
					SPListItem splistItem = objRequested as SPListItem;
					if (splistItem != null && splistItem.ParentList is SPDocumentLibrary)
					{
						SPSharingEmailHelper.SendShareNotificationToUsers(web, splistItem, userList, externalEmailAddressList, customMessage, anonymousUrl, resourceLinkToUse, isPasswordProtected);
						return;
					}
					ULS.SendTraceTag(20324685U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Use the old pipe line to send sharing emails since the shared object is not a list item.");
				}
			}
			if (SPUtility.IsFlightActive(ExpFeatureId.DelveAadObjectSupport))
			{
				SPSharingEmailHelper.SendResourceIsAvailableNotificationInternal(web, objRequested, customMessage, userList, externalEmailAddressList, anonymousUrl, sender, ccSender, senderInfo, resourceLinkToUse, includeFollowLink);
			}
			else
			{
				SPSharingEmailHelper.SendResourceIsAvailableNotificationObsolete(web, objRequested, customMessage, userList, externalEmailAddressList, anonymousUrl, sender, ccSender, senderInfo, resourceLinkToUse, includeFollowLink);
			}
			if (SPUtility.IsFlightActive(ExpFeatureId.SharingPushNotifications))
			{
				string redeemableUrl = SPSharingEmailHelper.GetRedeemableUrl(anonymousUrl, resourceLinkToUse);
				SPSharingEmailHelper.SendSharePushNotificationToUsers(web, objRequested, userList, redeemableUrl, isPasswordProtected);
			}
		}

		// Token: 0x06013798 RID: 79768 RVA: 0x00783E6C File Offset: 0x0078206C
		internal static void SendResourceIsAvailableNotificationObsolete(SPWeb web, SPSecurableObject objRequested, string customMessage, List<SPUser> userList, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, bool ccSender, CachedSenderInformation senderInfo = null, string resourceLinkToUse = null, bool includeFollowLink = true)
		{
			if ((userList == null || userList.Count == 0) && (externalEmailAddressList == null || externalEmailAddressList.Count == 0))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(7094592U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: No recipients found, userList{0}, externalEmailAddressList{1}", new object[]
					{
						(userList == null) ? "=[[null]]" : ".Count=0",
						(externalEmailAddressList == null) ? "=[[null]]" : ".Count=0"
					});
				}
				return;
			}
			if (externalEmailAddressList != null && externalEmailAddressList.Count > 0)
			{
				ULS.SendTraceTag(8777875U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: externalEmailAddressList contains emails");
			}
			using (new SPMonitoredScope("SPSharingEmailHelper.SendResourceIsAvailableNotification"))
			{
				if (sender == null)
				{
					sender = web.CurrentUser;
				}
				SPListItem splistItem = objRequested as SPListItem;
				if (splistItem != null)
				{
					if (sender != null)
					{
						SPSharingGeneratedAlerts.AddAlert(sender, splistItem);
					}
					SPSharingGeneratedAlerts.AddAlert(userList, splistItem);
				}
				string text;
				string text2;
				SPSharingEmailHelper.GetSenderInfo(senderInfo, web, sender, out text, out text2);
				string text3;
				string text4;
				string text5;
				string text6;
				string text7;
				string text8;
				string text9;
				string text10;
				string text11;
				string text12;
				bool flag;
				SPSharingEmailHelper.GetNotificationMessageComponentsObsolete(web, objRequested, sender, out text3, out text4, out text5, out text6, out text7, out text8, out text9, out text10, out text11, out text12, out flag);
				if (!includeFollowLink)
				{
					text6 = null;
				}
				List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
				{
					SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("sharingemaillogo.png", SPSharingEmailHelper.BRANDING_ID, list);
				}
				Stream stream = null;
				Stream stream2 = null;
				bool flag2 = stream2 != null;
				bool flag3 = stream != null;
				string sharingEmailSidebarHtml = SPSharingEmailHelper.GetSharingEmailSidebarHtml(flag2);
				Dictionary<CultureInfo, string> dictionary = new Dictionary<CultureInfo, string>();
				Dictionary<CultureInfo, string> dictionary2 = new Dictionary<CultureInfo, string>();
				Dictionary<CultureInfo, string> dictionary3 = new Dictionary<CultureInfo, string>();
				List<MailMessage> list2 = new List<MailMessage>();
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				bool flag4 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPGroups_SharingEmailImprovements);
				bool flag5 = false;
				if (flag4 && userList != null && userList.Count > 0)
				{
					ULS.SendTraceTag(7094593U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification(): Start email send with new behavior of 1 email for all internal users and CC sender.");
					SPReliabilityMonitorBase.WriteStartTag(7094594U, "Sharing Email Improvements", null, default(Guid), SPLogType.Engagement, null, null);
					flag5 = true;
				}
				bool flag6 = !string.IsNullOrWhiteSpace(resourceLinkToUse);
				SPSharingEmailHelper.GetInternalMailToSendObsolete(web, customMessage, userList, anonymousUrl, sender, text, text3, text4, flag6 ? resourceLinkToUse : text5, text6, text7, text9, text10, text11, text12, flag, list, flag3, sharingEmailSidebarHtml, dictionary, dictionary2, dictionary3, list2, currentUICulture, flag4, ccSender);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (SPUser spuser in userList)
					{
						stringBuilder.Append(spuser.Email + ";");
					}
					ULS.SendTraceTag(7094595U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: userList email addresses after GetInternalMailToSend(): {0}", new object[] { (stringBuilder.Length == 0) ? "[[No Value]]" : stringBuilder.ToString() });
				}
				SPSharingEmailHelper.GetExternalMailToSendObsolete(web, customMessage, externalEmailAddressList, anonymousUrl, sender, text, text3, text4, flag6 ? resourceLinkToUse : text5, text6, text9, text10, text11, flag, list, flag3, sharingEmailSidebarHtml, dictionary, dictionary2, dictionary3, list2, currentUICulture);
				ULS.SendTraceTag(7094596U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: MailTo External Users email addresses after GetExternalMailToSend(): {0}", new object[] { (externalEmailAddressList == null || externalEmailAddressList.Count == 0) ? "[[No Value]]" : string.Join(";", externalEmailAddressList.ToArray()) });
				bool flag7 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
				SPSharingEmailHelper.SendSharingMailMessageObsolete(list2, web, flag5, flag7);
			}
		}

		// Token: 0x06013799 RID: 79769 RVA: 0x00784228 File Offset: 0x00782428
		internal static void SendResourceIsAvailableNotificationInternal(SPWeb web, SPSecurableObject objRequested, string customMessage, List<SPUser> userList, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, bool ccSender, CachedSenderInformation senderInfo = null, string resourceLinkToUse = null, bool includeFollowLink = true)
		{
			if ((userList == null || userList.Count == 0) && (externalEmailAddressList == null || externalEmailAddressList.Count == 0))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(8777876U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: No recipients found, userList{0}, externalEmailAddressList{1}", new object[]
					{
						(userList == null) ? "=[[null]]" : ".Count=0",
						(externalEmailAddressList == null) ? "=[[null]]" : ".Count=0"
					});
				}
				return;
			}
			if (externalEmailAddressList != null && externalEmailAddressList.Count > 0)
			{
				ULS.SendTraceTag(8777877U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::SendResourceIsAvailableNotification: externalEmailAddressList contains emails");
			}
			using (new SPMonitoredScope("SPSharingEmailHelper.SendResourceIsAvailableNotification"))
			{
				if (sender == null)
				{
					sender = web.CurrentUser;
				}
				SPListItem splistItem = objRequested as SPListItem;
				if (splistItem != null)
				{
					if (sender != null)
					{
						SPSharingGeneratedAlerts.AddAlert(sender, splistItem);
					}
					SPSharingGeneratedAlerts.AddAlert(userList, splistItem);
				}
				string text;
				string text2;
				SPSharingEmailHelper.GetSenderInfo(senderInfo, web, sender, out text, out text2);
				string text3;
				string text4;
				string text5;
				string text6;
				string text7;
				string text8;
				string text9;
				string text10;
				bool flag;
				bool flag2;
				SPSharingEmailHelper.GetNotificationMessageComponents(web, objRequested, out text3, out text4, out text5, out text6, out text7, out text8, out text9, out text10, out flag, out flag2, resourceLinkToUse);
				if (!includeFollowLink)
				{
					text6 = null;
				}
				List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
				{
					if (SPKillSwitch.IsActivated(SPSharingEmailHelper.SharePointUpsellKillswitch, "03/29/2017", "GenerateSharePointUpsell"))
					{
						SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("sharingemaillogo.png", SPSharingEmailHelper.BRANDING_ID, list);
					}
					else
					{
						SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("SharePointLogoIcon.png", SPSharingEmailHelper.SHAREPOINT_LOGO_ID, list);
						SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("androidicon.png", SPSharingEmailHelper.ANDROID_ICON_ID, list);
						SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("iosicon.png", SPSharingEmailHelper.IOS_ICON_ID, list);
						SPMailMessageHelper.AddImageAttachmentFromLayoutsFolder("windowsicon.png", SPSharingEmailHelper.WINDOWS_ICON_ID, list);
					}
				}
				Stream stream = null;
				Stream stream2 = null;
				bool flag3 = stream2 != null;
				bool flag4 = stream != null;
				string sharingEmailSidebarHtml = SPSharingEmailHelper.GetSharingEmailSidebarHtml(flag3);
				Dictionary<CultureInfo, string> dictionary = new Dictionary<CultureInfo, string>();
				Dictionary<CultureInfo, string> dictionary2 = new Dictionary<CultureInfo, string>();
				Dictionary<CultureInfo, string> dictionary3 = new Dictionary<CultureInfo, string>();
				List<SPSharingEmailHelper.MailMessageData> list2 = new List<SPSharingEmailHelper.MailMessageData>();
				CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
				bool flag5 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPGroups_SharingEmailImprovements);
				bool flag6 = false;
				if (flag5 && userList != null && userList.Count > 0)
				{
					ULS.SendTraceTag(8777878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification(): Start email send with new behavior of 1 email for all internal users and CC sender.");
					SPReliabilityMonitorBase.WriteStartTag(8777879U, "Sharing Email Improvements", null, default(Guid), SPLogType.Engagement, null, null);
					flag6 = true;
				}
				SPSharingEmailHelper.GetInternalMailToSend(web, customMessage, userList, anonymousUrl, sender, text, text3, text4, text5, text6, text8, text9, text10, flag, list, flag4, sharingEmailSidebarHtml, dictionary, dictionary2, dictionary3, list2, currentUICulture, flag5, ccSender);
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium))
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (SPUser spuser in userList)
					{
						stringBuilder.Append(spuser.Email + ";");
					}
					ULS.SendTraceTag(8777880U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: userList email addresses after GetInternalMailToSend(): {0}", new object[] { (stringBuilder.Length == 0) ? "[[No Value]]" : stringBuilder.ToString() });
				}
				SPSharingEmailHelper.GetExternalMailToSend(web, customMessage, externalEmailAddressList, anonymousUrl, sender, text, text3, text4, text5, text6, text8, text9, text10, flag, list, flag4, sharingEmailSidebarHtml, dictionary, dictionary2, dictionary3, list2, currentUICulture, ccSender);
				ULS.SendTraceTag(8777881U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::SendResourceIsAvailableNotification: MailTo External Users email addresses after GetExternalMailToSend(): {0}", new object[] { (externalEmailAddressList == null || externalEmailAddressList.Count == 0) ? "[[No Value]]" : string.Join(";", externalEmailAddressList.ToArray()) });
				bool flag7 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
				SPSharingEmailHelper.SendSharingMailMessage(list2, list, web, flag6, flag7, flag2, sender.Name);
			}
		}

		// Token: 0x0601379A RID: 79770 RVA: 0x00784634 File Offset: 0x00782834
		internal static bool AccessRequestEmailImprovementsEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessRequestEmailImprovements);
		}

		// Token: 0x0601379B RID: 79771 RVA: 0x00784650 File Offset: 0x00782850
		internal static void SendSharerAccessRequestListEmailObsolete(SPSecurableObject objRequested, SPWeb web, SPUser requester, List<string> userDisplayNames)
		{
			List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			string text6;
			string text7;
			string text8;
			string text9;
			string text10;
			bool flag;
			SPSharingEmailHelper.GetNotificationMessageComponentsObsolete(web, objRequested, requester, out text, out text2, out text3, out text4, out text5, out text6, out text7, out text8, out text9, out text10, out flag);
			CultureInfo bestMatchCultureInfoForUser = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, requester);
			string text11 = ((requester != null) ? requester.Email : string.Empty);
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailSubject", new object[] { text });
			StringBuilder stringBuilder = new StringBuilder();
			string text12 = SPHttpUtility.UrlPathEncode(text3, false);
			string text13 = string.Format(CultureInfo.InvariantCulture, "<a href =\"{0}\">{1}</a>", new object[]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(text12),
				text2
			});
			stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody1", new object[] { text13 }));
			stringBuilder.Append("<br/><br/>");
			stringBuilder.Append(string.Join("<br/>", userDisplayNames.ToArray()));
			stringBuilder.Append("<br/><br/>");
			stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody2", new object[] { text13 }));
			MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, string.Empty, string.Empty, true, text11, bestMatchCultureInfoForUser, @string, string.Empty, string.Empty, stringBuilder.ToString(), list, null);
			if (socialNotificationMailMessage != null)
			{
				SPSharingEmailHelper.SendSharingMailMessageObsolete(new List<MailMessage> { socialNotificationMailMessage }, web, false, false);
				return;
			}
			ULS.SendTraceTag(7094597U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharerAccessRequestListEmail: The mailMessage object is null.");
		}

		// Token: 0x0601379C RID: 79772 RVA: 0x007847D8 File Offset: 0x007829D8
		internal static void SendSharerAccessRequestListEmail(SPSecurableObject objRequested, SPWeb web, SPUser requester, List<string> userDisplayNames)
		{
			List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
			string text;
			string text2;
			string text3;
			string text4;
			string text5;
			string text6;
			string text7;
			string text8;
			bool flag;
			bool flag2;
			SPSharingEmailHelper.GetNotificationMessageComponents(web, objRequested, out text, out text2, out text3, out text4, out text5, out text6, out text7, out text8, out flag, out flag2, null);
			CultureInfo bestMatchCultureInfoForUser = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, requester);
			string text9 = ((requester != null) ? requester.Email : string.Empty);
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailSubject", new object[] { text });
			StringBuilder stringBuilder = new StringBuilder();
			string text10 = text3;
			string text11 = string.Format(CultureInfo.InvariantCulture, "<a href =\"{0}\">{1}</a>", new object[]
			{
				SPHttpUtility.HtmlUrlAttributeEncode(text10),
				text2
			});
			stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody1", new object[] { text11 }));
			stringBuilder.Append("<br/><br/>");
			stringBuilder.Append(string.Join("<br/>", userDisplayNames.ToArray()));
			stringBuilder.Append("<br/><br/>");
			stringBuilder.Append(SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_SharerListNoticeEmailBody2", new object[] { text11 }));
			MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, string.Empty, string.Empty, true, text9, bestMatchCultureInfoForUser, @string, string.Empty, string.Empty, stringBuilder.ToString(), list, null);
			if (socialNotificationMailMessage != null)
			{
				SPSharingEmailHelper.SendSharingMailMessage(new List<SPSharingEmailHelper.MailMessageData>
				{
					new SPSharingEmailHelper.MailMessageData
					{
						MailMessage = socialNotificationMailMessage
					}
				}, list, web, false, false, false, "");
				return;
			}
			ULS.SendTraceTag(8777882U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharerAccessRequestListEmail: The mailMessage object is null.");
		}

		// Token: 0x0601379D RID: 79773 RVA: 0x00784970 File Offset: 0x00782B70
		private static void SendSharingMailMessageObsolete(IEnumerable<MailMessage> mailMessages, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false)
		{
			if (mailMessages == null || web == null)
			{
				if (emailImproSlapiOn)
				{
					SPReliabilityMonitorBase.WriteFailureTag(7927298U, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				}
				ULS.SendTraceTag(7222690U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.  mailMessages == null: {0}; web == null: {1}", new object[]
				{
					mailMessages == null,
					web == null
				});
				return;
			}
			if (SPSharingEmailHelper.IsSharingEmailSendAsyncEnabled())
			{
				SPSharingEmailHelper.SendSharingMailMessageAsyncObsolete(mailMessages, web, emailImproSlapiOn, useEwsIfFromCurrentUser);
				return;
			}
			SPSharingEmailHelper.SendSharingMailMessageCoreObsolete(mailMessages, web.Site, emailImproSlapiOn, false, false, null, null, useEwsIfFromCurrentUser);
		}

		// Token: 0x0601379E RID: 79774 RVA: 0x00784A08 File Offset: 0x00782C08
		private static void SendSharingMailMessage(IEnumerable<SPSharingEmailHelper.MailMessageData> mailMessages, List<EmbeddedAttachment> embeddedAttachments, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false, bool useFollowOrDelveFooter = false, string senderName = "")
		{
			if (mailMessages == null || web == null)
			{
				if (emailImproSlapiOn)
				{
					SPReliabilityMonitorBase.WriteFailureTag(8777883U, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				}
				ULS.SendTraceTag(8777884U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessage: Mail message list and/or web are null; will not send messages.  mailMessages == null: {0}; web == null: {1}", new object[]
				{
					mailMessages == null,
					web == null
				});
				return;
			}
			if (SPSharingEmailHelper.IsSharingEmailSendAsyncEnabled())
			{
				SPSharingEmailHelper.SendSharingMailMessageAsync(mailMessages, embeddedAttachments, web, emailImproSlapiOn, useEwsIfFromCurrentUser, useFollowOrDelveFooter, senderName);
				return;
			}
			SPSharingEmailHelper.SendSharingMailMessageCore(mailMessages, web.Site, emailImproSlapiOn, false, false, null, null, useEwsIfFromCurrentUser);
		}

		// Token: 0x0601379F RID: 79775 RVA: 0x00784AA8 File Offset: 0x00782CA8
		private static bool IsSharingEmailSendAsyncEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingEmailSendAsync);
			if (flag)
			{
				ULS.SendTraceTag(7222691U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper.IsSharingEmailSendAsyncEnabled: Returning true - the SharingEmailSendAsync flight is enabled.");
			}
			return flag;
		}

		// Token: 0x060137A0 RID: 79776 RVA: 0x00784AEC File Offset: 0x00782CEC
		private static void SendSharingMailMessageAsyncObsolete(IEnumerable<MailMessage> mailMessages, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false)
		{
			bool flag;
			if (web.CurrentUser == null)
			{
				flag = false;
				ULS.SendTraceTag(7222720U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Current user is null, so unable to create a work item to send the notification.  Will send synchronously.");
			}
			else
			{
				SPSharingEmailHelper.SendSharingMailMessageStateObsolete sendSharingMailMessageStateObsolete = new SPSharingEmailHelper.SendSharingMailMessageStateObsolete(mailMessages, web.Site.ID, emailImproSlapiOn, SPContext.Current, useEwsIfFromCurrentUser);
				if (SPKillSwitch.IsActivated(SPSharingEmailHelper.QueueWorkItemWithDiagnosticsStateKillSwitchId, "10/26/2017", "Queue SendMail WorkItem With DiagnosticsState"))
				{
					flag = SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPSharingEmailHelper.SendSharingMailMessageWorkItemObsolete), sendSharingMailMessageStateObsolete, web.CurrentUser.UserToken);
				}
				else
				{
					flag = SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState(new SPThreadPool.QueueAsyncWorkItemWithUserTokenDelegate(SPThreadPool.QueueUserWorkItemWithCurrentContext), new WaitCallback(SPSharingEmailHelper.SendSharingMailMessageWorkItemObsolete), sendSharingMailMessageStateObsolete, web.CurrentUser.UserToken);
				}
				if (!flag)
				{
					ULS.SendTraceTag(7222721U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Unable to queue a work item to send the notification.  Will send synchronously.");
				}
				else
				{
					bool flag2 = false;
					foreach (MailMessage mailMessage in mailMessages)
					{
						SPSharingEmailHelper.LogSuccessMonitoringObsolete(emailImproSlapiOn, false, false, ref flag2, mailMessage);
					}
				}
			}
			if (!flag)
			{
				SPSharingEmailHelper.SendSharingMailMessageCoreObsolete(mailMessages, web.Site, emailImproSlapiOn, false, false, null, null, useEwsIfFromCurrentUser);
			}
		}

		// Token: 0x060137A1 RID: 79777 RVA: 0x00784C18 File Offset: 0x00782E18
		private static void SendSharingMailMessageAsync(IEnumerable<SPSharingEmailHelper.MailMessageData> mailMessages, List<EmbeddedAttachment> embeddedAttachments, SPWeb web, bool emailImproSlapiOn, bool useEwsIfFromCurrentUser = false, bool useFollowOrDelveFooter = false, string senderName = "")
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3;
			if (web.CurrentUser == null)
			{
				flag3 = false;
				ULS.SendTraceTag(8777885U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Current user is null, so unable to create a work item to send the notification.  Will send synchronously.");
			}
			else
			{
				HttpWebRequest httpWebRequest = null;
				string text = string.Empty;
				Guid guid = Guid.Empty;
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
						flag = (bool)dictionary["FlightAndTenantCheckOn"];
						text = (string)dictionary["UserName"];
						httpWebRequest = (HttpWebRequest)dictionary["AadHttpWebRequest"];
						guid = (Guid)dictionary["CurrentTenantId"];
						flag2 = (bool)dictionary["AvailabilityCheckOff"];
					}
					catch (Exception ex)
					{
						flag = false;
						ULS.SendTraceTag(8777886U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception using Delve Link delegate control in main thread: {0}", new object[] { ex });
					}
				}
				bool flag4 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport);
				SPSharingEmailHelper.SendSharingMailMessageState sendSharingMailMessageState = new SPSharingEmailHelper.SendSharingMailMessageState(mailMessages, embeddedAttachments, web.Site.ID, emailImproSlapiOn, SPContext.Current, useEwsIfFromCurrentUser, flag, senderName, httpWebRequest, delegateControl, flag4, text, guid, flag2);
				if (SPKillSwitch.IsActivated(SPSharingEmailHelper.QueueWorkItemWithDiagnosticsStateKillSwitchId, "10/26/2017", "Queue SendMail WorkItem With DiagnosticsState"))
				{
					flag3 = SPThreadPool.QueueUserWorkItemWithCurrentContext(new WaitCallback(SPSharingEmailHelper.SendSharingMailMessageWorkItem), sendSharingMailMessageState, web.CurrentUser.UserToken);
				}
				else
				{
					flag3 = SPThreadPool.QueueUserWorkItemWithCurrentDiagnosticsState(new SPThreadPool.QueueAsyncWorkItemWithUserTokenDelegate(SPThreadPool.QueueUserWorkItemWithCurrentContext), new WaitCallback(SPSharingEmailHelper.SendSharingMailMessageWorkItem), sendSharingMailMessageState, web.CurrentUser.UserToken);
				}
				if (!flag3)
				{
					ULS.SendTraceTag(8777887U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SendSharingMailMessage::SendSharingMailMessageAsync: Unable to queue a work item to send the notification.  Will send synchronously.");
				}
				else
				{
					bool flag5 = false;
					foreach (SPSharingEmailHelper.MailMessageData mailMessageData in mailMessages)
					{
						MailMessage mailMessage = mailMessageData.MailMessage;
						SPSharingEmailHelper.LogSuccessMonitoring(emailImproSlapiOn, false, false, ref flag5, mailMessage);
					}
				}
			}
			if (!flag3)
			{
				SPSharingEmailHelper.SendSharingMailMessageCore(mailMessages, web.Site, emailImproSlapiOn, false, false, null, null, useEwsIfFromCurrentUser);
			}
		}

		// Token: 0x060137A2 RID: 79778 RVA: 0x00784E60 File Offset: 0x00783060
		private static void SendSharingMailMessageWorkItemObsolete(object state)
		{
			try
			{
				SPSharingEmailHelper.SendSharingMailMessageStateObsolete sendSharingMailMessageStateObsolete = (SPSharingEmailHelper.SendSharingMailMessageStateObsolete)state;
				bool emailImproSlapiOn = sendSharingMailMessageStateObsolete.EmailImproSlapiOn;
				SPReliabilityMonitorBase.WriteStartTag(8733002U, "Sharing Email Improvements Work Item", null, default(Guid), SPLogType.Engagement, null, null);
				using (SPSite spsite = new SPSite(sendSharingMailMessageStateObsolete.SiteId))
				{
					SPSharingEmailHelper.SendSharingMailMessageCoreObsolete(sendSharingMailMessageStateObsolete.MailMessages, spsite, emailImproSlapiOn, true, true, sendSharingMailMessageStateObsolete.CurrentUserToken, sendSharingMailMessageStateObsolete.CurrentUserInfo, sendSharingMailMessageStateObsolete.UseEwsIfFromCurrentUser);
				}
			}
			catch (Exception ex)
			{
				string text = "SPSharingEmailHelper::SendSharingMailMessageWorkItem: Failed sending the sharing mails during the work item.  Will not retry.";
				ULS.SendExceptionTag(7222722U, ULSCat.msoulscat_WSS_General, ex, text, new object[0]);
				SPReliabilityMonitorBase.WriteFailureTag(8733003U, text, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				throw;
			}
		}

		// Token: 0x060137A3 RID: 79779 RVA: 0x00784F30 File Offset: 0x00783130
		private static void SendSharingMailMessageWorkItem(object state)
		{
			bool flag = false;
			try
			{
				SPSharingEmailHelper.SendSharingMailMessageState sendSharingMailMessageState = (SPSharingEmailHelper.SendSharingMailMessageState)state;
				flag = sendSharingMailMessageState.EmailImproSlapiOn;
				SPReliabilityMonitorBase.WriteStartTag(8777888U, "Sharing Email Improvements Work Item", null, default(Guid), SPLogType.Engagement, null, null);
				bool isAadObjectSupportEnabled = sendSharingMailMessageState.IsAadObjectSupportEnabled;
				if (sendSharingMailMessageState.ReplaceFollowWithDelve && sendSharingMailMessageState.AadHttpWebRequest != null && sendSharingMailMessageState.DelveLinkGeneratorControl != null && (isAadObjectSupportEnabled || OfficeGraphUtil.IsDocumentSharingEnabledWithDelveLink))
				{
					using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-Total", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
					{
						string mySiteHostUrl = sendSharingMailMessageState.MySiteHostUrl;
						Guid guid = Guid.NewGuid();
						if (!string.IsNullOrWhiteSpace(mySiteHostUrl))
						{
							string text = SPUrlUtility.CombineUrl(mySiteHostUrl, SPUtility.ContextLayoutsFolder);
							string text2 = SPSharingEmailHelper.GenerateMyDelveUrl(text, guid, sendSharingMailMessageState.AadHttpWebRequest, sendSharingMailMessageState.DelveLinkGeneratorControl, isAadObjectSupportEnabled, sendSharingMailMessageState.UserName, sendSharingMailMessageState.TenantId, sendSharingMailMessageState.AvailabilityCheckOff);
							if (!string.IsNullOrEmpty(text2))
							{
								string text3 = "SharingLinkRelatedDelveUser";
								foreach (SPSharingEmailHelper.MailMessageData mailMessageData in sendSharingMailMessageState.MailMessages)
								{
									if (mailMessageData.IsInternalMail && mailMessageData.FollowLinkLength > 0)
									{
										MailMessage mailMessage = mailMessageData.MailMessage;
										List<AlternateView> list = new List<AlternateView>();
										if (mailMessage.AlternateViews.Count > 0)
										{
											foreach (AlternateView alternateView in mailMessage.AlternateViews)
											{
												Stream contentStream = alternateView.ContentStream;
												byte[] array = new byte[contentStream.Length];
												Encoding encoding = Encoding.GetEncoding(alternateView.ContentType.CharSet);
												string @string = encoding.GetString(array, 0, contentStream.Read(array, 0, array.Length));
												int num = @string.IndexOf("<div id=\"Follow\"", StringComparison.OrdinalIgnoreCase);
												if (num > -1)
												{
													string text4 = @string.Substring(0, num);
													string text5 = @string.Substring(num + mailMessageData.FollowLinkLength);
													string delveLinkHtml = SPSharingEmailHelper.GetDelveLinkHtml(text2, sendSharingMailMessageState.SenderName, text3, mailMessageData.EmailCulture);
													string text6 = text4 + delveLinkHtml + text5;
													AlternateView alternateView2 = AlternateView.CreateAlternateViewFromString(text6, encoding, alternateView.ContentType.MediaType);
													foreach (LinkedResource linkedResource in alternateView.LinkedResources)
													{
														alternateView2.LinkedResources.Add(linkedResource);
													}
													list.Add(alternateView2);
												}
												else
												{
													ULS.SendTraceTag(8777889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document with delve footer failed, Follow div not found");
												}
											}
											if (list.Count > 0)
											{
												mailMessage.AlternateViews.Clear();
												foreach (AlternateView alternateView3 in list)
												{
													mailMessage.AlternateViews.Add(alternateView3);
												}
											}
										}
									}
								}
								ULS.SendTraceTag(7094618U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with delve document footer : {0}", new object[] { guid.ToString() });
							}
							else
							{
								ULS.SendTraceTag(9057179U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document with delve footer failed due to not being able to determine delveUrl : {0}", new object[] { guid.ToString() });
							}
						}
						else
						{
							ULS.SendTraceTag(7094619U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document with delve footer failed due to not being able to determine mySiteHostUrl : {0}", new object[] { guid.ToString() });
							SPReliabilityMonitorBase.WriteFailureTag(7094620U, "Sharing a document with delve footer failed due to not being able to determine mySiteHostUrl", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
						}
					}
				}
				using (SPSite spsite = new SPSite(sendSharingMailMessageState.SiteId))
				{
					SPSharingEmailHelper.SendSharingMailMessageCore(sendSharingMailMessageState.MailMessages, spsite, flag, true, true, sendSharingMailMessageState.CurrentUserToken, sendSharingMailMessageState.CurrentUserInfo, sendSharingMailMessageState.UseEwsIfFromCurrentUser);
				}
			}
			catch (Exception ex)
			{
				string text7 = "SPSharingEmailHelper::SendSharingMailMessageWorkItem: Failed sending the sharing mails during the work item.  Will not retry.";
				ULS.SendExceptionTag(8777890U, ULSCat.msoulscat_WSS_General, ex, text7, new object[0]);
				SPReliabilityMonitorBase.WriteFailureTag(8777891U, text7, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				throw;
			}
		}

		// Token: 0x060137A4 RID: 79780 RVA: 0x00785418 File Offset: 0x00783618
		private static void SendSharingMailMessageCoreObsolete(IEnumerable<MailMessage> mailMessages, SPSite site, bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false)
		{
			SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
			if (mailMessages != null && site != null)
			{
				using (SPSmtpClient spsmtpClient = new SPSmtpClient(site))
				{
					bool flag = false;
					foreach (MailMessage mailMessage in mailMessages)
					{
						ULS.SendTraceTag(7094598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper.SendSharingMailMessageCore: Sending email to {0}", new object[] { mailMessage.To.ToString() });
						if (!SPMailMessageHelper.TrySendMailMessage(spsmtpClient, mailMessage, out emailStatusCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser, false, null))
						{
							ULS.SendTraceTag(7094599U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email to {0}", new object[] { mailMessage.To.ToString() });
							if (!isUserWorkItem && emailImproSlapiOn)
							{
								SPReliabilityMonitorBase.WriteFailureTag(7927299U, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
							}
							else if (isUserWorkItem && isUserWorkItemSlapiOn)
							{
								SPReliabilityMonitorBase.WriteFailureTag(8733004U, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
							}
						}
						else if (!isUserWorkItem || isUserWorkItemSlapiOn)
						{
							SPSharingEmailHelper.LogSuccessMonitoringObsolete(emailImproSlapiOn, isUserWorkItem, isUserWorkItemSlapiOn, ref flag, mailMessage);
						}
					}
					return;
				}
			}
			if (!isUserWorkItem && emailImproSlapiOn)
			{
				SPReliabilityMonitorBase.WriteFailureTag(7927300U, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			}
			else if (isUserWorkItem && isUserWorkItemSlapiOn)
			{
				SPReliabilityMonitorBase.WriteFailureTag(8733005U, "SPSharingEmailHelper.SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			}
			ULS.SendTraceTag(7222723U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.  mailMessages == null: {0}; site == null: {1}", new object[]
			{
				mailMessages == null,
				site == null
			});
		}

		// Token: 0x060137A5 RID: 79781 RVA: 0x00785610 File Offset: 0x00783810
		private static bool SendSharingMailMessageCore(IEnumerable<SPSharingEmailHelper.MailMessageData> mailMessages, SPSite site, bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false)
		{
			SPSmtpClient.EmailStatusCode emailStatusCode;
			return SPSharingEmailHelper.SendSharingMailMessageCore(mailMessages, site, emailImproSlapiOn, isUserWorkItem, isUserWorkItemSlapiOn, out emailStatusCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser);
		}

		// Token: 0x060137A6 RID: 79782 RVA: 0x00785630 File Offset: 0x00783830
		private static bool SendSharingMailMessageCore(IEnumerable<SPSharingEmailHelper.MailMessageData> mailMessages, SPSite site, bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, out SPSmtpClient.EmailStatusCode errorCode, SPUserToken currentUserToken = null, SPUserInfo? currentUserInfo = null, bool useEwsIfFromCurrentUser = false)
		{
			bool flag = false;
			errorCode = SPSmtpClient.EmailStatusCode.Undefined;
			if (mailMessages != null && site != null)
			{
				using (SPSmtpClient spsmtpClient = new SPSmtpClient(site))
				{
					bool flag2 = false;
					foreach (SPSharingEmailHelper.MailMessageData mailMessageData in mailMessages)
					{
						MailMessage mailMessage = mailMessageData.MailMessage;
						ULS.SendTraceTag(8777920U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper.SendSharingMailMessageCore: Sending email to {0}", new object[] { mailMessage.To.ToString() });
						string text = string.Empty;
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.CurrentUserTokenNullCheckKillSwitchId, "12-20-2016", "CurrentUserTokenNullCheckKillSwitch") && currentUserToken != null)
						{
							ULS.SendTraceTag(21067036U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendSharingMailMessageCore: Will call TrySendMailMessage with userloginName populated with ClaimsUserLoginName");
							text = currentUserToken.GetClaimsUserLoginName();
						}
						if (!SPMailMessageHelper.TrySendMailMessage(spsmtpClient, mailMessage, out errorCode, currentUserToken, currentUserInfo, useEwsIfFromCurrentUser, false, text))
						{
							ULS.SendTraceTag(8777921U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email to {0}", new object[] { mailMessage.To.ToString() });
							if (!isUserWorkItem && emailImproSlapiOn)
							{
								SPReliabilityMonitorBase.WriteFailureTag(8777922U, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
							}
							else if (isUserWorkItem && isUserWorkItemSlapiOn)
							{
								SPReliabilityMonitorBase.WriteFailureTag(8777923U, "SPSharingEmailHelper.SendSharingMailMessageCore: Failed to send email.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
							}
						}
						else
						{
							flag = true;
							if (!isUserWorkItem || isUserWorkItemSlapiOn)
							{
								SPSharingEmailHelper.LogSuccessMonitoring(emailImproSlapiOn, isUserWorkItem, isUserWorkItemSlapiOn, ref flag2, mailMessage);
							}
						}
					}
					return flag;
				}
			}
			if (!isUserWorkItem && emailImproSlapiOn)
			{
				SPReliabilityMonitorBase.WriteFailureTag(8777924U, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			}
			else if (isUserWorkItem && isUserWorkItemSlapiOn)
			{
				SPReliabilityMonitorBase.WriteFailureTag(8777925U, "SPSharingEmailHelper.SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
			}
			ULS.SendTraceTag(8777926U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper::SendSharingMailMessageCore: Mail message list and/or site are null; will not send messages.  mailMessages == null: {0}; site == null: {1}", new object[]
			{
				mailMessages == null,
				site == null
			});
			return flag;
		}

		// Token: 0x060137A7 RID: 79783 RVA: 0x0078587C File Offset: 0x00783A7C
		internal static bool SendToAEmail(MailMessage message, out SPSmtpClient.EmailStatusCode errorCode, SPWeb web)
		{
			List<SPSharingEmailHelper.MailMessageData> list = new List<SPSharingEmailHelper.MailMessageData>();
			list.Add(new SPSharingEmailHelper.MailMessageData
			{
				MailMessage = message
			});
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl);
			return SPSharingEmailHelper.SendSharingMailMessageCore(list, web.Site, false, false, false, out errorCode, null, null, flag);
		}

		// Token: 0x060137A8 RID: 79784 RVA: 0x007858F0 File Offset: 0x00783AF0
		private static void LogSuccessMonitoringObsolete(bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, ref bool seiSuccessLogged, MailMessage mailMessage)
		{
			if (emailImproSlapiOn && mailMessage.CC.Count == 1)
			{
				if (!seiSuccessLogged)
				{
					if (isUserWorkItem)
					{
						if (isUserWorkItemSlapiOn)
						{
							ULS.SendTraceTag(8733006U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
							SPReliabilityMonitorBase.WriteSuccessTag(8733007U, "Sharing Email Improvements Work Item", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
						}
					}
					else
					{
						ULS.SendTraceTag(7094600U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
						SPReliabilityMonitorBase.WriteSuccessTag(7094601U, "Sharing Email Improvements", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					}
					seiSuccessLogged = true;
					return;
				}
				if (!isUserWorkItem)
				{
					SPReliabilityMonitorBase.WriteFailureTag(7927301U, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					ULS.SendTraceTag(7094602U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", new object[]
					{
						(mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(),
						(mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString()
					});
					return;
				}
				if (isUserWorkItemSlapiOn)
				{
					SPReliabilityMonitorBase.WriteFailureTag(8733008U, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email during the work item", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					ULS.SendTraceTag(8733009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", new object[]
					{
						(mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(),
						(mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString()
					});
					return;
				}
			}
			else if (isUserWorkItem)
			{
				if (isUserWorkItemSlapiOn)
				{
					ULS.SendTraceTag(8733010U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(7094603U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
			}
		}

		// Token: 0x060137A9 RID: 79785 RVA: 0x00785ACC File Offset: 0x00783CCC
		private static void LogSuccessMonitoring(bool emailImproSlapiOn, bool isUserWorkItem, bool isUserWorkItemSlapiOn, ref bool seiSuccessLogged, MailMessage mailMessage)
		{
			if (emailImproSlapiOn && mailMessage.CC.Count == 1)
			{
				if (!seiSuccessLogged)
				{
					if (isUserWorkItem)
					{
						if (isUserWorkItemSlapiOn)
						{
							ULS.SendTraceTag(9057180U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
							SPReliabilityMonitorBase.WriteSuccessTag(9057181U, "Sharing Email Improvements Work Item", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
						}
					}
					else
					{
						ULS.SendTraceTag(9057182U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with new behavior of 1 email for all internal users and CC sender.");
						SPReliabilityMonitorBase.WriteSuccessTag(9057183U, "Sharing Email Improvements", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					}
					seiSuccessLogged = true;
					return;
				}
				if (!isUserWorkItem)
				{
					SPReliabilityMonitorBase.WriteFailureTag(9057186U, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					ULS.SendTraceTag(9057187U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", new object[]
					{
						(mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(),
						(mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString()
					});
					return;
				}
				if (isUserWorkItemSlapiOn)
				{
					SPReliabilityMonitorBase.WriteFailureTag(9057184U, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email during the work item", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					ULS.SendTraceTag(9057185U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::LogSuccessMonitoring(): Found more than one sharing email, mailMessage.To='{0}' mailMessage.CC='{1}'", new object[]
					{
						(mailMessage.To == null) ? "[[No Value]]" : mailMessage.To.ToString(),
						(mailMessage.CC == null) ? "[[No Value]]" : mailMessage.CC.ToString()
					});
					return;
				}
			}
			else if (isUserWorkItem)
			{
				if (isUserWorkItemSlapiOn)
				{
					ULS.SendTraceTag(9057216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(9057217U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::LogSuccessMonitoring(): Email sent successfully with old behavior of sending 1 email per user.");
			}
		}

		// Token: 0x060137AA RID: 79786 RVA: 0x00785CA8 File Offset: 0x00783EA8
		private static void GetExternalMailToSendObsolete(SPWeb web, string customMessage, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<MailMessage> mailMessages, CultureInfo defaultWebCulture)
		{
			if (externalEmailAddressList != null)
			{
				foreach (string text in externalEmailAddressList)
				{
					if (SPUtility.IsValidEmailAddress(text))
					{
						MailMessage mailMessage = SPSharingEmailHelper.ConstructLocalizedMailMessageObsolete(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, null, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, null, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, text, defaultWebCulture, isSiteShare);
						if (mailMessage != null)
						{
							mailMessages.Add(mailMessage);
						}
					}
				}
			}
		}

		// Token: 0x060137AB RID: 79787 RVA: 0x00785D34 File Offset: 0x00783F34
		private static void GetExternalMailToSend(SPWeb web, string customMessage, List<string> externalEmailAddressList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<SPSharingEmailHelper.MailMessageData> mailMessages, CultureInfo defaultWebCulture, bool ccSender)
		{
			if (externalEmailAddressList != null)
			{
				foreach (string text in externalEmailAddressList)
				{
					if (SPUtility.IsValidEmailAddress(text))
					{
						int num;
						MailMessage mailMessage = SPSharingEmailHelper.ConstructLocalizedMailMessage(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, text, defaultWebCulture, isSiteShare, out num);
						if (mailMessage != null)
						{
							if (!string.IsNullOrWhiteSpace(sender.Email) && ccSender)
							{
								mailMessage.CC.Add(sender.Email);
								ULS.SendTraceTag(22061829U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::GetExternalMailToSend(): CC is enabled. Sharing with external users with the sender login name is {0}.", new object[] { sender.LoginName });
							}
							mailMessages.Add(new SPSharingEmailHelper.MailMessageData
							{
								MailMessage = mailMessage,
								IsInternalMail = false
							});
						}
					}
				}
			}
		}

		// Token: 0x060137AC RID: 79788 RVA: 0x00785E30 File Offset: 0x00784030
		private static string PiiName(SPUser mailToUser)
		{
			if (!string.IsNullOrEmpty(mailToUser.Name))
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}@domain.com", new object[] { mailToUser.Name.Replace(" ", "_") });
			}
			return "[[No Value]]";
		}

		// Token: 0x060137AD RID: 79789 RVA: 0x00785E80 File Offset: 0x00784080
		private static void GetInternalMailToSendObsolete(SPWeb web, string customMessage, List<SPUser> userList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string delveUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, string sharingDelveLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<MailMessage> mailMessages, CultureInfo defaultWebCulture, bool emailImproFeatureOn, bool ccSender)
		{
			if (userList != null)
			{
				MailMessage mailMessage = null;
				foreach (SPUser spuser in userList)
				{
					string text = spuser.Email;
					if (string.IsNullOrWhiteSpace(text))
					{
						ULS.SendTraceTag(7094604U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper::GetInternalMailToSend(): user email was unusable - falling back to other properties.");
						text = spuser.EmailWithFallback;
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium) && (spuser.Name == null || (!spuser.Name.Equals(SPResource.GetString("AllUsersExceptExternalClaimValue", new object[0])) && !spuser.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue", new object[0])) && !spuser.Name.Contains(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { "" }).TrimEnd(new char[] { ')' })) && !spuser.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue_15", new object[0])))))
						{
							ULS.SendTraceTag(7094605U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}' has no valid email address.", new object[]
							{
								spuser.ID,
								spuser.LoginName,
								SPSharingEmailHelper.PiiName(spuser)
							});
						}
					}
					else if (SPUnifiedGroup.IsUnifiedGroup(spuser) && (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl)))
					{
						ULS.SendTraceTag(7094606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}') represents a Unified Group. Skipping sending mail to this principal.", new object[]
						{
							spuser.ID,
							spuser.LoginName,
							SPSharingEmailHelper.PiiName(spuser)
						});
					}
					else if (!SPUtility.IsValidEmailAddress(text))
					{
						ULS.SendTraceTag(19510343U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): The SPUser.Email property doesn't have a valid e-mail address. User ID='{0}' (with User loginname='{1}', name='{2}', email='{3}'", new object[]
						{
							spuser.ID,
							spuser.LoginName,
							SPSharingEmailHelper.PiiName(spuser),
							text
						});
					}
					else
					{
						ULS.SendTraceTag(7094607U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::GetInternalMailToSend(): Found user email '{0}'", new object[] { string.IsNullOrEmpty(text) ? "[[No Value]]" : text });
						CultureInfo cultureInfo = defaultWebCulture;
						if (!emailImproFeatureOn)
						{
							cultureInfo = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, spuser);
						}
						if (mailMessage == null)
						{
							mailMessage = SPSharingEmailHelper.ConstructLocalizedMailMessageObsolete(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, delveUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, sharingDelveLinkResource, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, text, cultureInfo, isSiteShare);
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
		}

		// Token: 0x060137AE RID: 79790 RVA: 0x007861C4 File Offset: 0x007843C4
		private static void GetInternalMailToSend(SPWeb web, string customMessage, List<SPUser> userList, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, bool isSiteShare, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, List<SPSharingEmailHelper.MailMessageData> mailMessages, CultureInfo defaultWebCulture, bool emailImproFeatureOn, bool ccSender)
		{
			if (userList != null)
			{
				MailMessage mailMessage = null;
				int num = 0;
				foreach (SPUser spuser in userList)
				{
					string text = spuser.Email;
					if (string.IsNullOrWhiteSpace(text))
					{
						ULS.SendTraceTag(8777927U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper::GetInternalMailToSend(): user email was unusable - falling back to other properties.");
						text = spuser.EmailWithFallback;
					}
					if (string.IsNullOrWhiteSpace(text))
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium) && (spuser.Name == null || (!spuser.Name.Equals(SPResource.GetString("AllUsersExceptExternalClaimValue", new object[0])) && !spuser.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue", new object[0])) && !spuser.Name.Contains(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("AllUserClaimValue", new object[0]), new object[] { "" }).TrimEnd(new char[] { ')' })) && !spuser.Name.Equals(SPResource.GetString("AllUsersAuthenticatedClaimValue_15", new object[0])))))
						{
							ULS.SendTraceTag(8777928U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}' has no valid email address.", new object[]
							{
								spuser.ID,
								spuser.LoginName,
								SPSharingEmailHelper.PiiName(spuser)
							});
						}
					}
					else if (SPUnifiedGroup.IsUnifiedGroup(spuser) && (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableEWSForSharingEmails) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OutgoingMailViaDelegateControl)))
					{
						ULS.SendTraceTag(8777929U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingEmailHelper::GetInternalMailToSend(): User ID='{0}' (with User loginname='{1}', name='{2}') represents a Unified Group. Skipping sending mail to this principal.", new object[]
						{
							spuser.ID,
							spuser.LoginName,
							SPSharingEmailHelper.PiiName(spuser)
						});
					}
					else if (!SPUtility.IsValidEmailAddress(text))
					{
						ULS.SendTraceTag(19510344U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPSharingEmailHelper::GetInternalMailToSend(): The SPUser.Email property doesn't have a valid e-mail address. User ID='{0}' (with User loginname='{1}', name='{2}', email='{3}'", new object[]
						{
							spuser.ID,
							spuser.LoginName,
							SPSharingEmailHelper.PiiName(spuser),
							text
						});
					}
					else
					{
						ULS.SendTraceTag(8777930U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper::GetInternalMailToSend(): Found user email '{0}'", new object[] { string.IsNullOrEmpty(text) ? "[[No Value]]" : text });
						CultureInfo cultureInfo = defaultWebCulture;
						if (!emailImproFeatureOn)
						{
							cultureInfo = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, spuser);
						}
						if (mailMessage == null)
						{
							mailMessage = SPSharingEmailHelper.ConstructLocalizedMailMessage(web, customMessage, anonymousUrl, sender, senderFullName, itemTitle, itemDirectLinkText, directUrl, followUrl, sharingDefaultMessageResource, sharingDirectLinkResource, sharingFollowLinkResource, embeddedAttachments, displayPreviewImage, sidebarHtml, subjectDict, descriptionHtmlDict, customMessageHtmlDict, text, cultureInfo, isSiteShare, out num);
							if (!emailImproFeatureOn && mailMessage != null)
							{
								mailMessages.Add(new SPSharingEmailHelper.MailMessageData
								{
									MailMessage = mailMessage,
									EmailCulture = cultureInfo,
									IsInternalMail = true,
									FollowLinkLength = num
								});
								mailMessage = null;
							}
						}
						else
						{
							mailMessage.To.Add(text);
						}
					}
				}
				if (emailImproFeatureOn && mailMessage != null)
				{
					if (!string.IsNullOrWhiteSpace(sender.Email) && ccSender)
					{
						mailMessage.CC.Add(sender.Email);
					}
					mailMessages.Add(new SPSharingEmailHelper.MailMessageData
					{
						MailMessage = mailMessage,
						EmailCulture = defaultWebCulture,
						IsInternalMail = true,
						FollowLinkLength = num
					});
				}
			}
		}

		// Token: 0x060137AF RID: 79791 RVA: 0x00786560 File Offset: 0x00784760
		private static MailMessage ConstructLocalizedMailMessageObsolete(SPWeb web, string customMessage, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string delveUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, string sharingDelveLinkResource, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, string mailToEmailAddress, CultureInfo emailCulture, bool isSiteShare)
		{
			string text;
			string text2;
			string text3;
			if (!subjectDict.ContainsKey(emailCulture))
			{
				text = SPSharingEmailHelper.GetSharingEmailDescriptionHtmlObsolete(emailCulture, displayPreviewImage, directUrl, followUrl, anonymousUrl, delveUrl, sharingDirectLinkResource, sharingFollowLinkResource, itemDirectLinkText, sharingDelveLinkResource, sender.Name);
				text2 = SPSharingEmailHelper.GetSharingEmailCustomMessageHtml(emailCulture, customMessage, sharingDefaultMessageResource, senderFullName, false);
				text3 = SPSharingEmailHelper.GetSharingEmailSubject(emailCulture, senderFullName, itemTitle, isSiteShare);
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
			return SPMailMessageHelper.GetSocialNotificationMailMessage(web, sender.Email, sender.Name, true, mailToEmailAddress, emailCulture, text3, sidebarHtml, text, text2, embeddedAttachments, null);
		}

		// Token: 0x060137B0 RID: 79792 RVA: 0x00786614 File Offset: 0x00784814
		private static MailMessage ConstructLocalizedMailMessage(SPWeb web, string customMessage, string anonymousUrl, SPUser sender, string senderFullName, string itemTitle, string itemDirectLinkText, string directUrl, string followUrl, string sharingDefaultMessageResource, string sharingDirectLinkResource, string sharingFollowLinkResource, List<EmbeddedAttachment> embeddedAttachments, bool displayPreviewImage, string sidebarHtml, Dictionary<CultureInfo, string> subjectDict, Dictionary<CultureInfo, string> descriptionHtmlDict, Dictionary<CultureInfo, string> customMessageHtmlDict, string mailToEmailAddress, CultureInfo emailCulture, bool isSiteShare, out int followLinkLength)
		{
			followLinkLength = 0;
			string text;
			string text2;
			string text3;
			if (!subjectDict.ContainsKey(emailCulture))
			{
				text = SPSharingEmailHelper.GetSharingEmailDescriptionHtml(emailCulture, displayPreviewImage, directUrl, followUrl, anonymousUrl, sharingDirectLinkResource, sharingFollowLinkResource, itemDirectLinkText, out followLinkLength);
				text2 = SPSharingEmailHelper.GetSharingEmailCustomMessageHtml(emailCulture, customMessage, sharingDefaultMessageResource, senderFullName, false);
				text3 = SPSharingEmailHelper.GetSharingEmailSubject(emailCulture, senderFullName, itemTitle, isSiteShare);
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
			return SPMailMessageHelper.GetSocialNotificationMailMessage(web, sender.Email, sender.Name, true, mailToEmailAddress, emailCulture, text3, sidebarHtml, text, text2, embeddedAttachments, null);
		}

		// Token: 0x060137B1 RID: 79793 RVA: 0x007866C4 File Offset: 0x007848C4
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
				ULS.SendTraceTag(7475873U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper.IsUseEwsForAccessRequestsEmail: Returning true - the UseEwsForAccessRequestsEmail flight is enabled.");
			}
			return flag;
		}

		// Token: 0x060137B2 RID: 79794 RVA: 0x0078672C File Offset: 0x0078492C
		internal static bool SendAccessRequestsEmail(SPCachedItemEventProperties eventProperties, SPUser sender, string message, SPUser recipient, string recipientEmailAddress, string strSubject, string body, string messageCardstr = null)
		{
			ULS.SendTraceTag(7094608U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: Start");
			SPWeb web = eventProperties.Web;
			CultureInfo bestMatchCultureInfoForUser = SPMailMessageHelper.GetBestMatchCultureInfoForUser(web, recipient);
			StringBuilder stringBuilder = new StringBuilder();
			SPSharingEmailHelper.AppendResourceLinkHtml(bestMatchCultureInfoForUser, body, stringBuilder);
			List<EmbeddedAttachment> list = new List<EmbeddedAttachment>();
			string text = string.Empty;
			string empty = string.Empty;
			if (sender != null)
			{
				SPSharingEmailHelper.GetSenderInfo(eventProperties.SenderInfo, web, sender, out text, out empty);
			}
			else
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_EmailOwnerDefaultName", new object[0]);
				eventProperties.CacheSenderInfo(text, null);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("recipient.Email: " + ((recipient == null) ? "recipient is null" : ("<name>" + recipient.Email + "</name>")));
			stringBuilder2.Append(", recipientEmailAddress: <name>" + recipientEmailAddress + "</name>");
			stringBuilder2.Append(", sender.Email: " + ((sender == null) ? "sender is null" : ("<name>" + sender.Email + "</name>")));
			stringBuilder2.Append(", senderName: <name>" + text + "</name>");
			stringBuilder2.Append(", emailCulture: " + bestMatchCultureInfoForUser.Name);
			stringBuilder2.Append(", subject: <name>" + strSubject + "</name>");
			ULS.SendTraceTag(7094609U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: {0}", new object[] { stringBuilder2.ToString() });
			using (Stream stream = SPMailMessageHelper.AddImageAttachmentFromContentDatabase(empty, SPSharingEmailHelper.SENDER_PICTURE_CONTENT_ID, list))
			{
				string text2 = string.Empty;
				if (stream != null)
				{
					text2 = SPSharingEmailHelper.GetSharingEmailSidebarHtml(true);
				}
				string sharingEmailCustomMessageHtml = SPSharingEmailHelper.GetSharingEmailCustomMessageHtml(bestMatchCultureInfoForUser, message, string.Empty, text, !string.IsNullOrWhiteSpace(messageCardstr));
				string text3 = ((sender != null) ? sender.Email : string.Empty);
				MailMessage socialNotificationMailMessage = SPMailMessageHelper.GetSocialNotificationMailMessage(web, text3, text, true, (recipient == null) ? recipientEmailAddress : recipient.Email, bestMatchCultureInfoForUser, strSubject, text2, stringBuilder.ToString(), sharingEmailCustomMessageHtml, list, messageCardstr);
				if (socialNotificationMailMessage != null)
				{
					bool flag = false;
					bool flag2 = false;
					SPUserToken spuserToken = null;
					SPUserInfo? spuserInfo = null;
					if (sender != null && sender.UserToken != null && SPSharingEmailHelper.IsUseEwsForAccessRequestsEmailEnabled())
					{
						spuserToken = sender.UserToken;
						spuserInfo = new SPUserInfo?(new SPUserInfo
						{
							LoginName = sender.LoginName,
							Name = sender.Name,
							Email = sender.Email,
							Notes = sender.Notes
						});
						flag2 = true;
						flag = true;
					}
					ULS.SendTraceTag(7094610U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: Attempting to send email to '{0}'", new object[] { socialNotificationMailMessage.To.ToString() });
					using (SPSmtpClient spsmtpClient = new SPSmtpClient(web.Site))
					{
						SPSmtpClient.EmailStatusCode emailStatusCode = SPSmtpClient.EmailStatusCode.Undefined;
						ULS.SendTraceTag(7094611U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper.SendAccessRequestsEmail: Sending email to '{0}'", new object[] { socialNotificationMailMessage.To.ToString() });
						if (!SPMailMessageHelper.TrySendMailMessage(spsmtpClient, socialNotificationMailMessage, out emailStatusCode, spuserToken, spuserInfo, flag, flag2, null))
						{
							ULS.SendTraceTag(7094612U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SPSharingEmailHelper.SendAccessRequestsEmail: Failed to send email to '{0}'", new object[] { socialNotificationMailMessage.To.ToString() });
							return false;
						}
						goto IL_0349;
					}
				}
				ULS.SendTraceTag(7094613U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper.SendAccessRequestsEmail: mailMessage is null");
				IL_0349:;
			}
			return true;
		}

		// Token: 0x060137B3 RID: 79795 RVA: 0x00786AC8 File Offset: 0x00784CC8
		internal static bool ReturnInvitationLinkFeatureEnabled()
		{
			bool flag = false;
			try
			{
				VariantConfigurationSnapshot globalSnapshot;
				IExpFeatureToggle expFeature;
				if ((globalSnapshot = VariantConfiguration.GetGlobalSnapshot()) == null)
				{
					ULS.SendTraceTag(7094614U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Couldn't get snapshot for global context.");
				}
				else if ((expFeature = globalSnapshot.GetExpFeature<IExpFeatureToggle>(ExpFeatureId.GuestReturnInvitationLink, new KeyValuePair<string, string>[0])) == null)
				{
					ULS.SendTraceTag(7094615U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Couldn't get feature toggle. FeatureID: '{0}'", new object[] { ExpFeatureId.GuestReturnInvitationLink });
				}
				else
				{
					flag = expFeature.Enabled;
					ULS.SendTraceTag(7094616U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Got feature toggle. Toggle: '{0}'", new object[] { flag });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094617U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Exception getting variant configuration snapshot. Exception: '{0}'.", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x060137B4 RID: 79796 RVA: 0x00786BB0 File Offset: 0x00784DB0
		internal static void GetDelveLinkHtmlObsolete(string delveUrl, string senderName, string sharingDelveLinkResource, CultureInfo emailCulture, StringBuilder descriptionBuilder)
		{
			if (!string.IsNullOrEmpty(delveUrl) && !string.IsNullOrEmpty(sharingDelveLinkResource))
			{
				descriptionBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
				string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					SPHttpUtility.UrlPathEncode(delveUrl, true, false),
					senderName
				});
				descriptionBuilder.Append(SPResource.GetString(emailCulture, sharingDelveLinkResource, new object[] { text }));
				descriptionBuilder.Append("</div>");
			}
		}

		// Token: 0x060137B5 RID: 79797 RVA: 0x00786C68 File Offset: 0x00784E68
		internal static string GetDelveLinkHtml(string delveUrl, string senderName, string sharingDelveLinkResource, CultureInfo emailCulture)
		{
			if (!string.IsNullOrEmpty(delveUrl) && !string.IsNullOrEmpty(sharingDelveLinkResource))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
				string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					SPHttpUtility.UrlPathEncode(delveUrl, true, false),
					senderName
				});
				stringBuilder.Append(SPResource.GetString(emailCulture, sharingDelveLinkResource, new object[] { text }));
				stringBuilder.Append("</div>");
				return stringBuilder.ToString();
			}
			return string.Empty;
		}

		// Token: 0x060137B6 RID: 79798 RVA: 0x00786DCC File Offset: 0x00784FCC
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
				SPSharingEmailHelper.GetSenderInfoCore(web, user, out senderFullName, out senderPictureUrl);
			}
			else
			{
				string senderFullNameAsSytem = null;
				string senderPictureUrlAsSystem = null;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite spsite = new SPSite(web.Site.ID))
					{
						using (SPWeb spweb = spsite.OpenWeb(web.ID))
						{
							SPSharingEmailHelper.GetSenderInfoCore(spweb, user, out senderFullNameAsSytem, out senderPictureUrlAsSystem);
						}
					}
				});
				senderFullName = senderFullNameAsSytem;
				senderPictureUrl = senderPictureUrlAsSystem;
			}
			if (senderInfo != null)
			{
				senderInfo.CacheSenderInfo(senderFullName, senderPictureUrl);
			}
		}

		// Token: 0x060137B7 RID: 79799 RVA: 0x00786E80 File Offset: 0x00785080
		private static void GetSenderInfoCore(SPWeb web, SPUser user, out string senderFullName, out string senderPictureUrl)
		{
			senderFullName = string.Empty;
			senderPictureUrl = string.Empty;
			SPListItem itemById = web.SiteUserInfoList.GetItemById(user.ID);
			string text;
			string text2;
			string text3;
			bool flag;
			bool flag2;
			SPObjectSharingInformation.GetUserInfoDetails(user, itemById, out senderFullName, out senderPictureUrl, out text, out text2, out text3, out flag, out flag2);
		}

		// Token: 0x060137B8 RID: 79800 RVA: 0x00786EC0 File Offset: 0x007850C0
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
			SPWeb spweb;
			if (objRequested == null)
			{
				spweb = web;
			}
			else
			{
				spweb = objRequested as SPWeb;
			}
			SPList splist = objRequested as SPList;
			SPListItem splistItem = objRequested as SPListItem;
			if (spweb != null)
			{
				itemTitle = spweb.Title;
				itemDirectLinkText = spweb.Title;
				directUrl = spweb.Url;
				sharingDefaultMessageResource = "SharingDefaultMessageSite";
				sharingDirectLinkResource = "SharingLinkDirect";
				isSiteShare = true;
				if (SPUtility.IsEmailFollowLinkEnabled(spweb))
				{
					sharingFollowLinkResource = "SharingLinkFollowSiteContent";
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.FollowSiteQuery, "1");
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.SiteNameQuery, itemDirectLinkText);
					return;
				}
			}
			else if (splist != null)
			{
				Uri uri = null;
				SPAccessRequestsUtility.GetListTitleAndUri(web, splist, out itemTitle, out itemDirectLinkText, out uri);
				directUrl = ((uri != null) ? SPHttpUtility.UrlPathDecode(uri.AbsoluteUri, true) : null);
				sharingDirectLinkResource = "SharingLinkDirect";
				if (splist.BaseType == SPBaseType.DocumentLibrary)
				{
					sharingDefaultMessageResource = "SharingDefaultMessageDocumentLibrary";
					return;
				}
				sharingDefaultMessageResource = "SharingDefaultMessageList";
				return;
			}
			else if (splistItem != null)
			{
				if (splistItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
				{
					Uri uri2 = null;
					Uri uri3 = null;
					SPAccessRequestsUtility.GetItemTitleAndUri(web, splistItem, out itemTitle, out itemDirectLinkText, out uri2, out uri3, false);
					directUrl = ((uri2 != null) ? SPHttpUtility.UrlPathDecode(uri2.AbsoluteUri, true) : null);
					previewUrl = ((uri3 != null) ? SPHttpUtility.UrlPathDecode(uri3.AbsoluteUri, true) : null);
					if (splistItem.Folder != null)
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
								followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountSiteId", splistItem.ParentList.ParentWeb.Site.ID);
								followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountWebId", splistItem.ParentList.ParentWeb.ID);
								followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemUniqueId", splistItem.UniqueId);
								followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemTitle", itemDirectLinkText);
								return;
							}
						}
					}
					else
					{
						sharingDefaultMessageResource = "SharingDefaultMessageDocument";
						sharingDirectLinkResource = "SharingLinkDocumentDirect";
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport) || OfficeGraphUtil.IsDocumentSharingEnabledWithDelveLink)
						{
							using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-Total", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
							{
								string mySiteHostUrl2 = MySiteUtility.GetMySiteHostUrl();
								Guid guid = Guid.NewGuid();
								if (!string.IsNullOrWhiteSpace(mySiteHostUrl2))
								{
									string text = SPUrlUtility.CombineUrl(mySiteHostUrl2, SPUtility.ContextLayoutsFolder);
									delveUrl = SPSharingEmailHelper.GenerateMyDelveUrlObsolete(text, senderUser.SipAddress, guid);
									sharingDelveLinkResource = "SharingLinkRelatedDelveUser";
									ULS.SendTraceTag(8777931U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with delve document footer : {0}", new object[] { guid.ToString() });
								}
								else
								{
									ULS.SendTraceTag(8777932U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Sharing a document delve document footer failed due to not being able to determine mySiteHostUrl : {0}", new object[] { guid.ToString() });
									SPReliabilityMonitorBase.WriteFailureTag(8777933U, "Sharing a document delve document footer failed due to not being able to determine mySiteHostUrl", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
								}
							}
						}
						if (string.IsNullOrEmpty(delveUrl) && SPUtility.IsEmailFollowLinkEnabled(splistItem.ParentList.ParentWeb))
						{
							sharingFollowLinkResource = "SharingLinkFollowDocContent";
							followUrl = splistItem.ParentList.ParentWeb.Site.MakeFullUrl(splistItem.ParentList.DefaultViewUrl);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.FollowDocQuery, "1");
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.ItemIDQuery, splistItem.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.ListIDQuery, splistItem.ParentList.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.DocNameQuery, itemDirectLinkText);
							ULS.SendTraceTag(7094621U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with follow document footer");
							return;
						}
					}
				}
				else
				{
					itemTitle = splistItem.Title;
					itemDirectLinkText = splistItem.Title;
					Uri listItemUri = SPSharingEmailHelper.GetListItemUri(web, splistItem);
					directUrl = ((listItemUri != null) ? SPHttpUtility.UrlPathDecode(listItemUri.AbsoluteUri, true) : null);
					sharingDefaultMessageResource = "SharingDefaultMessageListItem";
					sharingDirectLinkResource = "SharingLinkDirect";
				}
			}
		}

		// Token: 0x060137B9 RID: 79801 RVA: 0x0078737C File Offset: 0x0078557C
		private static void GetNotificationMessageComponents(SPWeb web, SPSecurableObject objRequested, out string itemTitle, out string itemDirectLinkText, out string directUrl, out string followUrl, out string previewUrl, out string sharingDefaultMessageResource, out string sharingDirectLinkResource, out string sharingFollowLinkResource, out bool isSiteShare, out bool useFollowOrDelveFooter, string resourceLinkToUse = null)
		{
			SPSharingEmailHelper.GetNotificationMessageComponents(web, objRequested, SPSharingEmailTemplateVersion.V1, out itemTitle, out itemDirectLinkText, out directUrl, out followUrl, out previewUrl, out sharingDefaultMessageResource, out sharingDirectLinkResource, out sharingFollowLinkResource, out isSiteShare, out useFollowOrDelveFooter, resourceLinkToUse, null);
		}

		// Token: 0x060137BA RID: 79802 RVA: 0x007873A8 File Offset: 0x007855A8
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
			SPWeb spweb;
			if (objRequested == null)
			{
				spweb = web;
			}
			else
			{
				spweb = objRequested as SPWeb;
			}
			SPList splist = objRequested as SPList;
			SPListItem splistItem = objRequested as SPListItem;
			string text = (flag2 ? clickThroughId : Guid.NewGuid().ToString("N"));
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DirectUrlEmailQS:Guid", text);
			dictionary.Add("DirectUrlEmailQS:TemplateVersion", emailTemplateVersion);
			dictionary.Add("DirectUrlEmailQS:ResourceLink", flag.ToString());
			if (spweb != null)
			{
				itemTitle = spweb.Title;
				itemDirectLinkText = spweb.Title;
				directUrl = (flag ? resourceLinkToUse : SPHttpUtility.UrlPathEncode(spweb.Url, true, false));
				sharingDefaultMessageResource = "SharingDefaultMessageSite";
				sharingDirectLinkResource = "SharingLinkDirect";
				isSiteShare = true;
				if (SPUtility.IsEmailFollowLinkEnabled(spweb))
				{
					sharingFollowLinkResource = "SharingLinkFollowSiteContent";
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.FollowSiteQuery, "1");
					followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.SiteNameQuery, itemDirectLinkText);
				}
				directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.DirectUrlEmailQS, SPSharingEmailHelper.DirectUrlEmailQS_Web + ":" + text);
				dictionary.Add("DirectUrlEmailQS:Web", spweb.ID);
				SPReliabilityMonitorBase.WriteUsageTag(17889353U, "DirectUrlEmailQS:Web", null, default(Guid), dictionary, null);
				return;
			}
			if (splist == null)
			{
				if (splistItem != null)
				{
					if (splistItem.ParentList.BaseType == SPBaseType.DocumentLibrary)
					{
						Uri uri = null;
						Uri uri2 = null;
						SPAccessRequestsUtility.GetItemTitleAndUri(web, splistItem, out itemTitle, out itemDirectLinkText, out uri, out uri2, false);
						directUrl = ((uri != null) ? uri.AbsoluteUri : null);
						directUrl = SPSharingEmailHelper.ConvertUrlFormatIfNecessary(directUrl, splistItem, true);
						previewUrl = ((uri2 != null) ? uri2.AbsoluteUri : null);
						if (flag)
						{
							directUrl = resourceLinkToUse;
						}
						if (splistItem.Folder != null)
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
									followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountSiteId", splistItem.ParentList.ParentWeb.Site.ID);
									followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountWebId", splistItem.ParentList.ParentWeb.ID);
									followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemUniqueId", splistItem.UniqueId);
									followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, "MountItemTitle", itemDirectLinkText);
									followUrl = SPHttpUtility.UrlPathEncode(followUrl, true, false);
								}
							}
							directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.DirectUrlEmailQS, SPSharingEmailHelper.DirectUrlEmailQS_Folder + ":" + text);
							dictionary.Add("DirectUrlEmailQS:Folder", splistItem.Folder.UniqueId);
							SPReliabilityMonitorBase.WriteUsageTag(17889356U, "DirectUrlEmailQS:Folder", null, default(Guid), dictionary, null);
							return;
						}
						if (!flag && SPSharingUtility.ShouldUseDownloadUrl(splistItem))
						{
							directUrl = splistItem.DownloadUrl.AbsoluteUri;
						}
						sharingDefaultMessageResource = "SharingDefaultMessageDocument";
						sharingDirectLinkResource = "SharingLinkDocumentDirect";
						useFollowOrDelveFooter = true;
						if (SPUtility.IsEmailFollowLinkEnabled(splistItem.ParentList.ParentWeb))
						{
							sharingFollowLinkResource = "SharingLinkFollowDocContent";
							followUrl = splistItem.ParentList.ParentWeb.Site.MakeFullUrl(splistItem.ParentList.DefaultViewUrl);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.FollowDocQuery, "1");
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.ItemIDQuery, splistItem.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.ListIDQuery, splistItem.ParentList.ID);
							followUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(followUrl, SPSharingEmailHelper.DocNameQuery, itemDirectLinkText);
							followUrl = SPHttpUtility.UrlPathEncode(followUrl, true, false);
							ULS.SendTraceTag(8777934U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Sharing a document with follow/Delve document footer");
						}
						directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.DirectUrlEmailQS, SPSharingEmailHelper.DirectUrlEmailQS_Document + ":" + text);
						dictionary.Add("DirectUrlEmailQS:Document", splistItem.File.UniqueId);
						SPReliabilityMonitorBase.WriteUsageTag(17889357U, "DirectUrlEmailQS:Document", null, default(Guid), dictionary, null);
						return;
					}
					else
					{
						if (!string.IsNullOrEmpty(splistItem.Title))
						{
							itemTitle = splistItem.Title;
							itemDirectLinkText = splistItem.Title;
						}
						else
						{
							itemTitle = splistItem.Url;
							itemDirectLinkText = splistItem.Url;
						}
						if (flag)
						{
							directUrl = resourceLinkToUse;
						}
						else
						{
							Uri listItemUri = SPSharingEmailHelper.GetListItemUri(web, splistItem);
							directUrl = ((listItemUri != null) ? listItemUri.AbsoluteUri : null);
						}
						sharingDefaultMessageResource = "SharingDefaultMessageListItem";
						sharingDirectLinkResource = "SharingLinkDirect";
						directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.DirectUrlEmailQS, SPSharingEmailHelper.DirectUrlEmailQS_ListItem + ":" + text);
						dictionary.Add("DirectUrlEmailQS:ListItem", splistItem.UniqueId);
						SPReliabilityMonitorBase.WriteUsageTag(17889358U, "DirectUrlEmailQS:ListItem", null, default(Guid), dictionary, null);
					}
				}
				return;
			}
			Uri uri3 = null;
			SPAccessRequestsUtility.GetListTitleAndUri(web, splist, out itemTitle, out itemDirectLinkText, out uri3);
			directUrl = ((uri3 != null) ? uri3.AbsoluteUri : null);
			if (flag)
			{
				directUrl = resourceLinkToUse;
			}
			sharingDirectLinkResource = "SharingLinkDirect";
			if (splist.BaseType == SPBaseType.DocumentLibrary)
			{
				sharingDefaultMessageResource = "SharingDefaultMessageDocumentLibrary";
				directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.DirectUrlEmailQS, SPSharingEmailHelper.DirectUrlEmailQS_DocLib + ":" + text);
				dictionary.Add("DirectUrlEmailQS:DocLib", splist.ID);
				SPReliabilityMonitorBase.WriteUsageTag(17889354U, "DirectUrlEmailQS:DocLib", null, default(Guid), dictionary, null);
				return;
			}
			sharingDefaultMessageResource = "SharingDefaultMessageList";
			directUrl = SPUtilityInternal.AppendQueryStringParameterToUrl(directUrl, SPSharingEmailHelper.DirectUrlEmailQS, SPSharingEmailHelper.DirectUrlEmailQS_List + ":" + text);
			dictionary.Add("DirectUrlEmailQS:List", splist.ID);
			SPReliabilityMonitorBase.WriteUsageTag(17889355U, "DirectUrlEmailQS:List", null, default(Guid), dictionary, null);
		}

		// Token: 0x060137BB RID: 79803 RVA: 0x00787A40 File Offset: 0x00785C40
		internal static string GenerateMyDelveUrlObsolete(string mySiteLayoutUrl, string email, Guid sharingClickTrackingGuid)
		{
			string text3;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper-GenerateMyDelveUrl", TaggingUtilities.ReserveTag(8261794U), TaggingUtilities.ReserveTag(8261795U), TaggingUtilities.ReserveTag(8261824U), SPLogType.Engagement, null))
			{
				string text = SPUrlUtility.CombineUrl(mySiteLayoutUrl, "me.aspx");
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DelveAadObjectSupport))
				{
					try
					{
						using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-AadParameter", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							string text2 = SPSharingEmailHelper.GenerateAadBasedDelveUrlObsolete(text, sharingClickTrackingGuid);
							spreliabilityMonitor.Success(null);
							return text2;
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8261825U), ex, null);
						return "";
					}
				}
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "p", email);
				spreliabilityMonitor.Success(null);
				text3 = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "origin", sharingClickTrackingGuid.ToString());
			}
			return text3;
		}

		// Token: 0x060137BC RID: 79804 RVA: 0x00787B4C File Offset: 0x00785D4C
		internal static string GenerateMyDelveUrl(string mySiteLayoutUrl, Guid sharingClickTrackingGuid, HttpWebRequest aadHttpWebRequest, DelegateControl dc, bool isAadObjectSupportEnabled, string userName, Guid tenantId, bool availabilityCheckOff = false)
		{
			string text3;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingEmailHelper-GenerateMyDelveUrl", TaggingUtilities.ReserveTag(8777935U), TaggingUtilities.ReserveTag(8777936U), TaggingUtilities.ReserveTag(8777937U), SPLogType.Engagement, null))
			{
				string text = SPUrlUtility.CombineUrl(mySiteLayoutUrl, "me.aspx");
				if (isAadObjectSupportEnabled)
				{
					try
					{
						using (new SPMonitoredScope("SPSharingEmailHelper-GenerateMyDelveUrl-AadParameter", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
						{
							string text2 = SPSharingEmailHelper.GenerateAadBasedDelveUrl(text, sharingClickTrackingGuid, aadHttpWebRequest, dc, userName, tenantId, availabilityCheckOff);
							spreliabilityMonitor.Success(null);
							return text2;
						}
					}
					catch (Exception ex)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8777938U), ex, null);
						return "";
					}
				}
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "p", userName);
				text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "v", "work");
				spreliabilityMonitor.Success(null);
				text3 = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "origin", sharingClickTrackingGuid.ToString());
			}
			return text3;
		}

		// Token: 0x060137BD RID: 79805 RVA: 0x00787C64 File Offset: 0x00785E64
		private static string GenerateAadBasedDelveUrlObsolete(string delvePageUrl, Guid sharingClickTrackingGuid)
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = "SharingEmailDelveLinkGeneratorControl";
			ULS.SendTraceTag(8261826U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper - Calling SharingEmailDelveLinkGenerator delegate control");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DelvePageUrl", delvePageUrl);
			dictionary.Add("TrackingGuid", sharingClickTrackingGuid);
			delegateControl.CreateChildControlsInternal();
			delegateControl.CallFormInitForChildren(dictionary);
			return (string)dictionary["ResultUrl"];
		}

		// Token: 0x060137BE RID: 79806 RVA: 0x00787CD8 File Offset: 0x00785ED8
		private static string GenerateAadBasedDelveUrl(string delvePageUrl, Guid sharingClickTrackingGuid, HttpWebRequest aadHttpWebRequest, DelegateControl dc, string userName, Guid tenantId, bool availabilityCheckOff)
		{
			ULS.SendTraceTag(8777939U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingEmailHelper - Calling SharingEmailDelveLinkGenerator delegate control");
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

		// Token: 0x060137BF RID: 79807 RVA: 0x00787D78 File Offset: 0x00785F78
		internal static Uri GetListItemUri(SPWeb web, SPListItem item)
		{
			string text;
			string text2;
			Uri uri;
			Uri uri2;
			SPAccessRequestsUtility.GetListItemTitleAndUri(web, item, out text, out text2, out uri, out uri2, false);
			return uri;
		}

		// Token: 0x060137C0 RID: 79808 RVA: 0x00787D96 File Offset: 0x00785F96
		internal static ShareActivityEvent GetShareActivityEventInternal(SPWeb web, SPListItem sharedItem, string redeemableUrl, bool isPasswordProtected)
		{
			return SPSharingEmailHelper.GetShareActivityEvent(web, sharedItem, redeemableUrl, isPasswordProtected, null);
		}

		// Token: 0x060137C1 RID: 79809 RVA: 0x00787DA4 File Offset: 0x00785FA4
		private static string GetSharingEmailSubjectForAccessRequest(string objRequestedTitle, string reqByDisplayName, SPWeb web)
		{
			CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
			return SPResource.GetString(accessRequestEmailCulture, "AccReq_EmailSubjectToOwner", new object[] { reqByDisplayName, objRequestedTitle });
		}

		// Token: 0x060137C2 RID: 79810 RVA: 0x00787DD4 File Offset: 0x00785FD4
		private static string GetSharingEmailSubject(CultureInfo emailCulture, string senderFullName, string itemTitle, bool isSiteShare)
		{
			if (!isSiteShare)
			{
				return SPResource.GetString(emailCulture, "SharingSubjectDocument", new object[] { senderFullName, itemTitle });
			}
			return SPResource.GetString(emailCulture, "SharingSubjectSite", new object[] { senderFullName, itemTitle });
		}

		// Token: 0x060137C3 RID: 79811 RVA: 0x00787E1C File Offset: 0x0078601C
		private static string GetSharingEmailSidebarHtml(bool displaySenderPicture)
		{
			string text = string.Empty;
			if (displaySenderPicture)
			{
				text = string.Format(CultureInfo.InvariantCulture, "<img src=\"cid:{0}\" width=\"96\" />", new object[] { SPSharingEmailHelper.SENDER_PICTURE_CONTENT_ID });
			}
			return text;
		}

		// Token: 0x060137C4 RID: 79812 RVA: 0x00787E54 File Offset: 0x00786054
		private static string GetSharingEmailDescriptionHtmlObsolete(CultureInfo emailCulture, bool displayPreviewImage, string directUrl, string followUrl, string anonymousUrl, string delveUrl, string sharingDirectLinkResource, string sharingFollowLinkResource, string itemDirectLinkText, string sharingDelveLinkResource, string senderName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table border=\"0\" cellpadding=\"0\" cellspacing=\"0\" dir=\"{0}\"><tr><td align=\"{1}\" valign=\"top\">", SPResource.GetString(emailCulture, "DirectionDirValue", new object[0]), SPResource.GetString(emailCulture, "AlignLeft", new object[0]));
			if (displayPreviewImage)
			{
				stringBuilder.Append("<div style=\"margin-right: 16px;\">");
				stringBuilder.AppendFormat("<img src=\"cid:{0}\" width=\"144\" style=\"box-shadow: 0px 0px 6px #7f7f7f;\" />", SPSharingEmailHelper.DOCUMENT_PREVIEW_CONTENT_ID);
				stringBuilder.Append("</div>");
				stringBuilder.AppendFormat("</td><td align=\"{0}\" valign=\"top\">", SPResource.GetString(emailCulture, "AlignLeft", new object[0]));
			}
			if (!string.IsNullOrEmpty(anonymousUrl))
			{
				stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + "; margin-bottom: 22px\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
				string text = SPHttpUtility.UrlPathEncode(anonymousUrl, true, false);
				stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkDocumentAnonymous", new object[] { text }));
				stringBuilder.Append("</div>");
			}
			else
			{
				string text2 = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					SPHttpUtility.UrlPathEncode(directUrl, false),
					SPHttpUtility.HtmlEncode(itemDirectLinkText)
				});
				SPSharingEmailHelper.AppendResourceLinkHtml(emailCulture, SPResource.GetString(emailCulture, sharingDirectLinkResource, new object[] { text2 }), stringBuilder);
				stringBuilder.Append("</div>");
				if (!string.IsNullOrEmpty(anonymousUrl))
				{
					stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + "; margin-bottom: 22px\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
					string text3 = SPHttpUtility.UrlPathEncode(anonymousUrl, true, false);
					stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkDocumentAnonymous", new object[] { text3 }));
					stringBuilder.Append("</div>");
				}
				if (!string.IsNullOrEmpty(followUrl))
				{
					stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
					string text4 = string.Format(emailCulture, "<a href=\"{0}\">", new object[] { SPHttpUtility.UrlPathEncode(followUrl, true, false) });
					stringBuilder.Append(SPResource.GetString(emailCulture, sharingFollowLinkResource, new object[] { text4, "</a>" }));
					stringBuilder.Append("</div>");
				}
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
			{
				stringBuilder.Append("<hr style=\"width:100%;size:2;color:\"" + SPMailMessageHelper.DefaultTextColor + "\" />");
				stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
				string text5 = SPHttpUtility.UrlPathEncode("https://app.adjust.com/7di2ta_rzdzb9_7jl10a", true, false);
				string text6 = string.Format(emailCulture, "<a href=\"{0}\">", new object[] { text5 });
				string text7 = SPHttpUtility.HtmlEncode(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisementAltText", new object[0]));
				string text8 = string.Format(emailCulture, "<a href=\"{0}\"><img src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[]
				{
					text5,
					SPSharingEmailHelper.BRANDING_ID,
					text7
				});
				stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisement", new object[] { text6, "</a>", text8 }));
				stringBuilder.Append("</div>");
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PulseWebOneDriveEmailSharing))
			{
				SPSharingEmailHelper.GetDelveLinkHtmlObsolete(delveUrl, senderName, sharingDelveLinkResource, emailCulture, stringBuilder);
			}
			stringBuilder.Append("</td></tr></table>");
			return stringBuilder.ToString();
		}

		// Token: 0x060137C5 RID: 79813 RVA: 0x0078824C File Offset: 0x0078644C
		private static string GenerateSharePointUpsell(CultureInfo emailCulture)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<hr style=\"width:100%;size:2;color:#B9B9B9;margin-top: 40px;margin-bottom: 6px;\" />");
			string text = string.Format("<span style=\"font-size: 16px; font-family: {0}; color: {1};\" >", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''), SPMailMessageHelper.DefaultTextColor);
			stringBuilder.Append("<table style=\"width:100%;\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\"><tr>");
			string text2 = "https://aka.ms/getspmobile";
			string text3 = "https://aka.ms/getspandroid";
			string text4 = "https://aka.ms/getspios";
			string text5 = "https://aka.ms/getspwindows";
			string text6 = (emailCulture.TextInfo.IsRightToLeft ? "margin-left" : "margin-right");
			string text7 = (emailCulture.TextInfo.IsRightToLeft ? "padding-left" : "padding-right");
			string text8 = (emailCulture.TextInfo.IsRightToLeft ? "right" : "left");
			string text9 = (emailCulture.TextInfo.IsRightToLeft ? "left" : "right");
			string text10 = string.Format(emailCulture, "<td width=\"31\" align=\"{3}\"><div style=\"{2}: 12px;\"><img width=\"31\" height=\"30\" style=\"vertical-align:middle;\" src=\"cid:{0}\" alt=\"{1}\"/></div></td>", new object[]
			{
				SPSharingEmailHelper.SHAREPOINT_LOGO_ID,
				SPResource.GetString(emailCulture, "SharePointLogoAltText", new object[0]),
				text6,
				text8
			});
			string text11 = string.Format(emailCulture, "<td align=\"{3}\" style=\"{2}: 15px;\">{0}<a href=\"{1}\">", new object[] { text, text2, text7, text8 });
			string text12 = string.Format(emailCulture, "</a></span></td>", new object[0]);
			string text13 = string.Format(emailCulture, "<a href=\"{0}\"><img width=\"20\" height=\"22\" style=\"vertical-align:middle\" src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[]
			{
				text3,
				SPSharingEmailHelper.ANDROID_ICON_ID,
				SPResource.GetString(emailCulture, "AndroidIconAltText", new object[0])
			});
			string text14 = string.Format(emailCulture, "<a href=\"{0}\"><img width=\"21\" height=\"27\" style=\"vertical-align:middle\" src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[]
			{
				text4,
				SPSharingEmailHelper.IOS_ICON_ID,
				SPResource.GetString(emailCulture, "iOSIconAltText", new object[0])
			});
			string text15 = string.Format(emailCulture, "<a href=\"{0}\"><img width=\"19\" height=\"22\" style=\"vertical-align:middle\" src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[]
			{
				text5,
				SPSharingEmailHelper.WINDOWS_ICON_ID,
				SPResource.GetString(emailCulture, "WindowsIconAltText", new object[0])
			});
			string text16 = string.Format(emailCulture, "<td align=\"{4}\"><table border=\"0\" cellpadding=\"0\" cellspacing=\"0\"><tr><td><div style=\"{3}: 30px;\">{0}</div></td><td><div style=\"{3}: 30px;\">{1}</div></td><td>{2}</td></tr></table></td>", new object[] { text13, text14, text15, text6, text9 });
			stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkForSharePointNativeAppAdvertisement", new object[] { text10, text11, text12, text16 }));
			stringBuilder.Append("</tr></table>");
			return stringBuilder.ToString();
		}

		// Token: 0x060137C6 RID: 79814 RVA: 0x007884D4 File Offset: 0x007866D4
		private static string GetSharingEmailDescriptionHtml(CultureInfo emailCulture, bool displayPreviewImage, string directUrl, string followUrl, string anonymousUrl, string sharingDirectLinkResource, string sharingFollowLinkResource, string itemDirectLinkText, out int followLinkLength)
		{
			followLinkLength = 0;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<table style=\"width:100%;\" border=\"0\" cellpadding=\"0\" cellspacing=\"0\" dir=\"{0}\"><tr><td align=\"{1}\" valign=\"top\">", SPResource.GetString(emailCulture, "DirectionDirValue", new object[0]), SPResource.GetString(emailCulture, "AlignLeft", new object[0]));
			if (displayPreviewImage)
			{
				stringBuilder.Append("<div style=\"margin-right: 16px;\">");
				stringBuilder.AppendFormat("<img src=\"cid:{0}\" width=\"144\" style=\"box-shadow: 0px 0px 6px #7f7f7f;\" />", SPSharingEmailHelper.DOCUMENT_PREVIEW_CONTENT_ID);
				stringBuilder.Append("</div>");
				stringBuilder.AppendFormat("</td><td align=\"{0}\" valign=\"top\">", SPResource.GetString(emailCulture, "AlignLeft", new object[0]));
			}
			if (!string.IsNullOrEmpty(anonymousUrl))
			{
				string text = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					anonymousUrl,
					SPHttpUtility.HtmlEncode(itemDirectLinkText)
				});
				SPSharingEmailHelper.AppendResourceLinkHtml(emailCulture, SPResource.GetString(emailCulture, sharingDirectLinkResource, new object[] { text }), stringBuilder);
			}
			else
			{
				string text2 = string.Format(emailCulture, "<a href=\"{0}\">{1}</a>", new object[]
				{
					directUrl,
					SPHttpUtility.HtmlEncode(itemDirectLinkText)
				});
				SPSharingEmailHelper.AppendResourceLinkHtml(emailCulture, SPResource.GetString(emailCulture, sharingDirectLinkResource, new object[] { text2 }), stringBuilder);
				if (!string.IsNullOrEmpty(followUrl))
				{
					int length = stringBuilder.Length;
					stringBuilder.AppendFormat("<div id=\"Follow\" style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
					string text3 = string.Format(emailCulture, "<a href=\"{0}\">", new object[] { followUrl });
					stringBuilder.Append(SPResource.GetString(emailCulture, sharingFollowLinkResource, new object[] { text3, "</a>" }));
					stringBuilder.Append("</div>");
					followLinkLength = stringBuilder.Length - length;
				}
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AdvertiseNativeAppsInSharingEmails))
			{
				if (SPKillSwitch.IsActivated(SPSharingEmailHelper.SharePointUpsellKillswitch, "03/29/2017", "GenerateSharePointUpsell"))
				{
					stringBuilder.Append("<hr style=\"width:100%;size:2;color:\"" + SPMailMessageHelper.DefaultTextColor + "\" />");
					stringBuilder.AppendFormat("<div style=\"font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">", SPResource.GetString(emailCulture, "SharingLinkAnonymousFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''));
					string text4 = SPHttpUtility.UrlPathEncode("https://go.microsoft.com/fwlink/?linkid=829262", true, false);
					string text5 = string.Format(emailCulture, "<a href=\"{0}\">", new object[] { text4 });
					string text6 = SPHttpUtility.HtmlEncode(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisementAltText", new object[0]));
					string text7 = string.Format(emailCulture, "<a href=\"{0}\"><img src=\"cid:{1}\" alt=\"{2}\"/></a>", new object[]
					{
						text4,
						SPSharingEmailHelper.BRANDING_ID,
						text6
					});
					stringBuilder.Append(SPResource.GetString(emailCulture, "SharingLinkNativeAppAdvertisement", new object[] { text5, "</a>", text7 }));
					stringBuilder.Append("</div>");
				}
				else
				{
					stringBuilder.Append(SPSharingEmailHelper.GenerateSharePointUpsell(emailCulture));
				}
			}
			stringBuilder.Append("</td></tr></table>");
			return stringBuilder.ToString();
		}

		// Token: 0x060137C7 RID: 79815 RVA: 0x00788814 File Offset: 0x00786A14
		private static void AppendResourceLinkHtml(CultureInfo emailCulture, string linkToStyle, StringBuilder descriptionBuilder)
		{
			string text = "<div style=\"margin-bottom: 8px; font-size: {0}; font-family: {1}; color: " + SPMailMessageHelper.DefaultTextColor + ";\">";
			descriptionBuilder.AppendFormat(text, SPResource.GetString(emailCulture, "SharingLinkDirectFontSize", new object[0]), SPResource.GetString(emailCulture, "SharingLinkDirectFontFamily", new object[0]).Replace('"', '\''));
			descriptionBuilder.Append(linkToStyle);
			descriptionBuilder.Append("</div>");
		}

		// Token: 0x060137C8 RID: 79816 RVA: 0x00788880 File Offset: 0x00786A80
		private static string GetSharingEmailCustomMessageHtml(CultureInfo emailCulture, string customMessage, string sharingDefaultMessageResource, string senderFullName, bool forceHtmlEncode = false)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(customMessage))
			{
				if (forceHtmlEncode)
				{
					text = SPHttpUtility.HtmlEncode(customMessage.Trim());
				}
				else
				{
					text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(customMessage.Trim(), false);
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = SPHttpUtility.HtmlEncode(SPResource.GetString(emailCulture, sharingDefaultMessageResource, new object[] { senderFullName }));
			}
			return text;
		}

		// Token: 0x060137C9 RID: 79817 RVA: 0x007888DC File Offset: 0x00786ADC
		private static string GetBodyForEmailToRequestor(SPListItem request, SPObjectType requestedType, SPWeb web, bool isMessageUpdate, int status)
		{
			string text = string.Empty;
			if (isMessageUpdate)
			{
				string urlToPendingRequestsPage = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PersonalViewOfPermissions);
				text += SPSharingEmailHelper.GetHyperLinkForEmail(urlToPendingRequestsPage, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_PromptForRequestorResponse", new object[0]));
			}
			else if (status == 1)
			{
				string urlFromFieldUrlValueString = SPAccessRequestsUtility.GetUrlFromFieldUrlValueString(request[SPAccessRequestsUtility.FieldIds.RequestedObjectUrl] as string);
				string text2;
				switch (requestedType)
				{
				case SPObjectType.Web:
					text2 = "AccReq_VisitSiteMessage";
					break;
				case SPObjectType.List:
					text2 = "AccReq_VisitListMessage";
					break;
				case SPObjectType.Item:
					text2 = "AccReq_VisitItemMessage";
					break;
				default:
					text2 = "AccReq_VisitSiteMessage";
					break;
				}
				text += SPSharingEmailHelper.GetHyperLinkForEmail(urlFromFieldUrlValueString, SPResource.GetString(CultureInfo.CurrentUICulture, text2, new object[0]));
			}
			else
			{
				string urlToPendingRequestsPage2 = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PersonalViewOfPermissions);
				text += SPSharingEmailHelper.GetHyperLinkForEmail(urlToPendingRequestsPage2, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_RequestAgainMessage", new object[0]));
			}
			return text;
		}

		// Token: 0x060137CA RID: 79818 RVA: 0x007889C8 File Offset: 0x00786BC8
		private static string GetBodyForEmailToSiteOwner(SPWeb web, string requestedObjectUrl)
		{
			string text = string.Empty;
			string urlToPendingRequestsPage = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
			CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
			text += SPSharingEmailHelper.GetHyperLinkForEmail(urlToPendingRequestsPage, SPResource.GetString(accessRequestEmailCulture, "AccReq_PromptForOwnerResponse", new object[0]));
			text += SPSharingEmailHelper.GetBodyForRequestedObjectUrl(accessRequestEmailCulture, requestedObjectUrl);
			if (SPAccessRequestsUtility.ShouldDisplayMembersCanShareAttractUI(web))
			{
				text += SPSharingEmailHelper.GetBodyForMembersCanShareAttractUI(web);
			}
			return text;
		}

		// Token: 0x060137CB RID: 79819 RVA: 0x00788A2C File Offset: 0x00786C2C
		private static string GetBodyForOneClickApprovalEmailToSiteOwner(SPWeb web, string accReqID, string requestedObjectUrl)
		{
			string text = string.Empty;
			string urlToPendingRequestsPage = SPAccessRequestsUtility.GetUrlToPendingRequestsPage(web, SPAccessRequestsUtility.RequestsPageType.PendingRequestsAndInvitations);
			string text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(urlToPendingRequestsPage, SPSharingEmailHelper.ApproveAccessRequestActionQuery, "true");
			string text3 = SPUtilityInternal.AppendQueryStringParameterToUrl(urlToPendingRequestsPage, SPSharingEmailHelper.ApproveAccessRequestActionQuery, "false");
			if (string.IsNullOrEmpty(accReqID))
			{
				text2 = urlToPendingRequestsPage;
				text3 = urlToPendingRequestsPage;
			}
			else
			{
				text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, SPSharingEmailHelper.AccessRequestIDQuery, accReqID);
				text3 = SPUtilityInternal.AppendQueryStringParameterToUrl(text3, SPSharingEmailHelper.AccessRequestIDQuery, accReqID);
			}
			CultureInfo accessRequestEmailCulture = SPSharingEmailHelper.GetAccessRequestEmailCulture(web);
			text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString(accessRequestEmailCulture, "AccReq_AccOrDenyEmailBodyLink", new object[0]), new object[]
			{
				"<a href =\"" + SPHttpUtility.UrlPathEncode(text2, true) + "\">",
				"</a>",
				"<a href =\"" + SPHttpUtility.UrlPathEncode(text3, true) + "\">",
				"</a>"
			});
			text += SPSharingEmailHelper.GetBodyForRequestedObjectUrl(accessRequestEmailCulture, requestedObjectUrl);
			if (SPAccessRequestsUtility.ShouldDisplayMembersCanShareAttractUI(web))
			{
				text += SPSharingEmailHelper.GetBodyForMembersCanShareAttractUI(web);
			}
			return text;
		}

		// Token: 0x060137CC RID: 79820 RVA: 0x00788B34 File Offset: 0x00786D34
		private static string GetBodyForRequestedObjectUrl(CultureInfo culture, string requestedObjectUrl)
		{
			if (string.IsNullOrEmpty(requestedObjectUrl))
			{
				ULS.SendTraceTag(18212609U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Resource URL is null or empty");
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			string text = SPHttpUtility.UrlPathEncode(requestedObjectUrl, false);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<div style=\"font-family: {0}; font-size: {1}; margin-top: 14px\">", new object[]
			{
				SPResource.GetString(culture, "SharingEmailBodyFontFamily", new object[0]).Replace('"', '\''),
				SPResource.GetString(culture, "SharingEmailDescriptionFontSize", new object[0])
			});
			string text2 = string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{0}</a>", new object[] { text });
			stringBuilder.Append(SPResource.GetString(culture, "AccReq_ResourceUrlInEmail", new object[] { text2 }));
			stringBuilder.Append("</div>");
			return stringBuilder.ToString();
		}

		// Token: 0x060137CD RID: 79821 RVA: 0x00788C10 File Offset: 0x00786E10
		private static string GetBodyForMembersCanShareAttractUI(SPWeb web)
		{
			string text = string.Empty;
			string text2 = web.ServerRelativeUrl;
			text2 = SPUrlUtility.CombineUrl(text2, SPUtility.GetLayoutsFolder(web));
			text2 = SPUrlUtility.CombineUrl(text2, "setrqacc.aspx?type=web");
			text2 = SPUtility.GetFullUrl(web.Site, text2);
			text += string.Format(CultureInfo.InvariantCulture, "<div style=\"font-size: {0}; font-family: {1}; color: {2}; margin-top: 16px\">", new object[]
			{
				SPResource.GetString(CultureInfo.CurrentUICulture, "SharingLinkAnonymousFontSize", new object[0]),
				SPResource.GetString(CultureInfo.CurrentUICulture, "SharingLinkAnonymousFontFamily", new object[0]).Replace('"', '\''),
				SPMailMessageHelper.DefaultTextColor
			});
			text += string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_AdvertiseMembersCanShare", new object[0]), new object[]
			{
				"<a href =\"" + SPHttpUtility.UrlPathEncode(text2, true) + "\">",
				"</a>"
			});
			return text + "</div>";
		}

		// Token: 0x060137CE RID: 79822 RVA: 0x00788D0C File Offset: 0x00786F0C
		private static string GetRequestorStatusChangeMessage(string objRequestedTitle, string reqForDisplayName, bool isRequestOnBehalfMode, int status)
		{
			string text = string.Empty;
			if (status == 1)
			{
				if (isRequestOnBehalfMode)
				{
					text = string.Format(CultureInfo.InvariantCulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqOnBehalf_MessageToRequestorOnApproval", new object[0]), new object[] { reqForDisplayName, objRequestedTitle });
				}
				else
				{
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_MessageToRequestorOnApproval", new object[] { objRequestedTitle });
				}
			}
			else if (isRequestOnBehalfMode)
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReqOnBehalf_MessageToRequestorOnDenial", new object[] { objRequestedTitle });
			}
			else
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "AccReq_MessageToRequestorOnDenial", new object[] { objRequestedTitle });
			}
			return text;
		}

		// Token: 0x060137CF RID: 79823 RVA: 0x00788DB8 File Offset: 0x00786FB8
		private static string GetHyperLinkForEmail(string fullUrl, string hyperlinkTitle)
		{
			return string.Concat(new string[]
			{
				"<a href = \"",
				SPHttpUtility.UrlPathEncode(fullUrl, true),
				"\">",
				hyperlinkTitle,
				"</a>"
			});
		}

		// Token: 0x060137D0 RID: 79824 RVA: 0x00788DFA File Offset: 0x00786FFA
		private static void AppendMessageLine(StringBuilder message, string line)
		{
			message.Append(line);
			message.Append("<br />");
		}

		// Token: 0x060137D1 RID: 79825 RVA: 0x00788E10 File Offset: 0x00787010
		private static void LogException(string method, Exception exception)
		{
			ULS.SendTraceTag(7094622U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingEmailHelper." + method + ": " + exception.ToString());
		}

		// Token: 0x060137D2 RID: 79826 RVA: 0x00788E3C File Offset: 0x0078703C
		private static void SendSharePushNotificationToUsers(SPWeb web, SPSecurableObject sharedObject, List<SPUser> resolvedUsers, string redeemableUrl, bool isPasswordProtected)
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
			SPReliabilityMonitor spreliabilityMonitor;
			if (flag)
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25249172U), TaggingUtilities.ReserveTag(25249173U), TaggingUtilities.ReserveTag(25249174U), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest, SPLogType.Engagement, null);
			}
			else
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendSharePushNotificationToUsers", TaggingUtilities.ReserveTag(18358471U), TaggingUtilities.ReserveTag(18358472U), TaggingUtilities.ReserveTag(18358473U), SPLogType.Engagement, null);
			}
			using (spreliabilityMonitor)
			{
				try
				{
					if (web == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358474U), "Web is null.", null);
						return;
					}
					if (web.CurrentUser == null || web.CurrentUser.LoginName == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358475U), "Current user is null on the web.", null);
						return;
					}
					if (resolvedUsers == null || resolvedUsers.Count == 0)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18358476U), "No users or users array is null.", null);
						return;
					}
					SPListItem splistItem = sharedObject as SPListItem;
					if (splistItem == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19399435U), "Shared item is not of type SPListItem.", null);
						return;
					}
					ShareActivityEvent shareActivityEvent = SPSharingEmailHelper.GetShareActivityEvent(web, splistItem, redeemableUrl, isPasswordProtected, null);
					List<ActivityIdentity> list = SPSharingEmailHelper.SpUserListToActivityIdentityList(resolvedUsers);
					if (flag)
					{
						ULS.SendTraceTag(25249175U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Call to SendPushNotificationWithBackgroundRequest");
						if (!NotificationManager.SendPushNotificationWithBackgroundRequest(shareActivityEvent, list, web, CultureInfo.CurrentUICulture, null, null, null))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266396U), "Unexpected failure: SendPushNotificationWithBackgroundRequest returned false.", null);
						}
					}
					else
					{
						NotificationManager.SendPushNotification(shareActivityEvent, list, web);
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x060137D3 RID: 79827 RVA: 0x0078902C File Offset: 0x0078722C
		private static ShareActivityEvent GetShareActivityEvent(SPWeb web, SPListItem sharedItem, string redeemableUrl, bool isPasswordProtected, SharePointIdentity sharer = null)
		{
			string microserviceSharePointTenantId = MicroServiceUtilities.GetMicroserviceSharePointTenantId("notify", null);
			ShareActivityEvent shareActivityEvent = new ShareActivityEvent();
			if (sharer == null)
			{
				bool flag = web.CurrentUser.IsShareByEmailGuestUser | web.CurrentUser.IsShareByLinkGuestUser;
				sharer = new SharePointIdentity
				{
					Email = string.Empty,
					FriendlyName = web.CurrentUser.Name,
					UserType = (flag ? UserType.Guest : UserType.Member),
					IsAnonymous = web.CurrentUser.IsShareByLinkGuestUser,
					ObjectId = string.Empty,
					TenantUrl = string.Empty,
					UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(web.CurrentUser.LoginName)
				};
			}
			sharer.TenantId = microserviceSharePointTenantId;
			shareActivityEvent.Actor = sharer;
			ActivityIdentity activityIdentity = null;
			if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.SetOwnerOfSharedItemKillSwitch, "12/10/2017", "SOX_RichSharing_SetOwnerOfSharedItem"))
			{
				if (web.WebTemplate == "SPSPERS")
				{
					activityIdentity = new SharePointIdentity
					{
						Email = SPSharingEmailHelper.GetSiteOwnerEmail(web),
						FriendlyName = web.Site.Owner.Name,
						UserType = UserType.Member,
						IsAnonymous = false,
						ObjectId = string.Empty,
						TenantId = microserviceSharePointTenantId,
						TenantUrl = string.Empty,
						UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(web.Site.Owner.LoginName)
					};
				}
				else
				{
					object obj = sharedItem[SPBuiltInFieldId.Author];
					if (obj != null)
					{
						SPUser user = new SPFieldUserValue(web, obj.ToString()).User;
						activityIdentity = new SharePointIdentity
						{
							Email = user.Email,
							FriendlyName = user.Name,
							UserType = UserType.Member,
							IsAnonymous = false,
							ObjectId = string.Empty,
							TenantId = microserviceSharePointTenantId,
							TenantUrl = string.Empty,
							UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(user.LoginName)
						};
					}
				}
			}
			else if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushOwnerNotification) && web.WebTemplate == "SPSPERS")
			{
				activityIdentity = new SharePointIdentity
				{
					Email = SPSharingEmailHelper.GetSiteOwnerEmail(web),
					FriendlyName = web.Site.Owner.Name,
					UserType = UserType.Member,
					IsAnonymous = false,
					ObjectId = string.Empty,
					TenantId = microserviceSharePointTenantId,
					TenantUrl = string.Empty,
					UserPrincipalName = SPUtility.EnsureDecodedUserLoginName(web.Site.Owner.LoginName)
				};
			}
			string text = sharedItem.GetValue("File_x0020_Type", false) as string;
			TargetObjectType targetObjectType = TargetObjectType.None;
			StorageItemType storageItemType = StorageItemType.None;
			OfficeItemType officeItemType = OfficeItemType.None;
			if (sharedItem.Folder != null)
			{
				if (!SPSharingEmailHelper.IsOneNoteFile(sharedItem))
				{
					targetObjectType = TargetObjectType.Folder;
					storageItemType = StorageItemType.Folder;
				}
				else
				{
					targetObjectType = TargetObjectType.File;
					storageItemType = StorageItemType.Document;
					officeItemType = OfficeItemType.Onenote;
				}
			}
			else if (sharedItem.File != null)
			{
				targetObjectType = TargetObjectType.File;
				storageItemType = StorageItemType.Document;
				officeItemType = NotificationServiceUtils.GetDocumentOfficeType(text);
			}
			SharepointItem sharepointItem = new SharepointItem();
			sharepointItem.ItemType = storageItemType;
			sharepointItem.OfficeType = officeItemType;
			sharepointItem.Name = sharedItem.Name;
			sharepointItem.Owner = activityIdentity;
			sharepointItem.TenantName = string.Empty;
			sharepointItem.Url = sharedItem.GetValue("EncodedAbsUrl").ToString();
			sharepointItem.LinkUrl = redeemableUrl;
			sharepointItem.WebUrl = sharedItem.Web.Url;
			sharepointItem.UniqueId = sharedItem.UniqueId;
			if (SPKillSwitch.IsActivated(SPSharingEmailHelper.SendRequiresPasswordPropertyKillSwitchId, "3/19/2018", "Send isPasswordProtected property to microservice"))
			{
				sharepointItem.IsPasswordProtectedLink = isPasswordProtected;
			}
			if (!SPKillSwitch.IsActivated(NotificationServiceUtils.SendVroomUrlToNotificationServiceKillswitch, "03/28/2017", "Send item VroomUrl to notification service") && sharedItem.Web != null && sharedItem.Web.Site != null && sharedItem.ParentList != null)
			{
				sharepointItem.VroomUrl = FileServiceHelper.GenerateFileAccessUrl(sharedItem.Web.Site.ServerUrl, sharedItem.Web.Site.ID, sharedItem.Web.ID, sharedItem.ParentList.ID, new Guid?(sharedItem.UniqueId), false);
			}
			sharepointItem.SiteId = sharedItem.Web.Site.ID;
			sharepointItem.WebId = sharedItem.Web.ID;
			shareActivityEvent.Object = sharepointItem;
			shareActivityEvent.TargetType = targetObjectType;
			shareActivityEvent.ItemCount = 1;
			shareActivityEvent.Timestamp = DateTime.UtcNow;
			shareActivityEvent.ActivityId = Guid.NewGuid().ToString();
			return shareActivityEvent;
		}

		// Token: 0x060137D4 RID: 79828 RVA: 0x007894B8 File Offset: 0x007876B8
		internal static List<ActivityIdentity> SpUserListToActivityIdentityList(List<SPUser> resolvedUsers)
		{
			List<ActivityIdentity> list = new List<ActivityIdentity>();
			foreach (SPUser spuser in resolvedUsers)
			{
				string text = SPUtility.EnsureDecodedUserLoginName(spuser.LoginName);
				bool flag = spuser.IsShareByEmailGuestUser | spuser.IsShareByLinkGuestUser;
				list.Add(new SharePointIdentity
				{
					Email = ((spuser.Email == null) ? string.Empty : spuser.Email),
					FriendlyName = spuser.Name,
					UserType = (flag ? UserType.Guest : UserType.Member),
					IsAnonymous = spuser.IsShareByLinkGuestUser,
					ObjectId = string.Empty,
					TenantId = string.Empty,
					TenantUrl = string.Empty,
					UserPrincipalName = text
				});
			}
			return list;
		}

		// Token: 0x060137D5 RID: 79829 RVA: 0x007895A8 File Offset: 0x007877A8
		internal static bool IsOneNoteFile(SPListItem sharedItem)
		{
			string text = sharedItem.GetValue("HTML_x0020_File_x0020_Type", false) as string;
			return text != null && text.StartsWith("Onenote", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060137D6 RID: 79830 RVA: 0x007895F0 File Offset: 0x007877F0
		private static void SendShareNotificationToUsers(SPWeb web, SPListItem sharedItem, List<SPUser> resolvedUsers, List<string> externalEmails, string customMessage, string anonymousRedeemableUrl, string cslOrAnonymousRedeemableUrl, bool isPasswordProtected)
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
			SPReliabilityMonitor spreliabilityMonitor;
			if (flag)
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25249176U), TaggingUtilities.ReserveTag(25249177U), TaggingUtilities.ReserveTag(25249178U), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest, SPLogType.Engagement, null);
			}
			else
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendShareNotificationToUsers", TaggingUtilities.ReserveTag(20324686U), TaggingUtilities.ReserveTag(20324687U), TaggingUtilities.ReserveTag(20324688U), SPLogType.Engagement, null);
			}
			using (spreliabilityMonitor)
			{
				try
				{
					CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
					string redeemableUrl = SPSharingEmailHelper.GetRedeemableUrl(anonymousRedeemableUrl, cslOrAnonymousRedeemableUrl);
					ShareActivityEvent shareActivityEvent = SPSharingEmailHelper.GetShareActivityEvent(web, sharedItem, redeemableUrl, false, null);
					List<string> list = null;
					if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.SendBccEmailsKillSwitchId, "11-06-2017", "Add Bcc list to sharing notification killswitch"))
					{
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.CheckForExternalUsersKillSwitchId, "2/1/2018", "Only send bcc list if external users are present") && (externalEmails == null || externalEmails.Count <= 0))
						{
							if (!resolvedUsers.Any<SPUser>((SPUser user) => user.IsEmailAuthenticationGuestUser || user.IsShareByEmailGuestUser))
							{
								goto IL_0126;
							}
						}
						string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
						if (bccListForEmailSharing != null && bccListForEmailSharing.Length != 0)
						{
							list = bccListForEmailSharing.ToList<string>();
						}
					}
					IL_0126:
					SPSharingEmailDataProvider spsharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, resolvedUsers, externalEmails, null, list, sharedItem, customMessage, currentUICulture, anonymousRedeemableUrl, cslOrAnonymousRedeemableUrl, null);
					spsharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEvent);
					if (flag)
					{
						ULS.SendTraceTag(25249179U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Call to SendPushNotificationWithBackgroundRequest");
						if (!NotificationManager.SendPushNotificationWithBackgroundRequest(shareActivityEvent, spsharingEmailDataProvider.Recipients, web, currentUICulture, null, null, spsharingEmailDataProvider.BccRecipients))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266397U), "Unexpected failure: SendPushNotificationWithBackgroundRequest returned false.", null);
						}
					}
					else
					{
						NotificationManager.SendPushNotification(shareActivityEvent, spsharingEmailDataProvider.Recipients, web, currentUICulture, null, null, spsharingEmailDataProvider.BccRecipients);
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					ULS.SendTraceTag(20324689U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to send sharing email and notification to users. Error: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x060137D7 RID: 79831 RVA: 0x00789840 File Offset: 0x00787A40
		private static void SendShareNotificationToUsers(SPWeb web, SPListItem sharedItem, List<SPUser> resolvedUsers, List<string> externalEmails, string customMessage, SharingLinkInfo sharingLinkInfo, string clickThroughId)
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SendPushNotificationWithBackgroundRequest);
			SPReliabilityMonitor spreliabilityMonitor;
			if (flag)
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendShareNotificationWithBackgroundRequest", TaggingUtilities.ReserveTag(25249180U), TaggingUtilities.ReserveTag(25249181U), TaggingUtilities.ReserveTag(25249182U), SPComponentId.Sharing, SPFeatureId.Sharing_SharingEmail, SPOperationId.Sharing_SharingEmail_SendPushNotificationWithBackgroundRequest, SPLogType.Engagement, null);
			}
			else
			{
				spreliabilityMonitor = new SPReliabilityMonitor("SendShareNotificationToUsers", TaggingUtilities.ReserveTag(24241216U), TaggingUtilities.ReserveTag(24241217U), TaggingUtilities.ReserveTag(24241218U), SPLogType.Engagement, null);
			}
			using (spreliabilityMonitor)
			{
				try
				{
					CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
					string text = string.Empty;
					string text2 = string.Empty;
					bool flag2 = sharingLinkInfo != null && sharingLinkInfo.RequiresPassword;
					ShareActivityEvent shareActivityEvent = SPSharingEmailHelper.GetShareActivityEvent(web, sharedItem, (sharingLinkInfo == null) ? null : sharingLinkInfo.Url, flag2, null);
					List<string> list = null;
					if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.SendBccEmailsKillSwitchId, "11-06-2017", "Add Bcc list to sharing notification killswitch"))
					{
						if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.CheckForExternalUsersKillSwitchId, "2/1/2018", "Only send bcc list if external users are present") && (externalEmails == null || externalEmails.Count <= 0))
						{
							if (!resolvedUsers.Any<SPUser>((SPUser user) => user.IsEmailAuthenticationGuestUser || user.IsShareByEmailGuestUser))
							{
								goto IL_0147;
							}
						}
						string[] bccListForEmailSharing = SendInvitationMailProvider.InvitationMailSenderProxy.GetBccListForEmailSharing();
						if (bccListForEmailSharing != null && bccListForEmailSharing.Length != 0)
						{
							list = bccListForEmailSharing.ToList<string>();
						}
					}
					IL_0147:
					SPSharingEmailDataProvider spsharingEmailDataProvider = new SPSharingEmailDataProvider(web, web.CurrentUser, resolvedUsers, externalEmails, null, list, sharedItem, customMessage, currentUICulture, sharingLinkInfo, clickThroughId);
					spsharingEmailDataProvider.ConfigShareEventForSendingEmail(shareActivityEvent);
					if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.RefactorReminderEmailForCodeReuse, "03/19/2018", "Refactor reminder email for code reuse"))
					{
						string empty = string.Empty;
						if (SPSharingRemindEmailHelper.UpdateClickthroughQueryParameterIfReminderEmailEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, resolvedUsers, externalEmails, out empty, out text, out text2))
						{
							shareActivityEvent.OpenButtonLink = empty;
						}
					}
					else if (SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, resolvedUsers, externalEmails, false))
					{
						try
						{
							Uri uri = new Uri(shareActivityEvent.OpenButtonLink);
							text2 = SPUtility.GetQueryParameterValue(uri, "e");
							shareActivityEvent.OpenButtonLink = SPUtility.UpdateQueryParameterValue(uri, "e", text2 + ":origemail").AbsoluteUri;
							text = SPUtility.UpdateQueryParameterValue(uri, "e", text2 + ":remindemail").AbsoluteUri;
						}
						catch (Exception ex)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36234393U), ex.ToString(), null);
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(25249183U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Call to SendPushNotificationWithBackgroundRequest");
						if (!NotificationManager.SendPushNotificationWithBackgroundRequest(shareActivityEvent, spsharingEmailDataProvider.Recipients, web, currentUICulture, null, null, spsharingEmailDataProvider.BccRecipients))
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25266398U), "Unexpected failure: SendPushNotificationWithBackgroundRequest returned false.", null);
						}
					}
					else
					{
						NotificationManager.SendPushNotification(shareActivityEvent, spsharingEmailDataProvider.Recipients, web, currentUICulture, null, null, spsharingEmailDataProvider.BccRecipients);
					}
					if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.RefactorReminderEmailForCodeReuse, "03/19/2018", "Refactor reminder email for code reuse"))
					{
						SPSharingRemindEmailHelper.AddWorkItemIfReminderEmailEnabled(web, sharedItem, sharingLinkInfo, shareActivityEvent, spsharingEmailDataProvider, resolvedUsers, externalEmails, text, text2, currentUICulture);
					}
					else if (SPSharingRemindEmailHelper.IsRemindEmailExperimentEnabled(web, sharingLinkInfo, shareActivityEvent.OpenButtonLink, resolvedUsers, externalEmails, false))
					{
						try
						{
							string empty2 = string.Empty;
							bool flag3 = false;
							if (SPSharingRemindEmailHelper.RetrieveUserIdForRemindEmailUserEngagement(resolvedUsers, externalEmails, out empty2, out flag3) && text != string.Empty)
							{
								ShareReminderActivityEvent shareReminderActivityEvent = SPSharingRemindEmailHelper.GetShareReminderActivityEvent(shareActivityEvent, SPResource.GetString(currentUICulture, "SharingRemindEmailDefaultMessage", new object[]
								{
									spsharingEmailDataProvider.SenderFullName,
									SPSharingRemindEmailHelper.DaysToSendReminderEmail
								}), text);
								if (shareReminderActivityEvent == null)
								{
									throw new Exception("Fail to convert share event to share remind event");
								}
								ULS.SendTraceTag(36234394U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Try adding work item for sending remind email.");
								SPShareByLinkHelper.LogPerfTimeToULS("Start-AddWorkItemForRemindEmail");
								if (!SPSharingRemindEmailHelper.AddWorkItemForRemindEmail(shareReminderActivityEvent, spsharingEmailDataProvider.Recipients, web, sharedItem, currentUICulture, sharingLinkInfo, empty2, flag3, SPSharingRemindEmailHelper.GetClickThroughIdFromQueryParameterValue(text2)))
								{
									ULS.SendTraceTag(36234395U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to add work item for sending remind email.");
								}
								SPShareByLinkHelper.LogPerfTimeToULS("End-AddWorkItemForRemindEmail");
							}
						}
						catch (Exception ex2)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36234396U), ex2.ToString(), null);
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					ULS.SendTraceTag(24241219U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to send sharing email and notification to users. Error: {0}", new object[] { ex3 });
				}
			}
		}

		// Token: 0x060137D8 RID: 79832 RVA: 0x00789CD8 File Offset: 0x00787ED8
		private static string GetRedeemableUrl(string anonymousRedeemableUrl, string CslOrAnonymousRedeemableUrl)
		{
			if (string.IsNullOrWhiteSpace(anonymousRedeemableUrl))
			{
				return CslOrAnonymousRedeemableUrl;
			}
			return anonymousRedeemableUrl;
		}

		// Token: 0x060137D9 RID: 79833 RVA: 0x00789CE8 File Offset: 0x00787EE8
		private static string ConvertUrlFormatIfNecessary(string directUrl, SPListItem itemRequested, bool encode)
		{
			if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.SuppportShortUrlInEmailSharing, "11/17/2017", "Support short Url for direct link in email sharing"))
			{
				SPFileUrlType fileUrlType = SPFile.GetFileUrlType(directUrl);
				if (fileUrlType == SPFileUrlType.Canonical || fileUrlType == SPFileUrlType.Linking || fileUrlType == SPFileUrlType.Linking2)
				{
					if (encode)
					{
						directUrl = UrlConvertHelper.ConvertSharingLinkUrlFormat(new Uri(directUrl), itemRequested).AbsoluteUri;
					}
					else
					{
						directUrl = UrlConvertHelper.ConvertSharingLinkUrlFormat(new Uri(directUrl), itemRequested).ToString();
					}
				}
			}
			return directUrl;
		}

		// Token: 0x060137DA RID: 79834 RVA: 0x00789D4C File Offset: 0x00787F4C
		internal static CultureInfo GetAccessRequestEmailCulture(SPWeb web)
		{
			CultureInfo cultureInfo = CultureInfo.CurrentUICulture;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteLanguageAccessRequestEmail) && web != null)
			{
				cultureInfo = web.LanguageCulture;
			}
			return cultureInfo;
		}

		// Token: 0x0400CB25 RID: 52005
		private const string InvitationIdPropertyName = "InvitationId";

		// Token: 0x0400CB26 RID: 52006
		private const string AnonymousLinkPropertyName = "AnonymousLinkPropertyName";

		// Token: 0x0400CB27 RID: 52007
		private const string InvitationEMailDomain = "EmailDomain";

		// Token: 0x0400CB28 RID: 52008
		internal const string ItemType = "itemtype";

		// Token: 0x0400CB29 RID: 52009
		internal const string FileButton = "filebutton";

		// Token: 0x0400CB2A RID: 52010
		internal const string FileLink = "filelink";

		// Token: 0x0400CB2B RID: 52011
		internal const string DateShared = "dateshared";

		// Token: 0x0400CB2C RID: 52012
		internal const string Logo = "logo";

		// Token: 0x0400CB2D RID: 52013
		internal const string FooterLogo = "footerlogo";

		// Token: 0x0400CB2E RID: 52014
		internal const string ButtonColor = "buttoncolor";

		// Token: 0x0400CB2F RID: 52015
		internal const string Platform = "platform";

		// Token: 0x0400CB30 RID: 52016
		internal const string Browser = "browser";

		// Token: 0x0400CB31 RID: 52017
		internal const string Timestamp = "timestamp";

		// Token: 0x0400CB32 RID: 52018
		internal const string NotifyType = "notifytype";

		// Token: 0x0400CB33 RID: 52019
		internal const string InviterName = "invitername";

		// Token: 0x0400CB34 RID: 52020
		internal const string InviteeName = "inviteename";

		// Token: 0x0400CB35 RID: 52021
		internal const string InviterEmail = "inviteremail";

		// Token: 0x0400CB36 RID: 52022
		internal const string ItemName = "itemname";

		// Token: 0x0400CB37 RID: 52023
		internal const string InviteeEmail = "inviteeemail";

		// Token: 0x0400CB38 RID: 52024
		internal const string Status = "status";

		// Token: 0x0400CB39 RID: 52025
		internal const string Subject = "subject";

		// Token: 0x0400CB3A RID: 52026
		internal const string OriginalEmail = "originalemail";

		// Token: 0x0400CB3B RID: 52027
		internal const string RemoveLink = "removelink";

		// Token: 0x0400CB3C RID: 52028
		internal const string RemoveAccess = "removeaccess";

		// Token: 0x0400CB3D RID: 52029
		internal const string FromAddress = "no-reply@sharepointonline.com";

		// Token: 0x0400CB3E RID: 52030
		internal const string Alert = "alert";

		// Token: 0x0400CB3F RID: 52031
		internal const string ShowAlert = "showalert";

		// Token: 0x0400CB40 RID: 52032
		internal const string ShowRemoveLink = "showremovelink";

		// Token: 0x0400CB41 RID: 52033
		internal const string AlertStyle = "alertstyle";

		// Token: 0x0400CB42 RID: 52034
		internal const string AlertColor = "alertcolor";

		// Token: 0x0400CB43 RID: 52035
		internal const string TemplateName = "TemplateName";

		// Token: 0x0400CB44 RID: 52036
		internal const string WelcomeMsg = "welcomemsg";

		// Token: 0x0400CB45 RID: 52037
		internal const string InviterMsg = "invitormsg";

		// Token: 0x0400CB46 RID: 52038
		internal const string SignIn = "signin";

		// Token: 0x0400CB47 RID: 52039
		internal const string SignInLink = "signlink";

		// Token: 0x0400CB48 RID: 52040
		internal const string MsftLogo = "msftlogo";

		// Token: 0x0400CB49 RID: 52041
		internal const string WhiteLogo = "whitelogo";

		// Token: 0x0400CB4A RID: 52042
		internal const string BodyMessage = "BodyMessage";

		// Token: 0x0400CB4B RID: 52043
		internal const string ReceipentAddress = "ReceipentAddress";

		// Token: 0x0400CB4C RID: 52044
		internal const string OneNote = "OneNote";

		// Token: 0x0400CB4D RID: 52045
		internal const string Edge = "edge";

		// Token: 0x0400CB4E RID: 52046
		internal const string OwnerNotificationReshare = "OwnerNotificationReshare";

		// Token: 0x0400CB4F RID: 52047
		internal const string OwnerNotificationAccept = "OwnerNotificationAccept";

		// Token: 0x0400CB50 RID: 52048
		internal const string OwnerNotificationAnonymous = "OwnerNotificationAnonymous";

		// Token: 0x0400CB51 RID: 52049
		internal static string SENDER_PICTURE_CONTENT_ID = "SenderPicture";

		// Token: 0x0400CB52 RID: 52050
		internal static string DOCUMENT_PREVIEW_CONTENT_ID = "DocumentPreview";

		// Token: 0x0400CB53 RID: 52051
		internal static string BRANDING_ID = "AdvertisingBranding";

		// Token: 0x0400CB54 RID: 52052
		internal static string SHAREPOINT_LOGO_ID = "SharePointLogo";

		// Token: 0x0400CB55 RID: 52053
		internal static string ANDROID_ICON_ID = "AndroidIcon";

		// Token: 0x0400CB56 RID: 52054
		internal static string IOS_ICON_ID = "iOSIcon";

		// Token: 0x0400CB57 RID: 52055
		internal static string WINDOWS_ICON_ID = "WindowsIcon";

		// Token: 0x0400CB58 RID: 52056
		internal static string FollowSiteQuery = "FollowSite";

		// Token: 0x0400CB59 RID: 52057
		internal static string FollowDocQuery = "FollowDocument";

		// Token: 0x0400CB5A RID: 52058
		internal static string SiteNameQuery = "SiteName";

		// Token: 0x0400CB5B RID: 52059
		internal static string ItemIDQuery = "ItemID";

		// Token: 0x0400CB5C RID: 52060
		internal static string ListIDQuery = "ListID";

		// Token: 0x0400CB5D RID: 52061
		internal static string DocNameQuery = "DocName";

		// Token: 0x0400CB5E RID: 52062
		internal static string ApproveAccessRequestActionQuery = "ApproveAccessRequest";

		// Token: 0x0400CB5F RID: 52063
		internal static string AccessRequestIDQuery = "AccessRequestID";

		// Token: 0x0400CB60 RID: 52064
		internal static readonly Guid CurrentUserTokenNullCheckKillSwitchId = new Guid("33E0576E-D3E3-4E89-814F-C41694D6999E");

		// Token: 0x0400CB61 RID: 52065
		internal static readonly Guid ManagePermissionsKillSwitchId = new Guid("858D56E0-9CDA-4CB4-99E2-7F010EEE8E88");

		// Token: 0x0400CB62 RID: 52066
		private static readonly Guid SendBccEmailsKillSwitchId = new Guid("31A2C555-6FCB-49E4-B188-AA48B007DB3D");

		// Token: 0x0400CB63 RID: 52067
		private static readonly Guid QueueWorkItemWithDiagnosticsStateKillSwitchId = new Guid("E4CA3EAA-96F6-4137-9682-3B58B6944773");

		// Token: 0x0400CB64 RID: 52068
		private static readonly Guid SetOwnerOfSharedItemKillSwitch = new Guid("10d051df-5303-4f0f-80aa-8d8f1124cf9d");

		// Token: 0x0400CB65 RID: 52069
		private static readonly Guid CheckForExternalUsersKillSwitchId = new Guid("FDAB47E6-A5B6-45EC-9FFE-35BC91E54EF7");

		// Token: 0x0400CB66 RID: 52070
		private static readonly Guid reminderEmailInSendInvitation = new Guid("245650BC-FA88-4445-8912-B1E50F5B0BF2");

		// Token: 0x0400CB67 RID: 52071
		private static readonly Guid reminderEmailSupportTaskSendInvitation = new Guid("182C791C-3F5A-463C-BBDE-ED2E7CA3C28E");

		// Token: 0x0400CB68 RID: 52072
		private static readonly Guid reminderEmailInSendPeopleSharingLinkInvitation = new Guid("864080A4-AB34-4DEA-B796-EAF1BE305F9E");

		// Token: 0x0400CB69 RID: 52073
		private static readonly Guid reminderEmailInExternalPushEmailNotification = new Guid("9783C4A2-5266-470A-909A-92DAE219B08F");

		// Token: 0x0400CB6A RID: 52074
		private static readonly Guid RefactorReminderEmailForCodeReuse = new Guid("BEB51528-335F-4F29-A5BC-0B40E7C14FFF");

		// Token: 0x0400CB6B RID: 52075
		private static readonly Guid SendHasProfilePictureInRefreshStatus = new Guid("CF9FC6AC-0BF4-4133-B6E2-4FD2C8E08412");

		// Token: 0x0400CB6C RID: 52076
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

		// Token: 0x0400CB6D RID: 52077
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

		// Token: 0x0400CB6E RID: 52078
		internal static string DirectUrlEmailQS = "e";

		// Token: 0x0400CB6F RID: 52079
		internal static string DirectUrlEmailQS_Web = "1";

		// Token: 0x0400CB70 RID: 52080
		internal static string DirectUrlEmailQS_DocLib = "2";

		// Token: 0x0400CB71 RID: 52081
		internal static string DirectUrlEmailQS_List = "3";

		// Token: 0x0400CB72 RID: 52082
		internal static string DirectUrlEmailQS_Document = "4";

		// Token: 0x0400CB73 RID: 52083
		internal static string DirectUrlEmailQS_Folder = "5";

		// Token: 0x0400CB74 RID: 52084
		internal static string DirectUrlEmailQS_ListItem = "6";

		// Token: 0x0400CB75 RID: 52085
		private static readonly Guid SharePointUpsellKillswitch = new Guid("32363E33-F081-40AF-AE6C-3557E5E201F0");

		// Token: 0x0400CB76 RID: 52086
		private static readonly Guid SendRequiresPasswordPropertyKillSwitchId = new Guid("19BE16D1-966D-4EA7-AF22-6A34822DABC1");

		// Token: 0x0400CB77 RID: 52087
		private static Guid CheckOutboundMailUseClassicEmailTemplatesKillSwitch = new Guid("C345646B-43E7-4639-9531-FB257A12B957");

		// Token: 0x0400CB78 RID: 52088
		private static Guid SuppportShortUrlInEmailSharing = new Guid("40A4B97A-374E-45E6-AD2E-E3C82887E809");

		// Token: 0x02001EBD RID: 7869
		internal enum NotificationType
		{
			// Token: 0x0400CB83 RID: 52099
			Undefined,
			// Token: 0x0400CB84 RID: 52100
			AnonymousNew,
			// Token: 0x0400CB85 RID: 52101
			AnonymousUpdate,
			// Token: 0x0400CB86 RID: 52102
			Share,
			// Token: 0x0400CB87 RID: 52103
			View,
			// Token: 0x0400CB88 RID: 52104
			ExternalPush,
			// Token: 0x0400CB89 RID: 52105
			PeopleSharingLink,
			// Token: 0x0400CB8A RID: 52106
			EmailInvitation
		}

		// Token: 0x02001EBE RID: 7870
		internal enum ErrorStatus
		{
			// Token: 0x0400CB8C RID: 52108
			Undefined = -1,
			// Token: 0x0400CB8D RID: 52109
			ExpectedFailure,
			// Token: 0x0400CB8E RID: 52110
			UnexpectedFailure
		}

		// Token: 0x02001EBF RID: 7871
		private class SendSharingMailMessageStateObsolete
		{
			// Token: 0x060137E5 RID: 79845 RVA: 0x0078A2A4 File Offset: 0x007884A4
			internal SendSharingMailMessageStateObsolete(IEnumerable<MailMessage> mailMessages, Guid siteId, bool emailImproSlapiOn, SPContext context, bool useEwsIfFromCurrentUser)
			{
				this.MailMessages = mailMessages;
				this.SiteId = siteId;
				this.EmailImproSlapiOn = emailImproSlapiOn;
				SPUser spuser = ((context != null && context.Web != null) ? context.Web.CurrentUser : null);
				if (spuser != null)
				{
					this.CurrentUserToken = spuser.UserToken;
					this.CurrentUserInfo = new SPUserInfo?(new SPUserInfo
					{
						LoginName = spuser.LoginName,
						Name = spuser.Name,
						Email = spuser.Email,
						Notes = spuser.Notes
					});
				}
				else
				{
					this.CurrentUserToken = null;
					this.CurrentUserInfo = null;
				}
				this.UseEwsIfFromCurrentUser = useEwsIfFromCurrentUser;
			}

			// Token: 0x0400CB8F RID: 52111
			internal readonly IEnumerable<MailMessage> MailMessages;

			// Token: 0x0400CB90 RID: 52112
			internal readonly Guid SiteId;

			// Token: 0x0400CB91 RID: 52113
			internal readonly bool EmailImproSlapiOn;

			// Token: 0x0400CB92 RID: 52114
			internal readonly SPUserToken CurrentUserToken;

			// Token: 0x0400CB93 RID: 52115
			internal readonly SPUserInfo? CurrentUserInfo;

			// Token: 0x0400CB94 RID: 52116
			internal readonly bool UseEwsIfFromCurrentUser;
		}

		// Token: 0x02001EC0 RID: 7872
		private class SendSharingMailMessageState
		{
			// Token: 0x060137E6 RID: 79846 RVA: 0x0078A360 File Offset: 0x00788560
			internal SendSharingMailMessageState(IEnumerable<SPSharingEmailHelper.MailMessageData> mailMessages, List<EmbeddedAttachment> embeddedAttachments, Guid siteId, bool emailImproSlapiOn, SPContext context, bool useEwsIfFromCurrentUser, bool replaceFollowWithDelve, string senderName, HttpWebRequest aadHttpWebRequest, DelegateControl dc, bool isAadObjectSupportEnabled, string userName, Guid tenantId, bool availabilityCheckOff)
			{
				this.MailMessages = mailMessages;
				this.embeddedAttachments = embeddedAttachments;
				this.SiteId = siteId;
				this.EmailImproSlapiOn = emailImproSlapiOn;
				SPUser spuser = ((context != null && context.Web != null) ? context.Web.CurrentUser : null);
				if (spuser != null)
				{
					this.CurrentUserToken = spuser.UserToken;
					this.CurrentUserInfo = new SPUserInfo?(new SPUserInfo
					{
						LoginName = spuser.LoginName,
						Name = spuser.Name,
						Email = spuser.Email,
						Notes = spuser.Notes
					});
				}
				else
				{
					this.CurrentUserToken = null;
					this.CurrentUserInfo = null;
				}
				this.UseEwsIfFromCurrentUser = useEwsIfFromCurrentUser;
				this.ReplaceFollowWithDelve = replaceFollowWithDelve;
				this.SenderName = senderName;
				this.AadHttpWebRequest = aadHttpWebRequest;
				this.DelveLinkGeneratorControl = dc;
				this.IsAadObjectSupportEnabled = isAadObjectSupportEnabled;
				this.UserName = userName;
				this.TenantId = tenantId;
				this.AvailabilityCheckOff = availabilityCheckOff;
				this.MySiteHostUrl = MySiteUtility.GetMySiteHostUrl();
			}

			// Token: 0x0400CB95 RID: 52117
			internal readonly IEnumerable<SPSharingEmailHelper.MailMessageData> MailMessages;

			// Token: 0x0400CB96 RID: 52118
			internal readonly Guid SiteId;

			// Token: 0x0400CB97 RID: 52119
			internal readonly bool EmailImproSlapiOn;

			// Token: 0x0400CB98 RID: 52120
			internal readonly SPUserToken CurrentUserToken;

			// Token: 0x0400CB99 RID: 52121
			internal readonly SPUserInfo? CurrentUserInfo;

			// Token: 0x0400CB9A RID: 52122
			internal readonly bool UseEwsIfFromCurrentUser;

			// Token: 0x0400CB9B RID: 52123
			internal readonly bool ReplaceFollowWithDelve;

			// Token: 0x0400CB9C RID: 52124
			internal readonly string SenderName;

			// Token: 0x0400CB9D RID: 52125
			internal readonly DelegateControl DelveLinkGeneratorControl;

			// Token: 0x0400CB9E RID: 52126
			internal readonly string MySiteHostUrl;

			// Token: 0x0400CB9F RID: 52127
			internal readonly HttpWebRequest AadHttpWebRequest;

			// Token: 0x0400CBA0 RID: 52128
			internal readonly bool IsAadObjectSupportEnabled;

			// Token: 0x0400CBA1 RID: 52129
			internal readonly string UserName;

			// Token: 0x0400CBA2 RID: 52130
			internal readonly Guid TenantId;

			// Token: 0x0400CBA3 RID: 52131
			internal readonly bool AvailabilityCheckOff;

			// Token: 0x0400CBA4 RID: 52132
			private List<EmbeddedAttachment> embeddedAttachments;
		}

		// Token: 0x02001EC1 RID: 7873
		private class MailMessageData
		{
			// Token: 0x0400CBA5 RID: 52133
			internal MailMessage MailMessage;

			// Token: 0x0400CBA6 RID: 52134
			internal int FollowLinkLength;

			// Token: 0x0400CBA7 RID: 52135
			internal CultureInfo EmailCulture;

			// Token: 0x0400CBA8 RID: 52136
			internal bool IsInternalMail;
		}
	}
}
