using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EB7 RID: 7863
	internal static class SPSharingByLinkHelper
	{
		// Token: 0x06013752 RID: 79698 RVA: 0x0077E8C8 File Offset: 0x0077CAC8
		internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return SPSharingByLinkHelper.EnsureSharingLink(target, readWrite, SPShareByLinkHelper.SharingType.Default, null, out sharingLinkInfo);
		}

		// Token: 0x06013753 RID: 79699 RVA: 0x0077E8EC File Offset: 0x0077CAEC
		internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return SPSharingByLinkHelper.EnsureSharingLink(target, readWrite, type, null, out sharingLinkInfo);
		}

		// Token: 0x06013754 RID: 79700 RVA: 0x0077E910 File Offset: 0x0077CB10
		internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, DateTime? expiration)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return SPSharingByLinkHelper.EnsureSharingLink(target, readWrite, SPShareByLinkHelper.SharingType.Default, expiration, out sharingLinkInfo);
		}

		// Token: 0x06013755 RID: 79701 RVA: 0x0077E92C File Offset: 0x0077CB2C
		internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return SPSharingByLinkHelper.EnsureSharingLink(target, readWrite, type, expiration, out sharingLinkInfo);
		}

		// Token: 0x06013756 RID: 79702 RVA: 0x0077E948 File Offset: 0x0077CB48
		internal static string EnsureSharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
		{
			string text = null;
			sharingLinkInfo = null;
			SPListItem splistItem = target as SPListItem;
			if (splistItem == null)
			{
				throw new InvalidOperationException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.ListItemNotFound.ToString()
					} }
				};
			}
			ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
			bool flag = false;
			if (ispshareableByLinkObject == null)
			{
				throw new InvalidOperationException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.ListItemNotShareableByLink.ToString()
					} }
				};
			}
			SPSite site = splistItem.Web.Site;
			if ((type == SPShareByLinkHelper.SharingType.Organization && splistItem.Web.EnableCompanyWideSharingLinks) || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site))
			{
				text = ispshareableByLinkObject.ShareByLink(readWrite, type, expiration, out sharingLinkInfo);
			}
			else
			{
				flag = true;
			}
			if (text != null)
			{
				return text;
			}
			ULS.SendTraceTag(17879424U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingByLinkHelper.EnsureSharingLink : Share by link failed.");
			if (flag)
			{
				throw new SPException(SPResource.GetString(splistItem.Web.LanguageCulture, "ShareByLink_Disabled", new object[0]), -2130575132);
			}
			throw new SPException(SPResource.GetString(splistItem.Web.LanguageCulture, "ShareByLink_EnsureLinkFailed", new object[0]), -2130575131);
		}

		// Token: 0x06013757 RID: 79703 RVA: 0x0077EA70 File Offset: 0x0077CC70
		internal static void SetAnonymousNotification(SPListItem listItem, SharingLinkStatus notifyType, string fileLink)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("NotifyOwnerForAnonymousLinks", TaggingUtilities.ReserveTag(22561297U), TaggingUtilities.ReserveTag(22561298U), TaggingUtilities.ReserveTag(22561299U), SPLogType.Engagement, null))
			{
				try
				{
					if (fileLink == null)
					{
						ULS.SendTraceTag(20555287U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:SetAnonymousNotification. We can not send anonymous notification to the site owner since file link is null");
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22561300U), "SPSharingByLinkHelper:SetAnonymousNotifications send owner anonymous link invitations failed with expected failure: FileLink is null.", null);
					}
					else
					{
						if (SPSharingUtility.IsOneNoteClassNotebookSectionGroup(listItem))
						{
							ULS.SendTraceTag(24127051U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:SetAnonymousNotification. We should not send anonymous notification to the site owner since file is a onenote section group");
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24127052U), "SPSharingByLinkHelper:SetAnonymousNotifications send owner anonymous link invitations failed with expected failure: file is onenote section group.", null);
						}
						ULS.SendTraceTag(20555288U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingByLinkHelper:SetAnonymousNotification. Sending anonymous notification to the site owner for Item Id {0}.", new object[] { listItem.ID });
						SPUser currentUser = listItem.Web.CurrentUser;
						Uri invitationLink = SPAccessRequestsUtility.GetInvitationLink(listItem.Web, listItem.ParentList, listItem, "anonymous");
						string text = ((invitationLink != null) ? invitationLink.AbsoluteUri : null);
						string text2 = text.Replace("acceptinvite.aspx", "RevokeInvite.aspx");
						Dictionary<string, string> dictionary = new Dictionary<string, string>
						{
							{ "invitername", currentUser.Name },
							{ "inviteremail", currentUser.Email },
							{ "inviteeemail", "anonymous" },
							{ "itemname", listItem.Name },
							{ "removelink", text2 },
							{
								"notifytype",
								((SPSharingEmailHelper.NotificationType)notifyType).ToString()
							},
							{ "filelink", fileLink },
							{
								"itemtype",
								(listItem.Folder != null) ? "Folder" : ((listItem.File != null) ? "File" : string.Empty)
							},
							{
								"dateshared",
								(listItem.Folder != null) ? listItem.Folder.TimeLastModified.ToString("d") : ((listItem.File != null) ? listItem.File.TimeLastModified.ToString("MM/dd/yy") : string.Empty)
							}
						};
						if (dictionary["itemtype"].Equals("Folder"))
						{
							dictionary["OneNote"] = (SPSharingEmailHelper.IsOneNoteFile(listItem) ? ".one" : "0");
						}
						SPSharingEmailHelper.NotifyOwnerForExternalSharing(listItem.Web, dictionary);
						ULS.SendTraceTag(20555289U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingByLinkHelper:SetAnonymousNotification. Finish Sending anonymous notification to the site owner for fileLInk {0}.", new object[] { fileLink });
						spreliabilityMonitor.Success(null);
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PushOwnerNotification))
						{
							ULS.SendTraceTag(22880320U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingByLinklHelper: PushOwnerNotification started.");
							SPSharingEmailHelper.ExternalPushEmailNotification(listItem.Web, listItem, new List<string>(), (SPSharingEmailHelper.NotificationType)notifyType, currentUser, null, null, null, false);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20555290U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingLinksList:SetAnonymousNotification error. exception thrown is {0}", new object[] { ex.ToString() });
					spreliabilityMonitor.UnexpectedFailure(ex.ToString(), null);
				}
			}
		}

		// Token: 0x06013758 RID: 79704 RVA: 0x0077EDC8 File Offset: 0x0077CFC8
		internal static string GetSharingLink(SPSecurableObject target, bool readWrite)
		{
			return SPSharingByLinkHelper.GetSharingLink(target, readWrite, null);
		}

		// Token: 0x06013759 RID: 79705 RVA: 0x0077EDD2 File Offset: 0x0077CFD2
		internal static string GetSharingLink(SPSecurableObject target, bool readWrite, SPRoleAssignmentCollection roleAssignments)
		{
			return SPSharingByLinkHelper.GetSharingLink(target, readWrite, roleAssignments, SPShareByLinkHelper.SharingType.Default);
		}

		// Token: 0x0601375A RID: 79706 RVA: 0x0077EDE0 File Offset: 0x0077CFE0
		internal static string GetSharingLink(SPSecurableObject target, bool readWrite, SPRoleAssignmentCollection roleAssignments, SPShareByLinkHelper.SharingType type)
		{
			SharingLinkInfo sharingLinkInfo = null;
			return SPSharingByLinkHelper.GetSharingLink(target, readWrite, roleAssignments, type, out sharingLinkInfo);
		}

		// Token: 0x0601375B RID: 79707 RVA: 0x0077EDFC File Offset: 0x0077CFFC
		internal static string GetSharingLink(SPSecurableObject target, bool readWrite, SPRoleAssignmentCollection roleAssignments, SPShareByLinkHelper.SharingType type, out SharingLinkInfo sharingLinkInfo)
		{
			string text = null;
			sharingLinkInfo = null;
			SPListItem splistItem = target as SPListItem;
			if (splistItem != null)
			{
				ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
				if (ispshareableByLinkObject != null && ispshareableByLinkObject.CanGetSharingLink(readWrite, type))
				{
					SPSite site = splistItem.Web.Site;
					if ((type == SPShareByLinkHelper.SharingType.Organization && splistItem.Web.EnableCompanyWideSharingLinks) || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site))
					{
						text = ispshareableByLinkObject.GetSharingLink(readWrite, type, roleAssignments, out sharingLinkInfo);
					}
				}
			}
			return text;
		}

		// Token: 0x0601375C RID: 79708 RVA: 0x0077F08C File Offset: 0x0077D28C
		internal static void RemoveAllLinksIfExists(SPSecurableObject securable, bool removeCompanyLinks)
		{
			SPListItem splistItem = securable as SPListItem;
			if (splistItem == null)
			{
				return;
			}
			if (!splistItem.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				ULS.SendTraceTag(23094371U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Must have manage permissions right to unshare all links");
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			ISPShareableByLinkObject shareableObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
			if (shareableObject != null)
			{
				SPSecurity.RunWithSystemSiteAndWeb(splistItem.Web, delegate(SPSite systemSite, SPWeb systemWeb)
				{
					SPSharingManager spsharingManager = (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive() ? null : new SPSharingManager(systemWeb));
					SPShareCollection spshareCollection = ((spsharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, SPShareCollectionQuerySettings.ActiveShares, systemWeb) : spsharingManager.GetSPShareCollection(shareableObject, SPShareCollectionQuerySettings.ActiveShares));
					if (spshareCollection != null)
					{
						SPShareCollection spshareCollection2;
						if (!removeCompanyLinks)
						{
							spshareCollection2 = new SPShareCollection(spshareCollection.Where<SPShare>((SPShare share) => share.AllowAnonymous));
						}
						else
						{
							spshareCollection2 = spshareCollection;
						}
						SPShareCollection spshareCollection3 = spshareCollection2;
						int count = spshareCollection.Count;
						int count2 = spshareCollection3.Count;
						ULS.SendTraceTag(23094400U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. {0} total active sharing links found, {1} to be removed", new object[] { count, count2 });
						int num = 0;
						foreach (SPShare spshare in ((IEnumerable<SPShare>)spshareCollection3))
						{
							num++;
							Guid id = spshare.Id;
							SharingLinkKind shareKind = spshare.ShareKind;
							ULS.SendTraceTag(23094401U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Removing {0} of {1} links: {2} sharing link {3}", new object[] { num, count2, shareKind, id });
							if (spsharingManager == null)
							{
								SPSharingManager.OldDeleteSPShare(spshare, false);
							}
							else
							{
								spsharingManager.DeleteSPShare(spshare, false);
							}
							ULS.SendTraceTag(23094402U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Removed {0} of {1} links: {2} sharing link {3}", new object[] { num, count2, spshare.ShareKind, spshare.Id });
						}
						ULS.SendTraceTag(23094403U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. {0} active sharing links removed", new object[] { num });
						return;
					}
					ULS.SendTraceTag(23094404U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingLinkHelper:RemoveAllLinksIfExists. Sharing link collection is null");
				});
				SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
				SPUser guestUserFromRoleAssignments = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(true, shareableObject, SPShareByLinkHelper.SharingType.Forms, null, out spbasePermissions);
				if (guestUserFromRoleAssignments != null)
				{
					ULS.SendTraceTag(23094405U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Detected Forms sharing link for Excel Survey, removing.");
					shareableObject.UnshareLink(true, SPShareByLinkHelper.SharingType.Forms, SPShareByLinkHelper.ShareByLinkOptions.None);
					ULS.SendTraceTag(23094406U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingLinkHelper:RemoveAllLinksIfExists. Removed Forms sharing link for Excel Survey.");
				}
			}
		}

		// Token: 0x0601375D RID: 79709 RVA: 0x0077F175 File Offset: 0x0077D375
		internal static void DestroySharingLink(SPSecurableObject target, bool readWrite)
		{
			SPSharingByLinkHelper.DestroySharingLink(target, readWrite, SPShareByLinkHelper.SharingType.Default, SPShareByLinkHelper.ShareByLinkOptions.None);
		}

		// Token: 0x0601375E RID: 79710 RVA: 0x0077F180 File Offset: 0x0077D380
		internal static void DestroySharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type)
		{
			SPSharingByLinkHelper.DestroySharingLink(target, readWrite, type, SPShareByLinkHelper.ShareByLinkOptions.None);
		}

		// Token: 0x0601375F RID: 79711 RVA: 0x0077F18C File Offset: 0x0077D38C
		internal static void DestroySharingLink(SPSecurableObject target, bool readWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			SPListItem splistItem = target as SPListItem;
			if (splistItem != null)
			{
				ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
				if (ispshareableByLinkObject != null)
				{
					SPSite site = splistItem.Web.Site;
					if (ispshareableByLinkObject.CanManageSharingLink(readWrite, type) && (type == SPShareByLinkHelper.SharingType.Organization || SPCollaborationTypesHelper.IsShareByLinkUIEnabledOnSiteSubscription(site.SiteSubscription, site)))
					{
						ispshareableByLinkObject.UnshareLink(readWrite, type, options);
					}
				}
			}
		}

		// Token: 0x06013760 RID: 79712 RVA: 0x0077F1E0 File Offset: 0x0077D3E0
		internal static AnonymousLinkType GetAnonymousLinkTypeFromPermissionsRequested(SPSecurableObject target, SPGroup group, SPRoleDefinition role, bool useStandardRolesIfAvailable)
		{
			return SPSharingByLinkHelper.CanReadWriteFromPermissionsRequested(target, group, role, useStandardRolesIfAvailable) ? AnonymousLinkType.Edit : AnonymousLinkType.View;
		}

		// Token: 0x06013761 RID: 79713 RVA: 0x0077F204 File Offset: 0x0077D404
		private static bool CanReadWriteFromPermissionsRequested(SPSecurableObject target, SPGroup group, SPRoleDefinition role, bool useStandardRolesIfAvailable)
		{
			SPStandardRoleInformation spstandardRoleInformation = null;
			bool flag = false;
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			if (group != null)
			{
				spbasePermissions = SPSharingPermissionsHelper.GetCombinedPermissionsForPrincipal(target, group);
			}
			else if (role != null)
			{
				spbasePermissions = role.BasePermissions;
			}
			if (useStandardRolesIfAvailable)
			{
				SPListItem splistItem = target as SPListItem;
				if (splistItem != null)
				{
					spstandardRoleInformation = SPStandardRoleInformation.GetStandardRoleDefinitions(splistItem.Web);
				}
			}
			if (spstandardRoleInformation != null && spstandardRoleInformation.HasStandardRoles)
			{
				flag = spstandardRoleInformation.Editor != null && role.Id == spstandardRoleInformation.Editor.Id;
			}
			else if (spbasePermissions != SPBasePermissions.EmptyMask)
			{
				flag = SPSharingPermissionsHelper.PermissionsAreAtLeastContributorLevel(spbasePermissions);
			}
			return flag;
		}

		// Token: 0x0400CAFA RID: 51962
		internal const string AnonymousInvitationId = "anonymous";
	}
}
