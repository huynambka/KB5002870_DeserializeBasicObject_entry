using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IR;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(Name = "DocumentSharingManager", ServerTypeId = "10C23C0E-CEAD-4F15-9DEB-A0F1D7507495")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPDocumentSharingManager
{
	private delegate void ResourceProcessingCallback(SPWeb inWeb, SPList inList, SPListItem inItem);

	internal enum UpdateDocumentSharingInfoFailure
	{
		UnsupportedList,
		InvalidRoleAssignment
	}

	private const string FullControlPermissions = "allsites.fullcontrol";

	internal const string DS_ComponentName = "DocumentSharing";

	private const string DOCUMENT_SHARING_ENABLED = "DocumentSharingEnabled";

	internal const string UpdateDocumentSharingInfoFailureKey = "UpdateDocumentSharingInfoFailure";

	private const int MaxRemoveItemsFromSharedWithMeView = 200;

	private static readonly Guid AppPermissionsElevationKillSwitch = new Guid("DA844BAF-5D8E-4A2E-B715-6EA099382FDA");

	private static readonly Guid CheckUserSharingSettingsLogsKillSwitch = new Guid("68e9005a-a603-4022-a65c-061c98df99c5");

	private static void SendEmailNotifications(SPWeb web, SPSecurableObject secObject, List<SPUser> resolvedUsers, List<string> externalEmailAddresses, string customMessage, string anonymousLink)
	{
		if (SPUtility.IsEmailServerSet(web))
		{
			CachedSenderInformation senderInfo = new CachedSenderInformation();
			SPSharingEmailHelper.SendResourceIsAvailableNotification(web, secObject, customMessage, resolvedUsers, externalEmailAddresses, anonymousLink, null, ccSender: true, senderInfo);
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (resolvedUsers != null && resolvedUsers.Count > 0)
		{
			foreach (SPUser resolvedUser in resolvedUsers)
			{
				stringBuilder.Append(resolvedUser.Email + ", ");
			}
		}
		if (externalEmailAddresses != null && externalEmailAddresses.Count > 0)
		{
			foreach (string externalEmailAddress in externalEmailAddresses)
			{
				stringBuilder.Append(externalEmailAddress + ", ");
			}
		}
		ULS.SendTraceTag(7094409u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.SendEmailNotifications:{1}", "DocumentSharing", SPResource.GetString("EmailServerNotConfigured", web.Site.Url, stringBuilder.ToString().TrimEnd(' ', ',')));
	}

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

	internal static string EnsureAnonymousLink(SPSecurableObject secObject, bool bReadWrite, out SharingLinkInfo sharingLinkInfo, out Exception nonBlockingException)
	{
		SPListItem sPListItem = secObject as SPListItem;
		sharingLinkInfo = null;
		nonBlockingException = null;
		if (sPListItem == null)
		{
			return null;
		}
		string result = null;
		try
		{
			ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem);
			if (iSPShareableByLinkObject != null)
			{
				result = iSPShareableByLinkObject.ShareByLink(bReadWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
			}
			else
			{
				ULS.SendTraceTag(7094410u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.EnsureAnonymousLink: Shareable Link object not found", "DocumentSharing");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7094411u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.EnsureAnonymousLink:{1}:{2}", "DocumentSharing", ex.Message, ex.ToString());
			nonBlockingException = ex;
		}
		return result;
	}

	public static SPRoleDefinition GetRoleDefinitionFromWeb(SPWeb web, Role role)
	{
		int roleDefinitionIdFromWeb = GetRoleDefinitionIdFromWeb(web, role);
		return web.RoleDefinitions.GetByIdNoThrow(roleDefinitionIdFromWeb);
	}

	[ClientCallableMethod(Name = "GetRoleDefinition")]
	internal static SPRoleDefinition GetRoleDefinition_Client(Role role)
	{
		return GetRoleDefinitionFromWeb(SPContext.Current.Web, role);
	}

	public static int GetRoleDefinitionIdFromWeb(SPWeb web, Role role)
	{
		SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
		int result = -1;
		SPRoleDefinition sPRoleDefinition = null;
		switch (role)
		{
		case Role.View:
			sPRoleDefinition = standardRoleDefinitions.Reader;
			break;
		case Role.Edit:
			sPRoleDefinition = standardRoleDefinitions.Editor;
			break;
		case Role.Owner:
			sPRoleDefinition = standardRoleDefinitions.Owner;
			break;
		case Role.LimitedView:
			sPRoleDefinition = standardRoleDefinitions.LimitedReader;
			break;
		case Role.LimitedEdit:
			sPRoleDefinition = standardRoleDefinitions.LimitedEditor;
			break;
		case Role.Review:
			sPRoleDefinition = standardRoleDefinitions.Reviewer;
			break;
		case Role.RestrictedView:
			sPRoleDefinition = standardRoleDefinitions.RestrictedReader;
			break;
		}
		if (sPRoleDefinition != null)
		{
			result = sPRoleDefinition.Id;
		}
		return result;
	}

	internal static List<UserRoleAssignment> CleanupRoleAssignments(List<UserRoleAssignment> initialRoleAssignments)
	{
		List<UserRoleAssignment> list = new List<UserRoleAssignment>();
		foreach (UserRoleAssignment initialRoleAssignment in initialRoleAssignments)
		{
			if (!string.IsNullOrWhiteSpace(initialRoleAssignment.UserId))
			{
				list.Add(initialRoleAssignment);
			}
		}
		return list;
	}

	private static bool CanUserManagePermissions(SPSecurableObject secObject, bool additivePerms)
	{
		bool result = true;
		SPListItem sPListItem = secObject as SPListItem;
		SPWeb sPWeb = secObject as SPWeb;
		try
		{
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
			{
				ULS.SendTraceTag(19784915u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.CanUserManagePermissions:Checking whether sharing is allowed by Tenant Admin via PreventExternalUsersFromResharing", "DocumentSharing");
				if (sPListItem != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(sPListItem.Web.CurrentUser, sPListItem, sPListItem.Web.Site.SiteSubscription))
				{
					ULS.SendTraceTag(19784916u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.CanUserManagePermissions:SecurableObject is a listItem and is not allowed for reshare by external users", "DocumentSharing");
					return false;
				}
				if (sPWeb != null && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(sPWeb.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshareWeb(sPWeb, sPWeb.CurrentUser, sPWeb.Site.SiteSubscription))
				{
					ULS.SendTraceTag(19784917u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.CanUserManagePermissions:SecurableObject is a web and is not allowed for reshare by external users", "DocumentSharing");
					return false;
				}
			}
			if (secObject != null && secObject.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				return true;
			}
			if (sPListItem == null || !additivePerms || HttpContext.Current == null || SPKillSwitch.IsActivated(AppPermissionsElevationKillSwitch, "05/13/2016", "AppPermissionsElevationKillSwitch") || SPAppRequestContext.Current == null || SPAppRequestContext.Current.IsAppOnlyRequest)
			{
				ULS.SendTraceTag(19146132u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.CanUserManagePermissions:SecObject is not a ListItem. Checking for ManagePermissions", "DocumentSharing");
				secObject.CheckPermissions(SPBasePermissions.ManagePermissions);
				ULS.SendTraceTag(7094412u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.CanUserManagePermissions:Check succeeded.", "DocumentSharing");
			}
			else
			{
				string empty = string.Empty;
				ULS.SendTraceTag(19146133u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "DocumentSharingManager::CanUserManagePermissions(): Checking whether App has Edit Permissions.");
				if (!sPListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems))
				{
					return false;
				}
				empty = "allsites.fullcontrol";
				using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(empty))
				{
					using SPSite sPSite = new SPSite(sPListItem.Web.Site.Url);
					using SPWeb sPWeb2 = sPSite.OpenWeb(sPListItem.Web.ID);
					SPList sPList = sPWeb2.Lists[sPListItem.ParentList.ID];
					SPListItem itemById = sPList.GetItemById(sPListItem.ID);
					itemById.CheckPermissions(SPBasePermissions.ManagePermissions);
					ULS.SendTraceTag(19146134u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.CanUserManagePermissions:Check succeeded.", "DocumentSharing");
				}
			}
		}
		catch (UnauthorizedAccessException ex)
		{
			result = false;
			ULS.SendTraceTag(7094413u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.CanUserManagePermissions:{1}:{2}", "DocumentSharing", ex.Message, ex.ToString());
		}
		catch (Exception ex2)
		{
			result = false;
			ULS.SendTraceTag(7094414u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.CanUserManagePermissions:{1}:{2}", "DocumentSharing", ex2.Message, ex2.ToString());
		}
		return result;
	}

	private static void GetAnonLinks(SPSecurableObject secObject, bool includeAnonymousLinksInNotification, List<SPUser> viewUsers, List<SPUser> editUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit, out string anonymousLinkForView, out string anonymousLinkForEdit)
	{
		SharingLinkInfo sharingLinkInfo = null;
		anonymousLinkForView = null;
		anonymousLinkForEdit = null;
		Exception nonBlockingException = null;
		if (includeAnonymousLinksInNotification)
		{
			if (viewUsers.Count > 0 || externalLoginsForView.Count > 0)
			{
				anonymousLinkForView = EnsureAnonymousLink(secObject, bReadWrite: false, out sharingLinkInfo, out nonBlockingException);
			}
			if (editUsers.Count > 0 || externalLoginsForEdit.Count > 0)
			{
				anonymousLinkForEdit = EnsureAnonymousLink(secObject, bReadWrite: true, out sharingLinkInfo, out nonBlockingException);
			}
		}
	}

	internal static bool ChangePermissions(SPWeb web, SPSecurableObject secObject, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additivePermission, bool guestSignInRequired, List<UserSharingResult> updateResults, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification)
	{
		return ChangePermissions(web, secObject, userRoleAssignments, validateExistingPermissions, resolvedUsers, additivePermission, guestSignInRequired, updateResults, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, allowExternalSharing: true, propagateAcl: false);
	}

	internal static bool ChangePermissions(SPWeb web, SPSecurableObject secObject, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additivePermission, bool guestSignInRequired, List<UserSharingResult> updateResults, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl)
	{
		return ChangePermissions(web, secObject, userRoleAssignments, validateExistingPermissions, resolvedUsers, additivePermission, guestSignInRequired, updateResults, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, allowExternalSharing: true, propagateAcl);
	}

	internal static bool ChangePermissions(SPWeb web, SPSecurableObject secObject, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additivePermission, bool guestSignInRequired, List<UserSharingResult> updateResults, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool allowExternalSharing, bool propagateAcl)
	{
		bool result = true;
		if (!CanUserManagePermissions(secObject, additivePermission))
		{
			ULS.SendTraceTag(7094415u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "{0}.ChangePermissions:{1}", "DocumentSharing", SPResource.GetString("NoManagePermission", "ChangePermissions()"));
			return false;
		}
		userRoleAssignments = CleanupRoleAssignments(userRoleAssignments);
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
			ULS.SendTraceTag(7094416u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Retrieved SPUserCollection for resolvedUsers since it was passed in as null", "DocumentSharing");
		}
		DocumentSharingPrincipal.ConstructLists(web, userRoleAssignments, validateExistingPermissions, resolvedUsers, guestSignInRequired, includeAnonymousLinksInNotification, out var knownUsersList, out var unknownUsersList);
		ULS.SendTraceTag(7094417u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Granting bulk permissions to {1} known users.", "DocumentSharing", knownUsersList.Count);
		if (!SPKillSwitch.IsActivated(CheckUserSharingSettingsLogsKillSwitch, "10/27/2017", "Log resolved users count"))
		{
			ULS.SendTraceTag(25261524u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.ChangePermissions:Resolved users count:{1}", "DocumentSharing", resolvedUsers?.Count ?? 0);
		}
		if (knownUsersList != null)
		{
			bool flag = false;
			SPPrincipalInfo sPPrincipalInfo = null;
			using (new SPMonitoredScope("SPDocumentSharingManager.ChangePermissions Sharing settings check for existing guest user"))
			{
				foreach (DocumentSharingKnownPrincipal item in knownUsersList)
				{
					if (!SPKillSwitch.IsActivated(CheckUserSharingSettingsLogsKillSwitch, "10/27/2017", "Log information about user's PrincipalInfo"))
					{
						if (item.PrincipalInfo == null)
						{
							ULS.SendTraceTag(25261525u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.ChangePermissions:PrincipalInfo {1} is null.", "DocumentSharing", item.LoginName);
						}
						else
						{
							ULS.SendTraceTag(25261526u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.ChangePermissions:Show information about this principal. Email:{1}, UserPrincipalName:{2}, IsShareByEmailGuestUser:{3}", "DocumentSharing", item.PrincipalInfo.Email, item.PrincipalInfo.UserPrincipalName, item.PrincipalInfo.IsShareByEmailGuestUser);
						}
					}
					if (item.PrincipalInfo != null && item.PrincipalInfo.IsShareByEmailGuestUser)
					{
						flag = true;
						sPPrincipalInfo = item.PrincipalInfo;
						break;
					}
				}
				if (flag && !SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed(secObject, out var result2))
				{
					ULS.SendTraceTag(23725504u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "{0}.ChangePermissions:Sharing to existing guest users are not allowed. Failed Settings:{1}, existing guest:{2}.", "DocumentSharing", result2.FailureSetting, sPPrincipalInfo.PrincipalId);
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "EmailRecipientExternalUser"), -2130575132);
				}
			}
		}
		using (new SPMonitoredScope("SPDocumentSharingManager GrantPermissionBulk for Known users count: " + knownUsersList.Count))
		{
			SPSharingPermissionsHelper.GrantPermissionsBulk(web, secObject, knownUsersList, resolvedUsers, additivePermission, propagateAcl);
		}
		ULS.SendTraceTag(7094418u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Adding bulk invitations to {1} unknown users.", "DocumentSharing", unknownUsersList.Count);
		using (new SPMonitoredScope("SPDocumentSharingManager GrantPermissionBulk for Unknown users count: " + unknownUsersList.Count))
		{
			DocumentSharingUnknownPrincipal.AddInvitationsBulk(web, secObject, unknownUsersList, allowExternalSharing, customMessage, sendServerManagedNotification);
		}
		List<DocumentSharingPrincipal> first = new List<DocumentSharingPrincipal>();
		SPListItem sPListItem = secObject as SPListItem;
		foreach (DocumentSharingPrincipal dspda in first.Concat(knownUsersList).Concat(unknownUsersList))
		{
			if (dspda.PrincipalOperationAlreadyFailed)
			{
				ULS.SendTraceTag(7094419u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Operation failed for user result: [IsUserKnown={1}, Status={2}, Message={3}, User={4}, CurrentRole={5}]", "DocumentSharing", dspda.SharingResult.IsUserKnown.ToString(), dspda.SharingResult.Status.ToString(), dspda.SharingResult.Message, dspda.SharingResult.User, dspda.SharingResult.CurrentRole.ToString());
				updateResults.Add(dspda.SharingResult);
				continue;
			}
			try
			{
				DocumentSharingPrincipal.AssignAllowedPermissions(web.Site, dspda.SharingResult.IsUserKnown, dspda.SharingResult);
				if (sendServerManagedNotification && dspda.ShouldSendEmailNotification)
				{
					dspda.SetupEmailNotification(list, list2, list3, list4);
				}
				if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(sPListItem))
				{
					string text = string.Empty;
					bool flag2 = false;
					if (dspda.LoginName != null)
					{
						SPUser byLoginNoThrow = resolvedUsers.GetByLoginNoThrow(dspda.LoginName);
						if (byLoginNoThrow != null && byLoginNoThrow.IsShareByEmailGuestUser)
						{
							flag2 = true;
							text = byLoginNoThrow.Email;
						}
						else
						{
							DocumentSharingKnownPrincipal documentSharingKnownPrincipal = knownUsersList.Where((DocumentSharingKnownPrincipal c) => c.LoginName.Equals(dspda.LoginName, StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
							if (documentSharingKnownPrincipal != null && documentSharingKnownPrincipal.PrincipalInfo.IsShareByEmailGuestUser)
							{
								flag2 = true;
								text = documentSharingKnownPrincipal.PrincipalInfo.Email;
							}
						}
						if (flag2 && !string.IsNullOrWhiteSpace(text))
						{
							ULS.SendTraceTag(22156864u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentSharingManager::ChangePermissions: Notifying Owner for existing external user with email {0}.", text);
							OwnerNotificationForExistingExternalUsers(web, text, sPListItem);
						}
					}
					else
					{
						ULS.SendTraceTag(22156865u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DocumentSharingManager::ChangePermissions: user login name is null.");
					}
				}
				else
				{
					ULS.SendTraceTag(24127048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentSharingManager::ChangePermissions: Owner notification not sent because item was a OneNote Section Group.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094421u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.ChangePermissions:Exception encountered for user result: [IsUserKnown={1}, Status={2}, Message={3}, User={4}, CurrentRole={5}] , Exception:{6}", "DocumentSharing", dspda.SharingResult.IsUserKnown, dspda.SharingResult.Status, dspda.SharingResult.Message, dspda.SharingResult.User, dspda.SharingResult.CurrentRole, ex);
				dspda.SetSharingResultFailureAndMessage("ChangePermissions", ex);
			}
			updateResults.Add(dspda.SharingResult);
		}
		if (SPUtility.IsFlightActive(ExpFeatureId.IncludeLinkTypeInSharingEmail))
		{
			if (list.Count > 0 || list4.Count > 0)
			{
				SharingLinkInfo sharingLinkInfo = null;
				Exception nonBlockingException = null;
				if (includeAnonymousLinksInNotification)
				{
					EnsureAnonymousLink(secObject, bReadWrite: true, out sharingLinkInfo, out nonBlockingException);
				}
				SPSharingEmailHelper.SendResourceIsAvailableNotification(web, secObject, sharingLinkInfo, customMessage, web.CurrentUser, ccSender: true, list, list4);
			}
			if (list2.Count > 0 || list3.Count > 0)
			{
				SharingLinkInfo sharingLinkInfo2 = null;
				Exception nonBlockingException2 = null;
				if (includeAnonymousLinksInNotification)
				{
					EnsureAnonymousLink(secObject, bReadWrite: false, out sharingLinkInfo2, out nonBlockingException2);
				}
				SPSharingEmailHelper.SendResourceIsAvailableNotification(web, secObject, sharingLinkInfo2, customMessage, web.CurrentUser, ccSender: true, list2, list3);
			}
		}
		else
		{
			GetAnonLinks(secObject, includeAnonymousLinksInNotification, list2, list, list3, list4, out var anonymousLinkForView, out var anonymousLinkForEdit);
			if (list.Count > 0 || list4.Count > 0)
			{
				SendEmailNotifications(web, secObject, list, list4, customMessage, anonymousLinkForEdit);
			}
			if (list2.Count > 0 || list3.Count > 0)
			{
				SendEmailNotifications(web, secObject, list2, list3, customMessage, anonymousLinkForView);
			}
		}
		return result;
	}

	private static bool HasStandardRoles(SPWeb web)
	{
		bool flag = false;
		ULS.SendTraceTag(19510345u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPDocumentSharingManager.HasStandardRoles: Elevating Permissions to get standard roles.");
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
			return standardRoleDefinitions.HasStandardRoles;
		}
	}

	internal static bool IsSharingSupported(SPList list)
	{
		if (IsDocumentSharingEnabled(list) || HasStandardRoles(list.ParentWeb))
		{
			return true;
		}
		return false;
	}

	private static void OwnerNotificationForExistingExternalUsers(SPWeb web, string inviteeEmail, SPListItem itemRequested)
	{
		if (!(web.WebTemplate == "SPSPERS") || web.CurrentUser.LoginName == null || web.CurrentUser.LoginName.Equals(web.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("NotifyOwnerForExistingExternalUsers", TaggingUtilities.ReserveTag(22561294u), TaggingUtilities.ReserveTag(22561295u), TaggingUtilities.ReserveTag(22561296u));
		try
		{
			if (itemRequested != null)
			{
				string value = (SPKillSwitch.IsActivated(SPSharingEmailHelper.ManagePermissionsKillSwitchId, "2/15/2018", "Remove access link goes to manage permissions pane") ? string.Join("/", SPContext.Current.Web.Site.Url, SPUtility.GetLayoutsFolder(SPContext.Current.Web.Site), "start.aspx#/Documents/Forms/All.aspx?sharingDialogForListItemId=" + itemRequested.ID) : string.Join("/", SPContext.Current.Web.Site.Url, SPUtility.GetLayoutsFolder(SPContext.Current.Web.Site), "start.aspx#/Documents/Forms/All.aspx?managePermissionsForListItemId=" + itemRequested.ID + "&p=true"));
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("invitername", web.CurrentUser.Name);
				dictionary.Add("inviteremail", web.CurrentUser.Email);
				dictionary.Add("itemname", itemRequested.Name);
				dictionary.Add("inviteeemail", inviteeEmail);
				dictionary.Add("removelink", value);
				dictionary.Add("removeaccess", SPResource.GetString(CultureInfo.CurrentUICulture, "OwnerNotificationRemoveAccess"));
				dictionary.Add("notifytype", SPSharingEmailHelper.NotificationType.Share.ToString());
				dictionary.Add("filelink", SPObjectSharingInformation.GetDirectUrl(itemRequested, bEncode: true));
				dictionary.Add("itemtype", (itemRequested.Folder != null) ? "Folder" : ((itemRequested.File != null) ? "File" : string.Empty));
				dictionary.Add("dateshared", (itemRequested.Folder != null) ? itemRequested.Folder.TimeLastModified.ToString("d") : ((itemRequested.File != null) ? itemRequested.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty));
				Dictionary<string, string> dictionary2 = dictionary;
				if (dictionary2["itemtype"].Equals("Folder"))
				{
					dictionary2["OneNote"] = (SPSharingEmailHelper.IsOneNoteFile(itemRequested) ? ".one" : "0");
				}
				SPSharingEmailHelper.NotifyOwnerForExternalSharing(web, dictionary2);
				sPReliabilityMonitor.Success();
			}
			else
			{
				ULS.SendTraceTag(23094220u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentSharingManager::OwnerNotificationForExistingExternalUsers: itemrequested is null and we will not send owner notification.");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23094221u), "Item Requested is null.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22156866u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DocumentSharingManager::OwnerNotificationForExistingExternalUsers: failed to send owner notification for existing external user {0} with exception {1}.", inviteeEmail, ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23094222u), ex.ToString());
		}
	}

	[ClientCallable]
	public static bool IsDocumentSharingEnabled(SPList list)
	{
		bool result = false;
		if (list != null && list.RootFolder.Properties.ContainsKey("DocumentSharingEnabled"))
		{
			result = SPUtility.ParseBoolean(list.RootFolder.Properties["DocumentSharingEnabled"]);
		}
		return result;
	}

	[ClientCallable]
	public static bool CanMemberShare(SPList list)
	{
		return CanMemberShare(AclUIMode.DOCLIB, list, list.ParentWeb, additiveMode: true);
	}

	[ClientCallable]
	private static bool CanMemberShare(AclUIMode uiMode, SPSecurableObject securable, SPWeb web, bool additiveMode)
	{
		if (securable == null)
		{
			return false;
		}
		SPSharingHelper sPSharingHelper = new SPSharingHelper(uiMode, securable, null, web, additiveMode);
		return sPSharingHelper.MembersCanShareMode;
	}

	public static void SetDocumentSharingEnabled(SPList list, bool enabled)
	{
		if (IsDocumentSharingEnabled(list) != enabled)
		{
			list.RootFolder.Properties["DocumentSharingEnabled"] = enabled;
			list.RootFolder.Update();
		}
	}

	internal static bool VerifyResourceUrl(string resource)
	{
		if (resource == null || resource.Length == 0)
		{
			return false;
		}
		bool result = true;
		Uri uri = null;
		try
		{
			uri = new Uri(resource);
		}
		catch (Exception ex)
		{
			result = false;
			ULS.SendTraceTag(7094422u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.VerifyResourceUrl:{1}:{2}:{3}", "DocumentSharing", uri.ToString(), ex.Message, ex.ToString());
		}
		return result;
	}

	internal static bool VerifyResourceUrl(SPResourcePath resourcePath)
	{
		if (resourcePath != null)
		{
			return VerifyResourceUrl(SPResourcePath.GetDecodedUrlOrDefault(resourcePath));
		}
		return false;
	}

	[PoundPercentUnsafe(Message = "Use relevant Rest API", ID = "2ab007eb-2c69-410c-b874-5d2006f289f5")]
	private static void ProcessResource(string resourceAddress, string monitoredScopeName, bool verifySharingEnabled, ResourceProcessingCallback callback)
	{
		if (!VerifyResourceUrl(resourceAddress))
		{
			throw new ArgumentException(SPResource.GetString("InvalidInputURL", resourceAddress));
		}
		using (new SPMonitoredScope("SPDocumentSharingManager." + monitoredScopeName))
		{
			Uri uri = new Uri(resourceAddress);
			try
			{
				using SPSite sPSite = new SPSite(uri.ToString());
				if (verifySharingEnabled && !sPSite.ShareByLinkEnabled)
				{
					throw new InvalidOperationException(SPResource.GetString("AnonymousAccessNotAvailableMessage"));
				}
				using SPWeb sPWeb = sPSite.OpenWeb();
				string absolutePath = uri.AbsolutePath;
				if ((sPWeb.GetFolder(absolutePath).Exists && sPWeb.GetFolder(absolutePath).DocumentLibrary != null) || sPWeb.GetFile(absolutePath).Exists)
				{
					SPListItem listItem = sPWeb.GetListItem(absolutePath);
					SPList inList = ((listItem != null) ? listItem.ParentList : sPWeb.GetList(absolutePath));
					callback(sPWeb, inList, listItem);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7094423u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.{1}:{2}:{3}", "DocumentSharing", monitoredScopeName, ex.Message, ex.ToString());
				throw;
			}
		}
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "5894e5db-2dea-4b82-83cc-990a98c0d8c1")]
	public static string GetDocumentLink(string resourceAddress, bool bReadWrite)
	{
		string linkUrl = null;
		ProcessResource(resourceAddress, "GetDocumentLink", verifySharingEnabled: true, delegate(SPWeb inWeb, SPList inList, SPListItem inItem)
		{
			linkUrl = GetDocumentLink(inItem, bReadWrite);
		});
		return linkUrl;
	}

	internal static string GetDocumentLink(SPListItem inItem, bool bReadWrite)
	{
		string result = null;
		ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(inItem);
		if (iSPShareableByLinkObject != null)
		{
			SharingLinkInfo sharingLinkInfo = null;
			result = iSPShareableByLinkObject.GetSharingLink(bReadWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
		}
		else
		{
			ULS.SendTraceTag(7094424u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.GetDocumentLink: Shareable Link object not found", "DocumentSharing");
		}
		return result;
	}

	internal static void GetDocumentLinks(SPListItem inItem, SPShareByLinkHelper.SharingType sharingType, out string readLink, out string editLink, bool bReturnExpiredLinks)
	{
		ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(inItem);
		if (iSPShareableByLinkObject != null)
		{
			SharingLinkInfo sharingLinkInfo = null;
			if (iSPShareableByLinkObject.CanGetSharingLink(isReadWrite: false, sharingType))
			{
				readLink = iSPShareableByLinkObject.GetSharingLink(isReadWrite: false, sharingType, null, out sharingLinkInfo);
				if (!bReturnExpiredLinks && !ValidateSharingLinkExpiration(inItem, sharingLinkInfo))
				{
					readLink = null;
				}
			}
			else
			{
				readLink = null;
			}
			if (iSPShareableByLinkObject.CanGetSharingLink(isReadWrite: true, sharingType))
			{
				editLink = iSPShareableByLinkObject.GetSharingLink(isReadWrite: true, sharingType, null, out sharingLinkInfo);
				if (!bReturnExpiredLinks && !ValidateSharingLinkExpiration(inItem, sharingLinkInfo))
				{
					editLink = null;
				}
			}
			else
			{
				editLink = null;
			}
		}
		else
		{
			readLink = null;
			editLink = null;
			ULS.SendTraceTag(7094425u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.GetDocumentLink: Shareable Link object not found", "DocumentSharing");
		}
	}

	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.ShareLink instead", AlternateNotImplemented = true, ID = "b54f04a0-d062-4003-a0f1-3173d8b33955")]
	public static string SetDocumentLink(string resourceAddress, bool bReadWrite, bool bClearLink)
	{
		string linkUrl = null;
		ProcessResource(resourceAddress, "SetDocumentLink", verifySharingEnabled: true, delegate(SPWeb inWeb, SPList inList, SPListItem inItem)
		{
			linkUrl = SetDocumentLink(inItem, SPShareByLinkHelper.SharingType.Default, bReadWrite, bClearLink, bRefreshExpiredLink: false);
		});
		return linkUrl;
	}

	internal static string SetDocumentLink(SPListItem inItem, SPShareByLinkHelper.SharingType sharingType, bool bReadWrite, bool bClearLink, bool bRefreshExpiredLink)
	{
		string result = null;
		if (inItem != null)
		{
			ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(inItem);
			if (iSPShareableByLinkObject != null)
			{
				if (bClearLink)
				{
					iSPShareableByLinkObject.UnshareLink(bReadWrite, sharingType, SPShareByLinkHelper.ShareByLinkOptions.None);
				}
				else
				{
					SharingLinkInfo sharingLinkInfo = null;
					result = iSPShareableByLinkObject.ShareByLink(bReadWrite, sharingType, null, out sharingLinkInfo);
					if (bRefreshExpiredLink && !ValidateSharingLinkExpiration(inItem, sharingLinkInfo))
					{
						iSPShareableByLinkObject.UnshareLink(bReadWrite, sharingType, SPShareByLinkHelper.ShareByLinkOptions.None);
						result = iSPShareableByLinkObject.ShareByLink(bReadWrite, sharingType, null, out sharingLinkInfo);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(7094426u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.SetDocumentLink: Shareable Link object not found", "DocumentSharing");
			}
		}
		return result;
	}

	[ClientCallable]
	[PoundPercentUnsafe(Message = "Use SPSecurableObjectExtensions.UpdateDocumentSharingInfo instead", ID = "933f8278-0455-43bb-837c-2803c7944c43")]
	public static List<UserSharingResult> UpdateDocumentSharingInfo(string resourceAddress, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl = false)
	{
		List<UserSharingResult> results = new List<UserSharingResult>();
		if (userRoleAssignments == null || userRoleAssignments.Count == 0)
		{
			throw new ArgumentException(SPResource.GetString("InvalidRoleAssignments"));
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx))
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (userRoleAssignments != null && userRoleAssignments.Count > 0)
			{
				foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<User={0},Role={1}>;", new object[2] { userRoleAssignment.UserId, userRoleAssignment.Role }));
				}
			}
			ULS.SendTraceTag(7094427u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "{0}.UpdateDocumentSharingInfo:resourceAddress={1},userRoleAssignments={2},validateExistingPermissions={3},additiveMode={4},sendServerManagedNotification={5},customMessage={6},includeAnonymousLinksInNotification={7}", "DocumentSharing", resourceAddress, stringBuilder.ToString(), validateExistingPermissions.ToString(), additiveMode.ToString(), sendServerManagedNotification.ToString(), customMessage, includeAnonymousLinksInNotification.ToString());
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPDocumentSharingManager.UpdateDocumentSharingInfo", TaggingUtilities.ReserveTag(18917216u), TaggingUtilities.ReserveTag(18917217u), TaggingUtilities.ReserveTag(18917218u));
		try
		{
			int webTemplateId = -1;
			ProcessResource(resourceAddress, "UpdateDocumentSharingInfo", verifySharingEnabled: false, delegate(SPWeb inWeb, SPList inList, SPListItem inItem)
			{
				ULS.SendTraceTag(7094428u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "{0}.UpdateDocumentSharingInfo:inWeb={1},inList={2},inItem={3}", "DocumentSharing", (inWeb != null) ? inWeb.Url : "null", (inList != null) ? inList.ID.ToString() : "null", (inItem != null) ? inItem.ID.ToString() : "null");
				results = UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, null, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl);
				webTemplateId = inWeb.WebTemplateId;
			});
			int num = 0;
			int num2 = 0;
			if (results != null)
			{
				foreach (UserSharingResult item in results)
				{
					if (item.IsUserKnown)
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("webTemplate", webTemplateId);
			dictionary.Add("numberOfKnownUsers", num);
			dictionary.Add("numberOfExternalUSers", num2);
			Dictionary<string, object> properties = dictionary;
			sPReliabilityMonitor.Success(properties);
			return results;
		}
		catch (UnauthorizedAccessException)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917219u), "Unauthorized access exception");
			throw;
		}
		catch (FileNotFoundException)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917248u), "File not found exception");
			throw;
		}
		catch (InvalidOperationException ex3)
		{
			if (ex3.Data != null && ex3.Data.Contains("UpdateDocumentSharingInfoFailure"))
			{
				UpdateDocumentSharingInfoFailure? updateDocumentSharingInfoFailure = ex3.Data["UpdateDocumentSharingInfoFailure"] as UpdateDocumentSharingInfoFailure?;
				if (updateDocumentSharingInfoFailure.HasValue)
				{
					if (updateDocumentSharingInfoFailure == UpdateDocumentSharingInfoFailure.InvalidRoleAssignment)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917249u), "Invalid role assignment");
						throw;
					}
					UpdateDocumentSharingInfoFailure? updateDocumentSharingInfoFailure2 = updateDocumentSharingInfoFailure;
					if (updateDocumentSharingInfoFailure2.GetValueOrDefault() == UpdateDocumentSharingInfoFailure.UnsupportedList && updateDocumentSharingInfoFailure2.HasValue)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18917250u), "Unsupported list");
						throw;
					}
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18917251u), "Unexpected UpdateDocumentSharingInfoFailure");
			}
			else if (ex3.Data != null && ex3.Data.Contains(ObjectSharingContext.ShareFailureKey))
			{
				ObjectSharingContext.ShareFailure? shareFailure = ex3.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?;
				if (shareFailure.HasValue && shareFailure == ObjectSharingContext.ShareFailure.ClaimNotAllowed)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21528673u), "EveryoneClaimNotAllowed");
					throw;
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18917252u), "Unexpected invalid operation exception");
			}
			throw;
		}
		catch (SPException ex4)
		{
			switch (ex4.ErrorCode)
			{
			case -2147023556:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202642u), ex4);
				break;
			case -2130575139:
			case -2130575138:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202643u), "Unable to use SPRemoteWeb.");
				break;
			case -2130575133:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19202644u), "Email body too long.");
				break;
			case -2147024684:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992846u), ex4);
				break;
			case -2147352566:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798665u), ex4);
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19202645u), ex4);
				break;
			}
			throw;
		}
		catch (Exception ex5)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex5);
			throw;
		}
	}

	internal static List<UserSharingResult> UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification)
	{
		return UpdateDocumentSharingInfo(inWeb, inList, inItem, userRoleAssignments, validateExistingPermissions, resolvedUsers, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl: false);
	}

	internal static List<UserSharingResult> UpdateDocumentSharingInfo(SPWeb inWeb, SPList inList, SPListItem inItem, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, SPUserCollection resolvedUsers, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl, bool recordActivity = true)
	{
		List<UserSharingResult> results = new List<UserSharingResult>();
		SPSecurableObject secObject = ((inItem != null) ? ((SPSecurableObject)inItem) : ((SPSecurableObject)inList));
		bool localMembersCanShare = CanMemberShare(AclUIMode.DOCUMENT, inItem, inWeb, additiveMode);
		if (!IsSharingSupported(inList) && !localMembersCanShare)
		{
			InvalidOperationException ex = new InvalidOperationException(SPResource.GetString("SharingMethodNotSupported", "UpdateDocumentSharingInfo"));
			ex.Data.Add("UpdateDocumentSharingInfoFailure", UpdateDocumentSharingInfoFailure.UnsupportedList);
			throw ex;
		}
		if (localMembersCanShare)
		{
			foreach (UserRoleAssignment userRoleAssignment in userRoleAssignments)
			{
				if (userRoleAssignment.Role == Role.Owner)
				{
					InvalidOperationException ex2 = new InvalidOperationException(SPResource.GetString("SharingMethodNotSupported", "UpdateDocumentSharingInfo"));
					ex2.Data.Add("UpdateDocumentSharingInfoFailure", UpdateDocumentSharingInfoFailure.InvalidRoleAssignment);
					throw ex2;
				}
			}
		}
		SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(localMembersCanShare, delegate
		{
			ULS.SendTraceTag(18706576u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.UpdateDocumentSharingInfo: Current Identity can share: {0}. Trying to change appropriate permissions.", localMembersCanShare.ToString());
			if (localMembersCanShare)
			{
				foreach (UserRoleAssignment userRoleAssignment2 in userRoleAssignments)
				{
					SPAudit.WriteAuditEvent(inWeb, inWeb.Url, SPAuditItemType.Document, SPAuditEventType.SecGroupMemberAdd, "DocumentSharingManager.cs", "SPDocumentSharingManager.UpdateDocumentSharingInfo", string.Format(CultureInfo.InvariantCulture, "<Sharer>{0}</Sharer><Sharees>{1}</Sharees><Role>{2}</Role>", new object[3]
					{
						inWeb.CurrentUser.ID,
						userRoleAssignment2.UserId,
						userRoleAssignment2.Role
					}));
				}
			}
			if (!ChangePermissions(inWeb, secObject, userRoleAssignments, validateExistingPermissions, resolvedUsers, additiveMode, guestSignInRequired: true, results, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl))
			{
				throw new UnauthorizedAccessException(SPResource.GetString("NoPermissionMessage"));
			}
		});
		if (inItem != null && sendServerManagedNotification && recordActivity && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.LogShareObjectToActivities))
		{
			List<SPUser> list = new List<SPUser>();
			List<string> list2 = new List<string>();
			if (results != null)
			{
				foreach (UserSharingResult item2 in results)
				{
					if (!item2.IsUserKnown || item2.CurrentRole != Role.None)
					{
						list2.Add(item2.Email);
					}
				}
			}
			if (resolvedUsers != null)
			{
				foreach (SPUser resolvedUser in resolvedUsers)
				{
					list.Add(resolvedUser);
				}
			}
			ULS.SendTraceTag(24383961u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.UpdateDocumentSharingInfo: Logging sharing to Activities Table. InternalUsersCount: {0}; ExternalUsersCount: {1}", list.Count, list2.Count);
			SPActivityObject activityObj = SPActivityObjectFactory.CreateSPSharingActivityObject(inItem, list, list2, SharingActivityType.ShareObject);
			SPActivityController.ProcessActivity(activityObj);
		}
		return results;
	}

	[ClientCallableMethod]
	[PoundPercentUnsafe(Message = "Use RemoveItemsFromSharedWithMeViewByPath", ID = "e8fb7a48-9b27-4f26-8352-ea895022596d")]
	internal static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeView(IList<string> itemUrls)
	{
		try
		{
			FlagRemovedItemFromItemReference(itemUrls);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(23737921u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeView: Exception while calling FlagRemovedItemFromItemReference: {0}", ex.ToString());
		}
		if (itemUrls == null || itemUrls.Count == 0)
		{
			ULS.SendTraceTag(21845451u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeView: Called API with invalid or null itemPaths.");
			throw new ArgumentNullException("itemPaths");
		}
		List<SPResourcePath> list = new List<SPResourcePath>(itemUrls.Count);
		foreach (string itemUrl in itemUrls)
		{
			list.Add(SPResourcePath.FromLegacyUrl(itemUrl));
		}
		return RemoveItemsFromSharedWithMeViewByPath(list);
	}

	private static void FlagRemovedItemFromItemReference(IList<string> itemUrls)
	{
		if (itemUrls == null || itemUrls.Count == 0)
		{
			return;
		}
		IRStorageManager sPIRStorageManager = IRStorageManager.GetSPIRStorageManager();
		Collection<IRReference> collection = sPIRStorageManager.ReferenceReadAllItems(0, 500, "Modified", isAscendingSort: false, isHidden: false, allowExternal: true, allowInaccessible: false);
		if (collection == null || collection.Count == 0)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>(itemUrls, StringComparer.OrdinalIgnoreCase);
		foreach (IRReference item in collection)
		{
			if (hashSet.Contains(SPHttpUtility.UrlPathDecode(item.RemoteItemPath, allowHashParameter: true)))
			{
				try
				{
					ULS.SendTraceTag(24127561u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.FlagRemovedItemFromItemReference: found a matching IR with RemoteItemPath, {0}", item.RemoteItemPath);
					IRReference iRReference = new IRReference();
					iRReference.OwnerTenantId = item.OwnerTenantId;
					iRReference.RemoteItemSiteId = item.RemoteItemSiteId;
					iRReference.RemoteItemWebId = item.RemoteItemWebId;
					iRReference.RemoteItemListId = item.RemoteItemListId;
					iRReference.RemoteItemItemId = item.RemoteItemItemId;
					iRReference.SWMHidden = true;
					IRReference iRReference2 = iRReference;
					sPIRStorageManager.ReferenceUpdate(iRReference2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23737922u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.FlagRemovedItemFromItemReference: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", ex);
				}
			}
		}
	}

	private static List<SharedWithMeViewItemRemovalResult> FlagRemovedItemFromItemReferenceNew(IList<string> itemUrls)
	{
		if (itemUrls == null || itemUrls.Count == 0)
		{
			return new List<SharedWithMeViewItemRemovalResult>();
		}
		Dictionary<string, SharedWithMeViewItemRemovalResult> dictionary = new Dictionary<string, SharedWithMeViewItemRemovalResult>(StringComparer.OrdinalIgnoreCase);
		foreach (string itemUrl in itemUrls)
		{
			if (!dictionary.ContainsKey(itemUrl))
			{
				dictionary.Add(itemUrl, new SharedWithMeViewItemRemovalResult());
				continue;
			}
			ULS.SendTraceTag(25744858u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.FlagRemovedItemFromItemReferenceNew: duplicated url, {0}", itemUrl);
		}
		IRStorageManager sPIRStorageManager = IRStorageManager.GetSPIRStorageManager();
		Collection<IRReference> collection = sPIRStorageManager.ReferenceReadAllItems(0, 500, "Modified", isAscendingSort: false, isHidden: false, allowExternal: true, allowInaccessible: false);
		if (collection == null || collection.Count == 0)
		{
			return dictionary.Values.ToList();
		}
		foreach (IRReference item in collection)
		{
			string key = SPHttpUtility.UrlPathDecode(item.RemoteItemPath, allowHashParameter: true);
			if (dictionary.ContainsKey(key))
			{
				try
				{
					ULS.SendTraceTag(25744859u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.FlagRemovedItemFromItemReferenceNew: found a matching IR with RemoteItemPath, {0}", item.RemoteItemPath);
					IRReference iRReference = new IRReference();
					iRReference.OwnerTenantId = item.OwnerTenantId;
					iRReference.RemoteItemSiteId = item.RemoteItemSiteId;
					iRReference.RemoteItemWebId = item.RemoteItemWebId;
					iRReference.RemoteItemListId = item.RemoteItemListId;
					iRReference.RemoteItemItemId = item.RemoteItemItemId;
					iRReference.SWMHidden = true;
					IRReference iRReference2 = iRReference;
					sPIRStorageManager.ReferenceUpdate(iRReference2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25744860u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.FlagRemovedItemFromItemReferenceNew: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", ex);
					dictionary[key] = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem"), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
				}
			}
		}
		return dictionary.Values.ToList();
	}

	private static SharedWithMeViewItemRemovalResult RemoveItemFromSharedWithMeView(string itemUrl, ref SharedWithMeRemovedItem removedItem)
	{
		bool flag = false;
		SharedWithMeViewItemRemovalResult result;
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveItemFromSharedWithMeView", TaggingUtilities.ReserveTag(17114325u), TaggingUtilities.ReserveTag(17114326u), TaggingUtilities.ReserveTag(17114327u));
			ULS.SendTraceTag(18093144u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: current user will be removed from SharedWith column on item {0}.", itemUrl);
			SPListItem sPListItem = null;
			using (SPSite sPSite = new SPSite(itemUrl))
			{
				Guid guid = ((SPContext.Current.Site.SiteSubscription == null) ? Guid.Empty : ((Guid)SPContext.Current.Site.SiteSubscription.Id));
				Guid guid2 = ((sPSite.SiteSubscription == null) ? Guid.Empty : ((Guid)sPSite.SiteSubscription.Id));
				if (!guid.Equals(guid2))
				{
					ULS.SendTraceTag(18093145u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Target site subscription ID {0} does not match with current site subscription ID {1}", guid2, guid);
					result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18093146u), $"DocumentSharingManager.RemoveItemsFromSharedWithMeView: Called API with itemUrl not in same tenant at location: {itemUrl}.");
					return result;
				}
				try
				{
					using SPWeb sPWeb = sPSite.OpenWeb();
					removedItem.SiteId = sPSite.ID;
					removedItem.WebId = sPWeb.ID;
					sPListItem = sPWeb.GetListItem(itemUrl);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22902883u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", ex);
				}
			}
			if (sPListItem == null)
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114328u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find list item in web. Item: {0}.", new object[1] { itemUrl }));
				return result;
			}
			SPField sPField = sPListItem.ParentList.Fields.GetFieldById(new Guid("{EF991A83-108D-4407-8EE5-CCC0C3D836B9}"), bThrowException: false);
			if (sPField == null)
			{
				ULS.SendTraceTag(17670164u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't find SharedWithField by ID. Trying to find it by internal name instead.");
				sPField = sPListItem.ParentList.Fields.GetFieldByInternalName("SharedWithUsers", bThrowException: false);
				if (sPField == null)
				{
					result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114329u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find SharedWith field in list. Item: {0}.", new object[1] { itemUrl }));
					return result;
				}
			}
			removedItem.UniqueId = sPListItem.UniqueId;
			removedItem.DateRemoved = DateTime.UtcNow;
			object obj = sPListItem[sPField.InternalName];
			if (obj == null)
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(17114330u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item does not have a SharedWith column. Item: {0}.", new object[1] { itemUrl }));
				return result;
			}
			if (!(obj is SPFieldUserValueCollection sPFieldUserValueCollection))
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114331u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item's SharedWith column is not of the right type. Item: {0}.", new object[1] { itemUrl }));
				return result;
			}
			ULS.SendTraceTag(17114332u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Processing SharedWith column for item containing " + sPFieldUserValueCollection.Count + " users.");
			for (int i = 0; i < sPFieldUserValueCollection.Count; i++)
			{
				if (sPFieldUserValueCollection[i].User != null && sPFieldUserValueCollection[i].User.LoginName == SPContext.Current.Web.CurrentUser.LoginName)
				{
					sPFieldUserValueCollection.RemoveAt(i--);
					flag = true;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(17114333u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Updating SharedWith column on item {0} to remove current user {1}.", itemUrl, SPContext.Current.Web.CurrentUser.LoginName);
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.EventData.Add("AffectedODB", SPContext.Current.Web.Url);
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteItem(SharePointAuditOperation.RemovedFromSharedWithMe, sPListItem, sPAuditContext);
				sPListItem[sPField.InternalName] = sPFieldUserValueCollection;
				sPListItem.SystemUpdate();
				result = new SharedWithMeViewItemRemovalResult();
				sPReliabilityMonitor.Success();
			}
			else
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17114334u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find current user in item's SharedWith column. Item: {0}, User: {1}", new object[2]
				{
					itemUrl,
					SPContext.Current.Web.CurrentUser.LoginName
				}));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(17114335u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Unhandled exception:" + ex2);
			result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem"), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
		}
		return result;
	}

	[ClientCallableMethod]
	internal static ReadOnlyCollection<SharedWithMeViewItemRemovalResult> RemoveItemsFromSharedWithMeViewByPath(IList<SPResourcePath> itemPaths)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveItemsFromSharedWithMeViewByPath", TaggingUtilities.ReserveTag(21845452u), TaggingUtilities.ReserveTag(21845453u), TaggingUtilities.ReserveTag(21845454u));
		if (itemPaths == null || itemPaths.Count == 0)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845456u), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Called API with invalid or null itemPaths.");
			throw new ArgumentNullException("itemPaths");
		}
		if (SPContext.Current.Web.WebTemplateId != 21)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845457u), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Called API on site template that wasn't a personal site.");
			throw new InvalidOperationException(SPResource.GetString("SharedWithMeError_SiteIsNotPersonalSite"));
		}
		if (itemPaths.Count > 200)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845458u), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Too many items requested to be removed: " + itemPaths.Count + ".");
			throw new InvalidOperationException(SPResource.GetString("SharedWithMeError_TooManyItems"));
		}
		try
		{
			List<SharedWithMeViewItemRemovalResult> list = new List<SharedWithMeViewItemRemovalResult>();
			try
			{
				List<string> itemUrls = itemPaths.Select((SPResourcePath path) => path.DecodedUrl).ToList();
				list = FlagRemovedItemFromItemReferenceNew(itemUrls);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23737923u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Exception while calling FlagRemovedItemFromItemReference: {0}", ex.ToString());
			}
			List<SharedWithMeViewItemRemovalResult> list2 = new List<SharedWithMeViewItemRemovalResult>();
			List<SharedWithMeRemovedItem> list3 = new List<SharedWithMeRemovedItem>();
			for (int num = 0; num < itemPaths.Count; num++)
			{
				SPResourcePath sPResourcePath = itemPaths[num];
				SharedWithMeViewItemRemovalResult sharedWithMeViewItemRemovalResult;
				if (string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(sPResourcePath)))
				{
					sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845459u), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Called API with null or empty itemPath at location: ." + num);
				}
				else
				{
					SharedWithMeRemovedItem removedItem = new SharedWithMeRemovedItem();
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						sharedWithMeViewItemRemovalResult = RemoveItemFromSharedWithMeView(sPResourcePath, ref removedItem);
					}
					if (sharedWithMeViewItemRemovalResult.Success)
					{
						list3.Add(removedItem);
					}
					else
					{
						if (removedItem.UniqueId != Guid.Empty)
						{
							list3.Add(removedItem);
						}
						if (sharedWithMeViewItemRemovalResult.ErrorCode != RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem)
						{
							try
							{
								using SPSite sPSite = new SPSite(sPResourcePath);
								using SPWeb sPWeb = sPSite.OpenWeb();
								sPWeb.GetListItem(sPResourcePath);
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(21845460u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Checked that user doesn't have permissions to view the item so we will return a generic error message. Exception:" + ex2);
								sharedWithMeViewItemRemovalResult = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem"), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
							}
						}
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845461u), "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Failed to remove at least one item from SharedWithMe list.");
					}
				}
				list2.Add(sharedWithMeViewItemRemovalResult);
			}
			if (list3.Count > 0)
			{
				List<SharedWithMeRemovedItem> listOfRemovedItems = SharedWithMeRemovedItem.GetListOfRemovedItems(SPContext.Current.Web);
				for (int num2 = 0; num2 < list3.Count; num2++)
				{
					listOfRemovedItems.Add(list3[num2]);
				}
				SharedWithMeRemovedItem.SetListOfRemovedItems(SPContext.Current.Web, listOfRemovedItems);
			}
			sPReliabilityMonitor.Success(new Dictionary<string, object> { { "UrlCount", itemPaths.Count } });
			return list.AsReadOnly();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(21845462u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.RemoveItemsFromSharedWithMeViewByPath: Unhandled exception:" + ex3);
			throw;
		}
	}

	private static SharedWithMeViewItemRemovalResult RemoveItemFromSharedWithMeView(SPResourcePath itemPath, ref SharedWithMeRemovedItem removedItem)
	{
		bool flag = false;
		SharedWithMeViewItemRemovalResult result;
		try
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("RemoveItemFromSharedWithMeView", TaggingUtilities.ReserveTag(21845463u), TaggingUtilities.ReserveTag(21845464u), TaggingUtilities.ReserveTag(21845465u));
			ULS.SendTraceTag(21845466u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: current user will be removed from SharedWith column on item {0}.", itemPath.DecodedUrl);
			SPListItem sPListItem = null;
			using (SPSite sPSite = new SPSite(itemPath))
			{
				Guid guid = ((SPContext.Current.Site.SiteSubscription == null) ? Guid.Empty : ((Guid)SPContext.Current.Site.SiteSubscription.Id));
				Guid guid2 = ((sPSite.SiteSubscription == null) ? Guid.Empty : ((Guid)sPSite.SiteSubscription.Id));
				if (!guid.Equals(guid2))
				{
					ULS.SendTraceTag(21845467u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Target site subscription ID {0} does not match with current site subscription ID {1}", guid2, guid);
					result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845468u), $"DocumentSharingManager.RemoveItemsFromSharedWithMeView: Called API with itemPath not in same tenant at location: {itemPath.DecodedUrl}.");
					return result;
				}
				try
				{
					using SPWeb sPWeb = sPSite.OpenWeb();
					removedItem.SiteId = sPSite.ID;
					removedItem.WebId = sPWeb.ID;
					sPListItem = sPWeb.GetListItem(itemPath);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22902912u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't FlagRemovedItemFromItemReference. Unhandled exception:{0}", ex);
				}
			}
			if (sPListItem == null)
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidListItem"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidListItem);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845469u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find list item in web. Item: {0}.", new object[1] { itemPath.DecodedUrl }));
				return result;
			}
			SPField sPField = sPListItem.ParentList.Fields.GetFieldById(new Guid("{EF991A83-108D-4407-8EE5-CCC0C3D836B9}"), bThrowException: false);
			if (sPField == null)
			{
				ULS.SendTraceTag(21845470u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Couldn't find SharedWithField by ID. Trying to find it by internal name instead.");
				sPField = sPListItem.ParentList.Fields.GetFieldByInternalName("SharedWithUsers", bThrowException: false);
				if (sPField == null)
				{
					result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845471u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find SharedWith field in list. Item: {0}.", new object[1] { itemPath.DecodedUrl }));
					return result;
				}
			}
			removedItem.UniqueId = sPListItem.UniqueId;
			removedItem.DateRemoved = DateTime.UtcNow;
			object obj = sPListItem[sPField.InternalName];
			if (obj == null)
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845472u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item does not have a SharedWith column. Item: {0}.", new object[1] { itemPath.DecodedUrl }));
				return result;
			}
			if (!(obj is SPFieldUserValueCollection sPFieldUserValueCollection))
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845473u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Item's SharedWith column is not of the right type. Item: {0}.", new object[1] { itemPath.DecodedUrl }));
				return result;
			}
			ULS.SendTraceTag(21845474u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Processing SharedWith column for item containing " + sPFieldUserValueCollection.Count + " users.");
			for (int i = 0; i < sPFieldUserValueCollection.Count; i++)
			{
				if (sPFieldUserValueCollection[i].User != null && sPFieldUserValueCollection[i].User.LoginName == SPContext.Current.Web.CurrentUser.LoginName)
				{
					sPFieldUserValueCollection.RemoveAt(i--);
					flag = true;
				}
			}
			if (flag)
			{
				ULS.SendTraceTag(21845475u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Updating SharedWith column on item {0} to remove current user {1}.", itemPath.DecodedUrl, SPContext.Current.Web.CurrentUser.LoginName);
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.EventData.Add("AffectedODB", SPContext.Current.Web.Url);
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteItem(SharePointAuditOperation.RemovedFromSharedWithMe, sPListItem, sPAuditContext);
				sPListItem[sPField.InternalName] = sPFieldUserValueCollection;
				sPListItem.SystemUpdate();
				result = new SharedWithMeViewItemRemovalResult();
				sPReliabilityMonitor.Success();
			}
			else
			{
				result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_InvalidItemSharing"), RemoveItemsFromSharedWithMeViewErrorCode.InvalidItemSharing);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845504u), string.Format(CultureInfo.InvariantCulture, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Could not find current user in item's SharedWith column. Item: {0}, User: {1}", new object[2]
				{
					itemPath.DecodedUrl,
					SPContext.Current.Web.CurrentUser.LoginName
				}));
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(21845505u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "DocumentSharingManager.RemoveItemFromSharedWithMeView: Unhandled exception:" + ex2);
			result = new SharedWithMeViewItemRemovalResult(SPResource.GetString("SharedWithMeError_UnableToRemoveItem"), RemoveItemsFromSharedWithMeViewErrorCode.UnableToRemoveItem);
		}
		return result;
	}

	private static void FlagRemovedItemFromItemReference(SPListItem item, SPSite site, SPWeb web)
	{
		SPSiteSubscription siteSubscription = site.SiteSubscription;
		Guid ownerTenantId = ((siteSubscription == null) ? SPSiteSubscriptionIdentifier.Default : siteSubscription.Id);
		IRReference iRReference = new IRReference();
		iRReference.OwnerTenantId = ownerTenantId;
		iRReference.RemoteItemSiteId = site.ID;
		iRReference.RemoteItemWebId = web.ID;
		iRReference.RemoteItemListId = item.ParentList.ID;
		iRReference.RemoteItemItemId = item.ID;
		iRReference.SWMHidden = true;
		IRReference iRReference2 = iRReference;
		IRStorageManager sPIRStorageManager = IRStorageManager.GetSPIRStorageManager();
		sPIRStorageManager.ReferenceUpdate(iRReference2);
	}
}
