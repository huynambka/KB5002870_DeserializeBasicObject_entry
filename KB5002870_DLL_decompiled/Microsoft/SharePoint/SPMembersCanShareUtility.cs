using System;
using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class SPMembersCanShareUtility
{
	private const string FullControlPermissions = "allsites.fullcontrol";

	private static readonly Guid AppPermissionsElevationKillSwitch = new Guid("DA844BAF-5D8E-4A2E-B715-6EA099382FDA");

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

	internal static SharingState GetODBMembersCanShareStateFromTenantAdmin(SPWeb web)
	{
		SharingState sharingState = SharingState.Unspecified;
		try
		{
			if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBMembersCanShare) && web.WebTemplateId == 21)
			{
				ULS.SendTraceTag(20050645u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility:GetODBMembersCanShareStateFromTenantAdmin(): Flight for MCSODBPolicy is On. Getting MCSODBPolicy from TenantStore.");
				sharingState = SPCollaborationTypesHelper.GetODBMembersCanShare(web.Site.SiteSubscription);
				ULS.SendTraceTag(20050646u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMembersCanShareUtility: GetODBMembersCanSHareStateFromTenantAdmin(): MCSODBPolicy from TenantStore is {0}.", sharingState.ToString());
			}
			return sharingState;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20050647u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMembersCanShareUtility:GetODBMembersCanSHareStateFromTenantAdmin(): Error while trying to get MCSODBPolicy from Tenant Admin. Exception: {0}", ex.StackTrace.ToString());
			return SharingState.Unspecified;
		}
	}

	internal static bool CanCurrentUserShareDocumentsAsAMember(SPStandardRoleInformation standardRoles, SPListItem document)
	{
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && document != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(document.Web.CurrentUser, document, document.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(19206678u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): External Users with no Manage Permissions are not allowed to reshare. Returning false:");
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
		string empty = string.Empty;
		if (!SPKillSwitch.IsActivated(AppPermissionsElevationKillSwitch, "05/13/2016", "AppPermissionsElevationKillSwitch") && SPAppRequestContext.Current != null && !SPAppRequestContext.Current.IsAppOnlyRequest)
		{
			ULS.SendTraceTag(19146135u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): Checking whether current identity has Edit Permissions.");
			if (document.DoesUserHavePermissions(SPBasePermissions.EditListItems))
			{
				empty = "allsites.fullcontrol";
				ULS.SendTraceTag(18706577u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): To share, identity needs to be member. Checking if current identity has standardRoles.editor.basepermissions under PermissionsScope: {0}", empty);
				using (SPSecurity.CreateSPAppPrincipalAdditionalPermissionsScope(empty))
				{
					using SPSite sPSite = new SPSite(document.Web.Site.Url);
					using SPWeb sPWeb = sPSite.OpenWeb(document.Web.ID);
					SPList sPList = sPWeb.Lists[document.ParentList.ID];
					return sPList.GetItemById(document.ID)?.DoesUserHavePermissions(standardRoles.Editor.BasePermissions) ?? false;
				}
			}
			return false;
		}
		ULS.SendTraceTag(19146136u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CanCurrentUserShareDocumentsAsAMember(): KillSwitch is On. Already checked for correct permissions for Calling Identity. Returning false.");
		return false;
	}

	internal static bool CanMembersShareDocuments(SPStandardRoleInformation standardRoles, SPUser member, SPListItem document)
	{
		if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && document != null && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(member, document, document.Web.Site.SiteSubscription))
		{
			ULS.SendTraceTag(19206679u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPMembersCanShareUtility::CanMembersShareDocuments(): External Users with no ManagePermissions are not allowed to reshare. Returning false:");
			return false;
		}
		if (document != null && standardRoles.HasStandardRoles && standardRoles.Editor != null)
		{
			return SPUtility.DoesUserHavePermissions(member, standardRoles.Editor.BasePermissions, document);
		}
		return false;
	}

	internal static bool CheckSharingPermission(SPStandardRoleInformation standardRoles, SPUser member, SPListItem item)
	{
		bool result = false;
		bool flag = false;
		if (SPContext.IsCurrentContextInitialized && SPContext.Current != null)
		{
			flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CheckUserPermissionsMCS);
		}
		ULS.SendTraceTag(18706578u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CheckSharingPermission(): Flight CheckUserPermissionsMCS is turned ON: {0}", flag.ToString());
		if (flag)
		{
			ULS.SendTraceTag(18471052u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CheckSharingPermission(): Using Empty Mask and CanCurrentUserShareDocumentsAsAMember() to Check for User Permissions.");
			result = CanCurrentUserShareDocumentsAsAMember(standardRoles, item);
		}
		else
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				ULS.SendTraceTag(18471053u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMembersCanShareUtility::CheckSharingPermission(): Using Full Mask and CanMembersShareDocuments() to Check for User Permissions.");
				result = CanMembersShareDocuments(standardRoles, member, item);
			}
		}
		ULS.SendTraceTag(18706579u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPMembersCanShareUtility::CheckSharingPermission(): Returning CanCurrentUserShareDocument as {0}", result.ToString());
		return result;
	}

	internal static bool TryGetDefaultGroup(SPWeb web, string groupKey, out SPGroup memberGroup)
	{
		memberGroup = null;
		if (web == null)
		{
			return false;
		}
		Dictionary<int, bool> referencedGroupsDictionary = GetReferencedGroupsDictionary(web.RoleAssignments.Groups);
		string strId = web.AllProperties[groupKey] as string;
		int groupId = -1;
		if (TryGetGroupIdFromStr(strId, referencedGroupsDictionary, out groupId))
		{
			memberGroup = web.RoleAssignments.Groups.GetByIDNoThrow(groupId);
		}
		if (memberGroup != null)
		{
			return true;
		}
		return false;
	}

	internal static bool TryGetDefaultMemberGroup(SPWeb web, out SPGroup memberGroup)
	{
		return TryGetDefaultGroup(web, "vti_associatemembergroup", out memberGroup);
	}

	internal static bool TryGetGroupIdFromStr(string strId, Dictionary<int, bool> referencedGroupDict, out int groupId)
	{
		groupId = -1;
		bool result = false;
		if (!string.IsNullOrEmpty(strId) && int.TryParse(strId, out groupId))
		{
			if (groupId > 0 && referencedGroupDict.ContainsKey(groupId))
			{
				result = true;
			}
			else
			{
				result = false;
				groupId = -1;
			}
		}
		return result;
	}

	internal static bool CanMembersShareWebs(SPWeb web)
	{
		TryGetDefaultMemberGroup(web, out var memberGroup);
		if (memberGroup != null)
		{
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && SPPreventExternalUsersFromResharingUtility.IsUserExternalUser(web.CurrentUser) && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshareWeb(web, web.CurrentUser, web.Site.SiteSubscription))
			{
				return false;
			}
			if (memberGroup.AllowMembersEditMembership)
			{
				return memberGroup.ContainsCurrentUser;
			}
			return false;
		}
		return false;
	}

	internal static Dictionary<int, bool> GetReferencedGroupsDictionary(SPGroupCollection groupColl)
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (SPGroup item in groupColl)
		{
			if (!item.Hidden)
			{
				dictionary[item.ID] = true;
			}
		}
		return dictionary;
	}

	internal static SPUser EnsureUser(SPWeb web)
	{
		string name = HttpContext.Current.User.Identity.Name;
		return EnsureUser(web, name);
	}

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
}
