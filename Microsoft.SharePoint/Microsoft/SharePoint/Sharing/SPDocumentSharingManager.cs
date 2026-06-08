using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E1D RID: 7709
	[ClientCallableType(Name = "DocumentSharingManager", ServerTypeId = "10C23C0E-CEAD-4F15-9DEB-A0F1D7507495")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPDocumentSharingManager
	{
		// Token: 0x06012FCC RID: 77772 RVA: 0x0074E450 File Offset: 0x0074C650
		private static void SendEmailNotifications(SPWeb web, SPSecurableObject secObject, List<SPUser> resolvedUsers, List<string> externalEmailAddresses, string customMessage, string anonymousLink)
		{
			if (SPUtility.IsEmailServerSet(web))
			{
				CachedSenderInformation cachedSenderInformation = new CachedSenderInformation();
				SPSharingEmailHelper.SendResourceIsAvailableNotification(web, secObject, customMessage, resolvedUsers, externalEmailAddresses, anonymousLink, null, true, cachedSenderInformation, null, true, false);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (resolvedUsers != null && resolvedUsers.Count > 0)
			{
				foreach (SPUser spuser in resolvedUsers)
				{
					stringBuilder.Append(spuser.Email + ", ");
				}
			}
			if (externalEmailAddresses != null && externalEmailAddresses.Count > 0)
			{
				foreach (string text in externalEmailAddresses)
				{
					stringBuilder.Append(text + ", ");
				}
			}
			ULS.SendTraceTag(7094409U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.SendEmailNotifications:{1}", new object[]
			{
				"DocumentSharing",
				SPResource.GetString("EmailServerNotConfigured", new object[]
				{
					web.Site.Url,
					stringBuilder.ToString().TrimEnd(new char[] { ' ', ',' })
				})
			});
		}

		// Token: 0x06012FCD RID: 77773 RVA: 0x0074E5B0 File Offset: 0x0074C7B0
		private static bool ValidateSharingLinkExpiration(SPListItem item, SharingLinkInfo info)
		{
			if (item != null && info != null && item.Web != null && item.Web.Site != null)
			{
				SPSiteSubscription siteSubscription = item.Web.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					return SPShareByLinkHelper.ValidateExpiration(siteSubscription, info);
				}
			}
			return true;
		}

		// Token: 0x06012FCE RID: 77774 RVA: 0x0074E5F8 File Offset: 0x0074C7F8
		internal static string EnsureAnonymousLink(SPSecurableObject secObject, bool bReadWrite, out SharingLinkInfo sharingLinkInfo, out Exception nonBlockingException)
		{
			SPListItem splistItem = secObject as SPListItem;
			sharingLinkInfo = null;
			nonBlockingException = null;
			if (splistItem == null)
			{
				return null;
			}
			string text = null;
			try
			{
				ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
				if (ispshareableByLinkObject != null)
				{
					text = ispshareableByLinkObject.ShareByLink(bReadWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
				}
				else
				{
					ULS.SendTraceTag(7094410U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.EnsureAnonymousLink: Shareable Link object not found", new object[] { "DocumentSharing" });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094411U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.EnsureAnonymousLink:{1}:{2}", new object[]
				{
					"DocumentSharing",
					ex.Message,
					ex.ToString()
				});
				nonBlockingException = ex;
			}
			return text;
		}

		// Token: 0x06012FCF RID: 77775 RVA: 0x0074E6B8 File Offset: 0x0074C8B8
		public static SPRoleDefinition GetRoleDefinitionFromWeb(SPWeb web, Role role)
		{
			int roleDefinitionIdFromWeb = SPDocumentSharingManager.GetRoleDefinitionIdFromWeb(web, role);
			return web.RoleDefinitions.GetByIdNoThrow(roleDefinitionIdFromWeb);
		}

		// Token: 0x06012FD0 RID: 77776 RVA: 0x0074E6DB File Offset: 0x0074C8DB
		[ClientCallableMethod(Name = "GetRoleDefinition")]
		internal static SPRoleDefinition GetRoleDefinition_Client(Role role)
		{
			return SPDocumentSharingManager.GetRoleDefinitionFromWeb(SPContext.Current.Web, role);
		}

		// Token: 0x06012FD1 RID: 77777 RVA: 0x0074E6F0 File Offset: 0x0074C8F0
		public static int GetRoleDefinitionIdFromWeb(SPWeb web, Role role)
		{
			SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
			int num = -1;
			SPRoleDefinition sproleDefinition = null;
			switch (role)
			{
			case Role.View:
				sproleDefinition = standardRoleDefinitions.Reader;
				break;
			case Role.Edit:
				sproleDefinition = standardRoleDefinitions.Editor;
				break;
			case Role.Owner:
				sproleDefinition = standardRoleDefinitions.Owner;
				break;
			case Role.LimitedView:
				sproleDefinition = standardRoleDefinitions.LimitedReader;
				break;
			case Role.LimitedEdit:
				sproleDefinition = standardRoleDefinitions.LimitedEditor;
				break;
			case Role.Review:
				sproleDefinition = standardRoleDefinitions.Reviewer;
				break;
			case Role.RestrictedView:
				sproleDefinition = standardRoleDefinitions.RestrictedReader;
				break;
			}
			if (sproleDefinition != null)
			{
				num = sproleDefinition.Id;
			}
			return num;
		}

		// Token: 0x06012FD2 RID: 77778 RVA: 0x0074E778 File Offset: 0x0074C978
		internal static List<UserRoleAssignment> CleanupRoleAssignments(List<UserRoleAssignment> initialRoleAssignments)
		{
			List<UserRoleAssignment> list = new List<UserRoleAssignment>();
			foreach (UserRoleAssignment userRoleAssignment in initialRoleAssignments)
			{
				if (!string.IsNullOrWhiteSpace(userRoleAssignment.UserId))
				{
					list.Add(userRoleAssignment);
				}
			}
			return list;
		}

		// Token: 0x06012FD3 RID: 77779 RVA: 0x0074E7DC File Offset: 0x0074C9DC
		private static bool CanUserManagePermissions(SPSecurableObject secObject, bool additivePerms)
		{
			bool flag = true;
			SPListItem splistItem = secObject as SPListItem;
			SPWeb spweb = secObject as SPWeb;
			try
			{
				if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
				{
					ULS.SendTraceTag(19784915U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.CanUserManagePermissions:Checking whether sharing is allowed by Tenant Admin via PreventExternalUsersFromResharing", new object[] { "DocumentSharing" });
					if (splistItem != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(splistItem.Web.CurrentUser, splistItem, splistItem.Web.Site.SiteSubscription))
					{
						ULS.SendTraceTag(19784916U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.CanUserManagePermissions:SecurableObject is a listItem and is not allowed for reshare by external users", new object[] { "DocumentSharing" });
						return false;
					}
					if (spweb != null && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(spweb.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshareWeb(spweb, spweb.CurrentUser, spweb.Site.SiteSubscription))
					{
						ULS.SendTraceTag(19784917U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.CanUserManagePermissions:SecurableObject is a web and is not allowed for reshare by external users", new object[] { "DocumentSharing" });
						return false;
					}
				}
				if (secObject != null && secObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
				{
					return true;
				}
				if (splistItem == null || !additivePerms || HttpContext.Current == null || SPKillSwitch.IsActivated(SPDocumentSharingManager.AppPermissionsElevationKillSwitch, "05/13/2016", "AppPermissionsElevationKillSwitch") || SPAppRequestContext.Current == null || SPAppRequestContext.Current.IsAppOnlyRequest)
				{
					ULS.SendTraceTag(19146132U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.CanUserManagePermissions:SecObject is not a ListItem. Checking for ManagePermissions", new object[] { "DocumentSharing" });
					secObject.CheckPermissions(SPBasePermissions.ManagePermissions);
					ULS.SendTraceTag(7094412U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.CanUserManagePermissions:Check succeeded.", new object[] { "DocumentSharing" });
				}
				else
				{
					string text = string.Empty;
					ULS.SendTraceTag(19146133U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "DocumentSharingManager::CanUserManagePermissions(): Checking whether App has Edit Permissions.");
					if (!splistItem.DoesUserHavePermissions(SPBasePermissions.EditListItems))
					{
						return false;
					}
					text = "allsites.fullcontrol";
					using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
					{
						using (SPSite spsite = new SPSite(splistItem.Web.Site.Url))
						{
							using (SPWeb spweb2 = spsite.OpenWeb(splistItem.Web.ID))
							{
								SPList splist = spweb2.Lists[splistItem.ParentList.ID];
								SPListItem itemById = splist.GetItemById(splistItem.ID);
								itemById.CheckPermissions(SPBasePermissions.ManagePermissions);
								ULS.SendTraceTag(19146134U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.CanUserManagePermissions:Check succeeded.", new object[] { "DocumentSharing" });
							}
						}
					}
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				flag = false;
				ULS.SendTraceTag(7094413U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.CanUserManagePermissions:{1}:{2}", new object[]
				{
					"DocumentSharing",
					ex.Message,
					ex.ToString()
				});
			}
			catch (Exception ex2)
			{
				flag = false;
				ULS.SendTraceTag(7094414U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.CanUserManagePermissions:{1}:{2}", new object[]
				{
					"DocumentSharing",
					ex2.Message,
					ex2.ToString()
				});
			}
			return flag;
		}

		// Token: 0x06012FD4 RID: 77780 RVA: 0x0074EBA0 File Offset: 0x0074CDA0
		private static void GetAnonLinks(SPSecurableObject secObject, bool includeAnonymousLinksInNotification, List<SPUser> viewUsers, List<SPUser> editUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit, out string anonymousLinkForView, out string anonymousLinkForEdit)
		{
			SharingLinkInfo sharingLinkInfo = null;
			anonymousLinkForView = null;
			anonymousLinkForEdit = null;
			Exception ex = null;
			if (includeAnonymousLinksInNotification)
			{
				if (viewUsers.Count > 0 || externalLoginsForView.Count > 0)
				{
					anonymousLinkForView = SPDocumentSharingManager.EnsureAnonymousLink(secObject, false, out sharingLinkInfo, out ex);
				}
				if (editUsers.Count > 0 || externalLoginsForEdit.Count > 0)
				{
					anonymousLinkForEdit = SPDocumentSharingManager.EnsureAnonymousLink(secObject, true, out sharingLinkInfo, out ex);
				}
			}
		}

		// Token: 0x06012FD5 RID: 77781 RVA: 0x0074EC00 File Offset: 0x0074CE00
		internal static bool ChangePermissions(SPWeb web, SPSecurableObject secObject, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additivePermission, bool guestSignInRequired, List<UserSharingResult> updateResults, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification)
		{
			return SPDocumentSharingManager.ChangePermissions(web, secObject, userRoleAssignments, validateExistingPermissions, resolvedUsers, additivePermission, guestSignInRequired, updateResults, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, true, false);
		}

		// Token: 0x06012FD6 RID: 77782 RVA: 0x0074EC28 File Offset: 0x0074CE28
		internal static bool ChangePermissions(SPWeb web, SPSecurableObject secObject, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additivePermission, bool guestSignInRequired, List<UserSharingResult> updateResults, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl)
		{
			return SPDocumentSharingManager.ChangePermissions(web, secObject, userRoleAssignments, validateExistingPermissions, resolvedUsers, additivePermission, guestSignInRequired, updateResults, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, true, propagateAcl);
		}

		// Token: 0x06012FD7 RID: 77783 RVA: 0x0074EC70 File Offset: 0x0074CE70
		internal static bool ChangePermissions(SPWeb web, SPSecurableObject secObject, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additivePermission, bool guestSignInRequired, List<UserSharingResult> updateResults, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool allowExternalSharing, bool propagateAcl)
		{
			bool flag = true;
			if (!SPDocumentSharingManager.CanUserManagePermissions(secObject, additivePermission))
			{
				ULS.SendTraceTag(7094415U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.ChangePermissions:{1}", new object[]
				{
					"DocumentSharing",
					SPResource.GetString("NoManagePermission", new object[] { "ChangePermissions()" })
				});
				return false;
			}
			userRoleAssignments = SPDocumentSharingManager.CleanupRoleAssignments(userRoleAssignments);
			List<SPUser> list = new List<SPUser>();
			List<SPUser> list2 = new List<SPUser>();
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			if (resolvedUsers == null)
			{
				List<string> list5 = new List<string>();
				for (int i = 0; i < userRoleAssignments.Count; i++)
				{
					list5.Add(userRoleAssignments[i].UserId);
				}
				resolvedUsers = web.AllUsers.GetCollectionCore(list5.ToArray(), SPUserCollectionFlags.UCF_FetchExtToken | SPUserCollectionFlags.UCF_FetchSTSToken | SPUserCollectionFlags.UCF_IgnoreNonNormalizedUser);
				ULS.SendTraceTag(7094416U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Retrieved SPUserCollection for resolvedUsers since it was passed in as null", new object[] { "DocumentSharing" });
			}
			List<DocumentSharingKnownPrincipal> list6;
			List<DocumentSharingUnknownPrincipal> list7;
			DocumentSharingPrincipal.ConstructLists(web, userRoleAssignments, validateExistingPermissions, resolvedUsers, guestSignInRequired, includeAnonymousLinksInNotification, out list6, out list7);
			ULS.SendTraceTag(7094417U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Granting bulk permissions to {1} known users.", new object[] { "DocumentSharing", list6.Count });
			if (!SPKillSwitch.IsActivated(SPDocumentSharingManager.CheckUserSharingSettingsLogsKillSwitch, "10/27/2017", "Log resolved users count"))
			{
				ULS.SendTraceTag(25261524U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.ChangePermissions:Resolved users count:{1}", new object[]
				{
					"DocumentSharing",
					(resolvedUsers == null) ? 0 : resolvedUsers.Count
				});
			}
			if (list6 != null)
			{
				bool flag2 = false;
				SPPrincipalInfo spprincipalInfo = null;
				using (new SPMonitoredScope("SPDocumentSharingManager.ChangePermissions Sharing settings check for existing guest user"))
				{
					foreach (DocumentSharingKnownPrincipal documentSharingKnownPrincipal in list6)
					{
						if (!SPKillSwitch.IsActivated(SPDocumentSharingManager.CheckUserSharingSettingsLogsKillSwitch, "10/27/2017", "Log information about user's PrincipalInfo"))
						{
							if (documentSharingKnownPrincipal.PrincipalInfo == null)
							{
								ULS.SendTraceTag(25261525U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.ChangePermissions:PrincipalInfo {1} is null.", new object[] { "DocumentSharing", documentSharingKnownPrincipal.LoginName });
							}
							else
							{
								ULS.SendTraceTag(25261526U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.ChangePermissions:Show information about this principal. Email:{1}, UserPrincipalName:{2}, IsShareByEmailGuestUser:{3}", new object[]
								{
									"DocumentSharing",
									documentSharingKnownPrincipal.PrincipalInfo.Email,
									documentSharingKnownPrincipal.PrincipalInfo.UserPrincipalName,
									documentSharingKnownPrincipal.PrincipalInfo.IsShareByEmailGuestUser
								});
							}
						}
						if (documentSharingKnownPrincipal.PrincipalInfo != null && documentSharingKnownPrincipal.PrincipalInfo.IsShareByEmailGuestUser)
						{
							flag2 = true;
							spprincipalInfo = documentSharingKnownPrincipal.PrincipalInfo;
							break;
						}
					}
					SharingSettingValidationResult sharingSettingValidationResult;
					if (flag2 && !SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed(secObject, out sharingSettingValidationResult))
					{
						ULS.SendTraceTag(23725504U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.ChangePermissions:Sharing to existing guest users are not allowed. Failed Settings:{1}, existing guest:{2}.", new object[] { "DocumentSharing", sharingSettingValidationResult.FailureSetting, spprincipalInfo.PrincipalId });
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser", new object[0]), -2130575132);
					}
				}
			}
			using (new SPMonitoredScope("SPDocumentSharingManager GrantPermissionBulk for Known users count: " + list6.Count))
			{
				SPSharingPermissionsHelper.GrantPermissionsBulk(web, secObject, list6, resolvedUsers, additivePermission, propagateAcl);
			}
			ULS.SendTraceTag(7094418U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Adding bulk invitations to {1} unknown users.", new object[] { "DocumentSharing", list7.Count });
			using (new SPMonitoredScope("SPDocumentSharingManager GrantPermissionBulk for Unknown users count: " + list7.Count))
			{
				DocumentSharingUnknownPrincipal.AddInvitationsBulk(web, secObject, list7, allowExternalSharing, customMessage, sendServerManagedNotification);
			}
			List<DocumentSharingPrincipal> list8 = new List<DocumentSharingPrincipal>();
			SPListItem splistItem = secObject as SPListItem;
			using (IEnumerator<DocumentSharingPrincipal> enumerator2 = list8.Concat<DocumentSharingPrincipal>(list6).Concat<DocumentSharingPrincipal>(list7).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					DocumentSharingPrincipal dspda = enumerator2.Current;
					if (dspda.PrincipalOperationAlreadyFailed)
					{
						ULS.SendTraceTag(7094419U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Operation failed for user result: [IsUserKnown={1}, Status={2}, Message={3}, User={4}, CurrentRole={5}]", new object[]
						{
							"DocumentSharing",
							dspda.SharingResult.IsUserKnown.ToString(),
							dspda.SharingResult.Status.ToString(),
							dspda.SharingResult.Message,
							dspda.SharingResult.User,
							dspda.SharingResult.CurrentRole.ToString()
						});
						updateResults.Add(dspda.SharingResult);
					}
					else
					{
						try
						{
							DocumentSharingPrincipal.AssignAllowedPermissions(web.Site, dspda.SharingResult.IsUserKnown, dspda.SharingResult);
							if (sendServerManagedNotification && dspda.ShouldSendEmailNotification)
							{
								dspda.SetupEmailNotification(list, list2, list3, list4);
							}
							if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(splistItem))
							{
								string text = string.Empty;
								bool flag3 = false;
								if (dspda.LoginName != null)
								{
									SPUser byLoginNoThrow = resolvedUsers.GetByLoginNoThrow(dspda.LoginName);
									if (byLoginNoThrow != null && byLoginNoThrow.IsShareByEmailGuestUser)
									{
										flag3 = true;
										text = byLoginNoThrow.Email;
									}
									else
									{
										DocumentSharingKnownPrincipal documentSharingKnownPrincipal2 = list6.Where<DocumentSharingKnownPrincipal>((DocumentSharingKnownPrincipal c) => c.LoginName.Equals(dspda.LoginName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault<DocumentSharingKnownPrincipal>();
										if (documentSharingKnownPrincipal2 != null && documentSharingKnownPrincipal2.PrincipalInfo.IsShareByEmailGuestUser)
										{
											flag3 = true;
											text = documentSharingKnownPrincipal2.PrincipalInfo.Email;
										}
									}
									if (flag3 && !string.IsNullOrWhiteSpace(text))
									{
										ULS.SendTraceTag(22156864U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentSharingManager::ChangePermissions: Notifying Owner for existing external user with email {0}.", new object[] { text });
										SPDocumentSharingManager.OwnerNotificationForExistingExternalUsers(web, text, splistItem);
									}
								}
								else
								{
									ULS.SendTraceTag(22156865U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DocumentSharingManager::ChangePermissions: user login name is null.");
								}
							}
							else
							{
								ULS.SendTraceTag(24127048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentSharingManager::ChangePermissions: Owner notification not sent because item was a OneNote Section Group.");
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(7094421U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Exception encountered for user result: [IsUserKnown={1}, Status={2}, Message={3}, User={4}, CurrentRole={5}] , Exception:{6}", new object[]
							{
								"DocumentSharing",
								dspda.SharingResult.IsUserKnown,
								dspda.SharingResult.Status,
								dspda.SharingResult.Message,
								dspda.SharingResult.User,
								dspda.SharingResult.CurrentRole,
								ex
							});
							dspda.SetSharingResultFailureAndMessage("ChangePermissions", ex);
						}
						updateResults.Add(dspda.SharingResult);
					}
				}
			}
			if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
			{
				if (list.Count > 0 || list4.Count > 0)
				{
					SharingLinkInfo sharingLinkInfo = null;
					Exception ex2 = null;
					if (includeAnonymousLinksInNotification)
					{
						SPDocumentSharingManager.EnsureAnonymousLink(secObject, true, out sharingLinkInfo, out ex2);
					}
					SPSharingEmailHelper.SendResourceIsAvailableNotification(web, secObject, sharingLinkInfo, customMessage, web.CurrentUser, true, list, list4, null);
				}
				if (list2.Count > 0 || list3.Count > 0)
				{
					SharingLinkInfo sharingLinkInfo2 = null;
					Exception ex3 = null;
					if (includeAnonymousLinksInNotification)
					{
						SPDocumentSharingManager.EnsureAnonymousLink(secObject, false, out sharingLinkInfo2, out ex3);
					}
					SPSharingEmailHelper.SendResourceIsAvailableNotification(web, secObject, sharingLinkInfo2, customMessage, web.CurrentUser, true, list2, list3, null);
				}
			}
			else
			{
				string text2;
				string text3;
				SPDocumentSharingManager.GetAnonLinks(secObject, includeAnonymousLinksInNotification, list2, list, list3, list4, out text2, out text3);
				if (list.Count > 0 || list4.Count > 0)
				{
					SPDocumentSharingManager.SendEmailNotifications(web, secObject, list, list4, customMessage, text3);
				}
				if (list2.Count > 0 || list3.Count > 0)
				{
					SPDocumentSharingManager.SendEmailNotifications(web, secObject, list2, list3, customMessage, text2);
				}
			}
			return flag;
		}

		// Token: 0x06012FD8 RID: 77784 RVA: 0x0074F534 File Offset: 0x0074D734
		private static bool HasStandardRoles(SPWeb web)
		{
			bool flag = false;
			ULS.SendTraceTag(19510345U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPDocumentSharingManager.HasStandardRoles: Elevating Permissions to get standard roles.");
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
				flag = standardRoleDefinitions.HasStandardRoles;
			}
			return flag;
		}

		// Token: 0x06012FD9 RID: 77785 RVA: 0x0074F594 File Offset: 0x0074D794
		internal static bool IsSharingSupported(SPList list)
		{
			return SPDocumentSharingManager.IsDocumentSharingEnabled(list) || SPDocumentSharingManager.HasStandardRoles(list.ParentWeb);
		}

		// Token: 0x06012FDA RID: 77786 RVA: 0x0074F5B0 File Offset: 0x0074D7B0
		private static void OwnerNotificationForExistingExternalUsers(SPWeb web, string inviteeEmail, SPListItem itemRequested)
		{
			if (web.WebTemplate == "SPSPERS" && web.CurrentUser.LoginName != null && !web.CurrentUser.LoginName.Equals(web.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("NotifyOwnerForExistingExternalUsers", TaggingUtilities.ReserveTag(22561294U), TaggingUtilities.ReserveTag(22561295U), TaggingUtilities.ReserveTag(22561296U), SPLogType.Engagement, null))
				{
					try
					{
						if (itemRequested != null)
						{
							string text;
							if (!SPKillSwitch.IsActivated(SPSharingEmailHelper.ManagePermissionsKillSwitchId, "2/15/2018", "Remove access link goes to manage permissions pane"))
							{
								text = string.Join("/", new string[]
								{
									SPContext.Current.Web.Site.Url,
									SPUtility.GetLayoutsFolder(SPContext.Current.Web.Site),
									"start.aspx#/Documents/Forms/All.aspx?managePermissionsForListItemId=" + itemRequested.ID + "&p=true"
								});
							}
							else
							{
								text = string.Join("/", new string[]
								{
									SPContext.Current.Web.Site.Url,
									SPUtility.GetLayoutsFolder(SPContext.Current.Web.Site),
									"start.aspx#/Documents/Forms/All.aspx?sharingDialogForListItemId=" + itemRequested.ID
								});
							}
							Dictionary<string, string> dictionary = new Dictionary<string, string>
							{
								{
									"invitername",
									web.CurrentUser.Name
								},
								{
									"inviteremail",
									web.CurrentUser.Email
								},
								{ "itemname", itemRequested.Name },
								{ "inviteeemail", inviteeEmail },
								{ "removelink", text },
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
									SPObjectSharingInformation.GetDirectUrl(itemRequested, true)
								},
								{
									"itemtype",
									(itemRequested.Folder != null) ? "Folder" : ((itemRequested.File != null) ? "File" : string.Empty)
								},
								{
									"dateshared",
									(itemRequested.Folder != null) ? itemRequested.Folder.TimeLastModified.ToString("d") : ((itemRequested.File != null) ? itemRequested.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty)
								}
							};
							if (dictionary["itemtype"].Equals("Folder"))
							{
								dictionary["OneNote"] = (SPSharingEmailHelper.IsOneNoteFile(itemRequested) ? ".one" : "0");
							}
							SPSharingEmailHelper.NotifyOwnerForExternalSharing(web, dictionary);
							spreliabilityMonitor.Success(null);
						}
						else
						{
							ULS.SendTraceTag(23094220U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentSharingManager::OwnerNotificationForExistingExternalUsers: itemrequested is null and we will not send owner notification.");
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23094221U), "Item Requested is null.", null);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22156866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DocumentSharingManager::OwnerNotificationForExistingExternalUsers: failed to send owner notification for existing external user {0} with exception {1}.", new object[]
						{
							inviteeEmail,
							ex.ToString()
						});
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23094222U), ex.ToString(), null);
					}
				}
			}
		}

		// Token: 0x06012FDB RID: 77787 RVA: 0x0074F938 File Offset: 0x0074DB38
		[ClientCallable]
		public static bool IsDocumentSharingEnabled(SPList list)
		{
			bool flag = false;
			if (list != null && list.RootFolder.Properties.ContainsKey("DocumentSharingEnabled"))
			{
				flag = SPUtility.ParseBoolean(list.RootFolder.Properties["DocumentSharingEnabled"]);
			}
			return flag;
		}

		// Token: 0x06012FDC RID: 77788 RVA: 0x0074F97D File Offset: 0x0074DB7D
		[ClientCallable]
		public static bool CanMemberShare(SPList list)
		{
			return SPDocumentSharingManager.CanMemberShare(AclUIMode.DOCLIB, list, list.ParentWeb, true);
		}

		// Token: 0x06012FDD RID: 77789 RVA: 0x0074F990 File Offset: 0x0074DB90
		[ClientCallable]
		private static bool CanMemberShare(AclUIMode uiMode, SPSecurableObject securable, SPWeb web, bool additiveMode)
		{
			if (securable == null)
			{
				return false;
			}
			SPSharingHelper spsharingHelper = new SPSharingHelper(uiMode, securable, null, web, additiveMode);
			return spsharingHelper.MembersCanShareMode;
		}

		// Token: 0x06012FDE RID: 77790 RVA: 0x0074F9B3 File Offset: 0x0074DBB3
		public static void SetDocumentSharingEnabled(SPList list, bool enabled)
		{
			if (SPDocumentSharingManager.IsDocumentSharingEnabled(list) == enabled)
			{
				return;
			}
			list.RootFolder.Properties["DocumentSharingEnabled"] = enabled;
			list.RootFolder.Update();
		}

		// Token: 0x06012FDF RID: 77791 RVA: 0x0074F9E8 File Offset: 0x0074DBE8
		internal static bool VerifyResourceUrl(string resource)
		{
			if (resource == null || resource.Length == 0)
			{
				return false;
			}
			bool flag = true;
			Uri uri = null;
			try
			{
				uri = new Uri(resource);
			}
			catch (Exception ex)
			{
				flag = false;
				ULS.SendTraceTag(7094422U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.VerifyResourceUrl:{1}:{2}:{3}", new object[]
				{
					"DocumentSharing",
					uri.ToString(),
					ex.Message,
					ex.ToString()
				});
			}
			return flag;
		}

		// Token: 0x06012FE0 RID: 77792 RVA: 0x0074FA68 File Offset: 0x0074DC68
		internal static bool VerifyResourceUrl(SPResourcePath resourcePath)
		{
			return resourcePath != null && SPDocumentSharingManager.VerifyResourceUrl(SPResourcePath.GetDecodedUrlOrDefault(resourcePath));
		}

		// Token: 0x06012FE1 RID: 77793 RVA: 0x0074FA80 File Offset: 0x0074DC80
		[PoundPercentUnsafe(Message = "Use relevant Rest API", ID = "2ab007eb-2c69-410c-b874-5d2006f289f5")]
		private static void ProcessResource(string resourceAddress, string monitoredScopeName, bool verifySharingEnabled, SPDocumentSharingManager.ResourceProcessingCallback callback)
		{
			if (!SPDocumentSharingManager.VerifyResourceUrl(resourceAddress))
			{
				throw new ArgumentException(SPResource.GetString("InvalidInputURL", new object[] { resourceAddress }));
			}
			using (new SPMonitoredScope("SPDocumentSharingManager." + monitoredScopeName))
			{
				Uri uri = new Uri(resourceAddress);
				try
				{
					using (SPSite spsite = new SPSite(uri.ToString()))
					{
						if (verifySharingEnabled && !spsite.ShareByLinkEnabled)
						{
							throw new InvalidOperationException(SPResource.GetString("AnonymousAccessNotAvailableMessage", new object[0]));
						}
						using (SPWeb spweb = spsite.OpenWeb())
						{
							string absolutePath = uri.AbsolutePath;
							if ((spweb.GetFolder(absolutePath).Exists && spweb.GetFolder(absolutePath).DocumentLibrary != null) || spweb.GetFile(absolutePath).Exists)
							{
								SPListItem listItem = spweb.GetListItem(absolutePath);
								SPList splist = ((listItem != null) ? listItem.ParentList : spweb.GetList(absolutePath));
								callback(spweb, splist, listItem);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7094423U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.{1}:{2}:{3}", new object[]
					{
						"DocumentSharing",
						monitoredScopeName,
						ex.Message,
						ex.ToString()
					});
					throw;
				}
			}
		}

		// Token: 0x06012FE2 RID: 77794 RVA: 0x0074FC1C File Offset: 0x0074DE1C
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "5894e5db-2dea-4b82-83cc-990a98c0d8c1")]
		public static string GetDocumentLink(string resourceAddress, bool bReadWrite)
		{
			string linkUrl = null;
			SPDocumentSharingManager.ProcessResource(resourceAddress, "GetDocumentLink", true, delegate(SPWeb inWeb, SPList inList, SPListItem inItem)
			{
				linkUrl = SPDocumentSharingManager.GetDocumentLink(inItem, bReadWrite);
			});
			return linkUrl;
		}

		// Token: 0x06012FE3 RID: 77795 RVA: 0x0074FC5C File Offset: 0x0074DE5C
		internal static string GetDocumentLink(SPListItem inItem, bool bReadWrite)
		{
			string text = null;
			ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(inItem);
			if (ispshareableByLinkObject != null)
			{
				SharingLinkInfo sharingLinkInfo = null;
				text = ispshareableByLinkObject.GetSharingLink(bReadWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
			}
			else
			{
				ULS.SendTraceTag(7094424U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.GetDocumentLink: Shareable Link object not found", new object[] { "DocumentSharing" });
			}
			return text;
		}

		// Token: 0x06012FE4 RID: 77796 RVA: 0x0074FCAC File Offset: 0x0074DEAC
		internal static void GetDocumentLinks(SPListItem inItem, SPShareByLinkHelper.SharingType sharingType, out string readLink, out string editLink, bool bReturnExpiredLinks)
		{
			ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(inItem);
			if (ispshareableByLinkObject != null)
			{
				SharingLinkInfo sharingLinkInfo = null;
				if (ispshareableByLinkObject.CanGetSharingLink(false, sharingType))
				{
					readLink = ispshareableByLinkObject.GetSharingLink(false, sharingType, null, out sharingLinkInfo);
					if (!bReturnExpiredLinks && !SPDocumentSharingManager.ValidateSharingLinkExpiration(inItem, sharingLinkInfo))
					{
						readLink = null;
					}
				}
				else
				{
					readLink = null;
				}
				if (!ispshareableByLinkObject.CanGetSharingLink(true, sharingType))
				{
					editLink = null;
					return;
				}
				editLink = ispshareableByLinkObject.GetSharingLink(true, sharingType, null, out sharingLinkInfo);
				if (!bReturnExpiredLinks && !SPDocumentSharingManager.ValidateSharingLinkExpiration(inItem, sharingLinkInfo))
				{
					editLink = null;
					return;
				}
			}
			else
			{
				readLink = null;
				editLink = null;
				ULS.SendTraceTag(7094425U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.GetDocumentLink: Shareable Link object not found", new object[] { "DocumentSharing" });
			}
		}

		// Token: 0x06012FE5 RID: 77797 RVA: 0x0074FD70 File Offset: 0x0074DF70
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "b54f04a0-d062-4003-a0f1-3173d8b33955")]
		public static string SetDocumentLink(string resourceAddress, bool bReadWrite, bool bClearLink)
		{
			string linkUrl = null;
			SPDocumentSharingManager.ProcessResource(resourceAddress, "SetDocumentLink", true, delegate(SPWeb inWeb, SPList inList, SPListItem inItem)
			{
				linkUrl = SPDocumentSharingManager.SetDocumentLink(inItem, SPShareByLinkHelper.SharingType.Default, bReadWrite, bClearLink, false);
			});
			return linkUrl;
		}

		// Token: 0x06012FE6 RID: 77798 RVA: 0x0074FDB8 File Offset: 0x0074DFB8
		internal static string SetDocumentLink(SPListItem inItem, SPShareByLinkHelper.SharingType sharingType, bool bReadWrite, bool bClearLink, bool bRefreshExpiredLink)
		{
			string text = null;
			if (inItem != null)
			{
				ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(inItem);
				if (ispshareableByLinkObject != null)
				{
					if (bClearLink)
					{
						ispshareableByLinkObject.UnshareLink(bReadWrite, sharingType, SPShareByLinkHelper.ShareByLinkOptions.None);
					}
					else
					{
						SharingLinkInfo sharingLinkInfo = null;
						text = ispshareableByLinkObject.ShareByLink(bReadWrite, sharingType, null, out sharingLinkInfo);
						if (bRefreshExpiredLink && !SPDocumentSharingManager.ValidateSharingLinkExpiration(inItem, sharingLinkInfo))
						{
							ispshareableByLinkObject.UnshareLink(bReadWrite, sharingType, SPShareByLinkHelper.ShareByLinkOptions.None);
							text = ispshareableByLinkObject.ShareByLink(bReadWrite, sharingType, null, out sharingLinkInfo);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(7094426U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.SetDocumentLink: Shareable Link object not found", new object[] { "DocumentSharing" });
				}
			}
			return text;
		}

		// Token: 0x06012FE7 RID: 77799 RVA: 0x0074FF54 File Offset: 0x0074E154
		[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.UpdateDocumentSharingInfo instead", ID = "933f8278-0455-43bb-837c-2803c7944c43")]
		[ClientCallable]
		public static List<UserSharingResult> UpdateDocumentSharingInfo(string resourceAddress, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl = false)
		{
			List<UserSharingResult> results = new List<UserSharingResult>();
			if (userRoleAssignments == null || userRoleAssignments.Count == 0)
			{
				throw new ArgumentException(SPResource.GetString("InvalidRoleAssignments", new object[0]));
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx))
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (userRoleAssignments != null && userRoleAssignments.Count > 0)
				{
					foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
					{
						stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<User={0},Role={1}>;", new object[] { userRoleAssignment.UserId, userRoleAssignment.Role }));
					}
				}
				ULS.SendTraceTag(7094427U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.UpdateDocumentSharingInfo:resourceAddress={1},userRoleAssignments={2},validateExistingPermissions={3},additiveMode={4},sendServerManagedNotification={5},customMessage={6},includeAnonymousLinksInNotification={7}", new object[]
				{
					"DocumentSharing",
					resourceAddress,
					stringBuilder.ToString(),
					validateExistingPermissions.ToString(),
					additiveMode.ToString(),
					sendServerManagedNotification.ToString(),
					customMessage,
					includeAnonymousLinksInNotification.ToString()
				});
			}
			List<UserSharingResult> results2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPDocumentSharingManager.UpdateDocumentSharingInfo", TaggingUtilities.ReserveTag(18917216U), TaggingUtilities.ReserveTag(18917217U), TaggingUtilities.ReserveTag(18917218U), SPLogType.Engagement, null))
			{
				try
				{
					int webTemplateId = -1;
					SPDocumentSharingManager.ProcessResource(resourceAddress, "UpdateDocumentSharingInfo", false, delegate(SPWeb inWeb, SPList inList, SPListItem inItem)
					{
						ULS.SendTraceTag(7094428U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.UpdateDocumentSharingInfo:inWeb={1},inList={2},inItem={3}", new object[]
						{
							"DocumentSharing",
							(inWeb != null) ? inWeb.Url : "null",
							(inList != null) ? inList.ID.ToString() : "null",
							(inItem != null) ? inItem.ID.ToString() : "null"
						});
						results = SPDocumentSharingManager.UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, null, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl, true);
						webTemplateId = inWeb.WebTemplateId;
					});
					int num = 0;
					int num2 = 0;
					if (results != null)
					{
						foreach (UserSharingResult userSharingResult in results)
						{
							if (userSharingResult.IsUserKnown)
							{
								num++;
							}
							else
							{
								num2++;
							}
						}
					}
					Dictionary<string, object> dictionary = new Dictionary<string, object>
					{
						{ "webTemplate", webTemplateId },
						{ "numberOfKnownUsers", num },
						{ "numberOfExternalUSers", num2 }
					};
					spreliabilityMonitor.Success(dictionary);
					results2 = results;
				}
				catch (UnauthorizedAccessException)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917219U), "Unauthorized access exception", null);
					throw;
				}
				catch (FileNotFoundException)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917248U), "File not found exception", null);
					throw;
				}
				catch (InvalidOperationException ex)
				{
					if (ex.Data != null && ex.Data.Contains("UpdateDocumentSharingInfoFailure"))
					{
						SPDocumentSharingManager.UpdateDocumentSharingInfoFailure? updateDocumentSharingInfoFailure = ex.Data["UpdateDocumentSharingInfoFailure"] as SPDocumentSharingManager.UpdateDocumentSharingInfoFailure?;
						if (updateDocumentSharingInfoFailure != null)
						{
							if (updateDocumentSharingInfoFailure == SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.InvalidRoleAssignment)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917249U), "Invalid role assignment", null);
								throw;
							}
							if (updateDocumentSharingInfoFailure == SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.UnsupportedList)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917250U), "Unsupported list", null);
								throw;
							}
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18917251U), "Unexpected UpdateDocumentSharingInfoFailure", null);
					}
					else if (ex.Data != null && ex.Data.Contains(ObjectSharingContext.ShareFailureKey))
					{
						ObjectSharingContext.ShareFailure? shareFailure = ex.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?;
						if (shareFailure != null && shareFailure == ObjectSharingContext.ShareFailure.ClaimNotAllowed)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21528673U), "EveryoneClaimNotAllowed", null);
							throw;
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18917252U), "Unexpected invalid operation exception", null);
					}
					throw;
				}
				catch (SPException ex2)
				{
					int errorCode = ex2.ErrorCode;
					if (errorCode <= -2147024684)
					{
						if (errorCode == -2147352566)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798665U), ex2, null);
							goto IL_0509;
						}
						if (errorCode == -2147024684)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992846U), ex2, null);
							goto IL_0509;
						}
					}
					else
					{
						if (errorCode == -2147023556)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202642U), ex2, null);
							goto IL_0509;
						}
						switch (errorCode)
						{
						case -2130575139:
						case -2130575138:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202643U), "Unable to use SPRemoteWeb.", null);
							goto IL_0509;
						default:
							if (errorCode == -2130575133)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202644U), "Email body too long.", null);
								goto IL_0509;
							}
							break;
						}
					}
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19202645U), ex2, null);
					IL_0509:
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
			return results2;
		}

		// Token: 0x06012FE8 RID: 77800 RVA: 0x0075054C File Offset: 0x0074E74C
		internal static List<UserSharingResult> UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification)
		{
			return SPDocumentSharingManager.UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, resolvedUsers, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, false, true);
		}

		// Token: 0x06012FE9 RID: 77801 RVA: 0x007506C8 File Offset: 0x0074E8C8
		internal static List<UserSharingResult> UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl, bool recordActivity = true)
		{
			List<UserSharingResult> results = new List<UserSharingResult>();
			SPSecurableObject secObject = ((inItem != null) ? inItem : inList);
			bool localMembersCanShare = SPDocumentSharingManager.CanMemberShare(AclUIMode.DOCUMENT, inItem, inWeb, additiveMode);
			if (!SPDocumentSharingManager.IsSharingSupported(inList) && !localMembersCanShare)
			{
				throw new InvalidOperationException(SPResource.GetString("SharingMethodNotSupported", new object[] { "UpdateDocumentSharingInfo" }))
				{
					Data = { 
					{
						"UpdateDocumentSharingInfoFailure",
						SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.UnsupportedList
					} }
				};
			}
			if (localMembersCanShare)
			{
				foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
				{
					if (userRoleAssignment.Role == Role.Owner)
					{
						throw new InvalidOperationException(SPResource.GetString("SharingMethodNotSupported", new object[] { "UpdateDocumentSharingInfo" }))
						{
							Data = { 
							{
								"UpdateDocumentSharingInfoFailure",
								SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.InvalidRoleAssignment
							} }
						};
					}
				}
			}
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(localMembersCanShare, delegate
			{
				ULS.SendTraceTag(18706576U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.UpdateDocumentSharingInfo: Current Identity can share: {0}. Trying to change appropriate permissions.", new object[] { localMembersCanShare.ToString() });
				if (localMembersCanShare)
				{
					foreach (UserRoleAssignment userRoleAssignment2 in userRoleAssignments)
					{
						SPAudit.WriteAuditEvent(inWeb, inWeb.Url, SPAuditItemType.Document, SPAuditEventType.SecGroupMemberAdd, "DocumentSharingManager.cs", "SPDocumentSharingManager.UpdateDocumentSharingInfo", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[]
						{
							inWeb.CurrentUser.ID,
							userRoleAssignment2.UserId,
							userRoleAssignment2.Role
						}));
					}
				}
				if (!SPDocumentSharingManager.ChangePermissions(inWeb, secObject, userRoleAssignments, validateExistingPermissions, resolvedUsers, additiveMode, true, results, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl))
				{
					throw new UnauthorizedAccessException(SPResource.GetString("NoPermissionMessage", new object[0]));
				}
			});
			if (inItem != null && sendServerManagedNotification && recordActivity && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareObjectToActivities))
			{
				List<SPUser> list = new List<SPUser>();
				List<string> list2 = new List<string>();
				if (results != null)
				{
					foreach (UserSharingResult userSharingResult in results)
					{
						if (!userSharingResult.IsUserKnown || userSharingResult.CurrentRole != Role.None)
						{
							list2.Add(userSharingResult.Email);
						}
					}
				}
				if (resolvedUsers != null)
				{
					foreach (object obj in resolvedUsers)
					{
						SPUser spuser = (SPUser)obj;
						list.Add(spuser);
					}
				}
				ULS.SendTraceTag(24383961U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.UpdateDocumentSharingInfo: Logging sharing to Activities Table. InternalUsersCount: {0}; ExternalUsersCount: {1}", new object[] { list.Count, list2.Count });
				SPActivityObject spactivityObject = SPActivityObjectFactory.CreateSPSharingActivityObject(inItem, list, list2, SharingActivityType.ShareObject, null);
				SPActivityController.ProcessActivity(spactivityObject);
			}
			return results;
		}

		// Token: 0x06012FEA RID: 77802 RVA: 0x007509C0 File Offset: 0x0074EBC0
		[PoundPercentUnsafe(Message = "Use RemoveItemsFromSharedWithMeViewByPath", ID = "e8fb7a48-9b27-4f26-8352-ea895022596d")]
		[ClientCallableMethod]
		internal static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeView(IList<string> itemUrls)
		{
			try
			{
				SPDocumentSharingManager.FlagRemovedItemFromItemReference(itemUrls);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23737921U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeView: Exception while calling FlagRemovedItemFromItemReference: {0}", new object[] { ex.ToString() });
			}
			if (itemUrls == null || itemUrls.Count == 0)
			{
				ULS.SendTraceTag(21845451U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeView: Called API with invalid or null itemPaths.");
				throw new ArgumentNullException("itemPaths");
			}
			List<SPResourcePath> list = new List<SPResourcePath>(itemUrls.Count);
			foreach (string text in itemUrls)
			{
				list.Add(SPResourcePath.FromLegacyUrl(text));
			}
			return SPDocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath(list);
		}

		// Token: 0x06012FEB RID: 77803 RVA: 0x00750A90 File Offset: 0x0074EC90
		private static void FlagRemovedItemFromItemReference(IList<string> itemUrls)
		{
			if (itemUrls == null || itemUrls.Count == 0)
			{
				return;
			}
			IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager();
			Collection<IRReference> collection = spirstorageManager.ReferenceReadAllItems(0, 500, "Modified", false, false, true, false);
			if (collection == null || collection.Count == 0)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>(itemUrls, StringComparer.OrdinalIgnoreCase);
			foreach (IRReference irreference in collection)
			{
				if (hashSet.Contains(SPHttpUtility.UrlPathDecode(irreference.RemoteItemPath, true)))
				{
					try
					{
						ULS.SendTraceTag(24127561U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.FlagRemovedItemFromItemReference: found a matching IR with RemoteItemPath, {0}", new object[] { irreference.RemoteItemPath });
						IRReference irreference2 = new IRReference
						{
							OwnerTenantId = irreference.OwnerTenantId,
							RemoteItemSiteId = irreference.RemoteItemSiteId,
							RemoteItemWebId = irreference.RemoteItemWebId,
							RemoteItemListId = irreference.RemoteItemListId,
							RemoteItemItemId = irreference.RemoteItemItemId,
							SWMHidden = true
						};
						spirstorageManager.ReferenceUpdate(irreference2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23737922U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.FlagRemovedItemFromItemReference: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", new object[] { ex });
					}
				}
			}
		}

		// Token: 0x06012FEC RID: 77804 RVA: 0x00750BF4 File Offset: 0x0074EDF4
		private static List<SharedWithMeViewItemRemovalResult> FlagRemovedItemFromItemReferenceNew(IList<string> itemUrls)
		{
			if (itemUrls == null || itemUrls.Count == 0)
			{
				return new List<SharedWithMeViewItemRemovalResult>();
			}
			Dictionary<string, SharedWithMeViewItemRemovalResult> dictionary = new Dictionary<string, SharedWithMeViewItemRemovalResult>(StringComparer.OrdinalIgnoreCase);
			foreach (string text in itemUrls)
			{
				if (!dictionary.ContainsKey(text))
				{
					dictionary.Add(text, new SharedWithMeViewItemRemovalResult());
				}
				else
				{
					ULS.SendTraceTag(25744858U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.FlagRemovedItemFromItemReferenceNew: duplicated url, {0}", new object[] { text });
				}
			}
			IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager();
			Collection<IRReference> collection = spirstorageManager.ReferenceReadAllItems(0, 500, "Modified", false, false, true, false);
			if (collection == null || collection.Count == 0)
			{
				return dictionary.Values.ToList<SharedWithMeViewItemRemovalResult>();
			}
			foreach (IRReference irreference in collection)
			{
				string text2 = SPHttpUtility.UrlPathDecode(irreference.RemoteItemPath, true);
				if (dictionary.ContainsKey(text2))
				{
					try
					{
						ULS.SendTraceTag(25744859U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.FlagRemovedItemFromItemReferenceNew: found a matching IR with RemoteItemPath, {0}", new object[] { irreference.RemoteItemPath });
						IRReference irreference2 = new IRReference
						{
							OwnerTenantId = irreference.OwnerTenantId,
							RemoteItemSiteId = irreference.RemoteItemSiteId,
							RemoteItemWebId = irreference.RemoteItemWebId,
							RemoteItemListId = irreference.RemoteItemListId,
							RemoteItemItemId = irreference.RemoteItemItemId,
							SWMHidden = true
						};
						spirstorageManager.ReferenceUpdate(irreference2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(25744860U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.FlagRemovedItemFromItemReferenceNew: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", new object[] { ex });
						dictionary[text2] = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
					}
				}
			}
			return dictionary.Values.ToList<SharedWithMeViewItemRemovalResult>();
		}

		// Token: 0x06012FED RID: 77805 RVA: 0x00750E30 File Offset: 0x0074F030
		private static SharedWithMeViewItemRemovalResult RemoveItemFromSharedWithMeView(string itemUrl, ref SharedWithMeRemovedItem removedItem)
		{
			bool flag = false;
			SharedWithMeViewItemRemovalResult sharedWithMeViewItemRemovalResult;
			try
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveItemFromSharedWithMeView", TaggingUtilities.ReserveTag(17114325U), TaggingUtilities.ReserveTag(17114326U), TaggingUtilities.ReserveTag(17114327U), SPLogType.Engagement, null))
				{
					ULS.SendTraceTag(18093144U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: current user will be removed from SharedWith column on item {0}.", new object[] { itemUrl });
					SPListItem splistItem = null;
					using (SPSite spsite = new SPSite(itemUrl))
					{
						Guid guid = ((SPContext.Current.Site.SiteSubscription == null) ? Guid.Empty : SPContext.Current.Site.SiteSubscription.Id);
						Guid guid2 = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id);
						if (!guid.Equals(guid2))
						{
							ULS.SendTraceTag(18093145U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Target site subscription ID {0} does not match with current site subscription ID {1}", new object[] { guid2, guid });
							sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18093146U), string.Format("DocumentSharingManager.RemoveItemsFromSharedWithMeView: Called API with itemUrl not in same tenant at location: {0}.", itemUrl), null);
							return sharedWithMeViewItemRemovalResult;
						}
						try
						{
							using (SPWeb spweb = spsite.OpenWeb())
							{
								removedItem.SiteId = spsite.ID;
								removedItem.WebId = spweb.ID;
								splistItem = spweb.GetListItem(itemUrl);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(22902883U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", new object[] { ex });
						}
					}
					if (splistItem == null)
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114328U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find list item in web. Item: {0}.", new object[] { itemUrl }), null);
						return sharedWithMeViewItemRemovalResult;
					}
					SPField spfield = splistItem.ParentList.Fields.GetFieldById(new Guid("{EF991A83-108D-4407-8EE5-CCC0C3D836B9}"), false);
					if (spfield == null)
					{
						ULS.SendTraceTag(17670164U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't find SharedWithField by ID. Trying to find it by internal name instead.");
						spfield = splistItem.ParentList.Fields.GetFieldByInternalName("SharedWithUsers", false);
						if (spfield == null)
						{
							sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114329U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find SharedWith field in list. Item: {0}.", new object[] { itemUrl }), null);
							return sharedWithMeViewItemRemovalResult;
						}
					}
					removedItem.UniqueId = splistItem.UniqueId;
					removedItem.DateRemoved = DateTime.UtcNow;
					object obj = splistItem[spfield.InternalName];
					if (obj == null)
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17114330U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item does not have a SharedWith column. Item: {0}.", new object[] { itemUrl }), null);
						return sharedWithMeViewItemRemovalResult;
					}
					SPFieldUserValueCollection spfieldUserValueCollection = obj as SPFieldUserValueCollection;
					if (spfieldUserValueCollection == null)
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114331U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item's SharedWith column is not of the right type. Item: {0}.", new object[] { itemUrl }), null);
						return sharedWithMeViewItemRemovalResult;
					}
					ULS.SendTraceTag(17114332U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Processing SharedWith column for item containing " + spfieldUserValueCollection.Count + " users.");
					for (int i = 0; i < spfieldUserValueCollection.Count; i++)
					{
						if (spfieldUserValueCollection[i].User != null && spfieldUserValueCollection[i].User.LoginName == SPContext.Current.Web.CurrentUser.LoginName)
						{
							spfieldUserValueCollection.RemoveAt(i--);
							flag = true;
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(17114333U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Updating SharedWith column on item {0} to remove current user {1}.", new object[]
						{
							itemUrl,
							SPContext.Current.Web.CurrentUser.LoginName
						});
						SPAuditContext spauditContext = new SPAuditContext();
						spauditContext.EventData.Add("AffectedODB", SPContext.Current.Web.Url);
						spauditContext.SetCurrentUserAsOriginatingUser();
						Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.RemovedFromSharedWithMe, splistItem, spauditContext, false, null, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, default(Guid), false);
						splistItem[spfield.InternalName] = spfieldUserValueCollection;
						splistItem.SystemUpdate();
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult();
						spreliabilityMonitor.Success(null);
					}
					else
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114334U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find current user in item's SharedWith column. Item: {0}, User: {1}", new object[]
						{
							itemUrl,
							SPContext.Current.Web.CurrentUser.LoginName
						}), null);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(17114335U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Unhandled exception:" + ex2);
				sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
			}
			return sharedWithMeViewItemRemovalResult;
		}

		// Token: 0x06012FEE RID: 77806 RVA: 0x0075141C File Offset: 0x0074F61C
		[ClientCallableMethod]
		internal static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeViewByPath(IList<SPResourcePath> itemPaths)
		{
			ReadOnlyCollection<SharedWithMeViewItemRemovalResult> readOnlyCollection;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveItemsFromSharedWithMeViewByPath", TaggingUtilities.ReserveTag(21845452U), TaggingUtilities.ReserveTag(21845453U), TaggingUtilities.ReserveTag(21845454U), SPLogType.Engagement, null))
			{
				if (itemPaths == null || itemPaths.Count == 0)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845456U), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Called API with invalid or null itemPaths.", null);
					throw new ArgumentNullException("itemPaths");
				}
				if (SPContext.Current.Web.WebTemplateId != 21)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845457U), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Called API on site template that wasn't a personal site.", null);
					throw new InvalidOperationException(SPResource.GetString("SharedWithMeError_SiteIsNotPersonalSite", new object[0]));
				}
				if (itemPaths.Count > 200)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845458U), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Too many items requested to be removed: " + itemPaths.Count + ".", null);
					throw new InvalidOperationException(SPResource.GetString("SharedWithMeError_TooManyItems", new object[0]));
				}
				try
				{
					List<SharedWithMeViewItemRemovalResult> list = new List<SharedWithMeViewItemRemovalResult>();
					try
					{
						List<string> list2 = itemPaths.Select<SPResourcePath, string>((SPResourcePath path) => path.DecodedUrl).ToList<string>();
						list = SPDocumentSharingManager.FlagRemovedItemFromItemReferenceNew(list2);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23737923U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Exception while calling FlagRemovedItemFromItemReference: {0}", new object[] { ex.ToString() });
					}
					List<SharedWithMeViewItemRemovalResult> list3 = new List<SharedWithMeViewItemRemovalResult>();
					List<SharedWithMeRemovedItem> list4 = new List<SharedWithMeRemovedItem>();
					for (int i = 0; i < itemPaths.Count; i++)
					{
						SPResourcePath spresourcePath = itemPaths[i];
						SharedWithMeViewItemRemovalResult sharedWithMeViewItemRemovalResult;
						if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(spresourcePath)))
						{
							sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845459U), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Called API with null or empty itemPath at location: ." + i, null);
						}
						else
						{
							SharedWithMeRemovedItem sharedWithMeRemovedItem = new SharedWithMeRemovedItem();
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
							{
								sharedWithMeViewItemRemovalResult = SPDocumentSharingManager.RemoveItemFromSharedWithMeView(spresourcePath, ref sharedWithMeRemovedItem);
							}
							if (sharedWithMeViewItemRemovalResult.Success)
							{
								list4.Add(sharedWithMeRemovedItem);
							}
							else
							{
								if (sharedWithMeRemovedItem.UniqueId != Guid.Empty)
								{
									list4.Add(sharedWithMeRemovedItem);
								}
								if (sharedWithMeViewItemRemovalResult.ErrorCode != RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem)
								{
									try
									{
										using (SPSite spsite = new SPSite(spresourcePath))
										{
											using (SPWeb spweb = spsite.OpenWeb())
											{
												spweb.GetListItem(spresourcePath);
											}
										}
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(21845460U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Checked that user doesn't have permissions to view the item so we will return a generic error message. Exception:" + ex2);
										sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
									}
								}
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845461U), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Failed to remove at least one item from SharedWithMe list.", null);
							}
						}
						list3.Add(sharedWithMeViewItemRemovalResult);
					}
					if (list4.Count > 0)
					{
						List<SharedWithMeRemovedItem> listOfRemovedItems = SharedWithMeRemovedItem.GetListOfRemovedItems(SPContext.Current.Web);
						for (int j = 0; j < list4.Count; j++)
						{
							listOfRemovedItems.Add(list4[j]);
						}
						SharedWithMeRemovedItem.SetListOfRemovedItems(SPContext.Current.Web, listOfRemovedItems);
					}
					spreliabilityMonitor.Success(new Dictionary<string, object> { { "UrlCount", itemPaths.Count } });
					readOnlyCollection = list.AsReadOnly();
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(21845462U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Unhandled exception:" + ex3);
					throw;
				}
			}
			return readOnlyCollection;
		}

		// Token: 0x06012FEF RID: 77807 RVA: 0x00751850 File Offset: 0x0074FA50
		private static SharedWithMeViewItemRemovalResult RemoveItemFromSharedWithMeView(SPResourcePath itemPath, ref SharedWithMeRemovedItem removedItem)
		{
			bool flag = false;
			SharedWithMeViewItemRemovalResult sharedWithMeViewItemRemovalResult;
			try
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("RemoveItemFromSharedWithMeView", TaggingUtilities.ReserveTag(21845463U), TaggingUtilities.ReserveTag(21845464U), TaggingUtilities.ReserveTag(21845465U), SPLogType.Engagement, null))
				{
					ULS.SendTraceTag(21845466U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: current user will be removed from SharedWith column on item {0}.", new object[] { itemPath.DecodedUrl });
					SPListItem splistItem = null;
					using (SPSite spsite = new SPSite(itemPath))
					{
						Guid guid = ((SPContext.Current.Site.SiteSubscription == null) ? Guid.Empty : SPContext.Current.Site.SiteSubscription.Id);
						Guid guid2 = ((spsite.SiteSubscription == null) ? Guid.Empty : spsite.SiteSubscription.Id);
						if (!guid.Equals(guid2))
						{
							ULS.SendTraceTag(21845467U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Target site subscription ID {0} does not match with current site subscription ID {1}", new object[] { guid2, guid });
							sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845468U), string.Format("DocumentSharingManager.RemoveItemsFromSharedWithMeView: Called API with itemPath not in same tenant at location: {0}.", itemPath.DecodedUrl), null);
							return sharedWithMeViewItemRemovalResult;
						}
						try
						{
							using (SPWeb spweb = spsite.OpenWeb())
							{
								removedItem.SiteId = spsite.ID;
								removedItem.WebId = spweb.ID;
								splistItem = spweb.GetListItem(itemPath);
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(22902912U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", new object[] { ex });
						}
					}
					if (splistItem == null)
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845469U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find list item in web. Item: {0}.", new object[] { itemPath.DecodedUrl }), null);
						return sharedWithMeViewItemRemovalResult;
					}
					SPField spfield = splistItem.ParentList.Fields.GetFieldById(new Guid("{EF991A83-108D-4407-8EE5-CCC0C3D836B9}"), false);
					if (spfield == null)
					{
						ULS.SendTraceTag(21845470U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't find SharedWithField by ID. Trying to find it by internal name instead.");
						spfield = splistItem.ParentList.Fields.GetFieldByInternalName("SharedWithUsers", false);
						if (spfield == null)
						{
							sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845471U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find SharedWith field in list. Item: {0}.", new object[] { itemPath.DecodedUrl }), null);
							return sharedWithMeViewItemRemovalResult;
						}
					}
					removedItem.UniqueId = splistItem.UniqueId;
					removedItem.DateRemoved = DateTime.UtcNow;
					object obj = splistItem[spfield.InternalName];
					if (obj == null)
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845472U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item does not have a SharedWith column. Item: {0}.", new object[] { itemPath.DecodedUrl }), null);
						return sharedWithMeViewItemRemovalResult;
					}
					SPFieldUserValueCollection spfieldUserValueCollection = obj as SPFieldUserValueCollection;
					if (spfieldUserValueCollection == null)
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845473U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item's SharedWith column is not of the right type. Item: {0}.", new object[] { itemPath.DecodedUrl }), null);
						return sharedWithMeViewItemRemovalResult;
					}
					ULS.SendTraceTag(21845474U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Processing SharedWith column for item containing " + spfieldUserValueCollection.Count + " users.");
					for (int i = 0; i < spfieldUserValueCollection.Count; i++)
					{
						if (spfieldUserValueCollection[i].User != null && spfieldUserValueCollection[i].User.LoginName == SPContext.Current.Web.CurrentUser.LoginName)
						{
							spfieldUserValueCollection.RemoveAt(i--);
							flag = true;
						}
					}
					if (flag)
					{
						ULS.SendTraceTag(21845475U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Updating SharedWith column on item {0} to remove current user {1}.", new object[]
						{
							itemPath.DecodedUrl,
							SPContext.Current.Web.CurrentUser.LoginName
						});
						SPAuditContext spauditContext = new SPAuditContext();
						spauditContext.EventData.Add("AffectedODB", SPContext.Current.Web.Url);
						spauditContext.SetCurrentUserAsOriginatingUser();
						Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.RemovedFromSharedWithMe, splistItem, spauditContext, false, null, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Invalid, default(Guid), false);
						splistItem[spfield.InternalName] = spfieldUserValueCollection;
						splistItem.SystemUpdate();
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult();
						spreliabilityMonitor.Success(null);
					}
					else
					{
						sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845504U), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find current user in item's SharedWith column. Item: {0}, User: {1}", new object[]
						{
							itemPath.DecodedUrl,
							SPContext.Current.Web.CurrentUser.LoginName
						}), null);
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(21845505U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Unhandled exception:" + ex2);
				sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem", new object[0]), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
			}
			return sharedWithMeViewItemRemovalResult;
		}

		// Token: 0x06012FF0 RID: 77808 RVA: 0x00751E5C File Offset: 0x0075005C
		private static void FlagRemovedItemFromItemReference(SPListItem item, SPSite site, SPWeb web)
		{
			SPSiteSubscription siteSubscription = site.SiteSubscription;
			Guid guid = ((siteSubscription == null) ? SPSiteSubscriptionIdentifier.Default : siteSubscription.Id);
			IRReference irreference = new IRReference
			{
				OwnerTenantId = guid,
				RemoteItemSiteId = site.ID,
				RemoteItemWebId = web.ID,
				RemoteItemListId = item.ParentList.ID,
				RemoteItemItemId = item.ID,
				SWMHidden = true
			};
			IRStorageManager spirstorageManager = IRStorageManager.GetSPIRStorageManager();
			spirstorageManager.ReferenceUpdate(irreference);
		}

		// Token: 0x0400C71A RID: 50970
		private const string FullControlPermissions = "allsites.fullcontrol";

		// Token: 0x0400C71B RID: 50971
		internal const string DS_ComponentName = "DocumentSharing";

		// Token: 0x0400C71C RID: 50972
		private const string DOCUMENT_SHARING_ENABLED = "DocumentSharingEnabled";

		// Token: 0x0400C71D RID: 50973
		internal const string UpdateDocumentSharingInfoFailureKey = "UpdateDocumentSharingInfoFailure";

		// Token: 0x0400C71E RID: 50974
		private const int MaxRemoveItemsFromSharedWithMeView = 200;

		// Token: 0x0400C71F RID: 50975
		private static readonly Guid AppPermissionsElevationKillSwitch = new Guid("DA844BAF-5D8E-4A2E-B715-6EA099382FDA");

		// Token: 0x0400C720 RID: 50976
		private static readonly Guid CheckUserSharingSettingsLogsKillSwitch = new Guid("68e9005a-a603-4022-a65c-061c98df99c5");

		// Token: 0x02001E1E RID: 7710
		// (Invoke) Token: 0x06012FF4 RID: 77812
		private delegate void ResourceProcessingCallback(SPWeb inWeb, SPList inList, SPListItem inItem);

		// Token: 0x02001E1F RID: 7711
		internal enum UpdateDocumentSharingInfoFailure
		{
			// Token: 0x0400C723 RID: 50979
			UnsupportedList,
			// Token: 0x0400C724 RID: 50980
			InvalidRoleAssignment
		}
	}
}
