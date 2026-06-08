using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EAA RID: 7850
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal static class SPShareByLinkImplementation
	{
		// Token: 0x060136E2 RID: 79586 RVA: 0x00778C54 File Offset: 0x00776E54
		private static SharingLinkInfo DoFormsLink(ISPShareableByLinkObject shareableObject, bool isReadWrite)
		{
			ULS.SendTraceTag(21096584U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::DoFormsLink - Forms link share.");
			int num = 0;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, shareableObject.UniqueId, SPShareByLinkHelper.SharingType.Forms);
				SPUser guestUser = shareableObject.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
				if (guestUser == null)
				{
					string guestUserDisplayName = SPShareByLinkHelper.GetGuestUserDisplayName(shareableObject.Web, isReadWrite);
					shareableObject.Web.SiteUsers.EnsureShareByLinkGuestUser(guestUserLogin, guestUserDisplayName, null);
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
						aclResult = SPShareByLinkHelper.EnsureSharingPrincipalSecurableAccess(systemWeb, shareableObject.Item, guestUser, roleForGuestUser, false);
					});
				}
				finally
				{
					shareableObject.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				if (!aclResult)
				{
					SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, ShareByLinkFailureReason.None);
				}
				num = guestUser.ID;
			}
			string text = SPShareByLinkHelper.FormSharingLink(shareableObject.Web, isReadWrite, shareableObject.IsContainer, shareableObject.UniqueId, num, 0, null, SPShareByLinkHelper.SharingType.Forms);
			SharingLinkKind sharingLinkKind = (isReadWrite ? SharingLinkKind.AnonymousEdit : SharingLinkKind.AnonymousView);
			return new SharingLinkInfo(sharingLinkKind, null)
			{
				AllowsAnonymousAccess = true,
				IsActive = true,
				IsEditLink = isReadWrite,
				IsFormsLink = true,
				Url = text,
				CreatedBy = null,
				CreatedDate = null,
				LastModifiedBy = null,
				LastModifiedDate = null
			};
		}

		// Token: 0x060136E3 RID: 79587 RVA: 0x00778F38 File Offset: 0x00777138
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
			SharingLinkInfo sharingLinkInfo;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DoShareByLink", TaggingUtilities.ReserveTag(21096585U), TaggingUtilities.ReserveTag(21096586U), TaggingUtilities.ReserveTag(21096587U), SPLogType.Engagement, null))
			{
				SPShareByLinkImplementation.<>c__DisplayClassa CS$<>8__locals2 = new SPShareByLinkImplementation.<>c__DisplayClassa();
				ULS.SendTraceTag(21096588U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::DoShareByLink - Share by link using sharing objects.");
				CS$<>8__locals2.share = null;
				if (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						bOperationFailed = SPShareByLinkImplementation.DoShareByLinkInternal(null, shareableObject, settings, out CS$<>8__locals2.share, out status, out failureReason);
						goto IL_0130;
					}
				}
				ShareByLinkFailureReason innerfailureReason = ShareByLinkFailureReason.None;
				SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
				{
					SPSharingManager spsharingManager = new SPSharingManager(systemWeb);
					bOperationFailed = SPShareByLinkImplementation.DoShareByLinkInternal(spsharingManager, shareableObject, settings, out CS$<>8__locals2.share, out status, out innerfailureReason);
				});
				failureReason = innerfailureReason;
				IL_0130:
				if (bOperationFailed)
				{
					string text = string.Format(CultureInfo.InstalledUICulture, "SPShareByLinkImplementation::DoShareByLink - Failed to EnableSharingLink in sharing storage. ObjectId: {0}, LinkKind: {1}, Expiration: {2}", new object[]
					{
						shareableObject.UniqueId.ToString(),
						settings.ShareKind.ToString(),
						(settings.ExpirationDateTime != null) ? settings.ExpirationDateTime.ToString() : "N/A"
					});
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21096592U), text, null);
					ULS.SendTraceTag(21096593U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, text);
					sharingLinkInfo = null;
				}
				else
				{
					SharingLinkInfo sharingLinkInfoFromSPShare = SPSharingManager.GetSharingLinkInfoFromSPShare(CS$<>8__locals2.share, false, true);
					sharingLinkInfoFromSPShare.SharingLinkStatus = status;
					Uri sharingLinkUri = SPLinkUriBuilder.GetSharingLinkUri(CS$<>8__locals2.share);
					sharingLinkInfoFromSPShare.Url = sharingLinkUri.AbsoluteUri;
					bool allowAnonymous = CS$<>8__locals2.share.AllowAnonymous;
					bool restrictShareMembership = CS$<>8__locals2.share.RestrictShareMembership;
					bool flag = (CS$<>8__locals2.share.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
					if (settings.ShareKind == SharingLinkKind.Flexible)
					{
						SPShareByLinkImplementation.HandleFlexibleLinkSharingAudit(true, allowAnonymous, flag, restrictShareMembership, shareableObject.Item, CS$<>8__locals2.share.Id, settings.Invitees, CS$<>8__locals2.share.Web, settings.ExpirationDateTime);
					}
					else
					{
						SPShareByLinkImplementation.HandleShareByLinkAudit(settings.ShareKind, true, status == SharingLinkStatus.Update, allowAnonymous, flag, shareableObject.Item, CS$<>8__locals2.share.Id, settings.ExpirationDateTime);
					}
					spreliabilityMonitor.Success(null);
					sharingLinkInfo = sharingLinkInfoFromSPShare;
				}
			}
			return sharingLinkInfo;
		}

		// Token: 0x060136E4 RID: 79588 RVA: 0x00779298 File Offset: 0x00777498
		private static bool DoShareByLinkInternal(SPSharingManager sharingManager, ISPShareableByLinkObject shareableObject, SPShareSettings settings, out SPShare share, out SharingLinkStatus status, out ShareByLinkFailureReason failureReason)
		{
			share = null;
			failureReason = ShareByLinkFailureReason.None;
			status = SharingLinkStatus.Undefined;
			bool flag = false;
			if (settings.ShareId != null && settings.ShareId != Guid.Empty)
			{
				SPShare spshare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareById(shareableObject, settings.ShareId.Value, null) : sharingManager.GetSPShareById(shareableObject, settings.ShareId.Value));
				if (spshare != null && spshare.IsActive && spshare.ShareKind == settings.ShareKind)
				{
					share = spshare;
					status = SharingLinkStatus.Update;
				}
				if (share == null || share.IsDeleted)
				{
					failureReason = ShareByLinkFailureReason.ShareDoesNotExist;
					ULS.SendTraceTag(21096589U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::DoShareByLink - Share was not found or is marked as deleted.");
					return false;
				}
			}
			else
			{
				if (settings.ShareKind != SharingLinkKind.Flexible)
				{
					SPShareCollection spshareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, new SharingLinkKind?(settings.ShareKind), SPShareCollectionQuerySettings.ActiveShares, null) : sharingManager.GetSPShareCollection(shareableObject, new SharingLinkKind?(settings.ShareKind), SPShareCollectionQuerySettings.ActiveShares));
					SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-DoShareByLink-AfterGetSPSharecollection");
					if (spshareCollection != null && spshareCollection.Any<SPShare>())
					{
						share = spshareCollection.FirstOrDefault<SPShare>();
					}
				}
				if (share == null)
				{
					share = ((sharingManager == null) ? SPSharingManager.OldCreateSPShare(shareableObject, settings) : sharingManager.CreateSPShare(shareableObject, settings));
					if (share != null)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>
						{
							{ "LinkKind", share.ShareKind },
							{ "ShareId", share.Id }
						};
						SPReliabilityMonitorBase.WriteUsageTag(21096590U, "CreateShareLink", null, default(Guid), dictionary, null);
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
					ULS.SendTraceTag(21096591U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::DoShareByLink - Share has no group configured and will not function. Share must be deleted and re-created.");
				}
				bool flag2 = SPKillSwitch.IsActivated(SPShareByLinkImplementation.MoveGettingExistingShareIntoImplementationWhenCreatingLinkKillswitchId, "3/21/2018", "Sharing_MoveGettingExistingShareIntoImplementationWhenCreatingLink");
				if (status == SharingLinkStatus.Update && (flag2 || (!flag2 && (share.ExpirationDateTime != settings.ExpirationDateTime || settings.UpdatePassword || settings.ShareKind == SharingLinkKind.Flexible))))
				{
					if (sharingManager == null)
					{
						SPSharingManager.OldUpdateSPShare(share, settings);
					}
					else
					{
						sharingManager.UpdateSPShare(share, settings);
					}
				}
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x060136E5 RID: 79589 RVA: 0x0077951C File Offset: 0x0077771C
		private static bool UnshareLinkInternal(SPSharingManager sharingManager, ISPShareableByLinkObject shareableObject, SharingLinkKind shareKind, ref Guid? shareId, SPShareByLinkHelper.ShareByLinkOptions options, ref bool allowAnonymousAccess, ref bool allowEditing, ref bool allowExternalUserAccess, ref bool peopleSharingLink, ref IList<Invitee> invitees, ref SPWeb web)
		{
			bool flag = false;
			bool flag2 = SPKillSwitch.IsActivated(SPShareByLinkImplementation.RemoveIsSharebleByLinkChecksForLinkRemovalKillSwitchId, "1/23/2018", "Sharing_RemoveIsSharebleByLinkChecksForLinkRemoval");
			SPShare spshare = null;
			if (shareKind == SharingLinkKind.Flexible || (shareId != null && shareId != Guid.Empty))
			{
				if (shareId != null && shareId != Guid.Empty)
				{
					spshare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareById(shareableObject, shareId.Value, null) : sharingManager.GetSPShareById(shareableObject, shareId.Value));
				}
				if (shareKind == SharingLinkKind.Flexible && spshare != null && !spshare.IsDeleted)
				{
					allowAnonymousAccess = spshare.AllowAnonymous;
					allowEditing = (spshare.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
					allowExternalUserAccess = spshare.AllowExternalUsers;
					peopleSharingLink = spshare.RestrictShareMembership;
					invitees = new List<Invitee>(spshare.Invitees);
					web = spshare.Web;
					ShareByLinkFailureReason shareByLinkFailureReason;
					if (flag2 && !SPShareByLinkImplementation.IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out shareByLinkFailureReason))
					{
						SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, shareByLinkFailureReason);
					}
				}
			}
			else
			{
				SPShareCollection spshareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, new SharingLinkKind?(shareKind), SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares, null) : sharingManager.GetSPShareCollection(shareableObject, new SharingLinkKind?(shareKind), SPShareCollectionQuerySettings.ActiveInactiveAndDeletedShares));
				if (spshareCollection != null && spshareCollection.Any<SPShare>())
				{
					spshare = spshareCollection.FirstOrDefault<SPShare>();
				}
			}
			if (spshare == null)
			{
				flag = true;
				ULS.SendTraceTag(25228638U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::UnshareLink - No share exists to delete for the specific sharing link. DocId: {0}, LinkKind: {1}.", new object[]
				{
					shareableObject.UniqueId.ToString(),
					shareKind.ToString()
				});
			}
			else if (!spshare.IsDeleted)
			{
				if (sharingManager == null)
				{
					if (!SPSharingManager.OldDeleteSPShare(spshare, !options.HasFlag(SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup)))
					{
						flag = true;
					}
				}
				else if (!sharingManager.DeleteSPShare(spshare, !options.HasFlag(SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup)))
				{
					flag = true;
				}
			}
			if (spshare != null)
			{
				shareId = new Guid?(spshare.Id);
			}
			else
			{
				shareId = new Guid?(Guid.Empty);
			}
			return flag;
		}

		// Token: 0x060136E6 RID: 79590 RVA: 0x00779754 File Offset: 0x00777954
		private static SPShare GetSharingLinkInternal(SPSharingManager sharingManager, ISPShareableByLinkObject shareableObject, SharingLinkKind kind, Guid? shareId)
		{
			SPShare spshare = null;
			if (shareId == null)
			{
				SPShareCollection spshareCollection = ((sharingManager == null) ? SPSharingManager.OldGetSPShareCollection(shareableObject, new SharingLinkKind?(kind), SPShareCollectionQuerySettings.ActiveShares, null) : sharingManager.GetSPShareCollection(shareableObject, new SharingLinkKind?(kind), SPShareCollectionQuerySettings.ActiveShares));
				if (spshareCollection != null && spshareCollection.Any<SPShare>())
				{
					spshare = spshareCollection.FirstOrDefault<SPShare>();
				}
			}
			else
			{
				spshare = ((sharingManager == null) ? SPSharingManager.OldGetSPShareById(shareableObject, shareId.Value, null) : sharingManager.GetSPShareById(shareableObject, shareId.Value));
			}
			if (spshare != null && (spshare.IsDirty || string.IsNullOrEmpty(spshare.AuthKey)))
			{
				spshare.Update(null);
			}
			return spshare;
		}

		// Token: 0x060136E7 RID: 79591 RVA: 0x007797E8 File Offset: 0x007779E8
		private static SPUser GetGuestSharingUser(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments = null)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.EmptyMask;
			SPUser guestUserFromRoleAssignments = SPShareByLinkHelper.GetGuestUserFromRoleAssignments(isReadWrite, shareableObject, type, roleAssignments, out spbasePermissions);
			if (guestUserFromRoleAssignments == null)
			{
				return null;
			}
			if (shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				SPBasePermissions spbasePermissions2 = (isReadWrite ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems);
				if ((spbasePermissions & spbasePermissions2) != spbasePermissions2)
				{
					ULS.SendTraceTag(20258900U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.GetSharingLink : Share by link user found, but his permissions have been removed behind our back.");
					return null;
				}
			}
			return guestUserFromRoleAssignments;
		}

		// Token: 0x060136E8 RID: 79592 RVA: 0x00779848 File Offset: 0x00777A48
		private static void HandleShareByLinkAudit(SPShareByLinkHelper.SharingType type, bool isCreationEvent, bool isUpdate, bool isEditLink, SPSecurableObject sharedItem, DateTime? expirationDate = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (sharedItem == null)
			{
				ULS.SendTraceTag(20258890U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: sharedItem is null. IsCreationEvent: '{0}'. SharingType: '{1}'.", new object[] { isCreationEvent, type });
				return;
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation;
			if (isCreationEvent)
			{
				if (type == SPShareByLinkHelper.SharingType.Organization)
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkCreated;
				}
				else if (isUpdate)
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkUpdated;
				}
				else
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkCreated;
				}
			}
			else if (type == SPShareByLinkHelper.SharingType.Organization)
			{
				sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkRemoved;
			}
			else
			{
				sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkRemoved;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.EventData.Add("Type", isEditLink ? "Edit" : "View");
			if (expirationDate != null)
			{
				try
				{
					string text = expirationDate.Value.ToString("G", CultureInfo.InvariantCulture);
					spauditContext.EventData.Add("ExpirationDate", text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20258891U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: Failed to convert expiration date to string. Exception: '{0}'.", new object[] { ex.ToString() });
				}
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, sharedItem, null, spauditContext, false, default(Guid));
		}

		// Token: 0x060136E9 RID: 79593 RVA: 0x0077996C File Offset: 0x00777B6C
		private static void HandleShareByLinkAudit(SharingLinkKind kind, bool isCreationEvent, bool isUpdate, bool isAnonymousLink, bool isEditLink, SPSecurableObject sharedItem, Guid shareId, DateTime? expirationDate = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (sharedItem == null)
			{
				ULS.SendTraceTag(21096594U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: sharedItem is null. IsCreationEvent: '{0}'. SharingKind: '{1}'.", new object[] { isCreationEvent, kind });
				return;
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation;
			if (isCreationEvent)
			{
				if (!isAnonymousLink)
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkCreated;
				}
				else if (isUpdate)
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkUpdated;
				}
				else
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkCreated;
				}
			}
			else if (!isAnonymousLink)
			{
				sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.CompanyLinkRemoved;
			}
			else
			{
				sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.AnonymousLinkRemoved;
			}
			SPAuditContext spauditContext = new SPAuditContext();
			spauditContext.EventData.Add("Type", isEditLink ? "Edit" : "View");
			if (expirationDate != null)
			{
				try
				{
					string text = expirationDate.Value.ToString("G", CultureInfo.InvariantCulture);
					spauditContext.EventData.Add("ExpirationDate", text);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(21096595U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleShareByLinkAudit: Failed to convert expiration date to string. Exception: '{0}'.", new object[] { ex.ToString() });
				}
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, sharedItem, null, spauditContext, false, shareId);
		}

		// Token: 0x060136EA RID: 79594 RVA: 0x00779A84 File Offset: 0x00777C84
		private static void HandleFlexibleLinkSharingAudit(bool isCreationEvent, bool isAnonymousLink, bool isEditLink, bool isPeopleSharingLink, SPSecurableObject sharedItem, Guid shareId, IList<Invitee> invitees = null, SPWeb web = null, DateTime? expirationDate = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (sharedItem == null)
			{
				ULS.SendTraceTag(24940562U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleFlexibleLinkSharingAudit: sharedItem is null. IsCreationEvent: '{0}'. PeopleSharingLink: '{1}'.", new object[] { isCreationEvent, isPeopleSharingLink });
				return;
			}
			if (Guid.Empty == shareId)
			{
				ULS.SendTraceTag(24940563U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleFlexibleLinkSharingAudit: sharedId is null or empty. IsCreationEvent: '{0}'. PeopleSharingLink: '{1}'.", new object[] { isCreationEvent, isPeopleSharingLink });
				return;
			}
			if (!isAnonymousLink && isPeopleSharingLink)
			{
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation sharePointAuditOperation;
				if (isCreationEvent)
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SecureLinkCreated;
				}
				else
				{
					sharePointAuditOperation = Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SecureLinkDeleted;
				}
				SPAuditContext spauditContext = new SPAuditContext();
				spauditContext.EventData.Add("Type", isEditLink ? "Edit" : "View");
				if (expirationDate != null)
				{
					try
					{
						string text = expirationDate.Value.ToString("G", CultureInfo.InvariantCulture);
						spauditContext.EventData.Add("ExpirationDate", text);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(24940565U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "HandleFlexibleLinkSharingAudit: Failed to convert expiration date to string. Exception: '{0}'.", new object[] { ex.ToString() });
					}
				}
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, sharedItem, null, spauditContext, false, shareId);
				IList<AffectedPrincipal> list = null;
				if (invitees != null && invitees.Any<Invitee>() && web != null)
				{
					list = new List<AffectedPrincipal>();
					foreach (Invitee invitee in invitees)
					{
						AffectedPrincipal affectedPrincipal = null;
						switch (invitee.Type)
						{
						case InviteeType.UserInvitee:
						{
							UserInvitee userInvitee = invitee as UserInvitee;
							SPUser spuser = web.SiteUsers.GetByIDNoThrow(userInvitee.PrincipalId);
							affectedPrincipal = ((spuser != null) ? new AffectedPrincipal(spuser) : null);
							break;
						}
						case InviteeType.GroupInvitee:
						{
							GroupInvitee groupInvitee = invitee as GroupInvitee;
							SPUser spuser = web.SiteUsers.GetByIDNoThrow(groupInvitee.PrincipalId);
							affectedPrincipal = ((spuser != null) ? new AffectedPrincipal(spuser) : null);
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
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation, sharedItem, list, spauditContext, false, shareId);
				return;
			}
			ULS.SendTraceTag(24940564U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "HandleFlexibleLinkSharingAudit: Flexible SharingKind doesn't support this type yet. IsCreationEvent: '{0}'. isAnonymousLink: '{1}'. isPeopleSharingLink: '{2}'.", new object[] { isCreationEvent, isAnonymousLink, isPeopleSharingLink });
		}

		// Token: 0x060136EB RID: 79595 RVA: 0x00779D44 File Offset: 0x00777F44
		private static bool IsShareableByLinkContainer(SPList parentList, bool isReadWrite, bool bCanBeEnabled, SPShareByLinkHelper.SharingType type, out ShareByLinkFailureReason failureReason)
		{
			failureReason = ShareByLinkFailureReason.None;
			if (parentList == null)
			{
				ULS.SendTraceTag(20258950U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is null");
				failureReason = ShareByLinkFailureReason.ParentListIsNull;
				return false;
			}
			if (type == SPShareByLinkHelper.SharingType.Organization)
			{
				if (SPContext.Current == null || !parentList.ParentWeb.EnableCompanyWideSharingLinks)
				{
					ULS.SendTraceTag(20258951U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Requested Organization link while CompanyWideSharingLinks is DISABLED.");
					failureReason = ShareByLinkFailureReason.Disabled;
					return false;
				}
			}
			else if ((bCanBeEnabled && !parentList.ParentWeb.Site.ShareByLinkCanBeEnabled) || (!bCanBeEnabled && !parentList.ParentWeb.Site.ShareByLinkEnabled))
			{
				ULS.SendTraceTag(20258952U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ShareByLink disabled at SPSite or tenant level");
				failureReason = ShareByLinkFailureReason.Disabled;
				return false;
			}
			if (parentList.ForceCheckout && isReadWrite)
			{
				ULS.SendTraceTag(20258953U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a read-write link can't be generated for force checkout documents");
				failureReason = ShareByLinkFailureReason.ForceCheckoutEditLink;
				return false;
			}
			if (parentList.IsPrivate)
			{
				ULS.SendTraceTag(20258954U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in private list");
				failureReason = ShareByLinkFailureReason.ParentListIsPrivate;
				return false;
			}
			SPDocumentLibrary spdocumentLibrary = parentList as SPDocumentLibrary;
			if (spdocumentLibrary != null && spdocumentLibrary.IsCatalog)
			{
				ULS.SendTraceTag(20258955U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in doclibs that are catalog");
				failureReason = ShareByLinkFailureReason.DocLibIsCatalog;
				return false;
			}
			if (parentList.IrmEnabled)
			{
				ULS.SendTraceTag(20258956U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in IrmEnabled list");
				failureReason = ShareByLinkFailureReason.IRMIsEnabled;
				return false;
			}
			if (!parentList.ParentWeb.Site.WebApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(20258957U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The web app is a non-claims web app - which is not supported");
				failureReason = ShareByLinkFailureReason.NonClaimsWebapp;
				return false;
			}
			return true;
		}

		// Token: 0x060136EC RID: 79596 RVA: 0x00779EC0 File Offset: 0x007780C0
		private static bool IsShareableByLinkContainer(SPList parentList, bool allowEditing, bool allowAnonymousAccess, bool allowExternalAccess, bool peopleSharingLink, bool canBeEnabled, out ShareByLinkFailureReason failureReason)
		{
			failureReason = ShareByLinkFailureReason.None;
			if (parentList == null)
			{
				ULS.SendTraceTag(21096596U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is null");
				failureReason = ShareByLinkFailureReason.ParentListIsNull;
				return false;
			}
			if (allowAnonymousAccess)
			{
				if ((canBeEnabled && !parentList.ParentWeb.Site.ShareByLinkCanBeEnabled) || (!canBeEnabled && !parentList.ParentWeb.Site.ShareByLinkEnabled))
				{
					ULS.SendTraceTag(21096598U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ShareByLink disabled at SPSite or tenant level");
					failureReason = ShareByLinkFailureReason.Disabled;
					return false;
				}
			}
			else
			{
				bool flag = SPKillSwitch.IsActivated(SPShareByLinkImplementation.RemoveExternalChecksFromShareByLinkForCSLCasesKillSwitchId, "1/23/2018", "Sharing_RemoveExternalChecksFromShareByLinkForCSLCases");
				if (SPContext.Current == null || (!peopleSharingLink && (!flag || !allowExternalAccess) && !parentList.ParentWeb.EnableCompanyWideSharingLinks))
				{
					ULS.SendTraceTag(21096597U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Requested Organization link while CompanyWideSharingLinks is DISABLED.");
					failureReason = ShareByLinkFailureReason.Disabled;
					return false;
				}
			}
			if (parentList.ForceCheckout && allowEditing)
			{
				ULS.SendTraceTag(21096599U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a read-write link can't be generated for force checkout documents");
				failureReason = ShareByLinkFailureReason.ForceCheckoutEditLink;
				return false;
			}
			if (parentList.IsPrivate)
			{
				ULS.SendTraceTag(21096600U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in private list");
				failureReason = ShareByLinkFailureReason.ParentListIsPrivate;
				return false;
			}
			SPDocumentLibrary spdocumentLibrary = parentList as SPDocumentLibrary;
			if (spdocumentLibrary != null && spdocumentLibrary.IsCatalog)
			{
				ULS.SendTraceTag(21096601U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in doclibs that are catalog");
				failureReason = ShareByLinkFailureReason.DocLibIsCatalog;
				return false;
			}
			if (parentList.IrmEnabled)
			{
				ULS.SendTraceTag(21096602U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : a link can't be generated for items in IrmEnabled list");
				failureReason = ShareByLinkFailureReason.IRMIsEnabled;
				return false;
			}
			if (!parentList.ParentWeb.Site.WebApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(21096603U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The web app is a non-claims web app - which is not supported");
				failureReason = ShareByLinkFailureReason.NonClaimsWebapp;
				return false;
			}
			return true;
		}

		// Token: 0x060136ED RID: 79597 RVA: 0x0077A05C File Offset: 0x0077825C
		private static void ThrowAppropriateException(SPWeb web, ShareByLinkFailureReason failureReason)
		{
			ULS.SendTraceTag(20258825U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ShareByLink InvalidOperationException Reason : '{0}'", new object[] { failureReason.ToString() });
			string text;
			switch (failureReason)
			{
			case ShareByLinkFailureReason.ForceCheckoutEditLink:
				ULS.SendTraceTag(20258826U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.ThrowAppropriateException : Editable share by link attempted in a ForceCheckout list.");
				text = SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_ForceCheckoutEdit", new object[0]);
				break;
			case ShareByLinkFailureReason.Disabled:
				ULS.SendTraceTag(20258827U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.ThrowAppropriateException : Share by link disabled on site, web, or tenant.");
				text = SPResource.GetString(CultureInfo.CurrentCulture, "ShareByLink_Disabled", new object[0]);
				break;
			default:
				switch (failureReason)
				{
				case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
				case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
					ULS.SendTraceTag(20258828U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkImplementation.ThrowAppropriateException : Share by link operation failed due to lack of permissions.");
					text = SPResource.GetString(CultureInfo.CurrentCulture, "FileService_AccessDenied", new object[0]);
					throw new UnauthorizedAccessException(text)
					{
						Data = { 
						{
							"ShareByLinkFailureReason",
							failureReason.ToString()
						} }
					};
				default:
					ULS.SendTraceTag(20258829U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.VerboseEx, "SPShareByLinkImplementation.ThrowAppropriateException : Share by link failed.");
					text = "";
					break;
				}
				break;
			}
			if (!string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException(text)
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						failureReason.ToString()
					} }
				};
			}
			throw new InvalidOperationException
			{
				Data = { 
				{
					"ShareByLinkFailureReason",
					failureReason.ToString()
				} }
			};
		}

		// Token: 0x060136EE RID: 79598 RVA: 0x0077A1E4 File Offset: 0x007783E4
		internal static void UnshareFormsLink(ISPShareableByLinkObject shareableObject, bool isReadWrite)
		{
			SPShareByLinkHelper.SharingType sharingType = SPShareByLinkHelper.SharingType.Forms;
			ULS.SendTraceTag(21096604U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation.UnshareFormsLink : DocId: {0}", new object[] { shareableObject.UniqueId });
			ShareByLinkFailureReason shareByLinkFailureReason;
			if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, isReadWrite, SPShareByLinkHelper.SharingType.Forms, out shareByLinkFailureReason))
			{
				SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, shareByLinkFailureReason);
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.AccessDeniedToAnonGuest.ToString()
					} }
				}, false);
			}
			if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString()
					} }
				}, false);
			}
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, shareableObject.UniqueId, sharingType);
			ULS.SendTraceTag(21096605U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UnshareFormsLink : Request to unshare item {0} in {1} state using guest user {2}", new object[]
			{
				shareableObject.UniqueId,
				isReadWrite ? "read write" : "read only",
				guestUserLogin
			});
			SPWeb spweb = shareableObject.Web;
			while (!spweb.HasUniqueRoleAssignments && spweb.ParentWeb != null)
			{
				spweb = spweb.ParentWeb;
			}
			SPUser byLoginNoThrow = spweb.SiteUsers.GetByLoginNoThrow(guestUserLogin);
			if (byLoginNoThrow == null)
			{
				ULS.SendTraceTag(21096606U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler.UnshareFormsLink : Guest user {0} cound not be found. Continuing share removal.", new object[] { guestUserLogin });
			}
			else
			{
				using (SPAuditLog.SuppressActivityLoggingScope.CreateGlobalSuppression())
				{
					if (shareableObject.Item.HasUniqueRoleAssignments)
					{
						shareableObject.Item.RoleAssignments.Remove(byLoginNoThrow);
					}
					spweb.SiteUsers.RemoveShareByLinkGuestUser(guestUserLogin);
				}
			}
			SPShareByLinkImplementation.HandleShareByLinkAudit(sharingType, false, false, isReadWrite, shareableObject.Item, null);
			ULS.SendTraceTag(21096607U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UnshareFormsLink : Successfully unshared item {0}, sharing type {1}", new object[] { shareableObject.UniqueId, sharingType });
		}

		// Token: 0x060136EF RID: 79599 RVA: 0x0077A404 File Offset: 0x00778604
		internal static string GetPreAuthorizedAccessUrl(ISPShareableByLinkObject shareableObject, TimeSpan timeToLive)
		{
			return SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(shareableObject.Web, shareableObject.Item, shareableObject.IsContainer, shareableObject.UniqueId, timeToLive);
		}

		// Token: 0x060136F0 RID: 79600 RVA: 0x0077A424 File Offset: 0x00778624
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
				ULS.SendTraceTag(26067732U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "User does not have ViewListItems permission.");
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
			if (timeToLive > web.Site.WebApplication.MaxPreAuthorizedAccessUrlTimeToLive)
			{
				timeToLive = web.Site.WebApplication.MaxPreAuthorizedAccessUrlTimeToLive;
			}
			DateTime dateTime = DateTime.UtcNow.Add(timeToLive);
			string text = SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true) + "download.aspx";
			Uri uri = SPResourcePath.FromDecodedUrl(text).ToUri();
			UriBuilder uriBuilder = new UriBuilder(uri)
			{
				Query = "UniqueId=" + uniqueId.ToString() + "&Translate=false"
			};
			if (uriBuilder.Uri.IsDefaultPort)
			{
				uriBuilder.Port = -1;
			}
			Uri uri2 = ProofTokenUtility.AddHashedProofTokenToUri(web, uriBuilder.Uri, dateTime, false, false);
			return uri2.AbsoluteUri;
		}

		// Token: 0x060136F1 RID: 79601 RVA: 0x0077A554 File Offset: 0x00778754
		internal static string ShareByLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, DateTime? expiration, out SharingLinkInfo sharingLinkInfo)
		{
			sharingLinkInfo = null;
			if (type < SPShareByLinkHelper.SharingType.Default || type >= SPShareByLinkHelper.SharingType.Max)
			{
				throw new NotSupportedException();
			}
			string text;
			if (type == SPShareByLinkHelper.SharingType.Forms)
			{
				sharingLinkInfo = SPShareByLinkImplementation.DoFormsLink(shareableObject, isReadWrite);
				text = sharingLinkInfo.Url;
				SPShareByLinkHelper.LogPerfTimeToULS("CheckPoint-ShareByLink-AfterDoFormsLink");
			}
			else
			{
				SharingLinkKind sharingLinkKind = SPShareByLinkHelper.DetermineLinkKind(type, isReadWrite);
				SPShareSettings spshareSettings = new SPShareSettings(sharingLinkKind)
				{
					CurrentUser = shareableObject.Web.CurrentUser,
					ExpirationDateTime = expiration
				};
				sharingLinkInfo = SPShareByLinkImplementation.ShareByLink(shareableObject, spshareSettings);
				text = ((sharingLinkInfo != null) ? sharingLinkInfo.Url : null);
			}
			return text;
		}

		// Token: 0x060136F2 RID: 79602 RVA: 0x0077A5E0 File Offset: 0x007787E0
		internal static SharingLinkInfo ShareByLink(ISPShareableByLinkObject shareableObject, SPShareSettings settings)
		{
			ShareByLinkFailureReason shareByLinkFailureReason = ShareByLinkFailureReason.None;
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
			ULS.SendTraceTag(21096608U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : Request to share item DocId: {0}, LinkKind: {1}, Expiration: {2}", new object[]
			{
				shareableObject.UniqueId.ToString(),
				settings.ShareKind.ToString(),
				(settings.ExpirationDateTime != null) ? settings.ExpirationDateTime.ToString() : "N/A"
			});
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			if (settings.ShareKind == SharingLinkKind.OrganizationEdit || settings.ShareKind == SharingLinkKind.AnonymousEdit)
			{
				flag = true;
			}
			if (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView)
			{
				flag2 = true;
			}
			if (settings.ShareKind == SharingLinkKind.Flexible)
			{
				flag2 = settings.AllowAnonymousAccess;
				flag = (settings.RoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
				flag3 = settings.AllowExternalUserAccess;
				flag4 = settings.RestrictShareMembership;
			}
			if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, flag, flag2, flag3, flag4, out shareByLinkFailureReason))
			{
				SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, shareByLinkFailureReason);
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.AccessDeniedToAnonGuest.ToString()
					} }
				}, false);
			}
			if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString()
					} }
				}, false);
			}
			DateTime? dateTime = settings.ExpirationDateTime;
			if (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView || settings.AllowAnonymousAccess)
			{
				SPShareByLinkHelper.EnsureAnonymousLinkExpiration(shareableObject.Web.Site.SiteSubscription, ref dateTime);
			}
			if (dateTime != null)
			{
				DateTime value = dateTime.Value;
				dateTime = new DateTime?(new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second, value.Kind));
			}
			settings.ExpirationDateTime = dateTime;
			SharingLinkInfo sharingLinkInfo = SPShareByLinkImplementation.DoShareByLink(shareableObject, settings, out shareByLinkFailureReason);
			bool flag5 = settings.ShareKind == SharingLinkKind.Flexible && settings.RestrictShareMembership && settings.AllowExternalUserAccess && sharingLinkInfo != null && sharingLinkInfo.HasExternalGuestInvitees;
			if (shareableObject.Web.WebTemplate == "SPSPERS" && (settings.ShareKind == SharingLinkKind.AnonymousEdit || settings.ShareKind == SharingLinkKind.AnonymousView || settings.AllowAnonymousAccess || flag5))
			{
				if (!SPSharingUtility.IsOneNoteClassNotebookSectionGroup(shareableObject.Item))
				{
					SPUser currentUser = shareableObject.Web.CurrentUser;
					if (currentUser.LoginName != null && currentUser.LoginName.Equals(shareableObject.Web.Site.OwnerLoginName, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(21096609U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : we will not send owner notification to the ODB site owner");
					}
					else
					{
						SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
						bool ownerNotificationAnonymous = siteSubscription.SharingSettings.OwnerNotificationAnonymous;
						bool ownerNotificationReshare = siteSubscription.SharingSettings.OwnerNotificationReshare;
						if (!ownerNotificationAnonymous && settings.AllowAnonymousAccess)
						{
							ULS.SendTraceTag(21096610U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation-ShareByLink: The anonymous owner notification is not enabled on at tenant settings");
						}
						else if (flag5 && !ownerNotificationReshare)
						{
							ULS.SendTraceTag(24962951U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation-ShareByLink: The external owner notification is not enabled on at tenant settings");
						}
						else if (sharingLinkInfo != null && sharingLinkInfo.SharingLinkStatus != SharingLinkStatus.Undefined && !string.IsNullOrEmpty(sharingLinkInfo.Url))
						{
							if (settings.AllowAnonymousAccess)
							{
								string directUrl = SPObjectSharingInformation.GetDirectUrl(shareableObject.Item, true);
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
							ULS.SendTraceTag(21096611U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : we will not send owner notification due to empty or null values");
						}
					}
				}
				else
				{
					ULS.SendTraceTag(24127050U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.ShareByLink : we will not send owner notification to the ODB site owner because the item is a OneNote Section Group");
				}
			}
			return sharingLinkInfo;
		}

		// Token: 0x060136F3 RID: 79603 RVA: 0x0077AA20 File Offset: 0x00778C20
		internal static void UnshareLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, SPShareByLinkHelper.ShareByLinkOptions options)
		{
			if (type < SPShareByLinkHelper.SharingType.Default || type >= SPShareByLinkHelper.SharingType.Max)
			{
				throw new NotSupportedException();
			}
			if (type == SPShareByLinkHelper.SharingType.Forms)
			{
				SPShareByLinkImplementation.UnshareFormsLink(shareableObject, isReadWrite);
				return;
			}
			SharingLinkKind sharingLinkKind = SPShareByLinkHelper.DetermineLinkKind(type, isReadWrite);
			SPShareByLinkImplementation.UnshareLink(shareableObject, sharingLinkKind, null, options);
		}

		// Token: 0x060136F4 RID: 79604 RVA: 0x0077AAC4 File Offset: 0x00778CC4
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
			if (shareKind == SharingLinkKind.Flexible && (shareId == null || shareId == Guid.Empty))
			{
				throw new ArgumentNullException("shareId", "Flexible shares must be requested by shareId");
			}
			ULS.SendTraceTag(21096640U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation.UnshareLink : DocId: {0}, LinkKind: {1}", new object[]
			{
				shareableObject.UniqueId,
				shareKind.ToString()
			});
			bool allowEditing = false;
			bool allowAnonymousAccess = false;
			bool allowExternalUserAccess = false;
			bool peopleSharingLink = false;
			IList<Invitee> invitees = null;
			SPWeb web = null;
			bool flag = SPKillSwitch.IsActivated(SPShareByLinkImplementation.RemoveIsSharebleByLinkChecksForLinkRemovalKillSwitchId, "1/23/2018", "Sharing_RemoveIsSharebleByLinkChecksForLinkRemoval");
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
				ShareByLinkFailureReason shareByLinkFailureReason;
				if (flag && !SPShareByLinkImplementation.IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out shareByLinkFailureReason))
				{
					SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, shareByLinkFailureReason);
				}
			}
			if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions.ToString()
					} }
				}, false);
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException
				{
					Data = { 
					{
						"ShareByLinkFailureReason",
						ShareByLinkFailureReason.AccessDeniedToAnonGuest.ToString()
					} }
				}, false);
			}
			bool bOperationFailed = false;
			ULS.SendTraceTag(21096641U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::UnshareLink - Unshare by link using sharing objects.");
			if (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive())
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					bOperationFailed = SPShareByLinkImplementation.UnshareLinkInternal(null, shareableObject, shareKind, ref shareId, options, ref allowAnonymousAccess, ref allowEditing, ref allowExternalUserAccess, ref peopleSharingLink, ref invitees, ref web);
					goto IL_02EB;
				}
			}
			SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				SPSharingManager spsharingManager = new SPSharingManager(systemWeb);
				bOperationFailed = SPShareByLinkImplementation.UnshareLinkInternal(spsharingManager, shareableObject, shareKind, ref shareId, options, ref allowAnonymousAccess, ref allowEditing, ref allowExternalUserAccess, ref peopleSharingLink, ref invitees, ref web);
			});
			IL_02EB:
			if (bOperationFailed)
			{
				ULS.SendTraceTag(21096642U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::UnshareLink - [Shareable-Links] Failed to delete or mark the sharing link as deleted in the sharing storage. DocId: {0}, LinkKind: {1}, Expiration: {2}", new object[]
				{
					shareableObject.UniqueId.ToString(),
					shareKind.ToString(),
					"N/A"
				});
				return;
			}
			if (shareKind == SharingLinkKind.Flexible)
			{
				SPShareByLinkImplementation.HandleFlexibleLinkSharingAudit(false, allowAnonymousAccess, allowEditing, peopleSharingLink, shareableObject.Item, shareId.Value, invitees, web, null);
			}
			else
			{
				SPShareByLinkImplementation.HandleShareByLinkAudit(shareKind, false, false, allowAnonymousAccess, allowEditing, shareableObject.Item, shareId.Value, null);
			}
			ULS.SendTraceTag(21096643U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.UnshareLink : Successfully unshared item {0}, sharing kind {1}, share Id {2}", new object[] { shareableObject.UniqueId, shareKind, shareId });
		}

		// Token: 0x060136F5 RID: 79605 RVA: 0x0077AF20 File Offset: 0x00779120
		internal static string GetSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, SPRoleAssignmentCollection roleAssignments, out SharingLinkInfo sharingLinkInfo)
		{
			sharingLinkInfo = null;
			if (type < SPShareByLinkHelper.SharingType.Default || type >= SPShareByLinkHelper.SharingType.Max)
			{
				throw new NotSupportedException();
			}
			SharingLinkKind sharingLinkKind = SPShareByLinkHelper.DetermineLinkKind(type, isReadWrite);
			sharingLinkInfo = SPShareByLinkImplementation.GetSharingLink(shareableObject, sharingLinkKind, null, roleAssignments);
			if (sharingLinkInfo == null)
			{
				return null;
			}
			return sharingLinkInfo.Url;
		}

		// Token: 0x060136F6 RID: 79606 RVA: 0x0077B0E0 File Offset: 0x007792E0
		internal static SharingLinkInfo GetSharingLink(ISPShareableByLinkObject shareableObject, SharingLinkKind kind, Guid? shareId, SPRoleAssignmentCollection roleAssignments)
		{
			SharingLinkInfo sharingLinkInfo = null;
			ShareByLinkFailureReason shareByLinkFailureReason = ShareByLinkFailureReason.None;
			if (shareableObject == null)
			{
				throw new ArgumentNullException("shareableObject");
			}
			if (kind == SharingLinkKind.Uninitialized || kind == SharingLinkKind.Direct)
			{
				throw new NotSupportedException();
			}
			if (kind == SharingLinkKind.Flexible && (shareId == null || shareId == Guid.Empty))
			{
				throw new ArgumentNullException("shareId", "Flexible shares must be requested by shareId");
			}
			bool deepReferenceStorageManagerKillSwitchActivated = SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive();
			bool allowEditing = false;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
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
				if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, allowEditing, flag, flag2, flag3, out shareByLinkFailureReason))
				{
					SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, shareByLinkFailureReason);
				}
				if (!shareableObject.Item.DoesUserHavePermissions(allowEditing ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
			}
			bool flag4 = false;
			int groupId = 0;
			bool flag5 = false;
			DateTime expiration = DateTime.MaxValue;
			SPShare activeShare = null;
			ULS.SendTraceTag(21096644U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkImplementation::GetSharingLink - Get sharing link using sharing objects.");
			if (deepReferenceStorageManagerKillSwitchActivated)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					activeShare = SPShareByLinkImplementation.GetSharingLinkInternal(null, shareableObject, kind, shareId);
					goto IL_020D;
				}
			}
			SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
			{
				SPSharingManager spsharingManager = new SPSharingManager(systemWeb);
				activeShare = SPShareByLinkImplementation.GetSharingLinkInternal(spsharingManager, shareableObject, kind, shareId);
			});
			IL_020D:
			bool flag6 = false;
			if (activeShare != null)
			{
				flag5 = true;
				expiration = activeShare.ExpirationDateTime ?? DateTime.MaxValue;
				groupId = ((activeShare.SharingGroup != null) ? activeShare.SharingGroupId : 0);
				if (groupId == 0)
				{
					ULS.SendTraceTag(21096645U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Share has no group configured and will not function. Share must be deleted and re-created.");
					flag6 = true;
				}
				flag4 = activeShare.HasLinkClaim;
				if (activeShare.AllowAnonymous && activeShare.GuestPrincipalId == 0)
				{
					ULS.SendTraceTag(21096646U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Share has no guest principal configured and will not function. Share must be deleted and re-created.");
					flag6 = true;
				}
				sharingLinkInfo = SPSharingManager.GetSharingLinkInfoFromSPShare(activeShare, false, false);
				sharingLinkInfo.IsUnhealthy = flag6;
			}
			else if (kind == SharingLinkKind.Flexible || kind == SharingLinkKind.OrganizationEdit || kind == SharingLinkKind.OrganizationView)
			{
				return null;
			}
			if (kind == SharingLinkKind.Flexible)
			{
				flag = activeShare.AllowAnonymous;
				allowEditing = (activeShare.SharingGroupRoleDefinition.BasePermissions & SPBasePermissions.EditListItems) == SPBasePermissions.EditListItems;
				flag2 = activeShare.AllowExternalUsers;
				flag3 = activeShare.RestrictShareMembership;
				if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, allowEditing, flag, flag2, flag3, out shareByLinkFailureReason))
				{
					SPShareByLinkImplementation.ThrowAppropriateException(shareableObject.Web, shareByLinkFailureReason);
				}
				if (!shareableObject.Item.DoesUserHavePermissions(allowEditing ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems))
				{
					SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
				}
			}
			else if (!flag4 && SPKillSwitch.IsActivated(SPShareByLinkImplementation.DisableLookUpOfObseleteAnonymousLinkKillSwitchId, "3/12/2018", "DisableLookUpOfObseleteAnonymousLink") && flag && (!shareableObject.IsContainer || (shareableObject.IsContainer && shareableObject.Item != null && shareableObject.Item.ServerRedirected)))
			{
				bool flag7 = false;
				if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) && !shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions) && shareableObject.Web.MembersCanShare)
				{
					SPStandardRoleInformation standardRoleDefinitions;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						ULS.SendTraceTag(21096647U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "ShareByLinkHelper::GetSharingLink(): Using Full Mask to get standardRoleInformation.");
						standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(shareableObject.Web);
					}
					flag7 = SPMembersCanShareUtility.CheckSharingPermission(standardRoleDefinitions, shareableObject.Web.CurrentUser, shareableObject.Item);
					ULS.SendTraceTag(21096648U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareByLinkHelper::GetSharingLink(): returning membersCanShare as {0} for document {1} and user {2}.", new object[]
					{
						flag7,
						shareableObject.Item.ID,
						shareableObject.Web.CurrentUser
					});
				}
				SPUser spuser = SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded<SPUser>(flag7, () => SPShareByLinkImplementation.GetGuestSharingUser(shareableObject, allowEditing, SPShareByLinkHelper.SharingType.Default, roleAssignments));
				if (spuser == null)
				{
					if (sharingLinkInfo == null || activeShare == null)
					{
						return null;
					}
					ULS.SendTraceTag(21096649U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Found an unhealthy active share - either the guest user was removed or has incorrect permission on the object.");
					sharingLinkInfo.IsUnhealthy = true;
				}
				if (!flag5 && spuser != null)
				{
					ULS.SendTraceTag(21096650U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareByLinkHelper::GetSharingLink(): found guest user account {0} with no sharing link, adding missing sharing link for document {1}.", new object[]
					{
						spuser,
						shareableObject.Item.ID
					});
					SharingLinkInfo elevatedSharingLinkInfo = null;
					bool allowUnsafeUpdates = shareableObject.Web.AllowUnsafeUpdates;
					try
					{
						shareableObject.Web.AllowUnsafeUpdates = true;
						SPSecurity.RunWithSystemSiteAndWeb(shareableObject.Web, delegate(SPSite systemSite, SPWeb systemWeb)
						{
							ISPShareableByLinkObject ispshareableByLinkObject;
							if (!shareableObject.IsContainer)
							{
								ispshareableByLinkObject = systemWeb.GetFile(shareableObject.UniqueId);
							}
							else
							{
								ispshareableByLinkObject = systemWeb.GetFolder(shareableObject.UniqueId);
							}
							SPSharingManager spsharingManager2 = (deepReferenceStorageManagerKillSwitchActivated ? null : new SPSharingManager(systemWeb));
							SPShare spshare = ((spsharingManager2 == null) ? SPSharingManager.OldCreateSPShare(ispshareableByLinkObject, kind, new DateTime?(expiration)) : spsharingManager2.CreateSPShare(ispshareableByLinkObject, kind, new DateTime?(expiration)));
							elevatedSharingLinkInfo = SPSharingManager.GetSharingLinkInfoFromSPShare(spshare, false, false);
							groupId = ((spshare.SharingGroup != null) ? spshare.SharingGroupId : 0);
							if (groupId == 0)
							{
								ULS.SendTraceTag(21096652U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::GetSharingLink - Share has no group configured and will not function. Share must be deleted and re-created.");
								elevatedSharingLinkInfo.IsUnhealthy = true;
							}
							activeShare = spshare;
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

		// Token: 0x060136F7 RID: 79607 RVA: 0x0077B7A4 File Offset: 0x007799A4
		internal static bool CanManageSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			if (!SPKillSwitch.IsActivated(SPShareByLinkImplementation.RedirectIsShareableByLinkToNewMethodKillSwitchId, "2/23/2018", "RedirectIsShareableByLinkToNewMethod"))
			{
				return SPShareByLinkImplementation.CanManageSharingLink(shareableObject, isReadWrite, type == SPShareByLinkHelper.SharingType.Default || type == SPShareByLinkHelper.SharingType.Forms, false, false, out shareByLinkFailureReason);
			}
			if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, isReadWrite, type, out shareByLinkFailureReason))
			{
				ULS.SendTraceTag(20258901U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : object is not shareable");
				return false;
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				return false;
			}
			if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				ULS.SendTraceTag(20258902U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : User doesn't have manage permissions rights");
				return false;
			}
			if (type == SPShareByLinkHelper.SharingType.Organization && shareableObject.Web.CurrentUser.IsShareByEmailGuestUser)
			{
				ULS.SendTraceTag(25216280U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : User is external and cannot get organization sharing links.");
				return false;
			}
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(20258903U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPShareByLinkHandler::CanManageSharingLink : External Users with no Manage Permissions are not allowed to reshare. Returning false:");
				return false;
			}
			return true;
		}

		// Token: 0x060136F8 RID: 79608 RVA: 0x0077B8BC File Offset: 0x00779ABC
		internal static bool CanManageSharingLink(ISPShareableByLinkObject shareableObject, bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink, out ShareByLinkFailureReason failureReason)
		{
			if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason))
			{
				ULS.SendTraceTag(24666561U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : object is not shareable");
				return false;
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				return false;
			}
			if (!shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
			{
				ULS.SendTraceTag(24666562U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLink : User doesn't have manage permissions rights");
				return false;
			}
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(24666563U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPShareByLinkHandler::CanManageSharingLink(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
				return false;
			}
			return true;
		}

		// Token: 0x060136F9 RID: 79609 RVA: 0x0077B97C File Offset: 0x00779B7C
		internal static bool CanManageSharingLinkForNewDocument(SPList parentList, bool checkFolder, bool isReadWrite, SPShareByLinkHelper.SharingType type)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			if (!SPShareByLinkImplementation.IsShareableByLinkContainer(parentList, isReadWrite, true, type, out shareByLinkFailureReason))
			{
				ULS.SendTraceTag(20258905U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLinkForNewDocument : container is not shareable");
				return false;
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				return false;
			}
			if (!parentList.DoesUserHavePermissions(SPBasePermissions.ManagePermissions, checkFolder))
			{
				ULS.SendTraceTag(20258906U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanManageSharingLinkForNewDocument : User doesn't have manage permissions rights");
				return false;
			}
			if (type == SPShareByLinkHelper.SharingType.Default)
			{
				SharingSettingValidationResult sharingSettingValidationResult = new SharingSettingValidationResult();
				SPSharingSettingsManager.IsShareByLinkForNewDocumentAllowed(parentList, isReadWrite, out sharingSettingValidationResult);
				if (!sharingSettingValidationResult.Succeed)
				{
					ULS.SendTraceTag(22299530U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler::CanManageSharingLinkForNewDocument: Tenant settings do not allow anonymous sharing link on new document in Web: {0}, List: {1}, allowEditing:{2}, FailedSetting:{3}. Returning false.", new object[]
					{
						parentList.ParentWeb.ID,
						parentList.ID,
						isReadWrite,
						sharingSettingValidationResult.FailureSetting
					}));
					shareByLinkFailureReason = SPSharingSettingsManager.GetShareByLinkFailureReason(sharingSettingValidationResult.FailureSetting);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060136FA RID: 79610 RVA: 0x0077BA6C File Offset: 0x00779C6C
		internal static bool CanGetSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type)
		{
			ShareByLinkFailureReason shareByLinkFailureReason;
			if (!SPKillSwitch.IsActivated(SPShareByLinkImplementation.RedirectIsShareableByLinkToNewMethodKillSwitchId, "2/23/2018", "RedirectIsShareableByLinkToNewMethod"))
			{
				return SPShareByLinkImplementation.CanGetSharingLink(shareableObject, isReadWrite, type == SPShareByLinkHelper.SharingType.Default || type == SPShareByLinkHelper.SharingType.Forms, false, false, out shareByLinkFailureReason);
			}
			return SPShareByLinkImplementation.CanGetSharingLink(shareableObject, isReadWrite, type, out shareByLinkFailureReason);
		}

		// Token: 0x060136FB RID: 79611 RVA: 0x0077BAB0 File Offset: 0x00779CB0
		private static bool CanGetSharingLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, out ShareByLinkFailureReason failureReason)
		{
			if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, isReadWrite, type, out failureReason))
			{
				ULS.SendTraceTag(20258907U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : object is not shareable");
				return false;
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				ULS.SendTraceTag(20258908U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : current user is anonymous guest user. Returning false.");
				failureReason = ShareByLinkFailureReason.AccessDeniedToAnonGuest;
				return false;
			}
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(20258909U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler::CanGetSharingLink(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
			bool flag = shareableObject.Item.DoesUserHavePermissions(isReadWrite ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems);
			switch (type)
			{
			case SPShareByLinkHelper.SharingType.Default:
			case SPShareByLinkHelper.SharingType.Forms:
				if (!flag)
				{
					ULS.SendTraceTag(20258912U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have view / edit list item rights");
					failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
					return false;
				}
				break;
			case SPShareByLinkHelper.SharingType.Organization:
			{
				if (shareableObject.Web.CurrentUser.IsShareByEmailGuestUser)
				{
					ULS.SendTraceTag(25216281U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User is external and cannot get organization sharing links.");
					failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
					return false;
				}
				bool membersCanShare = shareableObject.Web.MembersCanShare;
				bool flag2 = shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
				if (!flag2 && (!flag || !membersCanShare))
				{
					ULS.SendTraceTag(20258911U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have list item rights for the organization sharing link. Manage Permissions: {0}, {1}: {2}, Members Can Share: {3}", new object[]
					{
						flag2,
						isReadWrite ? "View List Items" : "Edit List Items",
						flag,
						membersCanShare
					});
					failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
					return false;
				}
				break;
			}
			default:
				ULS.SendTraceTag(20258913U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkHandler.CanGetSharingLink : Unknown sharing type {0}", new object[] { type.ToString() });
				throw new ArgumentException("SPShareByLinkHandler.CanGetSharingLink : Unknown sharing type " + type.ToString(), "type");
			}
			return true;
		}

		// Token: 0x060136FC RID: 79612 RVA: 0x0077BCAC File Offset: 0x00779EAC
		internal static bool CanGetSharingLink(ISPShareableByLinkObject shareableObject, bool allowEditing, bool allowAnonymousAccess, bool allowExternalUserAccess, bool peopleSharingLink, out ShareByLinkFailureReason failureReason)
		{
			if (!SPShareByLinkImplementation.IsShareableByLink(shareableObject, allowEditing, allowAnonymousAccess, allowExternalUserAccess, peopleSharingLink, out failureReason))
			{
				ULS.SendTraceTag(24666564U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : object is not shareable");
				return false;
			}
			if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
			{
				ULS.SendTraceTag(24666565U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : current user is anonymous guest user. Returning false.");
				failureReason = ShareByLinkFailureReason.AccessDeniedToAnonGuest;
				return false;
			}
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && shareableObject.Item != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(shareableObject.Web.CurrentUser, shareableObject.Item, shareableObject.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(24666566U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPShareByLinkHandler::CanGetSharingLink(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
			bool flag = shareableObject.Item.DoesUserHavePermissions(allowEditing ? SPBasePermissions.EditListItems : SPBasePermissions.ViewListItems);
			if (!allowAnonymousAccess && !peopleSharingLink)
			{
				bool membersCanShare = shareableObject.Web.MembersCanShare;
				bool flag2 = shareableObject.Item.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
				if (!flag2 && (!flag || !membersCanShare))
				{
					ULS.SendTraceTag(24666567U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have list item rights for the organization sharing link. Manage Permissions: {0}, {1}: {2}, Members Can Share: {3}", new object[]
					{
						flag2,
						allowEditing ? "View List Items" : "Edit List Items",
						flag,
						membersCanShare
					});
					failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
					return false;
				}
			}
			else if (!flag)
			{
				ULS.SendTraceTag(24666568U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.CanGetSharingLink : User doesn't have view / edit list item rights");
				failureReason = ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions;
				return false;
			}
			return true;
		}

		// Token: 0x060136FD RID: 79613 RVA: 0x0077BE18 File Offset: 0x0077A018
		private static bool IsShareableByLink(ISPShareableByLinkObject shareableObject, bool isReadWrite, SPShareByLinkHelper.SharingType type, out ShareByLinkFailureReason failureReason)
		{
			ULS.SendTraceTag(20258915U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Begin IsShareableByLink");
			failureReason = ShareByLinkFailureReason.None;
			if (shareableObject.Item == null)
			{
				ULS.SendTraceTag(20258944U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : No associated ListItem found for the passed in object");
				failureReason = ShareByLinkFailureReason.ListItemNotFound;
				return false;
			}
			if (type == SPShareByLinkHelper.SharingType.Organization && !shareableObject.Web.EnableCompanyWideSharingLinks)
			{
				ULS.SendTraceTag(20258945U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Company wide sharing links is not enabled");
				failureReason = ShareByLinkFailureReason.Disabled;
				return false;
			}
			if (!SPShareByLinkImplementation.IsShareableByLinkContainer(shareableObject.Item.ParentList, isReadWrite, false, type, out failureReason))
			{
				ULS.SendTraceTag(20258946U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is not a shareable");
				return false;
			}
			if (shareableObject.Web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) && shareableObject.Web.RoleDefinitions.GetByTypeNoThrow(isReadWrite ? SPRoleType.Contributor : SPRoleType.Reader) == null)
			{
				ULS.SendTraceTag(20258947U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Contributor or Reader role definition not found");
				failureReason = ShareByLinkFailureReason.RoledefinitionNotFound;
				return false;
			}
			if (shareableObject.IsContainer && !SPWOPIHost.IsWOPIEnabled(string.Empty, shareableObject.ProgID, SPWOPIAction.Default, true) && shareableObject.Item.ParentList.BaseType != SPBaseType.DocumentLibrary)
			{
				ULS.SendTraceTag(20258948U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The specified container object is not supported by WOPI and so us");
				failureReason = ShareByLinkFailureReason.NotSupportedByWOPI;
				return false;
			}
			if (type == SPShareByLinkHelper.SharingType.Default)
			{
				SharingSettingValidationResult sharingSettingValidationResult = new SharingSettingValidationResult();
				SPSharingSettingsManager.IsShareByLinkAllowed(shareableObject.Item, isReadWrite, out sharingSettingValidationResult);
				if (!sharingSettingValidationResult.Succeed)
				{
					ULS.SendTraceTag(21501583U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler::IsShareableByLink: Tenant settings do not allow anonymous sharing link on securable object in web: {0} with unique id: {1}, allowEditing:{2}, FailedSetting:{3}. Returning false.", new object[]
					{
						shareableObject.Web.ID.ToString(),
						shareableObject.UniqueId.ToString(),
						isReadWrite.ToString(),
						sharingSettingValidationResult.FailureSetting.ToString()
					}));
					failureReason = SPSharingSettingsManager.GetShareByLinkFailureReason(sharingSettingValidationResult.FailureSetting);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060136FE RID: 79614 RVA: 0x0077C004 File Offset: 0x0077A204
		internal static bool IsShareableByLink(ISPShareableByLinkObject shareableObject, bool allowEditing, bool allowAnonymousAccess, bool allowExternalAccess, bool peopleSharingLink, out ShareByLinkFailureReason failureReason)
		{
			ULS.SendTraceTag(21096653U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Begin IsShareableByLink");
			failureReason = ShareByLinkFailureReason.None;
			if (shareableObject.Item == null)
			{
				ULS.SendTraceTag(21096654U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : No associated ListItem found for the passed in object");
				failureReason = ShareByLinkFailureReason.ListItemNotFound;
				return false;
			}
			bool flag = SPKillSwitch.IsActivated(SPShareByLinkImplementation.RemoveExternalChecksFromShareByLinkForCSLCasesKillSwitchId, "1/23/2018", "Sharing_RemoveExternalChecksFromShareByLinkForCSLCases");
			if (!allowAnonymousAccess && (!flag || !allowExternalAccess) && !peopleSharingLink && !shareableObject.Web.EnableCompanyWideSharingLinks)
			{
				ULS.SendTraceTag(21096655U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Company wide sharing links is not enabled");
				failureReason = ShareByLinkFailureReason.Disabled;
				return false;
			}
			if (!SPShareByLinkImplementation.IsShareableByLinkContainer(shareableObject.Item.ParentList, allowEditing, allowAnonymousAccess, allowExternalAccess, peopleSharingLink, false, out failureReason))
			{
				ULS.SendTraceTag(21096656U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : ParentList is not a shareable");
				return false;
			}
			if (shareableObject.Web.DoesUserHavePermissions(SPBasePermissions.EnumeratePermissions) && shareableObject.Web.RoleDefinitions.GetByTypeNoThrow(allowEditing ? SPRoleType.Contributor : SPRoleType.Reader) == null)
			{
				ULS.SendTraceTag(21096657U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : Contributor or Reader role definition not found");
				failureReason = ShareByLinkFailureReason.RoledefinitionNotFound;
				return false;
			}
			if (shareableObject.IsContainer && !SPWOPIHost.IsWOPIEnabled(string.Empty, shareableObject.ProgID, SPWOPIAction.Default, true) && shareableObject.Item.ParentList.BaseType != SPBaseType.DocumentLibrary)
			{
				ULS.SendTraceTag(21096658U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareByLinkHandler.IsShareableByLink : The specified container object is not supported by WOPI and so us");
				failureReason = ShareByLinkFailureReason.NotSupportedByWOPI;
				return false;
			}
			if (allowAnonymousAccess)
			{
				SharingSettingValidationResult sharingSettingValidationResult = new SharingSettingValidationResult();
				SPSharingSettingsManager.IsShareByLinkAllowed(shareableObject.Item, allowEditing, out sharingSettingValidationResult);
				if (!sharingSettingValidationResult.Succeed)
				{
					ULS.SendTraceTag(21501585U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPShareByLinkHandler::IsShareableByLink: Tenant settings do not allow anonymous sharing link on securable object in web: {0} with unique id: {1}, allowEditing:{2}, FailureSetting:{3} Returning false.", new object[]
					{
						shareableObject.Web.ID.ToString(),
						shareableObject.UniqueId.ToString(),
						allowEditing.ToString(),
						sharingSettingValidationResult.FailureSetting.ToString()
					}));
					failureReason = SPSharingSettingsManager.GetShareByLinkFailureReason(sharingSettingValidationResult.FailureSetting);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060136FF RID: 79615 RVA: 0x0077C218 File Offset: 0x0077A418
		public static void LogSharingExceptionToCil(IncomingRequestQosEvent qosEvent, Exception ex)
		{
			try
			{
				if (ex is InvalidOperationException)
				{
					ShareByLinkFailureReason shareByLinkFailureReason;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out shareByLinkFailureReason))
					{
						switch (shareByLinkFailureReason)
						{
						case ShareByLinkFailureReason.None:
							qosEvent.SetResult(QosErrorType.UnexpectedFailure, "ShareByLinkFailureReasonNone", 0, ex.ToString());
							goto IL_03DF;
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
							qosEvent.SetResult(QosErrorType.ExpectedFailure, shareByLinkFailureReason.ToString(), 0, null);
							goto IL_03DF;
						}
						qosEvent.SetResult(QosErrorType.UnexpectedFailure, shareByLinkFailureReason.ToString(), 0, ex.ToString());
					}
					else if (ex.Data != null && ex.Data.Contains(ObjectSharingContext.ShareFailureKey))
					{
						ObjectSharingContext.ShareFailure? shareFailure = ex.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?;
						ObjectSharingContext.ShareFailure valueOrDefault = shareFailure.GetValueOrDefault();
						if (shareFailure != null)
						{
							switch (valueOrDefault)
							{
							case ObjectSharingContext.ShareFailure.InvitationNotSent:
								if (ex.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex.Data[ObjectSharingContext.ExpectedShareFailureKey])
								{
									qosEvent.SetResult(QosErrorType.ExpectedFailure, shareFailure.ToString(), 0, null);
								}
								else
								{
									qosEvent.SetResult(QosErrorType.UnexpectedFailure, shareFailure.ToString(), 0, ex.ToString());
								}
								break;
							case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
								qosEvent.SetResult(QosErrorType.ExpectedFailure, shareFailure.ToString(), 0, null);
								break;
							default:
								qosEvent.SetResult(QosErrorType.UnexpectedFailure, shareFailure.ToString(), 0, ex.ToString());
								break;
							}
						}
						else
						{
							qosEvent.SetResult(QosErrorType.UnexpectedFailure, "ShareFailureKeyCastFailed", 0, string.Concat(new object[]
							{
								"ShareFailureKey:",
								ex.Data[ObjectSharingContext.ShareFailureKey],
								" ",
								ex.ToString()
							}));
						}
					}
					else
					{
						qosEvent.SetResult(QosErrorType.UnexpectedFailure, "InvalidOperationException", 0, ex.ToString());
					}
				}
				else if (ex is SPException)
				{
					SPException ex2 = ex as SPException;
					int errorCode = ex2.ErrorCode;
					if (errorCode <= -2130575306)
					{
						if (errorCode <= -2147024860)
						{
							if (errorCode == -2147352566)
							{
								qosEvent.SetResult(QosErrorType.ExpectedFailure, "SystemLimitExceeded", 0, null);
								goto IL_03DF;
							}
							if (errorCode != -2147024860)
							{
								goto IL_0385;
							}
							qosEvent.SetResult(QosErrorType.ExpectedFailure, "SystemLimitExceeded-ListItems", 0, null);
							goto IL_03DF;
						}
						else if (errorCode != -2147023080)
						{
							if (errorCode == -2146232060)
							{
								qosEvent.SetResult(QosErrorType.UnexpectedFailure, "SqlException", 0, ex2.ToString());
								goto IL_03DF;
							}
							if (errorCode != -2130575306)
							{
								goto IL_0385;
							}
							qosEvent.SetResult(QosErrorType.ExpectedFailure, "DocumentLocked", 0, null);
							goto IL_03DF;
						}
					}
					else if (errorCode <= -2130575136)
					{
						if (errorCode != -2130575282 && errorCode != -2130575260)
						{
							if (errorCode != -2130575136)
							{
								goto IL_0385;
							}
							qosEvent.SetResult(QosErrorType.ExpectedFailure, "NoResolvedUsers", 0, null);
							goto IL_03DF;
						}
					}
					else
					{
						switch (errorCode)
						{
						case -2130575132:
							qosEvent.SetResult(QosErrorType.ExpectedFailure, "DisabledByAdmin", 0, null);
							goto IL_03DF;
						case -2130575131:
							qosEvent.SetResult(QosErrorType.UnexpectedFailure, "SharingActionFailed", 0, ex2.ToString());
							goto IL_03DF;
						default:
							if (errorCode != -2130245277 && errorCode != -2130239147)
							{
								goto IL_0385;
							}
							break;
						}
					}
					qosEvent.SetResult(QosErrorType.ExpectedFailure, "OverQuota", 0, null);
					goto IL_03DF;
					IL_0385:
					qosEvent.SetResult(QosErrorType.UnexpectedFailure, "SPException:" + ex2.ErrorCode.ToString(), 0, ex2.ToString());
				}
				else if (ex is UnauthorizedAccessException)
				{
					qosEvent.SetResult(QosErrorType.ExpectedFailure, "UnauthorizedAccessException", 0, null);
				}
				else
				{
					qosEvent.SetResult(QosErrorType.UnexpectedFailure, ex.GetType().Name, 0, ex.ToString());
				}
				IL_03DF:
				SPLogger.LogEvent(qosEvent, SPLogLevel.Information, "LogSharingExceptionToCil", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPShareByLinkImplementation.cs", 3162);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(24154906U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPShareByLinkImplementation::LogSharingExceptionToCil - Catastrophic Failure processing exception. [ProcessingException={0}, OriginalException={1}]", new object[]
				{
					ex3.ToString(),
					ex.ToString()
				});
			}
		}

		// Token: 0x0400CAC6 RID: 51910
		private static readonly Guid RemoveExternalChecksFromShareByLinkForCSLCasesKillSwitchId = new Guid("A8C393BD-2D0F-4455-BBD0-B3C4F4374C1B");

		// Token: 0x0400CAC7 RID: 51911
		private static readonly Guid RemoveIsSharebleByLinkChecksForLinkRemovalKillSwitchId = new Guid("F5CA7AA7-FE11-4095-B5E4-C62944EF2DF3");

		// Token: 0x0400CAC8 RID: 51912
		private static readonly Guid RedirectIsShareableByLinkToNewMethodKillSwitchId = new Guid("3BC9968F-338A-492E-A171-1EA0CC6F718F");

		// Token: 0x0400CAC9 RID: 51913
		internal static readonly Guid DisableLookUpOfObseleteAnonymousLinkKillSwitchId = new Guid("231D7C50-886A-4DBD-ACB5-FA58418543C2");

		// Token: 0x0400CACA RID: 51914
		internal static readonly Guid MoveGettingExistingShareIntoImplementationWhenCreatingLinkKillswitchId = new Guid("132A7474-3310-4301-A2E4-514F591C0F2E");
	}
}
