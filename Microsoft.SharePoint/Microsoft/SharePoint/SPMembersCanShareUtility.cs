using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E80 RID: 7808
	internal static class SPMembersCanShareUtility
	{
		// Token: 0x0601346E RID: 78958 RVA: 0x00766284 File Offset: 0x00764484
		internal static void ExecuteCodeWithAdditionalPermissionsIfNeeded(bool MembersCanShareMode, Action doAction)
		{
			if (MembersCanShareMode)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					doAction();
					return;
				}
			}
			doAction();
		}

		// Token: 0x0601346F RID: 78959 RVA: 0x007662CC File Offset: 0x007644CC
		internal static T ExecuteCodeWithAdditionalPermissionsIfNeeded<T>(bool MembersCanShareMode, Func<T> doFunction)
		{
			if (MembersCanShareMode)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					return doFunction();
				}
			}
			return doFunction();
		}

		// Token: 0x06013470 RID: 78960 RVA: 0x00766318 File Offset: 0x00764518
		internal static SharingState GetODBMembersCanShareStateFromTenantAdmin(SPWeb web)
		{
			SharingState sharingState = SharingState.Unspecified;
			SharingState sharingState2;
			try
			{
				if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && web.WebTemplateId == 21)
				{
					ULS.SendTraceTag(20050645U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility:GetODBMembersCanShareStateFromTenantAdmin(): Flight for MCSODBPolicy is On. Getting MCSODBPolicy from TenantStore.");
					sharingState = SPCollaborationTypesHelper.GetODBMembersCanShare(web.Site.SiteSubscription);
					ULS.SendTraceTag(20050646U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMembersCanShareUtility: GetODBMembersCanSHareStateFromTenantAdmin(): MCSODBPolicy from TenantStore is {0}.", new object[] { sharingState.ToString() });
				}
				sharingState2 = sharingState;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20050647U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMembersCanShareUtility:GetODBMembersCanSHareStateFromTenantAdmin(): Error while trying to get MCSODBPolicy from Tenant Admin. Exception: {0}", new object[] { ex.StackTrace.ToString() });
				sharingState = SharingState.Unspecified;
				sharingState2 = sharingState;
			}
			return sharingState2;
		}

		// Token: 0x06013471 RID: 78961 RVA: 0x007663F0 File Offset: 0x007645F0
		internal static bool CanCurrentUserShareDocumentsAsAMember(SPStandardRoleInformation standardRoles, SPListItem document)
		{
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && document != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(document.Web.CurrentUser, document, document.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(19206678U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
				return false;
			}
			if (!standardRoles.HasStandardRoles || standardRoles.Editor == null || document == null)
			{
				return false;
			}
			if (document.DoesUserHavePermissions(standardRoles.Editor.BasePermissions))
			{
				return true;
			}
			string text = string.Empty;
			if (!SPKillSwitch.IsActivated(SPMembersCanShareUtility.AppPermissionsElevationKillSwitch, "05/13/2016", "AppPermissionsElevationKillSwitch") && SPAppRequestContext.Current != null && !SPAppRequestContext.Current.IsAppOnlyRequest)
			{
				ULS.SendTraceTag(19146135U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): Checking whether current identity has Edit Permissions.");
				if (!document.DoesUserHavePermissions(SPBasePermissions.EditListItems))
				{
					return false;
				}
				text = "allsites.fullcontrol";
				ULS.SendTraceTag(18706577U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): To share, identity needs to be member. Checking if current identity has standardRoles.editor.basepermissions under PermissionsScope: {0}", new object[] { text });
				using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(text))
				{
					using (SPSite spsite = new SPSite(document.Web.Site.Url))
					{
						using (SPWeb spweb = spsite.OpenWeb(document.Web.ID))
						{
							SPList splist = spweb.Lists[document.ParentList.ID];
							SPListItem itemById = splist.GetItemById(document.ID);
							return itemById != null && itemById.DoesUserHavePermissions(standardRoles.Editor.BasePermissions);
						}
					}
				}
			}
			ULS.SendTraceTag(19146136U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): KillSwitch is On. Already checked for correct permissions for Calling Identity. Returning false.");
			return false;
		}

		// Token: 0x06013472 RID: 78962 RVA: 0x007665D0 File Offset: 0x007647D0
		internal static bool CanMembersShareDocuments(SPStandardRoleInformation standardRoles, SPUser member, SPListItem document)
		{
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && document != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(member, document, document.Web.Site.SiteSubscription))
			{
				ULS.SendTraceTag(19206679U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMembersCanShareUtility::CanMembersShareDocuments(): External Users with no ManagePermissions are not allowed to reshare. Returning false:");
				return false;
			}
			return document != null && standardRoles.HasStandardRoles && standardRoles.Editor != null && SPUtility.DoesUserHavePermissions(member, standardRoles.Editor.BasePermissions, document);
		}

		// Token: 0x06013473 RID: 78963 RVA: 0x00766648 File Offset: 0x00764848
		internal static bool CheckSharingPermission(SPStandardRoleInformation standardRoles, SPUser member, SPListItem item)
		{
			bool flag = false;
			bool flag2 = false;
			if (SPContext.IsCurrentContextInitialized && SPContext.Current != null)
			{
				flag2 = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CheckUserPermissionsMCS);
			}
			ULS.SendTraceTag(18706578U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CheckSharingPermission(): Flight CheckUserPermissionsMCS is turned ON: {0}", new object[] { flag2.ToString() });
			if (flag2)
			{
				ULS.SendTraceTag(18471052U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CheckSharingPermission(): Using Empty Mask and CanCurrentUserShareDocumentsAsAMember() to Check for User Permissions.");
				flag = SPMembersCanShareUtility.CanCurrentUserShareDocumentsAsAMember(standardRoles, item);
			}
			else
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					ULS.SendTraceTag(18471053U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CheckSharingPermission(): Using Full Mask and CanMembersShareDocuments() to Check for User Permissions.");
					flag = SPMembersCanShareUtility.CanMembersShareDocuments(standardRoles, member, item);
				}
			}
			ULS.SendTraceTag(18706579U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMembersCanShareUtility::CheckSharingPermission(): Returning CanCurrentUserShareDocument as {0}", new object[] { flag.ToString() });
			return flag;
		}

		// Token: 0x06013474 RID: 78964 RVA: 0x00766738 File Offset: 0x00764938
		internal static bool TryGetDefaultGroup(SPWeb web, string groupKey, out SPGroup memberGroup)
		{
			memberGroup = null;
			if (web == null)
			{
				return false;
			}
			Dictionary<int, bool> referencedGroupsDictionary = SPMembersCanShareUtility.GetReferencedGroupsDictionary(web.RoleAssignments.Groups);
			string text = web.AllProperties[groupKey] as string;
			int num = -1;
			if (SPMembersCanShareUtility.TryGetGroupIdFromStr(text, referencedGroupsDictionary, out num))
			{
				memberGroup = web.RoleAssignments.Groups.GetByIDNoThrow(num);
			}
			return memberGroup != null;
		}

		// Token: 0x06013475 RID: 78965 RVA: 0x00766797 File Offset: 0x00764997
		internal static bool TryGetDefaultMemberGroup(SPWeb web, out SPGroup memberGroup)
		{
			return SPMembersCanShareUtility.TryGetDefaultGroup(web, "vti_associatemembergroup", out memberGroup);
		}

		// Token: 0x06013476 RID: 78966 RVA: 0x007667A8 File Offset: 0x007649A8
		internal static bool TryGetGroupIdFromStr(string strId, Dictionary<int, bool> referencedGroupDict, out int groupId)
		{
			groupId = -1;
			bool flag = false;
			if (!string.IsNullOrEmpty(strId) && int.TryParse(strId, out groupId))
			{
				if (groupId > 0 && referencedGroupDict.ContainsKey(groupId))
				{
					flag = true;
				}
				else
				{
					flag = false;
					groupId = -1;
				}
			}
			return flag;
		}

		// Token: 0x06013477 RID: 78967 RVA: 0x007667E4 File Offset: 0x007649E4
		internal static bool CanMembersShareWebs(SPWeb web)
		{
			SPGroup spgroup;
			SPMembersCanShareUtility.TryGetDefaultMemberGroup(web, out spgroup);
			return spgroup != null && (!SPGlobal.IsSPO || !SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() || !SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(web.CurrentUser) || SPPreventExternalUsersFromResharingUtility.CanExternalUserReshareWeb(web, web.CurrentUser, web.Site.SiteSubscription)) && spgroup.AllowMembersEditMembership && spgroup.ContainsCurrentUser;
		}

		// Token: 0x06013478 RID: 78968 RVA: 0x00766848 File Offset: 0x00764A48
		internal static Dictionary<int, bool> GetReferencedGroupsDictionary(SPGroupCollection groupColl)
		{
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			foreach (object obj in groupColl)
			{
				SPGroup spgroup = (SPGroup)obj;
				if (!spgroup.Hidden)
				{
					dictionary[spgroup.ID] = true;
				}
			}
			return dictionary;
		}

		// Token: 0x06013479 RID: 78969 RVA: 0x007668B4 File Offset: 0x00764AB4
		internal static SPUser EnsureUser(SPWeb web)
		{
			string name = HttpContext.Current.User.Identity.Name;
			return SPMembersCanShareUtility.EnsureUser(web, name);
		}

		// Token: 0x0601347A RID: 78970 RVA: 0x007668E0 File Offset: 0x00764AE0
		internal static SPUser EnsureUser(SPWeb web, string logonName)
		{
			if (SPUtility.IsClaimsAuthOperation(web, web.Site.WebApplication, SPPrincipalType.User))
			{
				SPClaimProviderManager local = SPClaimProviderManager.Local;
				if (local != null)
				{
					logonName = local.GetUserIdentifierEncodedClaim(HttpContext.Current.User.Identity);
				}
			}
			return web.EnsureUser(logonName);
		}

		// Token: 0x0400C960 RID: 51552
		private const string FullControlPermissions = "allsites.fullcontrol";

		// Token: 0x0400C961 RID: 51553
		private static readonly Guid AppPermissionsElevationKillSwitch = new Guid("DA844BAF-5D8E-4A2E-B715-6EA099382FDA");
	}
}
