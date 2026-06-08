using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPSharingByLinkHelper
{
	internal const string AnonymousInvitationId = "anonymous";

	internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return EnsureSharingLink(target, readWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
	}

	internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return EnsureSharingLink(target, readWrite, type, null, out sharingLinkInfo);
	}

	internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, DateTime? expiration)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return EnsureSharingLink(target, readWrite, SPShareByLinkHelper.SharingType.Default, expiration, out sharingLinkInfo);
	}

	internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return EnsureSharingLink(target, readWrite, type, expiration, out sharingLinkInfo);
	}

	internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
	{
		string text = null;
		sharingLinkInfo = null;
		if (target is SPListItem sPListItem)
		{
			ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem);
			bool flag = false;
			if (iSPShareableByLinkObject != null)
			{
				SPSite site = sPListItem.Web.Site;
				if ((type == SPShareByLinkHelper.SharingType.Organization && sPListItem.Web.EnableCompanyWideSharingLinks) || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site))
				{
					text = iSPShareableByLinkObject.ShareByLink(readWrite, type, expiration, out sharingLinkInfo);
				}
				else
				{
					flag = true;
				}
				if (text == null)
				{
					ULS.SendTraceTag(17879424u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingByLinkHelper.EnsureSharingLink : Share by link failed.");
					if (flag)
					{
						throw new SPException(SPResource.GetString(sPListItem.Web.LanguageCulture, "ShareByLink_Disabled"), -2130575132);
					}
					throw new SPException(SPResource.GetString(sPListItem.Web.LanguageCulture, "ShareByLink_EnsureLinkFailed"), -2130575131);
				}
				return text;
			}
			InvalidOperationException ex = new InvalidOperationException();
			ex.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.ListItemNotShareableByLink.ToString());
			throw ex;
		}
		InvalidOperationException ex2 = new InvalidOperationException();
		ex2.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.ListItemNotFound.ToString());
		throw ex2;
	}

	internal static void SetAnonymousNotification(SPListItem listItem, SharingLinkStatus notifyType, string fileLink)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("NotifyOwnerForAnonymousLinks", TaggingUtilities.ReserveTag(22561297u), TaggingUtilities.ReserveTag(22561298u), TaggingUtilities.ReserveTag(22561299u));
		try
		{
			if (fileLink == null)
			{
				ULS.SendTraceTag(20555287u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:SetAnonymousNotification. We can not send anonymous notification to the site owner since file link is null");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22561300u), "SPSharingByLinkHelper:SetAnonymousNotifications send owner anonymous link invitations failed with expected failure: FileLink is null.");
				return;
			}
			if (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(listItem))
			{
				ULS.SendTraceTag(24127051u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:SetAnonymousNotification. We should not send anonymous notification to the site owner since file is a onenote section group");
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24127052u), "SPSharingByLinkHelper:SetAnonymousNotifications send owner anonymous link invitations failed with expected failure: file is onenote section group.");
			}
			ULS.SendTraceTag(20555288u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingByLinkHelper:SetAnonymousNotification. Sending anonymous notification to the site owner for Item Id {0}.", listItem.ID);
			SPUser currentUser = listItem.Web.CurrentUser;
			Uri invitationLink = SPAccessRequestsUtility.GetInvitationLink(listItem.Web, listItem.ParentList, listItem, "anonymous");
			string text = ((invitationLink != null) ? invitationLink.AbsoluteUri : null);
			string value = text.Replace("acceptinvite.aspx", "RevokeInvite.aspx");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("invitername", currentUser.Name);
			dictionary.Add("inviteremail", currentUser.Email);
			dictionary.Add("inviteeemail", "anonymous");
			dictionary.Add("itemname", listItem.Name);
			dictionary.Add("removelink", value);
			dictionary.Add("notifytype", ((SPSharingEmailHelper.NotificationType)notifyType).ToString());
			dictionary.Add("filelink", fileLink);
			dictionary.Add("itemtype", (listItem.Folder != null) ? "Folder" : ((listItem.File != null) ? "File" : string.Empty));
			dictionary.Add("dateshared", (listItem.Folder != null) ? listItem.Folder.TimeLastModified.ToString("d") : ((listItem.File != null) ? listItem.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty));
			Dictionary<string, string> dictionary2 = dictionary;
			if (dictionary2["itemtype"].Equals("Folder"))
			{
				dictionary2["OneNote"] = (SPSharingEmailHelper.IsOneNoteFile(listItem) ? ".one" : "0");
			}
			SPSharingEmailHelper.NotifyOwnerForExternalSharing(listItem.Web, dictionary2);
			ULS.SendTraceTag(20555289u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingByLinkHelper:SetAnonymousNotification. Finish Sending anonymous notification to the site owner for fileLInk {0}.", fileLink);
			sPReliabilityMonitor.Success();
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushOwnerNotification))
			{
				ULS.SendTraceTag(22880320u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingByLinklHelper: PushOwnerNotification started.");
				SPSharingEmailHelper.ExternalPushEmailNotification(listItem.Web, listItem, new List<string>(), (SPSharingEmailHelper.NotificationType)notifyType, currentUser);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20555290u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksList:SetAnonymousNotification error. exception thrown is {0}", ex.ToString());
			sPReliabilityMonitor.UnexpectedFailure(ex.ToString());
		}
	}

	internal static string GetSharingLink(SPSecurableObject target, bool readWrite)
	{
		return GetSharingLink(target, readWrite, null);
	}

	internal static string GetSharingLink(SPSecurableObject target, bool readWrite, SPRoleAssignmentCollection roleAssignments)
	{
		return GetSharingLink(target, readWrite, roleAssignments, SPShareByLinkHelper.SharingType.Default);
	}

	internal static string GetSharingLink(SPSecurableObject target, bool readWrite, SPRoleAssignmentCollection roleAssignments, SPShareByLinkHelper.SharingType type)
	{
		SharingLinkInfo sharingLinkInfo = null;
		return GetSharingLink(target, readWrite, roleAssignments, type, out sharingLinkInfo);
	}

	internal static string GetSharingLink(SPSecurableObject target, bool readWrite, SPRoleAssignmentCollection roleAssignments, SPShareByLinkHelper.SharingType type, out SharingLinkInfo sharingLinkInfo)
	{
		string result = null;
		sharingLinkInfo = null;
		if (target is SPListItem sPListItem)
		{
			ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem);
			if (iSPShareableByLinkObject != null && iSPShareableByLinkObject.CanGetSharingLink(readWrite, type))
			{
				SPSite site = sPListItem.Web.Site;
				if ((type == SPShareByLinkHelper.SharingType.Organization && sPListItem.Web.EnableCompanyWideSharingLinks) || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site))
				{
					result = iSPShareableByLinkObject.GetSharingLink(readWrite, type, roleAssignments, out sharingLinkInfo);
				}
			}
		}
		return result;
	}

	internal static void RemoveAllLinksIfExists(SPSecurableObject securable, bool removeCompanyLinks)
	{
		if (!(securable is SPListItem sPListItem))
		{
			return;
		}
		if (!sPListItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			ULS.SendTraceTag(23094371u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Must have manage permissions right to unshare all links");
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		ISPShareableByLinkObject shareableObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem);
		if (shareableObject == null)
		{
			return;
		}
		SPSecurity.RunWithSystemSiteAndWeb(sPListItem.Web, delegate(SPSite systemSite, SPWeb systemWeb)
		{
			SPSharingManager sPSharingManager = (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive() ? null : new SPSharingManager(systemWeb));
			SPShareCollection sPShareCollection = ((sPSharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, SPShareCollectionQuerySettings.ActiveShares, systemWeb) : sPSharingManager.GetSPShareCollection(shareableObject));
			if (sPShareCollection != null)
			{
				SPShareCollection sPShareCollection2 = (removeCompanyLinks ? sPShareCollection : new SPShareCollection(sPShareCollection.Where((SPShare share) => share.AllowAnonymous)));
				int count = sPShareCollection.Count;
				int count2 = sPShareCollection2.Count;
				ULS.SendTraceTag(23094400u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. {0} total active sharing links found, {1} to be removed", count, count2);
				int num = 0;
				foreach (SPShare item in (IEnumerable<SPShare>)sPShareCollection2)
				{
					num++;
					Guid id = item.Id;
					SharingLinkKind shareKind = item.ShareKind;
					ULS.SendTraceTag(23094401u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Removing {0} of {1} links: {2} sharing link {3}", num, count2, shareKind, id);
					if (sPSharingManager == null)
					{
						SPSharingManager.OldDeleteSPShare(item, retainExistingShareUsersAccess: false);
					}
					else
					{
						sPSharingManager.DeleteSPShare(item, retainExistingShareUsersAccess: false);
					}
					ULS.SendTraceTag(23094402u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Removed {0} of {1} links: {2} sharing link {3}", num, count2, item.ShareKind, item.Id);
				}
				ULS.SendTraceTag(23094403u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. {0} active sharing links removed", num);
			}
			else
			{
				ULS.SendTraceTag(23094404u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinkHelper:RemoveAllLinksIfExists. Sharing link collection is null");
			}
		});
		SPBasePermissions permissions = SPBasePermissions.EmptyMask;
		SPUser guestUserFromRoleAssignments = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(isReadWrite: true, shareableObject, SPShareByLinkHelper.SharingType.Forms, null, out permissions);
		if (guestUserFromRoleAssignments != null)
		{
			ULS.SendTraceTag(23094405u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Detected Forms sharing link for Excel Survey, removing.");
			shareableObject.UnshareLink(isReadWrite: true, SPShareByLinkHelper.SharingType.Forms, SPShareByLinkHelper.ShareByLinkOptions.None);
			ULS.SendTraceTag(23094406u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Removed Forms sharing link for Excel Survey.");
		}
	}

	internal static void DestroySharingLink(SPSecurableObject target, bool readWrite)
	{
		DestroySharingLink(target, readWrite, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.None);
	}

	internal static void DestroySharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type)
	{
		DestroySharingLink(target, readWrite, type, SPShareByLinkHelper.ShareByLinkOptions.None);
	}

	internal static void DestroySharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		if (!(target is SPListItem sPListItem))
		{
			return;
		}
		ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(sPListItem);
		if (iSPShareableByLinkObject != null)
		{
			SPSite site = sPListItem.Web.Site;
			if (iSPShareableByLinkObject.CanManageSharingLink(readWrite, type) && (type == SPShareByLinkHelper.SharingType.Organization || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site)))
			{
				iSPShareableByLinkObject.UnshareLink(readWrite, type, options);
			}
		}
	}

	internal static AnonymousLinkType GetAnonymousLinkTypeFromPermissionsRequested(SPSecurableObject target, SPGroup group, SPRoleDefinition role, bool useStandardRolesIfAvailable)
	{
		AnonymousLinkType anonymousLinkType = AnonymousLinkType.None;
		return (!CanReadWriteFromPermissionsRequested(target, group, role, useStandardRolesIfAvailable)) ? AnonymousLinkType.View : AnonymousLinkType.Edit;
	}

	private static bool CanReadWriteFromPermissionsRequested(SPSecurableObject target, SPGroup group, SPRoleDefinition role, bool useStandardRolesIfAvailable)
	{
		SPStandardRoleInformation sPStandardRoleInformation = null;
		bool result = false;
		SPBasePermissions sPBasePermissions = SPBasePermissions.EmptyMask;
		if (group != null)
		{
			sPBasePermissions = SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(target, group);
		}
		else if (role != null)
		{
			sPBasePermissions = role.BasePermissions;
		}
		if (useStandardRolesIfAvailable && target is SPListItem sPListItem)
		{
			sPStandardRoleInformation = SPStandardRoleInformation.GetStandardRoleDefinitions(sPListItem.Web);
		}
		if (sPStandardRoleInformation != null && sPStandardRoleInformation.HasStandardRoles)
		{
			result = sPStandardRoleInformation.Editor != null && role.Id == sPStandardRoleInformation.Editor.Id;
		}
		else if (sPBasePermissions != SPBasePermissions.EmptyMask)
		{
			result = SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(sPBasePermissions);
		}
		return result;
	}
}
