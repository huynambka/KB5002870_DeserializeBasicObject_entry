using System;
using System.Globalization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017CF RID: 6095
	internal class SecurityCheck
	{
		// Token: 0x0600FCD4 RID: 64724 RVA: 0x00638238 File Offset: 0x00636438
		internal static bool DoesUserHavePermissions(SPSite site, object oAcl, SPBasePermissions perm)
		{
			return (perm & (SPBasePermissions)site.Request.GetEffectiveRightsForCurrentUser(site.Url, oAcl, 0UL)) == perm;
		}

		// Token: 0x0600FCD5 RID: 64725 RVA: 0x00638254 File Offset: 0x00636454
		public static bool OnWebExport(DeploymentStreamingContext context, object oAcl)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || SecurityCheck.DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ManageWeb);
			SecurityCheck.Log(flag, context, "OnWebExport");
			return flag;
		}

		// Token: 0x0600FCD6 RID: 64726 RVA: 0x00638290 File Offset: 0x00636490
		public static bool OnWebExport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			SecurityCheck.Log(flag, context, "OnWebExport");
			return flag;
		}

		// Token: 0x0600FCD7 RID: 64727 RVA: 0x006382C4 File Offset: 0x006364C4
		public static bool OnWebImport(ImportStreamingContext context, SPWeb parentWeb, SPWeb currentWeb)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || (!context.Settings.RetainObjectIdentity && currentWeb != null && currentWeb.DoesUserHavePermissions(SPBasePermissions.ManageWeb));
			SecurityCheck.Log(flag, context, "OnWebImport");
			return flag;
		}

		// Token: 0x0600FCD8 RID: 64728 RVA: 0x00638314 File Offset: 0x00636514
		public static bool OnFileExport(DeploymentStreamingContext context, SPWeb web, SPFile file)
		{
			bool flag;
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				flag = true;
			}
			else if (file.Item != null)
			{
				flag = file.Item.DoesUserHavePermissions(SPBasePermissions.ViewListItems);
			}
			else
			{
				flag = web.DoesUserHavePermissions(SPBasePermissions.ViewPages);
			}
			SecurityCheck.Log(flag, context, "OnFileExport");
			return flag;
		}

		// Token: 0x0600FCD9 RID: 64729 RVA: 0x00638364 File Offset: 0x00636564
		public static bool OnFileExport(DeploymentStreamingContext context, object oAcl)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || SecurityCheck.DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
			SecurityCheck.Log(flag, context, "OnFileExport");
			return flag;
		}

		// Token: 0x0600FCDA RID: 64730 RVA: 0x0063839C File Offset: 0x0063659C
		public static bool OnFileImport(ImportStreamingContext context, bool bGhostFile, bool bFileExists, SPWeb web, SPListItem item)
		{
			bool flag;
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				flag = true;
			}
			else if (context.Settings.RetainObjectIdentity)
			{
				flag = false;
			}
			else if (bFileExists && item != null)
			{
				flag = item.DoesUserHavePermissions(SPBasePermissions.EditListItems);
			}
			else
			{
				flag = web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
			}
			SecurityCheck.Log(flag, context, "OnFileImport");
			return flag;
		}

		// Token: 0x0600FCDB RID: 64731 RVA: 0x006383F8 File Offset: 0x006365F8
		public static bool OnFolderExport(DeploymentStreamingContext context, SPWeb web, SPFolder folder)
		{
			bool flag;
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				flag = true;
			}
			else if (folder.Item != null)
			{
				flag = folder.Item.DoesUserHavePermissions(SPBasePermissions.ViewListItems);
			}
			else
			{
				flag = web.DoesUserHavePermissions(SPBasePermissions.ViewPages);
			}
			SecurityCheck.Log(flag, context, "OnFolderExport");
			return flag;
		}

		// Token: 0x0600FCDC RID: 64732 RVA: 0x00638448 File Offset: 0x00636648
		public static bool OnFolderExport(DeploymentStreamingContext context, object oAcl)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || SecurityCheck.DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
			SecurityCheck.Log(flag, context, "OnFolderExport");
			return flag;
		}

		// Token: 0x0600FCDD RID: 64733 RVA: 0x00638480 File Offset: 0x00636680
		public static bool OnFolderImport(ImportStreamingContext context, SPWeb web, SPFolder folder)
		{
			bool flag = false;
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				flag = true;
			}
			else if (context.Settings.RetainObjectIdentity)
			{
				flag = false;
			}
			else if (context.Settings.MigrationType == SPMigrationType.Copy && context.Settings.UserToken != null)
			{
				flag = true;
			}
			else
			{
				SPList splist = null;
				if (folder != null)
				{
					Guid containingDocumentLibrary = folder.ContainingDocumentLibrary;
					if (!containingDocumentLibrary.Equals(Guid.Empty))
					{
						splist = web.Lists[containingDocumentLibrary];
						if (splist != null)
						{
							flag = splist.DoesUserHavePermissions(SPBasePermissions.ManageLists);
						}
					}
				}
				if (splist == null)
				{
					flag = web.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
				}
			}
			SecurityCheck.Log(flag, context, "OnFolderImport");
			return flag;
		}

		// Token: 0x0600FCDE RID: 64734 RVA: 0x00638520 File Offset: 0x00636720
		public static bool OnListExport(DeploymentStreamingContext context, SPList list)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || list.DoesUserHavePermissions(SPBasePermissions.ViewListItems);
			SecurityCheck.Log(flag, context, "OnListExport");
			return flag;
		}

		// Token: 0x0600FCDF RID: 64735 RVA: 0x00638554 File Offset: 0x00636754
		public static bool OnListExport(DeploymentStreamingContext context, object oAcl)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || SecurityCheck.DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
			SecurityCheck.Log(flag, context, "OnListExport");
			return flag;
		}

		// Token: 0x0600FCE0 RID: 64736 RVA: 0x0063858C File Offset: 0x0063678C
		public static bool OnListImport(ImportStreamingContext context, SPWeb web, SPList list)
		{
			bool flag;
			if (context.IsCurrentUserSiteAdminOrAuditor)
			{
				flag = true;
			}
			else if (context.Settings.RetainObjectIdentity)
			{
				flag = false;
			}
			else if (list == null)
			{
				flag = web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			}
			else
			{
				flag = list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			}
			SecurityCheck.Log(flag, context, "OnListImport");
			return flag;
		}

		// Token: 0x0600FCE1 RID: 64737 RVA: 0x006385E4 File Offset: 0x006367E4
		public static bool OnListItemExport(DeploymentStreamingContext context, object oAcl)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || SecurityCheck.DoesUserHavePermissions(context.Site, oAcl, SPBasePermissions.ViewListItems);
			SecurityCheck.Log(flag, context, "OnListItemExport");
			return flag;
		}

		// Token: 0x0600FCE2 RID: 64738 RVA: 0x0063861C File Offset: 0x0063681C
		public static bool OnListItemImport(ImportStreamingContext context, SPList list, SPListItem item)
		{
			bool flag;
			if (context.IsCurrentUserSiteAdminOrAuditor && context.HasAddAndCustomizePagesPermission)
			{
				flag = true;
			}
			else if (context.Settings.RetainObjectIdentity)
			{
				flag = false;
			}
			else if (context.Settings.MigrationType == SPMigrationType.Copy && context.Settings.UserToken != null)
			{
				flag = true;
			}
			else if (item == null)
			{
				flag = list.DoesUserHavePermissions(SPBasePermissions.AddListItems | SPBasePermissions.AddAndCustomizePages);
			}
			else
			{
				flag = item.DoesUserHavePermissions(SPBasePermissions.EditListItems | SPBasePermissions.AddAndCustomizePages);
			}
			SecurityCheck.Log(flag, context, "OnListItemImport");
			return flag;
		}

		// Token: 0x0600FCE3 RID: 64739 RVA: 0x0063869C File Offset: 0x0063689C
		public static bool OnWebStructureExport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			SecurityCheck.Log(flag, context, "OnWebStructureExport");
			return flag;
		}

		// Token: 0x0600FCE4 RID: 64740 RVA: 0x006386D0 File Offset: 0x006368D0
		public static bool OnWebStructureImport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageWeb);
			SecurityCheck.Log(flag, context, "OnWebStructureImport");
			return flag;
		}

		// Token: 0x0600FCE5 RID: 64741 RVA: 0x00638704 File Offset: 0x00636904
		public static bool OnContentTypeExport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			SecurityCheck.Log(flag, context, "OnContentTypeExport");
			return flag;
		}

		// Token: 0x0600FCE6 RID: 64742 RVA: 0x00638738 File Offset: 0x00636938
		public static bool OnContentTypeImport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			SecurityCheck.Log(flag, context, "OnContentTypeImport");
			return flag;
		}

		// Token: 0x0600FCE7 RID: 64743 RVA: 0x0063876C File Offset: 0x0063696C
		public static bool OnContentTypeImport(DeploymentStreamingContext context, SPList list)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || list.DoesUserHavePermissions(SPBasePermissions.ManageLists);
			SecurityCheck.Log(flag, context, "OnContentTypeImport");
			return flag;
		}

		// Token: 0x0600FCE8 RID: 64744 RVA: 0x006387A0 File Offset: 0x006369A0
		public static bool OnUserGroupExport(DeploymentStreamingContext context)
		{
			bool isCurrentUserSiteAdminOrAuditor = context.IsCurrentUserSiteAdminOrAuditor;
			SecurityCheck.Log(isCurrentUserSiteAdminOrAuditor, context, "OnUserGroupExport");
			return isCurrentUserSiteAdminOrAuditor;
		}

		// Token: 0x0600FCE9 RID: 64745 RVA: 0x006387C4 File Offset: 0x006369C4
		public static bool OnUserGroupImport(DeploymentStreamingContext context)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor;
			ImportStreamingContext importStreamingContext = context as ImportStreamingContext;
			flag = flag || (importStreamingContext != null && importStreamingContext.Settings.MigrationType == SPMigrationType.Copy && importStreamingContext.Settings.UserToken != null);
			SecurityCheck.Log(flag, context, "OnUserGroupImport");
			return flag;
		}

		// Token: 0x0600FCEA RID: 64746 RVA: 0x00638818 File Offset: 0x00636A18
		public static bool OnRoleExport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			SecurityCheck.Log(flag, context, "OnRoleExport");
			return flag;
		}

		// Token: 0x0600FCEB RID: 64747 RVA: 0x00638850 File Offset: 0x00636A50
		public static bool OnRoleImport(DeploymentStreamingContext context, SPWeb web)
		{
			bool flag = context.IsCurrentUserSiteAdminOrAuditor || web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
			SecurityCheck.Log(flag, context, "OnRoleImport");
			return flag;
		}

		// Token: 0x0600FCEC RID: 64748 RVA: 0x00638885 File Offset: 0x00636A85
		public static void Log(bool bResult, DeploymentStreamingContext context, string strFunctionName)
		{
			if (!bResult)
			{
				context.ObjectManager.Settings.Logger.Log(DeploymentLogSeverity.Debug, string.Format(CultureInfo.InvariantCulture, "Security check failed in ", new object[0]) + strFunctionName);
			}
		}
	}
}
