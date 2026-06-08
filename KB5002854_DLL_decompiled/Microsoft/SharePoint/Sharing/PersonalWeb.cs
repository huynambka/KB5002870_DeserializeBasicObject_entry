using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "df04740c-846c-466e-a30f-e3128f45f8c0 ", Name = "PersonalWeb", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
internal static class PersonalWeb
{
	[ClientCallableMethod(Name = "GetOversharedWebInfo", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
	internal static OversharedWebInfo GetOversharedWebInfo_Client()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			return SPContext.Current.Web.GetOversharedWebInfo();
		}
		throw new InvalidOperationException("This method only works in the context of a SharePoint web.");
	}

	internal static OversharedWebInfo GetOversharedWebInfo(this SPWeb web)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OversharingODB))
		{
			throw new SPExperimentalFeatureException();
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.WebTemplateId != 21)
		{
			ULS.SendTraceTag(25445334u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Given web is not a personal web");
			throw new NotSupportedException(SPResource.GetString("InvalidPersonalWeb"));
		}
		SPUser currentUser = web.CurrentUser;
		if (currentUser == null)
		{
			throw new UnauthorizedAccessException();
		}
		if (!currentUser.IsSiteAdmin && !currentUser.IsSiteAuditor)
		{
			throw new UnauthorizedAccessException();
		}
		List<Principal> list = null;
		OversharedWebInfo oversharedWebInfo = null;
		SPList sPList = web.DefaultDocumentLibrary();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PersonalWeb.OversharedPrincipals", TaggingUtilities.ReserveTag(25445335u), TaggingUtilities.ReserveTag(25445336u), TaggingUtilities.ReserveTag(25445337u), SPComponentId.Sharing, SPFeatureId.Sharing_OversharingOdb, SPOperationId.Sharing_OversharingOdb_GetOversharedWebInfo);
		try
		{
			SPRoleAssignmentCollection roleAssignments = sPList.RoleAssignments;
			list = new List<Principal>();
			foreach (SPRoleAssignment item2 in roleAssignments)
			{
				if (item2.Member == null)
				{
					continue;
				}
				foreach (SPRoleDefinition roleDefinitionBinding in item2.RoleDefinitionBindings)
				{
					if (roleDefinitionBinding.BasePermissions != SPBasePermissions.EmptyMask)
					{
						roleDefinitionBinding.BasePermissions ^= SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs;
						if (roleDefinitionBinding.BasePermissions != SPBasePermissions.EmptyMask)
						{
							Principal item = new Principal(item2.Member);
							list.Add(item);
							break;
						}
					}
				}
			}
			oversharedWebInfo = new OversharedWebInfo();
			oversharedWebInfo.Principals = list;
			oversharedWebInfo.HasUniqueRoleAssignmentsForList = sPList.HasUniqueRoleAssignments;
			sPReliabilityMonitor.Success();
			return oversharedWebInfo;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25445338u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception occured while getting list of users having access to the ODB: {0}", ex);
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}

	[ClientCallableMethod(Name = "RemovePermissionForUsers", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static IEnumerable<UserSharingResult> RemovePermissionForUsers_Client(Principal[] users)
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			return SPContext.Current.Web.RemovePermissionForUsers(users);
		}
		throw new InvalidOperationException("This method only works in the context of a SharePoint web.");
	}

	internal static IEnumerable<UserSharingResult> RemovePermissionForUsers(this SPWeb web, Principal[] users)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OversharingODB))
		{
			throw new SPExperimentalFeatureException();
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.CurrentUser == null)
		{
			throw new UnauthorizedAccessException();
		}
		if (!web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException(SPResource.GetString("UserMustBeAdmin"));
		}
		if (web.WebTemplateId != 21)
		{
			ULS.SendTraceTag(25445339u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Given web is not a personal web");
			throw new NotSupportedException(SPResource.GetString("InvalidPersonalWeb"));
		}
		if (users == null || users.Length == 0)
		{
			throw new ArgumentNullException("users");
		}
		SPList inList = web.DefaultDocumentLibrary();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PersonalWeb.RemovePermissionForUsers", TaggingUtilities.ReserveTag(25445340u), TaggingUtilities.ReserveTag(25445341u), TaggingUtilities.ReserveTag(25445342u), SPComponentId.Sharing, SPFeatureId.Sharing_OversharingOdb, SPOperationId.Sharing_OversharingOdb_RemovePermissionForUsers);
		try
		{
			List<UserRoleAssignment> list = new List<UserRoleAssignment>();
			foreach (Principal principal in users)
			{
				UserRoleAssignment item = new UserRoleAssignment(principal.LoginName, Role.None);
				list.Add(item);
			}
			List<UserSharingResult> result = SPDocumentSharingManager.UpdateDocumentSharingInfo(web, inList, null, list, validateExistingPermissions: true, null, additiveMode: false, sendServerManagedNotification: false, null, includeAnonymousLinksInNotification: false, propagateAcl: false);
			sPReliabilityMonitor.Success();
			return result;
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25445343u), ex);
			throw;
		}
		catch (SPException ex2)
		{
			int errorCode = ex2.ErrorCode;
			if (errorCode == -2147023556)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25445344u), ex2);
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25445345u), ex2);
			}
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	[ClientCallableMethod(Name = "FixPermissionInheritance", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static void FixPermissionInheritance_Client()
	{
		if (SPContext.Current != null && SPContext.Current.Web != null)
		{
			SPContext.Current.Web.FixPermissionInheritance();
			return;
		}
		throw new InvalidOperationException("This method only works in the context of a SharePoint web.");
	}

	internal static void FixPermissionInheritance(this SPWeb web)
	{
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OversharingODB))
		{
			throw new SPExperimentalFeatureException();
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.CurrentUser == null)
		{
			throw new UnauthorizedAccessException();
		}
		if (!web.CurrentUser.IsSiteAdmin)
		{
			throw new UnauthorizedAccessException(SPResource.GetString("UserMustBeAdmin"));
		}
		if (web.WebTemplateId != 21)
		{
			ULS.SendTraceTag(25445346u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Given web is not a personal web");
			throw new NotSupportedException(SPResource.GetString("InvalidPersonalWeb"));
		}
		SPList sPList = web.DefaultDocumentLibrary();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("PersonalWeb.FixPermissionInheritance", TaggingUtilities.ReserveTag(25445347u), TaggingUtilities.ReserveTag(25445376u), TaggingUtilities.ReserveTag(25445377u), SPComponentId.Sharing, SPFeatureId.Sharing_OversharingOdb, SPOperationId.Sharing_OversharingOdb_FixPermissionInheritance);
		try
		{
			sPList.BreakRoleInheritance(copyRoleAssignments: false);
			SPRoleAssignmentCollection roleAssignments = sPList.RoleAssignments;
			List<SPRoleDefinition> list = new List<SPRoleDefinition>();
			for (int i = 0; i < roleAssignments.Count; i++)
			{
				SPRoleDefinitionBindingCollection roleDefinitionBindings = roleAssignments[i].RoleDefinitionBindings;
				list = new List<SPRoleDefinition>();
				foreach (SPRoleDefinition item in roleDefinitionBindings)
				{
					if (item.Type != SPRoleType.Guest)
					{
						list.Add(item);
					}
				}
				foreach (SPRoleDefinition item2 in list)
				{
					roleDefinitionBindings.Remove(item2);
				}
				roleAssignments[i].Update();
			}
			if (sPList.HasUniqueScopes)
			{
				SPUser sPUser = SPAllUserClaimProvider.EveryoneExceptExternalUsersClaim(web);
				if (sPUser != null)
				{
					sPList.RoleAssignments.Remove(sPUser);
					sPList.RoleAssignments.Add(sPUser);
					ULS.SendTraceTag(25445378u, (ULSCat)0, (ULSTraceLevel)50, "Created Limited Access EEEU claim ", new object[0]);
				}
				else
				{
					ULS.SendTraceTag(25445379u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Could not find EEEU claim in the web");
				}
			}
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex);
			throw;
		}
	}
}
