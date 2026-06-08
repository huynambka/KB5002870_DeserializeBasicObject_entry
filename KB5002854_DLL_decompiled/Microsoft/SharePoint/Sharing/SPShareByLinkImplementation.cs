using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class SPShareByLinkImplementation
{
	private static readonly Guid RemoveExternalChecksFromShareByLinkForCSLCasesKillSwitchId = new Guid("A8C393BD-2D0F-4455-BBD0-B3C4F4374C1B");

	private static readonly Guid RemoveIsSharebleByLinkChecksForLinkRemovalKillSwitchId = new Guid("F5CA7AA7-FE11-4095-B5E4-C62944EF2DF3");

	private static readonly Guid RedirectIsShareableByLinkToNewMethodKillSwitchId = new Guid("3BC9968F-338A-492E-A171-1EA0CC6F718F");

	internal static readonly Guid DisableLookUpOfObseleteAnonymousLinkKillSwitchId = new Guid("231D7C50-886A-4DBD-ACB5-FA58418543C2");

	internal static readonly Guid MoveGettingExistingShareIntoImplementationWhenCreatingLinkKillswitchId = new Guid("132A7474-3310-4301-A2E4-514F591C0F2E");

	private static SharingLinkInfo DoFormsLink(ISPShareableByLinkObject shareableObject, bool isReadWrite)
	{
		ULS.SendTraceTag(21096584u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::DoFormsLink - Forms link share.");
		int userId = 0;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, shareableObject.UniqueId, SPShareByLinkHelper.SharingType.Forms);
			SPUser guestUser = shareableObject.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
			if (guestUser == null)
			{
				string guestUserDisplayName = SPShareByLinkHelper.GetGuestUserDisplayName(shareableObject.Web, isReadWrite);
				shareableObject.Web.SiteUsers.EnsureShareByLinkGuestUser(guestUserLogin, guestUserDisplayName);
				guestUser = shareableObject.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
			}
			Role roleForGuestUser = (isReadWrite ? Role.LimitedEdit : Role.LimitedView);
			bool aclResult = false;
			bool allowUnsafeUpdates = shareableObject.Web.AllowUnsafeUpdates;
			try
			{
				shareableObject.Web.AllowUnsafeUpdates = true;
				SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
				{
					aclResult = SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(systemWeb, shareableObject.Item, guestUser, roleForGuestUser);
				});
			}
			finally
			{
				shareableObject.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			if (!aclResult)
			{
				ThrowAppropriateException(shareableObject.Web, ShareByLinkFailureReason.None);
			}
			userId = guestUser.ID;
		}
		string url = SPShareByLinkHelper.FormSharingLink(shareableObject.Web, isReadWrite, shareableObject.IsContainer, shareableObject.UniqueId, userId, 0, null, SPShareByLinkHelper.SharingType.Forms);
		SharingLinkKind linkKind = (isReadWrite ? SharingLinkKind.AnonymousEdit : SharingLinkKind.AnonymousView);
		SharingLinkInfo sharingLinkInfo = new SharingLinkInfo(linkKind);
		sharingLinkInfo.AllowsAnonymousAccess = true;
		sharingLinkInfo.IsActive = true;
		sharingLinkInfo.IsEditLink = isReadWrite;
		sharingLinkInfo.IsFormsLink = true;
		sharingLinkInfo.Url = url;
		sharingLinkInfo.CreatedBy = null;
		sharingLinkInfo.CreatedDate = null;
		sharingLinkInfo.LastModifiedBy = null;
		sharingLinkInfo.LastModifiedDate = null;
		return sharingLinkInfo;
	}

	private static SharingLinkInfo DoShareByLink(ISPShareableByLinkObject shareableObject, SPShareSettings settings, out ShareByLinkFailureReason failureReason)
	{
		failureReason = ShareByLinkFailureReason.None;
		SharingLinkStatus status = SharingLinkStatus.Undefined;
		bool bOperationFailed = false;
		if (shareableObject == null)
		{
			throw new ArgumentNullException("shareableObject");
		}
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DoShareByLink", TaggingUtilities.ReserveTag(21096585u), TaggingUtilities.ReserveTag(21096586u), TaggingUtilities.ReserveTag(21096587u));
		ULS.SendTraceTag(21096588u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::DoShareByLink - Share by link using sharing objects.");
		SPShare share = null;
		if (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				bOperationFailed = DoShareByLinkInternal(null, shareableObject, settings, out share, out status, out failureReason);
			}
		}
		else
		{
			ShareByLinkFailureReason innerfailureReason = ShareByLinkFailureReason.None;
			SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				SPSharingManager sharingManager = new SPSharingManager(systemWeb);
				bOperationFailed = DoShareByLinkInternal(sharingManager, shareableObject, settings, out share, out status, out innerfailureReason);
			});
			failureReason = innerfailureReason;
		}
		if (bOperationFailed)
		{
			string text = string.Format(CultureInfo.InstalledUICulture, "SPShareByLinkImplementation::DoShareByLink - Failed to EnableSharingLink in sharing storage. ObjectId: {0}, LinkKind: {1}, Expiration: {2}", new object[3]
			{
				shareableObject.UniqueId.ToString(),
				settings.ShareKind.ToString(),
				settings.ExpirationDateTime.HasValue ? settings.ExpirationDateTime.ToString() : "N/A"
			});
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21096592u), text);
			ULS.SendTraceTag(21096593u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
			return null;
		}
		SharingLinkInfo sharingLinkInfoFromSPShare = SPSharingManager.GetSharingLinkInfoFromSPShare(share, populateUrl: false, populateInvitees: true);
		sharingLinkInfoFromSPShare.SharingLinkStatus = status;
		Uri sharingLinkUri = SPLinkUriBuilder.GetSharingLinkUri(share);
		sharingLinkInfoFromSPShare.Url = sharingLinkUri.AbsoluteUri;
		bool allowAnonymous = share.AllowAnonymous;
		bool restrictShareMembership = share.RestrictShareMembership;
		bool isEditLink = (share.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
		if (settings.ShareKind == SharingLinkKind.Flexible)
		{
			HandleFlexibleLinkSharingAudit(isCreationEvent: true, allowAnonymous, isEditLink, restrictShareMembership, shareableObject.Item, share.Id, settings.Invitees, share.Web, settings.ExpirationDateTime);
		}
		else
		{
			HandleShareByLinkAudit(settings.ShareKind, isCreationEvent: true, status == SharingLinkStatus.Update, allowAnonymous, isEditLink, shareableObject.Item, share.Id, settings.ExpirationDateTime);
		}
		sPReliabilityMonitor.Success();
		return sharingLinkInfoFromSPShare;
	}

	private static bool DoShareByLinkInternal(SPSharingManager sharingManager, ISPShareableByLinkObject shareableObject, SPShareSettings settings, out SPShare share, out SharingLinkStatus status, out ShareByLinkFailureReason failureReason)
	{
		share = null;
		failureReason = ShareByLinkFailureReason.None;
		status = SharingLinkStatus.Undefined;
		bool result = false;
		if (settings.ShareId.HasValue && settings.ShareId != Guid.Empty)
		{
			SPShare sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareById(shareableObject, settings.ShareId.Value) : sharingManager.GetSPShareById(shareableObject, settings.ShareId.Value));
			if (sPShare != null && sPShare.IsActive && sPShare.ShareKind == settings.ShareKind)
			{
				share = sPShare;
				status = SharingLinkStatus.Update;
			}
			if (share == null || share.IsDeleted)
			{
				failureReason = ShareByLinkFailureReason.ShareDoesNotExist;
				ULS.SendTraceTag(21096589u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::DoShareByLink - Share was not found or is marked as deleted.");
				return false;
			}
		}
		else
		{
			if (settings.ShareKind != SharingLinkKind.Flexible)
			{
				SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, settings.ShareKind) : sharingManager.GetSPShareCollection(shareableObject, settings.ShareKind));
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-DoShareByLink-AfterGetSPSharecollection");
				if (sPShareCollection != null && sPShareCollection.Any())
				{
					share = sPShareCollection.FirstOrDefault();
				}
			}
			if (share == null)
			{
				share = ((sharingManager == null) ? SPSharingManager.OldCreateSPShare(shareableObject, settings) : sharingManager.CreateSPShare(shareableObject, settings));
				if (share != null)
				{
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("LinkKind", share.ShareKind);
					dictionary.Add("ShareId", share.Id);
					Dictionary<string, object> properties = dictionary;
					SPReliabilityMonitorBase.WriteUsageTag(21096590u, "CreateShareLink", null, default(Guid), properties);
					status = SharingLinkStatus.New;
				}
			}
			else
			{
				status = SharingLinkStatus.Update;
			}
		}
		if (share != null && share.IsActive)
		{
			if (share.SharingGroup == null || share.SharingGroupId == 0)
			{
				ULS.SendTraceTag(21096591u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::DoShareByLink - Share has no group configured and will not function. Share must be deleted and re-created.");
			}
			bool flag = SPKillSwitch.IsActivated(MoveGettingExistingShareIntoImplementationWhenCreatingLinkKillswitchId, "3/21/2018", "Sharing_MoveGettingExistingShareIntoImplementationWhenCreatingLink");
			if (status == SharingLinkStatus.Update)
			{
				if (flag)
				{
					goto IL_0257;
				}
				if (!flag)
				{
					DateTime? expirationDateTime = share.ExpirationDateTime;
					DateTime? expirationDateTime2 = settings.ExpirationDateTime;
					if (expirationDateTime.HasValue != expirationDateTime2.HasValue || (expirationDateTime.HasValue && expirationDateTime.GetValueOrDefault() != expirationDateTime2.GetValueOrDefault()) || settings.UpdatePassword || settings.ShareKind == SharingLinkKind.Flexible)
					{
						goto IL_0257;
					}
				}
			}
		}
		else
		{
			result = true;
		}
		goto IL_0273;
		IL_0273:
		return result;
		IL_0257:
		if (sharingManager == null)
		{
			SPSharingManager.OldUpdateSPShare(share, settings);
		}
		else
		{
			sharingManager.UpdateSPShare(share, settings);
		}
		goto IL_0273;
	}

	private static bool UnshareLinkInternal(SPSharingManager sharingManager, ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, ref Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options, ref bool allowAnonymousAccess, ref bool allowEditing, ref bool allowExternalUserAccess, ref bool peopleSharingLink, ref IList<Invitee> invitees, ref SPWeb web)
	{
		bool result = false;
		bool flag = SPKillSwitch.IsActivated(RemoveIsSharebleByLinkChecksForLinkRemovalKillSwitchId, "1/23/2018", "Sharing_RemoveIsSharebleByLinkChecksForLinkRemoval");
		SPShare sPShare = null;
		if (shareKind == SharingLinkKind.Flexible || (shareId.HasValue && shareId != Guid.Empty))
		{
			if (shareId.HasValue && shareId != Guid.Empty)
			{
				sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareById(shareableObject, shareId.Value) : sharingManager.GetSPShareById(shareableObject, shareId.Value));
			}
			if (shareKind == SharingLinkKind.Flexible && sPShare != null && !sPShare.IsDeleted)
			{
				allowAnonymousAccess = sPShare.AllowAnonymous;
				allowEditing = (sPShare.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
				allowExternalUserAccess = sPShare.AllowExternalUsers;
				peopleSharingLink = sPShare.RestrictShareMembership;
				invitees = new List<Invitee>(sPShare.Invitees);
				web = sPShare.Web;
				if (flag && !IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out var failureReason))
				{
					ThrowAppropriateException(shareableObject.Web, failureReason);
				}
			}
		}
		else
		{
			SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, shareKind, SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares) : sharingManager.GetSPShareCollection(shareableObject, shareKind, SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares));
			if (sPShareCollection != null && sPShareCollection.Any())
			{
				sPShare = sPShareCollection.FirstOrDefault();
			}
		}
		if (sPShare == null)
		{
			result = true;
			ULS.SendTraceTag(25228638u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::UnshareLink - No share exists to delete for the specific sharing link. DocId: {0}, LinkKind: {1}.", shareableObject.UniqueId.ToString(), shareKind.ToString());
		}
		else if (!sPShare.IsDeleted)
		{
			if (sharingManager == null)
			{
				if (!SPSharingManager.OldDeleteSPShare(sPShare, !options.HasFlag(SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup)))
				{
					result = true;
				}
			}
			else if (!sharingManager.DeleteSPShare(sPShare, !options.HasFlag(SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup)))
			{
				result = true;
			}
		}
		if (sPShare != null)
		{
			shareId = sPShare.Id;
		}
		else
		{
			shareId = Guid.Empty;
		}
		return result;
	}

	private static SPShare GetSharingLinkInternal(SPSharingManager sharingManager, ISPShareableByLinkObject shareableObject, SharingLinkKind kind, Guid? shareId)
	{
		SPShare sPShare = null;
		if (!shareId.HasValue)
		{
			SPShareCollection sPShareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, kind) : sharingManager.GetSPShareCollection(shareableObject, kind));
			if (sPShareCollection != null && sPShareCollection.Any())
			{
				sPShare = sPShareCollection.FirstOrDefault();
			}
		}
		else
		{
			sPShare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareById(shareableObject, shareId.Value) : sharingManager.GetSPShareById(shareableObject, shareId.Value));
		}
		if (sPShare != null && (sPShare.IsDirty || string.IsNullOrEmpty(sPShare.AuthKey)))
		{
			sPShare.Update();
		}
		return sPShare;
	}

	private static SPUser GetGuestSharingUser(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments = null)
	{
		SPBasePermissions permissions = SPBasePermissions.EmptyMask;
		SPUser guestUserFromRoleAssignments = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(isReadWrite, shareableObject, type, roleAssignments, out permissions);
		if (guestUserFromRoleAssignments == null)
		{
			return null;
		}
		if (shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			SPBasePermissions sPBasePermissions = (SPBasePermissions)(isReadWrite ? 4 : 1);
			if ((permissions & sPBasePermissions) != sPBasePermissions)
			{
				ULS.SendTraceTag(20258900u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.GetSharingLink : Share by link user found, but his permissions have been removed behind our back.");
				return null;
			}
		}
		return guestUserFromRoleAssignments;
	}

	private static void HandleShareByLinkAudit(SPShareByLinkHelper.SharingType type, bool isCreationEvent, bool isUpdate, bool isEditLink, SPSecurableObject sharedItem, DateTime? expirationDate = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (sharedItem == null)
		{
			ULS.SendTraceTag(20258890u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: sharedItem is null. IsCreationEvent: '{0}'. SharingType: '{1}'.", isCreationEvent, type);
			return;
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation operation = (isCreationEvent ? ((type == SPShareByLinkHelper.SharingType.Organization) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkCreated : ((!isUpdate) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkCreated : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkUpdated)) : ((type != SPShareByLinkHelper.SharingType.Organization) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkRemoved : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkRemoved));
		SPAuditContext sPAuditContext = new SPAuditContext();
		sPAuditContext.EventData.Add("Type", isEditLink ? "Edit" : "View");
		if (expirationDate.HasValue)
		{
			try
			{
				string valueName = expirationDate.Value.ToString("G", CultureInfo.InvariantCulture);
				sPAuditContext.EventData.Add("ExpirationDate", valueName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20258891u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: Failed to convert expiration date to string. Exception: '{0}'.", ex.ToString());
			}
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(operation, sharedItem, null, sPAuditContext, ignoreSystemAccount: false);
	}

	private static void HandleShareByLinkAudit(SharingLinkKind kind, bool isCreationEvent, bool isUpdate, bool isAnonymousLink, bool isEditLink, SPSecurableObject sharedItem, Guid shareId, DateTime? expirationDate = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (sharedItem == null)
		{
			ULS.SendTraceTag(21096594u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: sharedItem is null. IsCreationEvent: '{0}'. SharingKind: '{1}'.", isCreationEvent, kind);
			return;
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation operation = (isCreationEvent ? ((!isAnonymousLink) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkCreated : ((!isUpdate) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkCreated : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkUpdated)) : (isAnonymousLink ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkRemoved : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkRemoved));
		SPAuditContext sPAuditContext = new SPAuditContext();
		sPAuditContext.EventData.Add("Type", isEditLink ? "Edit" : "View");
		if (expirationDate.HasValue)
		{
			try
			{
				string valueName = expirationDate.Value.ToString("G", CultureInfo.InvariantCulture);
				sPAuditContext.EventData.Add("ExpirationDate", valueName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21096595u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: Failed to convert expiration date to string. Exception: '{0}'.", ex.ToString());
			}
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(operation, sharedItem, null, sPAuditContext, ignoreSystemAccount: false, shareId);
	}

	private static void HandleFlexibleLinkSharingAudit(bool isCreationEvent, bool isAnonymousLink, bool isEditLink, bool isPeopleSharingLink, SPSecurableObject sharedItem, Guid shareId, IList<Invitee> invitees = null, SPWeb web = null, DateTime? expirationDate = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (sharedItem == null)
		{
			ULS.SendTraceTag(24940562u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleFlexibleLinkSharingAudit: sharedItem is null. IsCreationEvent: '{0}'. PeopleSharingLink: '{1}'.", isCreationEvent, isPeopleSharingLink);
			return;
		}
		if (Guid.Empty == shareId)
		{
			ULS.SendTraceTag(24940563u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleFlexibleLinkSharingAudit: sharedId is null or empty. IsCreationEvent: '{0}'. PeopleSharingLink: '{1}'.", isCreationEvent, isPeopleSharingLink);
			return;
		}
		if (isAnonymousLink || !isPeopleSharingLink)
		{
			ULS.SendTraceTag(24940564u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "HandleFlexibleLinkSharingAudit: Flexible SharingKind doesn't support this type yet. IsCreationEvent: '{0}'. isAnonymousLink: '{1}'. isPeopleSharingLink: '{2}'.", isCreationEvent, isAnonymousLink, isPeopleSharingLink);
			return;
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation = ((!isCreationEvent) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SecureLinkDeleted : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SecureLinkCreated);
		SPAuditContext sPAuditContext = new SPAuditContext();
		sPAuditContext.EventData.Add("Type", isEditLink ? "Edit" : "View");
		if (expirationDate.HasValue)
		{
			try
			{
				string valueName = expirationDate.Value.ToString("G", CultureInfo.InvariantCulture);
				sPAuditContext.EventData.Add("ExpirationDate", valueName);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24940565u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleFlexibleLinkSharingAudit: Failed to convert expiration date to string. Exception: '{0}'.", ex.ToString());
			}
		}
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, sharedItem, null, sPAuditContext, ignoreSystemAccount: false, shareId);
		IList<AffectedPrincipal> list = null;
		if (invitees != null && invitees.Any() && web != null)
		{
			list = new List<AffectedPrincipal>();
			foreach (Invitee invitee in invitees)
			{
				SPUser sPUser = null;
				AffectedPrincipal affectedPrincipal = null;
				switch (invitee.Type)
				{
				case InviteeType.UserInvitee:
				{
					UserInvitee userInvitee = invitee as UserInvitee;
					sPUser = web.SiteUsers.GetByIDNoThrow(userInvitee.PrincipalId);
					affectedPrincipal = ((sPUser != null) ? new AffectedPrincipal(sPUser) : null);
					break;
				}
				case InviteeType.GroupInvitee:
				{
					GroupInvitee groupInvitee = invitee as GroupInvitee;
					sPUser = web.SiteUsers.GetByIDNoThrow(groupInvitee.PrincipalId);
					affectedPrincipal = ((sPUser != null) ? new AffectedPrincipal(sPUser) : null);
					break;
				}
				case InviteeType.EmailInvitee:
				{
					EmailInvitee emailInvitee = invitee as EmailInvitee;
					affectedPrincipal = new AffectedPrincipal(emailInvitee.EmailAddress, Microsoft.Office.Audit.Schema.SharePoint.TargetUserOrGroupType.Guest);
					break;
				}
				}
				if (affectedPrincipal != null)
				{
					list.Add(affectedPrincipal);
				}
			}
		}
		sharePointAuditOperation = ((sharePointAuditOperation == Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SecureLinkCreated) ? Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AddedToSecureLink : Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.RemovedFromSecureLink);
		Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, sharedItem, list, sPAuditContext, ignoreSystemAccount: false, shareId);
	}

	private static bool IsShareableByLinkContainer(SPList parentList, bool isReadWrite, bool bCanBeEnabled, SPShareByLinkHelper.SharingType type, out ShareByLinkFailureReason failureReason)
	{
		failureReason = ShareByLinkFailureReason.None;
		if (parentList == null)
		{
			ULS.SendTraceTag(20258950u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is null");
			failureReason = ShareByLinkFailureReason.ParentListIsNull;
			return false;
		}
		if (type == SPShareByLinkHelper.SharingType.Organization)
		{
			if (SPContext.Current == null || !parentList.ParentWeb.EnableCompanyWideSharingLinks)
			{
				ULS.SendTraceTag(20258951u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Requested Organization link while CompanyWideSharingLinks is DISABLED.");
				failureReason = ShareByLinkFailureReason.Disabled;
				return false;
			}
		}
		else if ((bCanBeEnabled && !parentList.ParentWeb.Site.ShareByLinkCanBeEnabled) || (!bCanBeEnabled && !parentList.ParentWeb.Site.ShareByLinkEnabled))
		{
			ULS.SendTraceTag(20258952u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ShareByLink disabled at SPSite or tenant level");
			failureReason = ShareByLinkFailureReason.Disabled;
			return false;
		}
		if (parentList.ForceCheckout && isReadWrite)
		{
			ULS.SendTraceTag(20258953u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a read-write link can't be generated for force checkout documents");
			failureReason = ShareByLinkFailureReason.ForceCheckoutEditLink;
			return false;
		}
		if (parentList.IsPrivate)
		{
			ULS.SendTraceTag(20258954u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in private list");
			failureReason = ShareByLinkFailureReason.ParentListIsPrivate;
			return false;
		}
		if (parentList is SPDocumentLibrary { IsCatalog: not false })
		{
			ULS.SendTraceTag(20258955u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in doclibs that are catalog");
			failureReason = ShareByLinkFailureReason.DocLibIsCatalog;
			return false;
		}
		if (parentList.IrmEnabled)
		{
			ULS.SendTraceTag(20258956u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in IrmEnabled list");
			failureReason = ShareByLinkFailureReason.IRMIsEnabled;
			return false;
		}
		if (!parentList.ParentWeb.Site.WebApplication.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(20258957u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The web app is a non-claims web app - which is not supported");
			failureReason = ShareByLinkFailureReason.NonClaimsWebapp;
			return false;
		}
		return true;
	}

	private static bool IsShareableByLinkContainer(SPList parentList, bool allowEditing, bool allowAnonymousAccess, bool allowExternalAccess, bool peopleSharingLink, bool canBeEnabled, out ShareByLinkFailureReason failureReason)
	{
		failureReason = ShareByLinkFailureReason.None;
		if (parentList == null)
		{
			ULS.SendTraceTag(21096596u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is null");
			failureReason = ShareByLinkFailureReason.ParentListIsNull;
			return false;
		}
		if (allowAnonymousAccess)
		{
			if ((canBeEnabled && !parentList.ParentWeb.Site.ShareByLinkCanBeEnabled) || (!canBeEnabled && !parentList.ParentWeb.Site.ShareByLinkEnabled))
			{
				ULS.SendTraceTag(21096598u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ShareByLink disabled at SPSite or tenant level");
				failureReason = ShareByLinkFailureReason.Disabled;
				return false;
			}
		}
		else
		{
			bool flag = SPKillSwitch.IsActivated(RemoveExternalChecksFromShareByLinkForCSLCasesKillSwitchId, "1/23/2018", "Sharing_RemoveExternalChecksFromShareByLinkForCSLCases");
			if (SPContext.Current == null || (!peopleSharingLink && (!flag || !allowExternalAccess) && !parentList.ParentWeb.EnableCompanyWideSharingLinks))
			{
				ULS.SendTraceTag(21096597u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Requested Organization link while CompanyWideSharingLinks is DISABLED.");
				failureReason = ShareByLinkFailureReason.Disabled;
				return false;
			}
		}
		if (parentList.ForceCheckout && allowEditing)
		{
			ULS.SendTraceTag(21096599u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a read-write link can't be generated for force checkout documents");
			failureReason = ShareByLinkFailureReason.ForceCheckoutEditLink;
			return false;
		}
		if (parentList.IsPrivate)
		{
			ULS.SendTraceTag(21096600u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in private list");
			failureReason = ShareByLinkFailureReason.ParentListIsPrivate;
			return false;
		}
		if (parentList is SPDocumentLibrary { IsCatalog: not false })
		{
			ULS.SendTraceTag(21096601u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in doclibs that are catalog");
			failureReason = ShareByLinkFailureReason.DocLibIsCatalog;
			return false;
		}
		if (parentList.IrmEnabled)
		{
			ULS.SendTraceTag(21096602u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in IrmEnabled list");
			failureReason = ShareByLinkFailureReason.IRMIsEnabled;
			return false;
		}
		if (!parentList.ParentWeb.Site.WebApplication.UseClaimsAuthentication)
		{
			ULS.SendTraceTag(21096603u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The web app is a non-claims web app - which is not supported");
			failureReason = ShareByLinkFailureReason.NonClaimsWebapp;
			return false;
		}
		return true;
	}

	private static void ThrowAppropriateException(SPWeb web, ShareByLinkFailureReason failureReason)
	{
		ULS.SendTraceTag(20258825u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ShareByLink InvalidOperationException Reason : '{0}'", failureReason.ToString());
		string text = null;
		switch (failureReason)
		{
		case ShareByLinkFailureReason.ForceCheckoutEditLink:
			ULS.SendTraceTag(20258826u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.ThrowAppropriateException : Editable share by link attempted in a ForceCheckout list.");
			text = SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ForceCheckoutEdit");
			break;
		case ShareByLinkFailureReason.Disabled:
			ULS.SendTraceTag(20258827u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.ThrowAppropriateException : Share by link disabled on site, web, or tenant.");
			text = SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_Disabled");
			break;
		case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
		case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
		{
			ULS.SendTraceTag(20258828u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.ThrowAppropriateException : Share by link operation failed due to lack of permissions.");
			text = SPResource.GetString(CultureInfo.CurrentCulture, "FileService_AccessDenied");
			UnauthorizedAccessException ex = new UnauthorizedAccessException(text);
			ex.Data.Add("ShareByLinkFailureReason", failureReason.ToString());
			throw ex;
		}
		default:
			ULS.SendTraceTag(20258829u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "SPShareByLinkImplementation.ThrowAppropriateException : Share by link failed.");
			text = "";
			break;
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			InvalidOperationException ex2 = new InvalidOperationException(text);
			ex2.Data.Add("ShareByLinkFailureReason", failureReason.ToString());
			throw ex2;
		}
		InvalidOperationException ex3 = new InvalidOperationException();
		ex3.Data.Add("ShareByLinkFailureReason", failureReason.ToString());
		throw ex3;
	}

	internal static void UnshareFormsLink(ISPShareableByLinkObject shareableObject, bool isReadWrite)
	{
		SPShareByLinkHelper.SharingType sharingType = SPShareByLinkHelper.SharingType.Forms;
		ULS.SendTraceTag(21096604u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation.UnshareFormsLink : DocId: {0}", shareableObject.UniqueId);
		if (!IsShareableByLink(shareableObject, isReadWrite, SPShareByLinkHelper.SharingType.Forms, out var failureReason))
		{
			ThrowAppropriateException(shareableObject.Web, failureReason);
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			ex.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedToAnonGuest.ToString());
			SPGlobal.HandleUnauthorizedAccessException(ex);
		}
		if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
			ex2.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString());
			SPGlobal.HandleUnauthorizedAccessException(ex2);
		}
		string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, shareableObject.UniqueId, sharingType);
		ULS.SendTraceTag(21096605u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UnshareFormsLink : Request to unshare item {0} in {1} state using guest user {2}", shareableObject.UniqueId, isReadWrite ? "read write" : "read only", guestUserLogin);
		SPWeb sPWeb = shareableObject.Web;
		while (!sPWeb.HasUniqueRoleAssignments && sPWeb.ParentWeb != null)
		{
			sPWeb = sPWeb.ParentWeb;
		}
		SPUser byLoginNoThrow = sPWeb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
		if (byLoginNoThrow == null)
		{
			ULS.SendTraceTag(21096606u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.UnshareFormsLink : Guest user {0} cound not be found. Continuing share removal.", guestUserLogin);
		}
		else
		{
			using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
			{
				if (shareableObject.Item.HasUniqueRoleAssignments)
				{
					shareableObject.Item.RoleAssignments.Remove(byLoginNoThrow);
				}
				sPWeb.SiteUsers.RemoveShareByLinkGuestUser(guestUserLogin);
			}
		}
		HandleShareByLinkAudit(sharingType, isCreationEvent: false, isUpdate: false, isReadWrite, shareableObject.Item);
		ULS.SendTraceTag(21096607u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UnshareFormsLink : Successfully unshared item {0}, sharing type {1}", shareableObject.UniqueId, sharingType);
	}

	internal static string GetPreAuthorizedAccessUrl(ISPShareableByLinkObject shareableObject, TimeSpan timeToLive)
	{
		return GetPreAuthorizedAccessUrl(shareableObject.Web, shareableObject.Item, shareableObject.IsContainer, shareableObject.UniqueId, timeToLive);
	}

	internal static string GetPreAuthorizedAccessUrl(SPWeb web, SPListItem item, bool isContainer, Guid uniqueId, TimeSpan timeToLive)
	{
		if (web == null)
		{
			throw SPUtility.GetStandardArgumentNullException("web");
		}
		if (item == null)
		{
			throw SPUtility.GetStandardArgumentNullException("item");
		}
		if (item.FileSystemObjectType != SPFileSystemObjectType.File || item.File == null)
		{
			throw new ArgumentException("PreAuthorizedAccessUrl only works with files.", "item");
		}
		if (!item.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
		{
			ULS.SendTraceTag(26067732u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "User does not have ViewListItems permission.");
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
		if (timeToLive > web.Site.WebApplication.MaxPreAuthorizedAccessUrlTimeToLive)
		{
			timeToLive = web.Site.WebApplication.MaxPreAuthorizedAccessUrlTimeToLive;
		}
		DateTime expirationDateTime = DateTime.UtcNow.Add(timeToLive);
		string path = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, includeLCID: false, doNotInitWeb: true) + "download.aspx";
		Uri uri = SPResourcePath.FromDecodedUrl(path).ToUri();
		UriBuilder uriBuilder = new UriBuilder(uri);
		uriBuilder.Query = "UniqueId=" + uniqueId.ToString() + "&Translate=false";
		UriBuilder uriBuilder2 = uriBuilder;
		if (uriBuilder2.Uri.IsDefaultPort)
		{
			uriBuilder2.Port = -1;
		}
		Uri uri2 = ProofTokenUtility.AddHashedProofTokenToUri(web, uriBuilder2.Uri, expirationDateTime);
		return uri2.AbsoluteUri;
	}

	internal static string ShareByLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
	{
		sharingLinkInfo = null;
		string text = null;
		switch (type)
		{
		default:
			throw new NotSupportedException();
		case SPShareByLinkHelper.SharingType.Forms:
			sharingLinkInfo = DoFormsLink(shareableObject, isReadWrite);
			text = sharingLinkInfo.Url;
			SPShareByLinkHelper.LogPerfTimeToULS("CheckPoint-ShareByLink-AfterDoFormsLink");
			break;
		case SPShareByLinkHelper.SharingType.Default:
		case SPShareByLinkHelper.SharingType.Organization:
		{
			SharingLinkKind shareKind = SPShareByLinkHelper.DetermineLinkKind(type, isReadWrite);
			SPShareSettings sPShareSettings = new SPShareSettings(shareKind);
			sPShareSettings.CurrentUser = shareableObject.Web.CurrentUser;
			sPShareSettings.ExpirationDateTime = expiration;
			SPShareSettings settings = sPShareSettings;
			sharingLinkInfo = ShareByLink(shareableObject, settings);
			text = ((sharingLinkInfo != null) ? sharingLinkInfo.Url : null);
			break;
		}
		}
		return text;
	}

	internal static SharingLinkInfo ShareByLink(ISPShareableByLinkObject shareableObject, SPShareSettings settings)
	{
		SharingLinkInfo sharingLinkInfo = null;
		ShareByLinkFailureReason failureReason = ShareByLinkFailureReason.None;
		if (shareableObject == null)
		{
			throw new ArgumentNullException("shareableObject");
		}
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (settings.ShareKind == SharingLinkKind.Uninitialized || settings.ShareKind == SharingLinkKind.Direct)
		{
			throw new NotSupportedException();
		}
		if (settings.ShareKind == SharingLinkKind.Flexible && settings.RoleDefinition == null)
		{
			throw new ArgumentNullException("settings", "Flexible shares must have a RoleDefinition");
		}
		ULS.SendTraceTag(21096608u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : Request to share item DocId: {0}, LinkKind: {1}, Expiration: {2}", shareableObject.UniqueId.ToString(), settings.ShareKind.ToString(), settings.ExpirationDateTime.HasValue ? settings.ExpirationDateTime.ToString() : "N/A");
		bool allowEditing = false;
		bool allowAnonymousAccess = false;
		bool allowExternalAccess = false;
		bool peopleSharingLink = false;
		if (settings.ShareKind == SharingLinkKind.OrganizationEdit || settings.ShareKind == SharingLinkKind.AnonymousEdit)
		{
			allowEditing = true;
		}
		if (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView)
		{
			allowAnonymousAccess = true;
		}
		if (settings.ShareKind == SharingLinkKind.Flexible)
		{
			allowAnonymousAccess = settings.AllowAnonymousAccess;
			allowEditing = (settings.RoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
			allowExternalAccess = settings.AllowExternalUserAccess;
			peopleSharingLink = settings.RestrictShareMembership;
		}
		if (!IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalAccess, peopleSharingLink, out failureReason))
		{
			ThrowAppropriateException(shareableObject.Web, failureReason);
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			ex.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedToAnonGuest.ToString());
			SPGlobal.HandleUnauthorizedAccessException(ex);
		}
		if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
			ex2.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString());
			SPGlobal.HandleUnauthorizedAccessException(ex2);
		}
		DateTime? expiration = settings.ExpirationDateTime;
		if (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView || settings.AllowAnonymousAccess)
		{
			SPShareByLinkHelper.EnsureAnonymousLinkExpiration(shareableObject.Web.Site.SiteSubscription, ref expiration);
		}
		if (expiration.HasValue)
		{
			DateTime value = expiration.Value;
			expiration = new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Kind);
		}
		settings.ExpirationDateTime = expiration;
		sharingLinkInfo = DoShareByLink(shareableObject, settings, out failureReason);
		bool flag = settings.ShareKind == SharingLinkKind.Flexible && settings.RestrictShareMembership && settings.AllowExternalUserAccess && sharingLinkInfo != null && sharingLinkInfo.HasExternalGuestInvitees;
		if (shareableObject.Web.WebTemplate == "SPSPERS" && (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView || settings.AllowAnonymousAccess || flag))
		{
			if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(shareableObject.Item))
			{
				SPUser currentUser = shareableObject.Web.CurrentUser;
				if (currentUser.LoginName != null && currentUser.LoginName.Equals(shareableObject.Web.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(21096609u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : we will not send owner notification to the ODB site owner");
				}
				else
				{
					SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
					bool ownerNotificationAnonymous = siteSubscription.SharingSettings.OwnerNotificationAnonymous;
					bool ownerNotificationReshare = siteSubscription.SharingSettings.OwnerNotificationReshare;
					if (!ownerNotificationAnonymous && settings.AllowAnonymousAccess)
					{
						ULS.SendTraceTag(21096610u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation-ShareByLink: The anonymous owner notification is not enabled on at tenant settings");
					}
					else if (flag && !ownerNotificationReshare)
					{
						ULS.SendTraceTag(24962951u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation-ShareByLink: The external owner notification is not enabled on at tenant settings");
					}
					else if (sharingLinkInfo != null && sharingLinkInfo.SharingLinkStatus != SharingLinkStatus.Undefined && !string.IsNullOrEmpty(sharingLinkInfo.Url))
					{
						if (settings.AllowAnonymousAccess)
						{
							string directUrl = SPObjectSharingInformation.GetDirectUrl(shareableObject.Item, bEncode: true);
							SPSharingByLinkHelper.SetAnonymousNotification(shareableObject.Item, sharingLinkInfo.SharingLinkStatus, directUrl);
						}
						else
						{
							SPSharingEmailHelper.NotifyOwnerForPeopleSharingLink(shareableObject.Web, shareableObject.Item, settings.CurrentUser);
						}
						SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-ShareByLink-AfterSendOwnerNotification");
					}
					else
					{
						ULS.SendTraceTag(21096611u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : we will not send owner notification due to empty or null values");
					}
				}
			}
			else
			{
				ULS.SendTraceTag(24127050u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : we will not send owner notification to the ODB site owner because the item is a OneNote Section Group");
			}
		}
		return sharingLinkInfo;
	}

	internal static void UnshareLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		switch (type)
		{
		default:
			throw new NotSupportedException();
		case SPShareByLinkHelper.SharingType.Forms:
			UnshareFormsLink(shareableObject, isReadWrite);
			break;
		case SPShareByLinkHelper.SharingType.Default:
		case SPShareByLinkHelper.SharingType.Organization:
		{
			SharingLinkKind shareKind = SPShareByLinkHelper.DetermineLinkKind(type, isReadWrite);
			UnshareLink(shareableObject, shareKind, null, options);
			break;
		}
		}
	}

	internal static void UnshareLink(ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options)
	{
		if (shareableObject == null)
		{
			throw new ArgumentNullException("shareableObject");
		}
		if (shareKind == SharingLinkKind.Uninitialized || shareKind == SharingLinkKind.Direct)
		{
			throw new NotSupportedException();
		}
		if (shareKind == SharingLinkKind.Flexible && (!shareId.HasValue || shareId == Guid.Empty))
		{
			throw new ArgumentNullException("shareId", "Flexible shares must be requested by shareId");
		}
		ULS.SendTraceTag(21096640u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation.UnshareLink : DocId: {0}, LinkKind: {1}", shareableObject.UniqueId, shareKind.ToString());
		bool allowEditing = false;
		bool allowAnonymousAccess = false;
		bool allowExternalUserAccess = false;
		bool peopleSharingLink = false;
		IList<Invitee> invitees = null;
		SPWeb web = null;
		bool flag = SPKillSwitch.IsActivated(RemoveIsSharebleByLinkChecksForLinkRemovalKillSwitchId, "1/23/2018", "Sharing_RemoveIsSharebleByLinkChecksForLinkRemoval");
		if (shareKind != SharingLinkKind.Flexible)
		{
			if (shareKind == SharingLinkKind.OrganizationEdit || shareKind == SharingLinkKind.AnonymousEdit)
			{
				allowEditing = true;
			}
			if (shareKind == SharingLinkKind.AnonymousEdit || shareKind == SharingLinkKind.AnonymousView)
			{
				allowAnonymousAccess = true;
			}
			if (flag && !IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out var failureReason))
			{
				ThrowAppropriateException(shareableObject.Web, failureReason);
			}
		}
		if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			UnauthorizedAccessException ex = new UnauthorizedAccessException();
			ex.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString());
			SPGlobal.HandleUnauthorizedAccessException(ex);
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
			ex2.Data.Add("ShareByLinkFailureReason", ShareByLinkFailureReason.AccessDeniedToAnonGuest.ToString());
			SPGlobal.HandleUnauthorizedAccessException(ex2);
		}
		bool bOperationFailed = false;
		ULS.SendTraceTag(21096641u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::UnshareLink - Unshare by link using sharing objects.");
		if (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				bOperationFailed = UnshareLinkInternal(null, shareableObject, shareKind, ref shareId, options, ref allowAnonymousAccess, ref allowEditing, ref allowExternalUserAccess, ref peopleSharingLink, ref invitees, ref web);
			}
		}
		else
		{
			SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				SPSharingManager sharingManager = new SPSharingManager(systemWeb);
				bOperationFailed = UnshareLinkInternal(sharingManager, shareableObject, shareKind, ref shareId, options, ref allowAnonymousAccess, ref allowEditing, ref allowExternalUserAccess, ref peopleSharingLink, ref invitees, ref web);
			});
		}
		if (bOperationFailed)
		{
			ULS.SendTraceTag(21096642u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::UnshareLink - [Shareable-Links] Failed to delete or mark the sharing link as deleted in the sharing storage. DocId: {0}, LinkKind: {1}, Expiration: {2}", shareableObject.UniqueId.ToString(), shareKind.ToString(), "N/A");
			return;
		}
		if (shareKind == SharingLinkKind.Flexible)
		{
			HandleFlexibleLinkSharingAudit(isCreationEvent: false, allowAnonymousAccess, allowEditing, peopleSharingLink, shareableObject.Item, shareId.Value, invitees, web);
		}
		else
		{
			HandleShareByLinkAudit(shareKind, isCreationEvent: false, isUpdate: false, allowAnonymousAccess, allowEditing, shareableObject.Item, shareId.Value);
		}
		ULS.SendTraceTag(21096643u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UnshareLink : Successfully unshared item {0}, sharing kind {1}, share Id {2}", shareableObject.UniqueId, shareKind, shareId);
	}

	internal static string GetSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo)
	{
		sharingLinkInfo = null;
		if (type < SPShareByLinkHelper.SharingType.Default || type >= SPShareByLinkHelper.SharingType.Max)
		{
			throw new NotSupportedException();
		}
		SharingLinkKind kind = SPShareByLinkHelper.DetermineLinkKind(type, isReadWrite);
		sharingLinkInfo = GetSharingLink(shareableObject, kind, null, roleAssignments);
		if (sharingLinkInfo == null)
		{
			return null;
		}
		return sharingLinkInfo.Url;
	}

	internal static SharingLinkInfo GetSharingLink(ISPShareableByLinkObject shareableObject, SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments)
	{
		SharingLinkInfo sharingLinkInfo = null;
		ShareByLinkFailureReason failureReason = ShareByLinkFailureReason.None;
		if (shareableObject == null)
		{
			throw new ArgumentNullException("shareableObject");
		}
		if (kind == SharingLinkKind.Uninitialized || kind == SharingLinkKind.Direct)
		{
			throw new NotSupportedException();
		}
		if (kind == SharingLinkKind.Flexible && (!shareId.HasValue || shareId == Guid.Empty))
		{
			throw new ArgumentNullException("shareId", "Flexible shares must be requested by shareId");
		}
		bool deepReferenceStorageManagerKillSwitchActivated = SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive();
		bool allowEditing = false;
		bool flag = false;
		bool allowExternalAccess = false;
		bool peopleSharingLink = false;
		if (kind != SharingLinkKind.Flexible)
		{
			if (kind == SharingLinkKind.OrganizationEdit || kind == SharingLinkKind.AnonymousEdit)
			{
				allowEditing = true;
			}
			if (kind == SharingLinkKind.AnonymousEdit || kind == SharingLinkKind.AnonymousView)
			{
				flag = true;
			}
			if (!IsShareableByLink(shareableObject, allowEditing, flag, allowExternalAccess, peopleSharingLink, out failureReason))
			{
				ThrowAppropriateException(shareableObject.Web, failureReason);
			}
			if (!shareableObject.Item.DoesUserHavePermissions((SPBasePermissions)(allowEditing ? 4 : 1)))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
		}
		bool flag2 = false;
		int groupId = 0;
		bool flag3 = false;
		DateTime expiration = DateTime.MaxValue;
		SPShare activeShare = null;
		ULS.SendTraceTag(21096644u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::GetSharingLink - Get sharing link using sharing objects.");
		if (deepReferenceStorageManagerKillSwitchActivated)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				activeShare = GetSharingLinkInternal(null, shareableObject, kind, shareId);
			}
		}
		else
		{
			SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				SPSharingManager sharingManager = new SPSharingManager(systemWeb);
				activeShare = GetSharingLinkInternal(sharingManager, shareableObject, kind, shareId);
			});
		}
		bool isUnhealthy = false;
		if (activeShare != null)
		{
			flag3 = true;
			expiration = activeShare.ExpirationDateTime ?? DateTime.MaxValue;
			groupId = ((activeShare.SharingGroup != null) ? activeShare.SharingGroupId : 0);
			if (groupId == 0)
			{
				ULS.SendTraceTag(21096645u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Share has no group configured and will not function. Share must be deleted and re-created.");
				isUnhealthy = true;
			}
			flag2 = activeShare.HasLinkClaim;
			if (activeShare.AllowAnonymous && activeShare.GuestPrincipalId == 0)
			{
				ULS.SendTraceTag(21096646u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Share has no guest principal configured and will not function. Share must be deleted and re-created.");
				isUnhealthy = true;
			}
			sharingLinkInfo = SPSharingManager.GetSharingLinkInfoFromSPShare(activeShare);
			sharingLinkInfo.IsUnhealthy = isUnhealthy;
		}
		else if (kind == SharingLinkKind.Flexible || kind == SharingLinkKind.OrganizationEdit || kind == SharingLinkKind.OrganizationView)
		{
			return null;
		}
		if (kind == SharingLinkKind.Flexible)
		{
			flag = activeShare.AllowAnonymous;
			allowEditing = (activeShare.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
			allowExternalAccess = activeShare.AllowExternalUsers;
			peopleSharingLink = activeShare.RestrictShareMembership;
			if (!IsShareableByLink(shareableObject, allowEditing, flag, allowExternalAccess, peopleSharingLink, out failureReason))
			{
				ThrowAppropriateException(shareableObject.Web, failureReason);
			}
			if (!shareableObject.Item.DoesUserHavePermissions((SPBasePermissions)(allowEditing ? 4 : 1)))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
			}
		}
		else if (!flag2 && SPKillSwitch.IsActivated(DisableLookUpOfObseleteAnonymousLinkKillSwitchId, "3/12/2018", "DisableLookUpOfObseleteAnonymousLink") && flag && (!shareableObject.IsContainer || (shareableObject.IsContainer && shareableObject.Item != null && shareableObject.Item.ServerRedirected)))
		{
			SPUser sPUser = null;
			bool flag4 = false;
			if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) && !shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && shareableObject.Web.MembersCanShare)
			{
				SPStandardRoleInformation standardRoleDefinitions;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					ULS.SendTraceTag(21096647u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShareByLinkHelper::GetSharingLink(): Using Full Mask to get standardRoleInformation.");
					standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(shareableObject.Web);
				}
				flag4 = SPMembersCanShareUtility.CheckSharingPermission(standardRoleDefinitions, shareableObject.Web.CurrentUser, shareableObject.Item);
				ULS.SendTraceTag(21096648u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareByLinkHelper::GetSharingLink(): returning membersCanShare as {0} for document {1} and user {2}.", flag4, shareableObject.Item.ID, shareableObject.Web.CurrentUser);
			}
			sPUser = SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(flag4, () => GetGuestSharingUser(shareableObject, allowEditing, SPShareByLinkHelper.SharingType.Default, roleAssignments));
			if (sPUser == null)
			{
				if (sharingLinkInfo == null || activeShare == null)
				{
					return null;
				}
				ULS.SendTraceTag(21096649u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Found an unhealthy active share - either the guest user was removed or has incorrect permission on the object.");
				sharingLinkInfo.IsUnhealthy = true;
			}
			if (!flag3 && sPUser != null)
			{
				ULS.SendTraceTag(21096650u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareByLinkHelper::GetSharingLink(): found guest user account {0} with no sharing link, adding missing sharing link for document {1}.", sPUser, shareableObject.Item.ID);
				SharingLinkInfo elevatedSharingLinkInfo = null;
				bool allowUnsafeUpdates = shareableObject.Web.AllowUnsafeUpdates;
				try
				{
					shareableObject.Web.AllowUnsafeUpdates = true;
					SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
					{
						ISPShareableByLinkObject iSPShareableByLinkObject = null;
						iSPShareableByLinkObject = (shareableObject.IsContainer ? ((ISPShareableByLinkObject)systemWeb.GetFolder(shareableObject.UniqueId)) : ((ISPShareableByLinkObject)systemWeb.GetFile(shareableObject.UniqueId)));
						SPSharingManager sPSharingManager = (deepReferenceStorageManagerKillSwitchActivated ? null : new SPSharingManager(systemWeb));
						SPShare sPShare = ((sPSharingManager == null) ? SPSharingManager.OldCreateSPShare(iSPShareableByLinkObject, kind, expiration) : sPSharingManager.CreateSPShare(iSPShareableByLinkObject, kind, expiration));
						elevatedSharingLinkInfo = SPSharingManager.GetSharingLinkInfoFromSPShare(sPShare);
						groupId = ((sPShare.SharingGroup != null) ? sPShare.SharingGroupId : 0);
						if (groupId == 0)
						{
							ULS.SendTraceTag(21096652u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Share has no group configured and will not function. Share must be deleted and re-created.");
							elevatedSharingLinkInfo.IsUnhealthy = true;
						}
						activeShare = sPShare;
					});
					sharingLinkInfo = elevatedSharingLinkInfo;
				}
				finally
				{
					shareableObject.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}
		if (sharingLinkInfo == null)
		{
			return null;
		}
		Uri sharingLinkUri = SPLinkUriBuilder.GetSharingLinkUri(activeShare);
		sharingLinkInfo.Url = sharingLinkUri.AbsoluteUri;
		return sharingLinkInfo;
	}

	internal static bool CanManageSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type)
	{
		ShareByLinkFailureReason failureReason;
		if (!SPKillSwitch.IsActivated(RedirectIsShareableByLinkToNewMethodKillSwitchId, "2/23/2018", "RedirectIsShareableByLinkToNewMethod"))
		{
			return CanManageSharingLink(shareableObject, isReadWrite, type == SPShareByLinkHelper.SharingType.Default || type == SPShareByLinkHelper.SharingType.Forms, allowExternalUserAccess: false, peopleSharingLink: false, out failureReason);
		}
		if (!IsShareableByLink(shareableObject, isReadWrite, type, out failureReason))
		{
			ULS.SendTraceTag(20258901u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : object is not shareable");
			return false;
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			return false;
		}
		if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			ULS.SendTraceTag(20258902u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : User doesn't have manage permissions rights");
			return false;
		}
		if (type == SPShareByLinkHelper.SharingType.Organization && shareableObject.Web.CurrentUser.IsShareByEmailGuestUser)
		{
			ULS.SendTraceTag(25216280u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : User is external and cannot get organization sharing links.");
			return false;
		}
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(20258903u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPShareByLinkHandler::CanManageSharingLink : External Users with no Manage Permissions are not allowed to reshare. Returning false:");
			return false;
		}
		return true;
	}

	internal static bool CanManageSharingLink(ISPShareableByLinkObject shareableObject, bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink, out ShareByLinkFailureReason failureReason)
	{
		if (!IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason))
		{
			ULS.SendTraceTag(24666561u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : object is not shareable");
			return false;
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			return false;
		}
		if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
		{
			ULS.SendTraceTag(24666562u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : User doesn't have manage permissions rights");
			return false;
		}
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(24666563u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPShareByLinkHandler::CanManageSharingLink(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
			return false;
		}
		return true;
	}

	internal static bool CanManageSharingLinkForNewDocument(SPList parentList, bool checkFolder, bool isReadWrite, SPShareByLinkHelper.SharingType type)
	{
		if (!IsShareableByLinkContainer(parentList, isReadWrite, bCanBeEnabled: true, type, out var failureReason))
		{
			ULS.SendTraceTag(20258905u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLinkForNewDocument : container is not shareable");
			return false;
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			return false;
		}
		if (!parentList.DoesUserHavePermissions(SPBasePermissions.ManagePermissions, checkFolder))
		{
			ULS.SendTraceTag(20258906u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLinkForNewDocument : User doesn't have manage permissions rights");
			return false;
		}
		if (type == SPShareByLinkHelper.SharingType.Default)
		{
			SharingSettingValidationResult result = new SharingSettingValidationResult();
			SPSharingSettingsManager.IsShareByLinkForNewDocumentAllowed(parentList, isReadWrite, out result);
			if (!result.Succeed)
			{
				ULS.SendTraceTag(22299530u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler::CanManageSharingLinkForNewDocument: Tenant settings do not allow anonymous sharing link on new document in Web: {0}, List: {1}, allowEditing:{2}, FailedSetting:{3}. Returning false.", parentList.ParentWeb.ID, parentList.ID, isReadWrite, result.FailureSetting));
				failureReason = SPSharingSettingsManager.GetShareByLinkFailureReason(result.FailureSetting);
				return false;
			}
		}
		return true;
	}

	internal static bool CanGetSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type)
	{
		ShareByLinkFailureReason failureReason;
		if (!SPKillSwitch.IsActivated(RedirectIsShareableByLinkToNewMethodKillSwitchId, "2/23/2018", "RedirectIsShareableByLinkToNewMethod"))
		{
			return CanGetSharingLink(shareableObject, isReadWrite, type == SPShareByLinkHelper.SharingType.Default || type == SPShareByLinkHelper.SharingType.Forms, allowExternalUserAccess: false, peopleSharingLink: false, out failureReason);
		}
		return CanGetSharingLink(shareableObject, isReadWrite, type, out failureReason);
	}

	private static bool CanGetSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, out ShareByLinkFailureReason failureReason)
	{
		if (!IsShareableByLink(shareableObject, isReadWrite, type, out failureReason))
		{
			ULS.SendTraceTag(20258907u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : object is not shareable");
			return false;
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			ULS.SendTraceTag(20258908u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : current user is anonymous guest user. Returning false.");
			failureReason = ShareByLinkFailureReason.AccessDeniedToAnonGuest;
			return false;
		}
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(20258909u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler::CanGetSharingLink(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
			failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
			return false;
		}
		bool flag = shareableObject.Item.DoesUserHavePermissions((SPBasePermissions)(isReadWrite ? 4 : 1));
		switch (type)
		{
		case SPShareByLinkHelper.SharingType.Organization:
		{
			if (shareableObject.Web.CurrentUser.IsShareByEmailGuestUser)
			{
				ULS.SendTraceTag(25216281u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User is external and cannot get organization sharing links.");
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
			bool membersCanShare = shareableObject.Web.MembersCanShare;
			bool flag2 = shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			if (!flag2 && (!flag || !membersCanShare))
			{
				ULS.SendTraceTag(20258911u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have list item rights for the organization sharing link. Manage Permissions: {0}, {1}: {2}, Members Can Share: {3}", flag2, isReadWrite ? "View List Items" : "Edit List Items", flag, membersCanShare);
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
			break;
		}
		case SPShareByLinkHelper.SharingType.Default:
		case SPShareByLinkHelper.SharingType.Forms:
			if (!flag)
			{
				ULS.SendTraceTag(20258912u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have view / edit list item rights");
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
			break;
		default:
			ULS.SendTraceTag(20258913u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.CanGetSharingLink : Unknown sharing type {0}", type.ToString());
			throw new ArgumentException("SPShareByLinkHandler.CanGetSharingLink : Unknown sharing type " + type, "type");
		}
		return true;
	}

	internal static bool CanGetSharingLink(ISPShareableByLinkObject shareableObject, bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink, out ShareByLinkFailureReason failureReason)
	{
		if (!IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason))
		{
			ULS.SendTraceTag(24666564u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : object is not shareable");
			return false;
		}
		if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
		{
			ULS.SendTraceTag(24666565u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : current user is anonymous guest user. Returning false.");
			failureReason = ShareByLinkFailureReason.AccessDeniedToAnonGuest;
			return false;
		}
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(24666566u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler::CanGetSharingLink(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
			failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
			return false;
		}
		bool flag = shareableObject.Item.DoesUserHavePermissions((SPBasePermissions)(allowEditing ? 4 : 1));
		if (!allowAnonymousAccess && !peopleSharingLink)
		{
			bool membersCanShare = shareableObject.Web.MembersCanShare;
			bool flag2 = shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			if (!flag2 && (!flag || !membersCanShare))
			{
				ULS.SendTraceTag(24666567u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have list item rights for the organization sharing link. Manage Permissions: {0}, {1}: {2}, Members Can Share: {3}", flag2, allowEditing ? "View List Items" : "Edit List Items", flag, membersCanShare);
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
		}
		else if (!flag)
		{
			ULS.SendTraceTag(24666568u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have view / edit list item rights");
			failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
			return false;
		}
		return true;
	}

	private static bool IsShareableByLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, out ShareByLinkFailureReason failureReason)
	{
		ULS.SendTraceTag(20258915u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Begin IsShareableByLink");
		failureReason = ShareByLinkFailureReason.None;
		if (shareableObject.Item == null)
		{
			ULS.SendTraceTag(20258944u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : No associated ListItem found for the passed in object");
			failureReason = ShareByLinkFailureReason.ListItemNotFound;
			return false;
		}
		if (type == SPShareByLinkHelper.SharingType.Organization && !shareableObject.Web.EnableCompanyWideSharingLinks)
		{
			ULS.SendTraceTag(20258945u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Company wide sharing links is not enabled");
			failureReason = ShareByLinkFailureReason.Disabled;
			return false;
		}
		if (!IsShareableByLinkContainer(shareableObject.Item.ParentList, isReadWrite, bCanBeEnabled: false, type, out failureReason))
		{
			ULS.SendTraceTag(20258946u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is not a shareable");
			return false;
		}
		if (shareableObject.Web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
		{
			SPRoleDefinition sPRoleDefinition = null;
			sPRoleDefinition = shareableObject.Web.RoleDefinitions.GetByTypeNoThrow(isReadWrite ? SPRoleType.Contributor : SPRoleType.Reader);
			if (sPRoleDefinition == null)
			{
				ULS.SendTraceTag(20258947u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Contributor or Reader role definition not found");
				failureReason = ShareByLinkFailureReason.RoledefinitionNotFound;
				return false;
			}
		}
		if (shareableObject.IsContainer && !SPWOPIHost.IsWOPIEnabled(string.Empty, shareableObject.ProgID, SPWOPIAction.Default, isShareByLinkRequest: true) && shareableObject.Item.ParentList.BaseType != SPBaseType.DocumentLibrary)
		{
			ULS.SendTraceTag(20258948u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The specified container object is not supported by WOPI and so us");
			failureReason = ShareByLinkFailureReason.NotSupportedByWOPI;
			return false;
		}
		if (type == SPShareByLinkHelper.SharingType.Default)
		{
			SharingSettingValidationResult result = new SharingSettingValidationResult();
			SPSharingSettingsManager.IsShareByLinkAllowed(shareableObject.Item, isReadWrite, out result);
			if (!result.Succeed)
			{
				ULS.SendTraceTag(21501583u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler::IsShareableByLink: Tenant settings do not allow anonymous sharing link on securable object in web: {0} with unique id: {1}, allowEditing:{2}, FailedSetting:{3}. Returning false.", shareableObject.Web.ID.ToString(), shareableObject.UniqueId.ToString(), isReadWrite.ToString(), result.FailureSetting.ToString()));
				failureReason = SPSharingSettingsManager.GetShareByLinkFailureReason(result.FailureSetting);
				return false;
			}
		}
		return true;
	}

	internal static bool IsShareableByLink(ISPShareableByLinkObject shareableObject, bool allowEditing, bool allowAnonymousAccess, bool allowExternalAccess, bool peopleSharingLink, out ShareByLinkFailureReason failureReason)
	{
		ULS.SendTraceTag(21096653u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Begin IsShareableByLink");
		failureReason = ShareByLinkFailureReason.None;
		if (shareableObject.Item == null)
		{
			ULS.SendTraceTag(21096654u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : No associated ListItem found for the passed in object");
			failureReason = ShareByLinkFailureReason.ListItemNotFound;
			return false;
		}
		bool flag = SPKillSwitch.IsActivated(RemoveExternalChecksFromShareByLinkForCSLCasesKillSwitchId, "1/23/2018", "Sharing_RemoveExternalChecksFromShareByLinkForCSLCases");
		if (!allowAnonymousAccess && (!flag || !allowExternalAccess) && !peopleSharingLink && !shareableObject.Web.EnableCompanyWideSharingLinks)
		{
			ULS.SendTraceTag(21096655u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Company wide sharing links is not enabled");
			failureReason = ShareByLinkFailureReason.Disabled;
			return false;
		}
		if (!IsShareableByLinkContainer(shareableObject.Item.ParentList, allowEditing, allowAnonymousAccess, allowExternalAccess, peopleSharingLink, canBeEnabled: false, out failureReason))
		{
			ULS.SendTraceTag(21096656u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is not a shareable");
			return false;
		}
		if (shareableObject.Web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions))
		{
			SPRoleDefinition sPRoleDefinition = null;
			sPRoleDefinition = shareableObject.Web.RoleDefinitions.GetByTypeNoThrow(allowEditing ? SPRoleType.Contributor : SPRoleType.Reader);
			if (sPRoleDefinition == null)
			{
				ULS.SendTraceTag(21096657u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Contributor or Reader role definition not found");
				failureReason = ShareByLinkFailureReason.RoledefinitionNotFound;
				return false;
			}
		}
		if (shareableObject.IsContainer && !SPWOPIHost.IsWOPIEnabled(string.Empty, shareableObject.ProgID, SPWOPIAction.Default, isShareByLinkRequest: true) && shareableObject.Item.ParentList.BaseType != SPBaseType.DocumentLibrary)
		{
			ULS.SendTraceTag(21096658u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The specified container object is not supported by WOPI and so us");
			failureReason = ShareByLinkFailureReason.NotSupportedByWOPI;
			return false;
		}
		if (allowAnonymousAccess)
		{
			SharingSettingValidationResult result = new SharingSettingValidationResult();
			SPSharingSettingsManager.IsShareByLinkAllowed(shareableObject.Item, allowEditing, out result);
			if (!result.Succeed)
			{
				ULS.SendTraceTag(21501585u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler::IsShareableByLink: Tenant settings do not allow anonymous sharing link on securable object in web: {0} with unique id: {1}, allowEditing:{2}, FailureSetting:{3} Returning false.", shareableObject.Web.ID.ToString(), shareableObject.UniqueId.ToString(), allowEditing.ToString(), result.FailureSetting.ToString()));
				failureReason = SPSharingSettingsManager.GetShareByLinkFailureReason(result.FailureSetting);
				return false;
			}
		}
		return true;
	}

	public static void LogSharingExceptionToCil(IncomingRequestQosEvent qosEvent, Exception ex)
	{
		try
		{
			if (ex is InvalidOperationException)
			{
				if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out var r))
				{
					switch (r)
					{
					case ShareByLinkFailureReason.ForceCheckoutEditLink:
					case ShareByLinkFailureReason.Disabled:
					case ShareByLinkFailureReason.NotSupportedByWOPI:
					case ShareByLinkFailureReason.ListItemNotFound:
					case ShareByLinkFailureReason.ParentListIsPrivate:
					case ShareByLinkFailureReason.DocLibIsCatalog:
					case ShareByLinkFailureReason.IRMIsEnabled:
					case ShareByLinkFailureReason.ListItemNotShareableByLink:
					case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
					case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
					case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
						((QosEventBase)qosEvent).SetResult((QosErrorType)1, r.ToString(), 0, (string)null);
						break;
					case ShareByLinkFailureReason.None:
						((QosEventBase)qosEvent).SetResult((QosErrorType)2, "ShareByLinkFailureReasonNone", 0, ex.ToString());
						break;
					default:
						((QosEventBase)qosEvent).SetResult((QosErrorType)2, r.ToString(), 0, ex.ToString());
						break;
					}
				}
				else if (ex.Data != null && ex.Data.Contains(ObjectSharingContext.ShareFailureKey))
				{
					ObjectSharingContext.ShareFailure? shareFailure = ex.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?;
					switch (shareFailure)
					{
					case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
						((QosEventBase)qosEvent).SetResult((QosErrorType)1, shareFailure.ToString(), 0, (string)null);
						break;
					case ObjectSharingContext.ShareFailure.InvitationNotSent:
						if (ex.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex.Data[ObjectSharingContext.ExpectedShareFailureKey])
						{
							((QosEventBase)qosEvent).SetResult((QosErrorType)1, shareFailure.ToString(), 0, (string)null);
						}
						else
						{
							((QosEventBase)qosEvent).SetResult((QosErrorType)2, shareFailure.ToString(), 0, ex.ToString());
						}
						break;
					case null:
						((QosEventBase)qosEvent).SetResult((QosErrorType)2, "ShareFailureKeyCastFailed", 0, string.Concat("ShareFailureKey:", ex.Data[ObjectSharingContext.ShareFailureKey], " ", ex.ToString()));
						break;
					default:
						((QosEventBase)qosEvent).SetResult((QosErrorType)2, shareFailure.ToString(), 0, ex.ToString());
						break;
					}
				}
				else
				{
					((QosEventBase)qosEvent).SetResult((QosErrorType)2, "InvalidOperationException", 0, ex.ToString());
				}
			}
			else if (ex is SPException)
			{
				SPException ex2 = ex as SPException;
				switch (ex2.ErrorCode)
				{
				case -2130575136:
					((QosEventBase)qosEvent).SetResult((QosErrorType)1, "NoResolvedUsers", 0, (string)null);
					break;
				case -2130575132:
					((QosEventBase)qosEvent).SetResult((QosErrorType)1, "DisabledByAdmin", 0, (string)null);
					break;
				case -2147023080:
				case -2130575282:
				case -2130575260:
				case -2130245277:
				case -2130239147:
					((QosEventBase)qosEvent).SetResult((QosErrorType)1, "OverQuota", 0, (string)null);
					break;
				case -2130575306:
					((QosEventBase)qosEvent).SetResult((QosErrorType)1, "DocumentLocked", 0, (string)null);
					break;
				case -2147352566:
					((QosEventBase)qosEvent).SetResult((QosErrorType)1, "SystemLimitExceeded", 0, (string)null);
					break;
				case -2147024860:
					((QosEventBase)qosEvent).SetResult((QosErrorType)1, "SystemLimitExceeded-ListItems", 0, (string)null);
					break;
				case -2130575131:
					((QosEventBase)qosEvent).SetResult((QosErrorType)2, "SharingActionFailed", 0, ex2.ToString());
					break;
				case -2146232060:
					((QosEventBase)qosEvent).SetResult((QosErrorType)2, "SqlException", 0, ex2.ToString());
					break;
				default:
					((QosEventBase)qosEvent).SetResult((QosErrorType)2, "SPException:" + ex2.ErrorCode, 0, ex2.ToString());
					break;
				}
			}
			else if (ex is UnauthorizedAccessException)
			{
				((QosEventBase)qosEvent).SetResult((QosErrorType)1, "UnauthorizedAccessException", 0, (string)null);
			}
			else
			{
				((QosEventBase)qosEvent).SetResult((QosErrorType)2, ex.GetType().Name, 0, ex.ToString());
			}
			SPLogger.LogEvent(qosEvent, SPLogLevel.Information, "LogSharingExceptionToCil", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPShareByLinkImplementation.cs", 3162);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(24154906u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::LogSharingExceptionToCil - Catastrophic Failure processing exception. [ProcessingException={0}, OriginalException={1}]", ex3.ToString(), ex.ToString());
		}
	}
}
