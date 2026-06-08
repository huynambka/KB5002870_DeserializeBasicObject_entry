using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing;

internal class SPLinkClaimPrincipalProvider
{
	internal class SPLinkClaimPrincipalCreationModule : ISPShareOperationsModule
	{
		public string Name => "SPLinkClaimPrincipalCreationModule";

		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			if (pipelineWorkingObject.Share.AllowAnonymous)
			{
				SPPrincipal sPPrincipal = null;
				if (pipelineWorkingObject.SystemWeb != null)
				{
					sPPrincipal = pipelineWorkingObject.Share.GetGuestPrincipalUsingSystemWeb(pipelineWorkingObject.SystemWeb);
					if (sPPrincipal == null)
					{
						sPPrincipal = GetLinkClaim(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
						pipelineWorkingObject.Share.GuestPrincipal = sPPrincipal;
					}
				}
				else
				{
					sPPrincipal = pipelineWorkingObject.Share.GuestPrincipal;
					if (sPPrincipal == null)
					{
						sPPrincipal = GetLinkClaim(pipelineWorkingObject.Share);
						pipelineWorkingObject.Share.GuestPrincipal = sPPrincipal;
					}
				}
				if (sPPrincipal != null)
				{
					ULS.SendTraceTag(22057097u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Link claim was retrieved.");
					return true;
				}
				ULS.SendTraceTag(19522971u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Link claim could not be retrieved.");
				return false;
			}
			return true;
		}

		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			RemoveLinkClaim(pipelineWorkingObject.Share);
			return true;
		}
	}

	internal class SPLinkClaimPrincipalRemovalModule : ISPShareOperationsModule
	{
		public string Name => "SPLinkClaimPrincipalRemovalModule";

		public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			RemoveLinkClaim(pipelineWorkingObject.Share);
			return true;
		}

		public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
		{
			ULS.SendTraceTag(19522972u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of sharing link claim removal is not possible. Sharing link claim has been deleted permenantly.");
			return true;
		}
	}

	private static readonly Guid GetRoleForLinkClaimKillSwitchId = new Guid("BD2AF509-7AFA-492C-8AF3-955B19D44417");

	internal static Role GetRoleForLinkClaim(SPShare share)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		switch (share.ShareKind)
		{
		case SharingLinkKind.OrganizationView:
		case SharingLinkKind.AnonymousView:
			return Role.LimitedView;
		case SharingLinkKind.OrganizationEdit:
		case SharingLinkKind.AnonymousEdit:
			return Role.LimitedEdit;
		case SharingLinkKind.Flexible:
			switch (share.SharingGroupRoleDefinition.Type)
			{
			case SPRoleType.Contributor:
			case SPRoleType.WebDesigner:
			case SPRoleType.Administrator:
			case SPRoleType.Editor:
				return Role.LimitedEdit;
			case SPRoleType.Reader:
				return Role.LimitedView;
			case SPRoleType.Reviewer:
				return Role.Review;
			default:
				return Role.None;
			}
		default:
			ULS.SendTraceTag(19522967u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPLinkClaimPrincipalProvider: Share has invalid ShareKind value = {0}", share.ShareKind);
			throw new ArgumentOutOfRangeException("share", "Share has invalid ShareKind value");
		}
	}

	internal static SPRoleDefinition GetRoleDefinitionForLinkClaim(SPShare share)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPRoleDefinition sPRoleDefinition = null;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(share.Web);
			switch (share.ShareKind)
			{
			case SharingLinkKind.OrganizationView:
			case SharingLinkKind.AnonymousView:
				sPRoleDefinition = standardRoleDefinitions.LimitedReader;
				break;
			case SharingLinkKind.OrganizationEdit:
			case SharingLinkKind.AnonymousEdit:
				sPRoleDefinition = standardRoleDefinitions.LimitedEditor;
				break;
			case SharingLinkKind.Flexible:
				switch (share.SharingGroupRoleDefinition.Type)
				{
				case SPRoleType.Contributor:
				case SPRoleType.WebDesigner:
				case SPRoleType.Administrator:
				case SPRoleType.Editor:
					sPRoleDefinition = standardRoleDefinitions.LimitedEditor;
					break;
				case SPRoleType.Reader:
					sPRoleDefinition = standardRoleDefinitions.LimitedReader;
					break;
				}
				break;
			default:
				ULS.SendTraceTag(19522968u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPLinkClaimPrincipalProvider.GetRoleDefinitionForLinkClaim: Share has invalid ShareKind value = {0}", share.ShareKind);
				throw new ArgumentOutOfRangeException("share", "Share has invalid ShareKind value");
			}
			if (sPRoleDefinition == null)
			{
				SPBasePermissions basePermissions = share.SharingGroupRoleDefinition.BasePermissions;
				sPRoleDefinition = (((basePermissions & standardRoleDefinitions.LimitedEditor.BasePermissions) == standardRoleDefinitions.LimitedEditor.BasePermissions) ? standardRoleDefinitions.LimitedEditor : (((basePermissions & standardRoleDefinitions.LimitedReader.BasePermissions) != standardRoleDefinitions.LimitedReader.BasePermissions) ? share.SharingGroupRoleDefinition : standardRoleDefinitions.LimitedReader));
			}
		}
		return sPRoleDefinition;
	}

