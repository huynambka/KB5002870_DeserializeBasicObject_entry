using System;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPCentralAdministrationAcl : SPAcl<SPCentralAdministrationRights>
{
	public static string DelegatedAdminsGroupName => SPConstants.DelegatedAdministratorsGroupId;

	public static SPGroup DelegatedAdmins => GetDelegatedAdmins(createIfMissing: false);

	internal SPCentralAdministrationAcl()
	{
	}

	internal SPCentralAdministrationAcl(SPCentralAdministrationAcl acl)
		: base((SPAcl<SPCentralAdministrationRights>)acl)
	{
	}

	internal SPCentralAdministrationAcl(string persistedAcl)
		: base(persistedAcl)
	{
	}

	internal static SPGroup GetDelegatedAdmins(bool createIfMissing)
	{
		SPContext current = SPContext.Current;
		if (current == null)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPSiteCollection sites = local.Sites;
			using SPSite sPSite = sites[""];
			using SPWeb adminWeb = sPSite.RootWeb;
			return GetDelegatedAdmins(createIfMissing, adminWeb);
		}
		return GetDelegatedAdminsFromContext(createIfMissing, current);
	}

	private static SPGroup GetDelegatedAdminsFromContext(bool createIfMissing, SPContext context)
	{
		if (context.DelegatedAdmins != null)
		{
			return context.DelegatedAdmins;
		}
		SPWeb web = context.Web;
		SPGroup delegatedAdmins = GetDelegatedAdmins(createIfMissing, web);
		if (delegatedAdmins != null)
		{
			context.DelegatedAdmins = delegatedAdmins;
		}
		return delegatedAdmins;
	}

	private static SPGroup GetDelegatedAdmins(bool createIfMissing, SPWeb adminWeb)
	{
		SPGroupCollection siteGroups = adminWeb.SiteGroups;
		string delegatedAdminsGroupName = DelegatedAdminsGroupName;
		SPGroup sPGroup;
		try
		{
			sPGroup = siteGroups[delegatedAdminsGroupName];
		}
		catch (SPException)
		{
			sPGroup = null;
		}
		if (createIfMissing && sPGroup == null)
		{
			siteGroups.Add(delegatedAdminsGroupName, adminWeb.Groups[SPConstants.FarmAdministratorsGroupId], adminWeb.CurrentUser, "");
			sPGroup = adminWeb.SiteGroups[delegatedAdminsGroupName];
			SPRoleDefinitionCollection roleDefinitions = adminWeb.RoleDefinitions;
			SPRoleAssignment sPRoleAssignment = new SPRoleAssignment(sPGroup);
			sPRoleAssignment.RoleDefinitionBindings.Add(roleDefinitions.GetByType(SPRoleType.Contributor));
			adminWeb.RoleAssignments.Add(sPRoleAssignment);
			sPGroup.AllowRequestToJoinLeave = false;
			sPGroup.AutoAcceptRequestToJoinLeave = false;
			sPGroup.OnlyAllowMembersViewMembership = false;
			sPGroup.AllowMembersEditMembership = false;
		}
		return sPGroup;
	}

	internal void OnUpdate()
	{
		if (!DoesUserHavePermissions(SPCentralAdministrationRights.ChangePermissions) && !SPFarm.Local.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
		SPContext current = SPContext.Current;
		SPGroup delegatedAdmins;
		if (current == null)
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPSiteCollection sites = local.Sites;
			using SPSite sPSite = sites[""];
			using SPWeb adminWeb = sPSite.RootWeb;
			delegatedAdmins = GetDelegatedAdmins(createIfMissing: true, adminWeb);
			UpdateDelegatedAdmins(delegatedAdmins);
			return;
		}
		delegatedAdmins = GetDelegatedAdminsFromContext(createIfMissing: true, current);
		UpdateDelegatedAdmins(delegatedAdmins);
	}

	private void UpdateDelegatedAdmins(SPGroup delegatedAdmins)
	{
		using (IEnumerator<SPAce<SPCentralAdministrationRights>> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPAce<SPCentralAdministrationRights> current = enumerator.Current;
				if (current == null)
				{
					throw new ArgumentNullException("ace");
				}
				if (0 == (current.GrantRightsMask & SPCentralAdministrationRights.Read))
				{
					continue;
				}
				if (SPClaimEncodingManager.IsEncodedClaim(current.PrincipalName))
				{
					string text = null;
					SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(current.PrincipalName);
					if (sPClaim == null)
					{
						ULS.SendTraceTag(1718575926u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The claim '{0}' could not be added to the delegated administrators group because it could not be decoded.", current.PrincipalName);
						throw new InvalidOperationException();
					}
					if (SPActiveDirectoryClaimProvider.IsUserClaim(sPClaim))
					{
						text = sPClaim.Value;
					}
					else if (SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(sPClaim))
					{
						SecurityIdentifier securityIdentifier = new SecurityIdentifier(sPClaim.Value);
						NTAccount nTAccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
						text = nTAccount.ToString();
					}
					if (text == null)
					{
						ULS.SendTraceTag(1718575925u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The claim '{0}' could not be added to the delegated administrators group because it does not represent a user or security group.", sPClaim.ToString());
						throw new ArgumentOutOfRangeException("claim");
					}
					AddPrincipalToGroup(delegatedAdmins, text);
				}
				else
				{
					AddPrincipalToGroup(delegatedAdmins, current.PrincipalName);
				}
			}
		}
		delegatedAdmins.Update();
	}

	private void AddPrincipalToGroup(SPGroup group, string principalName)
	{
		if (group == null)
		{
			throw new ArgumentNullException("group");
		}
		if (principalName == null)
		{
			throw new ArgumentNullException("principalName");
		}
		SPUser byLoginNoThrow = group.Users.GetByLoginNoThrow(principalName);
		if (byLoginNoThrow == null)
		{
			group.AddUser(principalName, null, principalName, null);
		}
	}

	protected override ulong CalculatePermissions()
	{
		if (base.Count == 0)
		{
			return 0uL;
		}
		return base.CalculatePermissions();
	}
}
