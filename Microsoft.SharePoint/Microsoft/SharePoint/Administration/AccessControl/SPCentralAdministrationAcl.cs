using System;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AccessControl
{
	// Token: 0x0200078C RID: 1932
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPCentralAdministrationAcl : SPAcl<SPCentralAdministrationRights>
	{
		// Token: 0x06004B3F RID: 19263 RVA: 0x0024B20F File Offset: 0x0024940F
		internal SPCentralAdministrationAcl()
		{
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x0024B217 File Offset: 0x00249417
		internal SPCentralAdministrationAcl(SPCentralAdministrationAcl acl)
			: base(acl)
		{
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x0024B220 File Offset: 0x00249420
		internal SPCentralAdministrationAcl(string persistedAcl)
			: base(persistedAcl)
		{
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x06004B42 RID: 19266 RVA: 0x0024B229 File Offset: 0x00249429
		public static string DelegatedAdminsGroupName
		{
			get
			{
				return SPConstants.DelegatedAdministratorsGroupId;
			}
		}

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06004B43 RID: 19267 RVA: 0x0024B230 File Offset: 0x00249430
		public static SPGroup DelegatedAdmins
		{
			get
			{
				return SPCentralAdministrationAcl.GetDelegatedAdmins(false);
			}
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x0024B238 File Offset: 0x00249438
		internal static SPGroup GetDelegatedAdmins(bool createIfMissing)
		{
			SPContext spcontext = SPContext.Current;
			SPGroup spgroup;
			if (spcontext == null)
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				SPSiteCollection sites = local.Sites;
				using (SPSite spsite = sites[""])
				{
					using (SPWeb rootWeb = spsite.RootWeb)
					{
						spgroup = SPCentralAdministrationAcl.GetDelegatedAdmins(createIfMissing, rootWeb);
					}
					return spgroup;
				}
			}
			spgroup = SPCentralAdministrationAcl.GetDelegatedAdminsFromContext(createIfMissing, spcontext);
			return spgroup;
		}

		// Token: 0x06004B45 RID: 19269 RVA: 0x0024B2BC File Offset: 0x002494BC
		private static SPGroup GetDelegatedAdminsFromContext(bool createIfMissing, SPContext context)
		{
			if (context.DelegatedAdmins != null)
			{
				return context.DelegatedAdmins;
			}
			SPWeb web = context.Web;
			SPGroup delegatedAdmins = SPCentralAdministrationAcl.GetDelegatedAdmins(createIfMissing, web);
			if (delegatedAdmins != null)
			{
				context.DelegatedAdmins = delegatedAdmins;
			}
			return delegatedAdmins;
		}

		// Token: 0x06004B46 RID: 19270 RVA: 0x0024B2F4 File Offset: 0x002494F4
		private static SPGroup GetDelegatedAdmins(bool createIfMissing, SPWeb adminWeb)
		{
			SPGroupCollection siteGroups = adminWeb.SiteGroups;
			string delegatedAdminsGroupName = SPCentralAdministrationAcl.DelegatedAdminsGroupName;
			SPGroup spgroup;
			try
			{
				spgroup = siteGroups[delegatedAdminsGroupName];
			}
			catch (SPException)
			{
				spgroup = null;
			}
			if (createIfMissing && spgroup == null)
			{
				siteGroups.Add(delegatedAdminsGroupName, adminWeb.Groups[SPConstants.FarmAdministratorsGroupId], adminWeb.CurrentUser, "");
				spgroup = adminWeb.SiteGroups[delegatedAdminsGroupName];
				SPRoleDefinitionCollection roleDefinitions = adminWeb.RoleDefinitions;
				SPRoleAssignment sproleAssignment = new SPRoleAssignment(spgroup);
				sproleAssignment.RoleDefinitionBindings.Add(roleDefinitions.GetByType(SPRoleType.Contributor));
				adminWeb.RoleAssignments.Add(sproleAssignment);
				spgroup.AllowRequestToJoinLeave = false;
				spgroup.AutoAcceptRequestToJoinLeave = false;
				spgroup.OnlyAllowMembersViewMembership = false;
				spgroup.AllowMembersEditMembership = false;
			}
			return spgroup;
		}

		// Token: 0x06004B47 RID: 19271 RVA: 0x0024B3B0 File Offset: 0x002495B0
		internal void OnUpdate()
		{
			if (!base.DoesUserHavePermissions(SPCentralAdministrationRights.ChangePermissions) && !SPFarm.Local.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
			SPContext spcontext = SPContext.Current;
			SPGroup spgroup;
			if (spcontext == null)
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				SPSiteCollection sites = local.Sites;
				using (SPSite spsite = sites[""])
				{
					using (SPWeb rootWeb = spsite.RootWeb)
					{
						spgroup = SPCentralAdministrationAcl.GetDelegatedAdmins(true, rootWeb);
						this.UpdateDelegatedAdmins(spgroup);
					}
					return;
				}
			}
			spgroup = SPCentralAdministrationAcl.GetDelegatedAdminsFromContext(true, spcontext);
			this.UpdateDelegatedAdmins(spgroup);
		}

		// Token: 0x06004B48 RID: 19272 RVA: 0x0024B474 File Offset: 0x00249674
		private void UpdateDelegatedAdmins(SPGroup delegatedAdmins)
		{
			foreach (SPAce<SPCentralAdministrationRights> space in this)
			{
				if (space == null)
				{
					throw new ArgumentNullException("ace");
				}
				if (SPCentralAdministrationRights.None != (space.GrantRightsMask & SPCentralAdministrationRights.Read))
				{
					if (SPClaimEncodingManager.IsEncodedClaim(space.PrincipalName))
					{
						string text = null;
						SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(space.PrincipalName);
						if (spclaim == null)
						{
							ULS.SendTraceTag(1718575926U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The claim '{0}' could not be added to the delegated administrators group because it could not be decoded.", new object[] { space.PrincipalName });
							throw new InvalidOperationException();
						}
						if (SPActiveDirectoryClaimProvider.IsUserClaim(spclaim))
						{
							text = spclaim.Value;
						}
						else if (SPActiveDirectoryClaimProvider.IsSecurityGroupClaim(spclaim))
						{
							SecurityIdentifier securityIdentifier = new SecurityIdentifier(spclaim.Value);
							NTAccount ntaccount = (NTAccount)securityIdentifier.Translate(typeof(NTAccount));
							text = ntaccount.ToString();
						}
						if (text == null)
						{
							ULS.SendTraceTag(1718575925U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The claim '{0}' could not be added to the delegated administrators group because it does not represent a user or security group.", new object[] { spclaim.ToString() });
							throw new ArgumentOutOfRangeException("claim");
						}
						this.AddPrincipalToGroup(delegatedAdmins, text);
					}
					else
					{
						this.AddPrincipalToGroup(delegatedAdmins, space.PrincipalName);
					}
				}
			}
			delegatedAdmins.Update();
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x0024B5E0 File Offset: 0x002497E0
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
			if (byLoginNoThrow != null)
			{
				return;
			}
			group.AddUser(principalName, null, principalName, null);
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x0024B624 File Offset: 0x00249824
		protected override ulong CalculatePermissions()
		{
			if (base.Count == 0)
			{
				return 0UL;
			}
			return base.CalculatePermissions();
		}
	}
}
