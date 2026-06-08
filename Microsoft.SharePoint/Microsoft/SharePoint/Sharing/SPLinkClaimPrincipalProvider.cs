using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E8D RID: 7821
	internal class SPLinkClaimPrincipalProvider
	{
		// Token: 0x06013554 RID: 79188 RVA: 0x0076A0C8 File Offset: 0x007682C8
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
				case SPRoleType.Reader:
					return Role.LimitedView;
				case SPRoleType.Contributor:
				case SPRoleType.WebDesigner:
				case SPRoleType.Administrator:
				case SPRoleType.Editor:
					return Role.LimitedEdit;
				case SPRoleType.Reviewer:
					return Role.Review;
				default:
					return Role.None;
				}
				break;
			default:
				ULS.SendTraceTag(19522967U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPLinkClaimPrincipalProvider: Share has invalid ShareKind value = {0}", new object[] { share.ShareKind });
				throw new ArgumentOutOfRangeException("share", "Share has invalid ShareKind value");
			}
		}

		// Token: 0x06013555 RID: 79189 RVA: 0x0076A180 File Offset: 0x00768380
		internal static SPRoleDefinition GetRoleDefinitionForLinkClaim(SPShare share)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPRoleDefinition sproleDefinition = null;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(share.Web);
				switch (share.ShareKind)
				{
				case SharingLinkKind.OrganizationView:
				case SharingLinkKind.AnonymousView:
					sproleDefinition = standardRoleDefinitions.LimitedReader;
					break;
				case SharingLinkKind.OrganizationEdit:
				case SharingLinkKind.AnonymousEdit:
					sproleDefinition = standardRoleDefinitions.LimitedEditor;
					break;
				case SharingLinkKind.Flexible:
					switch (share.SharingGroupRoleDefinition.Type)
					{
					case SPRoleType.Reader:
						sproleDefinition = standardRoleDefinitions.LimitedReader;
						break;
					case SPRoleType.Contributor:
					case SPRoleType.WebDesigner:
					case SPRoleType.Administrator:
					case SPRoleType.Editor:
						sproleDefinition = standardRoleDefinitions.LimitedEditor;
						break;
					}
					break;
				default:
					ULS.SendTraceTag(19522968U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPLinkClaimPrincipalProvider.GetRoleDefinitionForLinkClaim: Share has invalid ShareKind value = {0}", new object[] { share.ShareKind });
					throw new ArgumentOutOfRangeException("share", "Share has invalid ShareKind value");
				}
				if (sproleDefinition == null)
				{
					SPBasePermissions basePermissions = share.SharingGroupRoleDefinition.BasePermissions;
					if ((basePermissions & standardRoleDefinitions.LimitedEditor.BasePermissions) == standardRoleDefinitions.LimitedEditor.BasePermissions)
					{
						sproleDefinition = standardRoleDefinitions.LimitedEditor;
					}
					else if ((basePermissions & standardRoleDefinitions.LimitedReader.BasePermissions) == standardRoleDefinitions.LimitedReader.BasePermissions)
					{
						sproleDefinition = standardRoleDefinitions.LimitedReader;
					}
					else
					{
						sproleDefinition = share.SharingGroupRoleDefinition;
					}
				}
			}
			return sproleDefinition;
		}

		// Token: 0x06013556 RID: 79190 RVA: 0x0076A344 File Offset: 0x00768544
		internal static SPPrincipal GetLinkClaim(SPShare share, SPWeb systemWeb = null)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPUser spuser = null;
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
					spuser = share.Web.SiteUsers.GetByIDNoThrow(systemGuestSharePrincipal.ID);
					if (spuser == null)
					{
						share.Web.SiteUsers.ClearAllVars();
						share.Web.SiteUsers.Undirty();
						spuser = share.Web.SiteUsers.GetByIDNoThrow(systemGuestSharePrincipal.ID);
					}
				}
				else
				{
					bool flag;
					if (SPKillSwitch.IsActivated(SPLinkClaimPrincipalProvider.GetRoleForLinkClaimKillSwitchId, "3/12/2018", "Kill GetRoleForLinkClaim"))
					{
						flag = share.GuestPrincipalSharingRole == Role.LimitedEdit;
					}
					else
					{
						flag = share.ProvidesEditAccess;
					}
					string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(flag, share.ShareableObjectUniqueId, SPShareByLinkHelper.SharingType.Default);
					spuser = share.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
					if (spuser == null)
					{
						string guestUserDisplayName = SPShareByLinkHelper.GetGuestUserDisplayName(share.Web, flag);
						if (systemWeb != null)
						{
							systemWeb.SiteUsers.EnsureShareByLinkGuestUser(guestUserLogin, guestUserDisplayName, null);
						}
						else
						{
							bool allowUnsafeUpdates2 = share.Web.AllowUnsafeUpdates;
							try
							{
								share.Web.AllowUnsafeUpdates = true;
								SPSecurity.RunWithSystemSiteAndWeb(share.Web, delegate(SPSite systemSite, SPWeb systemWebInternal)
								{
									systemWebInternal.SiteUsers.EnsureShareByLinkGuestUser(guestUserLogin, guestUserDisplayName, null);
								});
							}
							finally
							{
								share.Web.AllowUnsafeUpdates = allowUnsafeUpdates2;
							}
						}
						spuser = share.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
						if (spuser == null)
						{
							share.Web.SiteUsers.ClearAllVars();
							share.Web.SiteUsers.Undirty();
							spuser = share.Web.SiteUsers.GetByLoginNoThrow(guestUserLogin);
						}
					}
				}
			}
			return spuser;
		}

		// Token: 0x06013557 RID: 79191 RVA: 0x0076A5F0 File Offset: 0x007687F0
		internal static bool RemoveLinkClaim(SPShare share)
		{
			if (share == null)
			{
				throw new ArgumentNullException("share");
			}
			SPPrincipal guestPrincipal = share.GuestPrincipal;
			if (guestPrincipal != null)
			{
				bool flag;
				if (SPKillSwitch.IsActivated(SPLinkClaimPrincipalProvider.GetRoleForLinkClaimKillSwitchId, "3/12/2018", "Kill GetRoleForLinkClaim"))
				{
					flag = share.GuestPrincipalSharingRole == Role.LimitedEdit;
				}
				else
				{
					flag = share.ProvidesEditAccess;
				}
				ISPShareableByLinkObject sharedObject = share.SharedObject;
				if (sharedObject.Item.HasUniqueRoleAssignments && sharedObject.Item.RoleAssignments.TryGetByPrincipalId(guestPrincipal.ID) != null)
				{
					sharedObject.Item.RoleAssignments.Remove(guestPrincipal);
					ULS.SendTraceTag(20726493U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPLinkClaimPrincipalCreationModule.RemoveLinkClaim: Successfully removed sharing link claim/user '{0}' from the ACL.", new object[] { guestPrincipal.Name });
				}
				string guestUserLogin = SPShareByLinkHelper.GetGuestUserLogin(flag, share.ShareableObjectUniqueId, SPShareByLinkHelper.SharingType.Default);
				if (sharedObject.Web.SiteUsers.GetByIDNoThrow(guestPrincipal.ID) != null)
				{
					if (guestPrincipal.LoginName == guestUserLogin)
					{
						sharedObject.Web.FirstUniqueRoleDefinitionWeb.SiteUsers.RemoveShareByLinkGuestUser(guestPrincipal.LoginName);
						ULS.SendTraceTag(20726494U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPLinkClaimPrincipalCreationModule.RemoveLinkClaim: Successfully removed sharing link guest user '{0}' from the web.", new object[] { guestPrincipal.Name });
					}
					else
					{
						sharedObject.Web.FirstUniqueRoleDefinitionWeb.SiteUsers.RemoveShareByLinkGuestUser(guestPrincipal.LoginName);
						ULS.SendTraceTag(20726495U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPLinkClaimPrincipalCreationModule.RemoveLinkClaim: Successfully removed sharing link claim '{0}' from the web.", new object[] { guestPrincipal.Name });
					}
				}
			}
			return true;
		}

		// Token: 0x0400C9E1 RID: 51681
		private static readonly Guid GetRoleForLinkClaimKillSwitchId = new Guid("BD2AF509-7AFA-492C-8AF3-955B19D44417");

		// Token: 0x02001E8F RID: 7823
		internal class SPLinkClaimPrincipalCreationModule : ISPShareOperationsModule
		{
			// Token: 0x17005DD2 RID: 24018
			// (get) Token: 0x0601355D RID: 79197 RVA: 0x0076A785 File Offset: 0x00768985
			public string Name
			{
				get
				{
					return "SPLinkClaimPrincipalCreationModule";
				}
			}

			// Token: 0x0601355E RID: 79198 RVA: 0x0076A78C File Offset: 0x0076898C
			public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				if (!pipelineWorkingObject.Share.AllowAnonymous)
				{
					return true;
				}
				SPPrincipal spprincipal;
				if (pipelineWorkingObject.SystemWeb != null)
				{
					spprincipal = pipelineWorkingObject.Share.GetGuestPrincipalUsingSystemWeb(pipelineWorkingObject.SystemWeb);
					if (spprincipal == null)
					{
						spprincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(pipelineWorkingObject.Share, pipelineWorkingObject.SystemWeb);
						pipelineWorkingObject.Share.GuestPrincipal = spprincipal;
					}
				}
				else
				{
					spprincipal = pipelineWorkingObject.Share.GuestPrincipal;
					if (spprincipal == null)
					{
						spprincipal = SPLinkClaimPrincipalProvider.GetLinkClaim(pipelineWorkingObject.Share, null);
						pipelineWorkingObject.Share.GuestPrincipal = spprincipal;
					}
				}
				if (spprincipal != null)
				{
					ULS.SendTraceTag(22057097U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Link claim was retrieved.");
					return true;
				}
				ULS.SendTraceTag(19522971U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Link claim could not be retrieved.");
				return false;
			}

			// Token: 0x0601355F RID: 79199 RVA: 0x0076A844 File Offset: 0x00768A44
			public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				SPLinkClaimPrincipalProvider.RemoveLinkClaim(pipelineWorkingObject.Share);
				return true;
			}
		}

		// Token: 0x02001E90 RID: 7824
		internal class SPLinkClaimPrincipalRemovalModule : ISPShareOperationsModule
		{
			// Token: 0x17005DD3 RID: 24019
			// (get) Token: 0x06013561 RID: 79201 RVA: 0x0076A85B File Offset: 0x00768A5B
			public string Name
			{
				get
				{
					return "SPLinkClaimPrincipalRemovalModule";
				}
			}

			// Token: 0x06013562 RID: 79202 RVA: 0x0076A862 File Offset: 0x00768A62
			public bool Process(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				SPLinkClaimPrincipalProvider.RemoveLinkClaim(pipelineWorkingObject.Share);
				return true;
			}

			// Token: 0x06013563 RID: 79203 RVA: 0x0076A871 File Offset: 0x00768A71
			public bool RollBack(SPSharePipelineWorkingObject pipelineWorkingObject)
			{
				ULS.SendTraceTag(19522972U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Rollback of sharing link claim removal is not possible. Sharing link claim has been deleted permenantly.");
				return true;
			}
		}
	}
}