	internal static SPPrincipal GetLinkClaim(SPShare share, SPWeb systemWeb = null)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPUser sPUser = null;
		if (share.AllowAnonymous)
		{
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			if (!string.IsNullOrEmpty(share.AuthKey) && ((share.SharedObjectType == SPSharedObjectType.Folder && !sharedObject.Item.ServerRedirected) || share.HasLinkClaim))
			{
				byte[] authKeyBytes = SPShareTokenConverter.GetAuthKeyBytesFromString(share.AuthKey);
				SPPrincipal systemGuestSharePrincipal = null;
				if (systemWeb != null)
				{
					systemGuestSharePrincipal = SPGuestSharingHandler.GetSharePrincipal(systemWeb, authKeyBytes);
				}
				else
				{
					bool allowUnsafeUpdates = share.Web.AllowUnsafeUpdates;
					try
					{
						share.Web.AllowUnsafeUpdates = true;
						SPSecurity.RunWithSystemSiteAndWeb(share.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
						{
							systemGuestSharePrincipal = SPGuestSharingHandler.GetSharePrincipal(systemWebInternal, authKeyBytes);
						});
					}
					finally
					{
						share.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
					}
				}
				sPUser = share.Web.SiteUsers.GetByIDNoThrow(systemGuestSharePrincipal.ID);
				if (sPUser == null)
				{
					share.Web.SiteUsers.ClearAllVars();
					share.Web.SiteUsers.Undirty();
					sPUser = share.Web.SiteUsers.GetByIDNoThrow(systemGuestSharePrincipal.ID);
				}
			}
			else
			{
				bool isReadWrite = ((!SPKillSwitch.IsActivated(GetRoleForLinkClaimKillSwitchId, "3/12/2018", "Kill GetRoleForLinkClaim")) ? share.ProvidesEditAccess : (share.GuestPrincipalSharingRole == Role.LimitedEdit));
				string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, share.ShareableObjectUniqueId, SPShareByLinkHelper.SharingType.Default);
				sPUser = share.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
				if (sPUser == null)
				{
					string guestUserDisplayName = SPShareByLinkHelper.GetGuestUserDisplayName(share.Web, isReadWrite);
					if (systemWeb != null)
					{
						systemWeb.SiteUsers.EnsureShareByLinkGuestUser(guestUserLogin, guestUserDisplayName);
					}
					else
					{
						bool allowUnsafeUpdates2 = share.Web.AllowUnsafeUpdates;
						try
						{
							share.Web.AllowUnsafeUpdates = true;
							SPSecurity.RunWithSystemSiteAndWeb(share.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
							{
								systemWebInternal.SiteUsers.EnsureShareByLinkGuestUser(guestUserLogin, guestUserDisplayName);
							});
						}
						finally
						{
							share.Web.AllowUnsafeUpdates = allowUnsafeUpdates2;
						}
					}
					sPUser = share.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
					if (sPUser == null)
					{
						share.Web.SiteUsers.ClearAllVars();
						share.Web.SiteUsers.Undirty();
						sPUser = share.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
					}
				}
			}
		}
		return sPUser;
	}

	internal static bool RemoveLinkClaim(SPShare share)
	{
		if (share == null)
		{
			throw new ArgumentNullException("share");
		}
		SPPrincipal guestPrincipal = share.GuestPrincipal;
		if (guestPrincipal != null)
		{
			bool isReadWrite = ((!SPKillSwitch.IsActivated(GetRoleForLinkClaimKillSwitchId, "3/12/2018", "Kill GetRoleForLinkClaim")) ? share.ProvidesEditAccess : (share.GuestPrincipalSharingRole == Role.LimitedEdit));
			ISPShareableByLinkObject sharedObject = share.SharedObject;
			if (sharedObject.Item.HasUniqueRoleAssignments && sharedObject.Item.RoleAssignments.TryGetByPrincipalId(guestPrincipal.ID) != null)
			{
				sharedObject.Item.RoleAssignments.Remove(guestPrincipal);
				ULS.SendTraceTag(20726493u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPLinkClaimPrincipalCreationModule.RemoveLinkClaim: Successfully removed sharing link claim/user '{0}' from the ACL.", guestPrincipal.Name);
			}
			string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(isReadWrite, share.ShareableObjectUniqueId, SPShareByLinkHelper.SharingType.Default);
			if (sharedObject.Web.SiteUsers.GetByIDNoThrow(guestPrincipal.ID) != null)
			{
				if (guestPrincipal.LoginName == guestUserLogin)
				{
					sharedObject.Web.FirstUniqueRoleDefinitionWeb.SiteUsers.RemoveShareByLinkGuestUser(guestPrincipal.LoginName);
					ULS.SendTraceTag(20726494u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPLinkClaimPrincipalCreationModule.RemoveLinkClaim: Successfully removed sharing link guest user '{0}' from the web.", guestPrincipal.Name);
				}
				else
				{
					sharedObject.Web.FirstUniqueRoleDefinitionWeb.SiteUsers.RemoveShareByLinkGuestUser(guestPrincipal.LoginName);
					ULS.SendTraceTag(20726495u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPLinkClaimPrincipalCreationModule.RemoveLinkClaim: Successfully removed sharing link claim '{0}' from the web.", guestPrincipal.Name);
				}
			}
		}
		return true;
	}
}
